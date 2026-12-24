Imports System.Web.UI.WebControls
Imports System.Globalization
Imports Newtonsoft.Json

' Admin › New order – record a sale made outside the website (WhatsApp, phone, in store, events).
Public Class CreateOrder
    Inherits AdminPage

    Private ReadOnly db As New indiabobblesEntities
    Private Shared ReadOnly INR As New CultureInfo("en-IN")

    Private Shared ReadOnly States As String() = {
        "Andaman and Nicobar Islands", "Andhra Pradesh", "Arunachal Pradesh", "Assam", "Bihar", "Chandigarh",
        "Chhattisgarh", "Dadra and Nagar Haveli and Daman and Diu", "Delhi", "Goa", "Gujarat", "Haryana",
        "Himachal Pradesh", "Jammu and Kashmir", "Jharkhand", "Karnataka", "Kerala", "Ladakh", "Lakshadweep",
        "Madhya Pradesh", "Maharashtra", "Manipur", "Meghalaya", "Mizoram", "Nagaland", "Odisha", "Puducherry",
        "Punjab", "Rajasthan", "Sikkim", "Tamil Nadu", "Telangana", "Tripura", "Uttar Pradesh", "Uttarakhand",
        "West Bengal"}

    ''' <summary>One line of the order as sent by the page.</summary>
    Public Class ItemInput
        Public Property pid As Integer
        Public Property name As String
        Public Property qty As Integer
        Public Property price As Decimal
    End Class

    ''' <summary>Active products for the picker, as JSON for the page script.</summary>
    Protected ReadOnly Property ProductsJson As String
        Get
            Dim list = db.Products.Where(Function(p) p.Status = 0).OrderBy(Function(p) p.Name).ToList() _
                .Select(Function(p) New With {
                    .id = p.ID,
                    .name = p.Name,
                    .code = p.ProductCode,
                    .price = p.SalePrice,
                    .out = p.OutofStock,
                    .img = ResolveImg(ProductImage(p))
                }).ToList()
            Return JsonConvert.SerializeObject(list, New JsonSerializerSettings With {.StringEscapeHandling = StringEscapeHandling.EscapeHtml})
        End Get
    End Property

    Protected ReadOnly Property DefaultCodFee As String
        Get
            Return New OrderManager().CODFee.ToString("0.##", CultureInfo.InvariantCulture)
        End Get
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        ' Only admins may create orders
        If CurrentUser Is Nothing OrElse ForbidUserAccess(MemberTypeType.Admin) Then
            Response.Redirect("~/", True)
            Return
        End If

        SameBillingCheckBox.InputAttributes("class") = "form-check-input"
        SendReceiptCheckBox.InputAttributes("class") = "form-check-input"

        If Not IsPostBack Then
            FillStates(StateDropDown)
            FillStates(BillStateDropDown)
            PaidOnTextBox.Text = DateTime.Now.ToString("yyyy-MM-dd")
            ItemsHidden.Value = "[]"
        End If
    End Sub

    Private Shared Sub FillStates(dd As DropDownList)
        dd.Items.Clear()
        dd.Items.Add(New ListItem("Select state…", ""))
        For Each s In States
            dd.Items.Add(New ListItem(s, s))
        Next
    End Sub

    Private Shared Function ProductImage(p As Product) As String
        If Not String.IsNullOrWhiteSpace(p.ThumbPath) Then Return p.ThumbPath
        Dim ph = p.ProductPhotoes.FirstOrDefault()
        Return If(ph Is Nothing, "", ph.ImagePath)
    End Function

    Private Function ResolveImg(path As String) As String
        If String.IsNullOrWhiteSpace(path) Then Return ""
        If path.StartsWith("~") Then Return ResolveUrl(path)
        Return path
    End Function

    Private Shared Function Money(text As String) As Decimal
        Dim d As Decimal
        Dim clean As String = If(text, "").Replace("₹", "").Replace(",", "").Trim()
        If Not Decimal.TryParse(clean, NumberStyles.Number, CultureInfo.InvariantCulture, d) Then d = 0D
        Return Math.Round(Math.Max(d, 0D), 2)
    End Function

    Private Shared Function Digits(s As String) As String
        Return New String(If(s, "").Where(AddressOf Char.IsDigit).ToArray())
    End Function

    Protected Sub SaveButton_Click(ByVal sender As Object, ByVal e As EventArgs) Handles SaveButton.Click
        Dim errors As New List(Of String)

        ' ---------- Read the form ----------
        Dim name As String = NameTextBox.Text.Trim()
        Dim email As String = EmailTextBox.Text.Trim().ToLowerInvariant()
        Dim phone As String = PhoneTextBox.Text.Trim()
        Dim source As String = SourceDropDown.SelectedValue
        Dim inStore As Boolean = StoreRadio.Checked
        Dim mode As String = PaymentModeDropDown.SelectedValue
        If inStore AndAlso mode = "COD" Then mode = "Cash"
        Dim isCod As Boolean = (mode = "COD")
        Dim isPaid As Boolean = Not isCod AndAlso mode <> "Unpaid"

        If name = "" Then errors.Add("Enter the buyer's name.")
        If email = "" AndAlso phone = "" Then errors.Add("Enter the buyer's mobile number or email.")
        If email <> "" AndAlso Not Utility.ValidateEmail(email) Then errors.Add("The email address doesn't look right.")
        If phone <> "" AndAlso Digits(phone).Length < 10 Then errors.Add("The mobile number should have at least 10 digits.")

        Dim shipAddress As String = AddressTextBox.Text.Trim()
        Dim shipCity As String = CityTextBox.Text.Trim()
        Dim shipState As String = StateDropDown.SelectedValue
        Dim shipZip As String = PincodeTextBox.Text.Trim()
        If Not inStore Then
            If shipAddress = "" Then errors.Add("Enter the delivery address.")
            If shipCity = "" Then errors.Add("Enter the delivery city.")
            If shipState = "" Then errors.Add("Choose the delivery state.")
            If Digits(shipZip).Length <> 6 OrElse shipZip.Length <> 6 Then errors.Add("The pincode should be 6 digits.")
        End If

        ' ---------- Items ----------
        Dim inputs As List(Of ItemInput) = Nothing
        Try
            inputs = JsonConvert.DeserializeObject(Of List(Of ItemInput))(If(ItemsHidden.Value, "[]"))
        Catch
            inputs = Nothing
        End Try
        If inputs Is Nothing Then inputs = New List(Of ItemInput)

        Dim lines As New List(Of OrderItem)
        For Each it In inputs
            If it Is Nothing Then Continue For
            Dim qty As Integer = Math.Max(1, Math.Min(999, it.qty))
            Dim price As Decimal = Math.Round(Math.Max(0D, it.price), 2)
            Dim line As New OrderItem With {.Quantity = qty, .Price = price, .Amount = qty * price}

            If it.pid > 0 Then
                Dim pid As Integer = it.pid
                Dim p As Product = db.Products.FirstOrDefault(Function(x) x.ID = pid)
                If p Is Nothing Then
                    errors.Add("One of the products no longer exists. Please remove it and add it again.")
                    Continue For
                End If
                line.ProductName = p.Name
                line.ProductCode = p.ProductCode
                line.ProductImg = ProductImage(p)
            Else
                Dim nm As String = If(it.name, "").Trim()
                If nm = "" Then
                    errors.Add("Give every custom item a name.")
                    Continue For
                End If
                line.ProductName = If(nm.Length > 150, nm.Substring(0, 150), nm)
                line.ProductCode = "CUSTOM"
                line.ProductImg = ""
            End If

            ' Same product twice → one line
            Dim same = lines.FirstOrDefault(Function(l) l.ProductCode = line.ProductCode AndAlso l.ProductName = line.ProductName AndAlso l.Price = line.Price)
            If same IsNot Nothing Then
                same.Quantity += line.Quantity
                same.Amount = same.Quantity * same.Price
            Else
                lines.Add(line)
            End If
        Next
        If lines.Count = 0 AndAlso Not errors.Any(Function(x) x.Contains("product") OrElse x.Contains("custom")) Then
            errors.Add("Add at least one item.")
        End If

        Dim paidOn As DateTime = DateTime.Now
        If isPaid AndAlso PaidOnTextBox.Text.Trim() <> "" Then
            Dim d As DateTime
            If DateTime.TryParseExact(PaidOnTextBox.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, d) Then
                paidOn = If(d.Date = DateTime.Today, DateTime.Now, d.Date.AddHours(12))
            Else
                errors.Add("The payment date isn't valid.")
            End If
        End If

        Dim statusVal As Integer
        If Not Integer.TryParse(StatusDropDown.SelectedValue, statusVal) OrElse Not {2, 3, 4, 5, 6}.Contains(statusVal) Then
            errors.Add("Choose an order status.")
        End If

        If errors.Count > 0 Then
            ShowErrors(errors)
            Return
        End If

        ' ---------- Totals ----------
        Dim amount As Decimal = lines.Sum(Function(l) l.Amount)
        Dim discount As Decimal = Math.Min(Money(DiscountTextBox.Text), amount)
        Dim shipping As Decimal = Money(ShippingTextBox.Text)
        Dim cod As Decimal = If(isCod, Money(CodTextBox.Text), 0D)
        Dim total As Decimal = amount - discount + shipping + cod

        ' ---------- Billing ----------
        Dim billAddress As String, billCity As String, billState As String, billZip As String
        If Not inStore AndAlso SameBillingCheckBox.Checked Then
            billAddress = shipAddress : billCity = shipCity : billState = shipState : billZip = shipZip
        Else
            billAddress = BillAddressTextBox.Text.Trim()
            billCity = BillCityTextBox.Text.Trim()
            billState = BillStateDropDown.SelectedValue
            billZip = BillPincodeTextBox.Text.Trim()
        End If

        ' Link to an existing member with the same email
        Dim memberId As Long? = Nothing
        If email <> "" Then
            Dim m = db.Members.FirstOrDefault(Function(x) x.Email = email)
            If m IsNot Nothing Then memberId = m.ID
        End If

        Dim ref As String = TxnTextBox.Text.Trim()
        Dim detail As String = String.Format("Manual order · Bought via {0} · {1} · Entered by {2} on {3}",
                                             source, If(inStore, "Handed over in store", "Ship to buyer"),
                                             CurrentUser.Email, DateTime.Now.ToString("d MMM yyyy, h:mm tt", INR))
        If isPaid Then detail &= String.Format(" · Paid by {0}{1}", mode, If(ref = "", "", " (ref " & ref & ")"))

        Dim shipName As String = ShipNameTextBox.Text.Trim()
        Dim shipPhone As String = ShipPhoneTextBox.Text.Trim()

        Dim o As New Order With {
            .DateCreated = DateTime.UtcNow,
            .DateModified = DateTime.UtcNow,
            .Name = name,
            .Email = email,
            .Phone = phone,
            .MemberID = memberId,
            .BillingAddress = billAddress,
            .BillingCity = billCity,
            .BillingState = billState,
            .BillingCountry = "India",
            .BillingZip = billZip,
            .ShippingAddress = If(inStore, "", shipAddress),
            .ShippingCity = If(inStore, "", shipCity),
            .ShippingState = If(inStore, "", shipState),
            .ShippingCountry = "India",
            .ShippingZip = If(inStore, "", shipZip),
            .ShippingFirstName = If(inStore, "", If(shipName = "", name, shipName)),
            .ShippingLastName = "",
            .ShippingPhone = If(inStore, "", If(shipPhone = "", phone, shipPhone)),
            .ShippingService = If(inStore, "In store", ""),
            .ShippingTrackCode = "",
            .ShippingNotes = NotesTextBox.Text.Trim(),
            .Coupon = "",
            .Status = CByte(statusVal),
            .Amount = amount,
            .Discount = discount,
            .ShippingPrice = shipping,
            .COD = cod,
            .Tax = 0D,
            .TaxPercentage = 0D,
            .Total = total,
            .PaymentMode = mode,
            .TransactionCode = If(isPaid, If(ref = "", mode.ToUpperInvariant(), ref), If(isCod, "COD", "")),
            .TransactionDate = If(isPaid, CType(paidOn, DateTime?), Nothing),
            .TransactionDetail = detail
        }
        For Each l In lines
            o.OrderItems.Add(l)
        Next

        Try
            db.Orders.Add(o)
            db.SaveChanges()
        Catch ex As Exception
            Trace.Write("CreateOrder failed: " & ex.ToString())
            ShowErrors(New List(Of String) From {"The order could not be saved. Please try again."})
            Return
        End Try

        ' ---------- Receipt ----------
        Dim flash As String = String.Format("Order #{0} created.", o.ID)
        If SendReceiptCheckBox.Checked AndAlso email <> "" Then
            Try
                Dim om As New OrderManager()
                Dim body As String = om.GenerateReceipt(o.ID)
                Dim eman As New EmailManager()
                eman.SendMail(Utility.NewsletterEmail, email, Utility.AdminName, name, body,
                              String.Format("Order Receipt : {0} from {1}", o.ID, Utility.SiteName),
                              EmailMessageType.Communication, "Order Receipt")
                flash &= " Receipt emailed to " & email & "."
            Catch ex As Exception
                Trace.Write("CreateOrder receipt failed: " & ex.Message)
                flash &= " The receipt email could not be sent."
            End Try
        End If

        Session("OrderFlash") = flash
        Response.Redirect("~/admin/manageorder.aspx?orderid=" & o.ID, False)
        Context.ApplicationInstance.CompleteRequest()
    End Sub

    Private Sub ShowErrors(errors As List(Of String))
        Dim sb As New StringBuilder("<div class=""co-err""><i class=""fa fa-exclamation-circle""></i> Please fix the following:<ul>")
        For Each er In errors.Distinct()
            sb.Append("<li>").Append(HttpUtility.HtmlEncode(er)).Append("</li>")
        Next
        sb.Append("</ul></div>")
        ErrorLiteral.Text = sb.ToString()
    End Sub
End Class
