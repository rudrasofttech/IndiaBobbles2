Public Class HomeController
    Inherits System.Web.Mvc.Controller
    Private ReadOnly db As New indiabobblesEntities

    Function Index() As ActionResult
        Dim hl = db.CategoryTags.FirstOrDefault(Function(m) m.UrlName = "highlight")
        If hl IsNot Nothing Then
            ViewBag.Highlights = db.ProductTags.Where(Function(m) m.TagID = hl.ID).Select(Function(m) m.Product).ToList()
        Else
            ViewBag.Highlights = New List(Of Product)
        End If
        ViewBag.CanonicalUrl = IndiaBobbles.Utility.SiteURL & "/"
        Return View()
    End Function

    Function Tag(ByVal id As String) As ActionResult
        Dim t = db.CategoryTags.FirstOrDefault(Function(m) m.UrlName = id)
        ViewBag.Tag = id
        If t IsNot Nothing Then
            Return View(db.ProductTags.Where(Function(m) m.TagID = t.ID).OrderBy(Function(m) m.Product.OutofStock).Select(Function(m) m.Product).ToList())
        Else
            Return View(New List(Of Product))
        End If
    End Function

    Function About() As ActionResult
        ViewBag.CanonicalUrl = IndiaBobbles.Utility.SiteURL & "/about"
        Return View()
    End Function

    Function Contact() As ActionResult
        ViewBag.CanonicalUrl = IndiaBobbles.Utility.SiteURL & "/contact"
        Return View()
    End Function

    Function Privacy() As ActionResult
        ViewBag.CanonicalUrl = IndiaBobbles.Utility.SiteURL & "/privacy-policy"
        Return View()
    End Function

    Function Shipping() As ActionResult
        ViewBag.CanonicalUrl = IndiaBobbles.Utility.SiteURL & "/shipping-policy"
        Return View()
    End Function

    Function Terms() As ActionResult
        ViewBag.CanonicalUrl = IndiaBobbles.Utility.SiteURL & "/terms-and-conditions"
        Return View()
    End Function

    Function Payment() As ActionResult
        ViewBag.CanonicalUrl = IndiaBobbles.Utility.SiteURL & "/payment-options"
        Return View()
    End Function

    Function Collectibles() As ActionResult
        ViewBag.CanonicalUrl = IndiaBobbles.Utility.SiteURL & "/collectibles"
        Return RedirectPermanent("~/tag/collectibles")
    End Function

    Function Games() As ActionResult
        ViewBag.CanonicalUrl = IndiaBobbles.Utility.SiteURL & "/games"
        Return View(db.Posts.Where(Function(t) t.Status = PostStatusType.Publish And t.Category1.Name = "Games").OrderByDescending(Function(t) t.DateCreated).ToList())
    End Function

    Function CustomBobblehead() As ActionResult
        ViewBag.CanonicalUrl = IndiaBobbles.Utility.SiteURL & "/order-custom-bobbleheads"
        Return View()
    End Function

    Function BulkBobblehead() As ActionResult
        ViewBag.CanonicalUrl = IndiaBobbles.Utility.SiteURL & "/bulk-custom-bobbleheads"
        Return View()
    End Function

    ' POST: /home/bulkenquiry
    ' A bulk order enquiry (100+ pieces) from /bulk-custom-bobbleheads.
    ' No payment is taken here: we email the team (and the customer). Every email is also saved in EmailMessages.
    <HttpPost>
    <ValidateAntiForgeryToken>
    Function BulkEnquiry(ByVal name As String, ByVal company As String, ByVal phone As String, ByVal email As String,
                         ByVal quantity As String, ByVal designs As String, ByVal designType As String,
                         ByVal neededBy As String, ByVal city As String, ByVal idea As String,
                         ByVal honeypot As String) As JsonResult
        Const thanks As String = "Thank you! We have your enquiry and will reply with a quote. Next, share your photos or design on WhatsApp."
        Const minQuantity As Integer = 100
        Const minDays As Integer = 7
        Try
            ' Honeypot: bots fill hidden fields, humans don't
            If Not String.IsNullOrEmpty(honeypot) Then
                Return Json(New With {.success = True, .message = thanks})
            End If

            Dim clean = Function(v As String, max As Integer) As String
                            Dim t As String = If(v, "").Trim()
                            Return If(t.Length > max, t.Substring(0, max), t)
                        End Function

            ' Name and company go into the email subject, so keep them on one line
            name = Regex.Replace(clean(name, 100), "\s+", " ")
            company = Regex.Replace(clean(company, 150), "\s+", " ")
            email = If(email, "").Trim().ToLowerInvariant()
            phone = If(phone, "").Trim()
            designs = clean(designs, 10)
            designType = clean(designType, 50)
            city = clean(city, 100)
            idea = clean(idea, 1000)
            Dim phoneDigits As String = New String(phone.Where(AddressOf Char.IsDigit).ToArray())

            If name = "" Then
                Return Json(New With {.success = False, .message = "Please enter your name."})
            End If
            If phoneDigits.Length < 10 OrElse phoneDigits.Length > 13 OrElse phone.Length > 20 Then
                Return Json(New With {.success = False, .message = "Please enter a valid 10-digit mobile number."})
            End If
            If email.Length > 250 OrElse Not Regex.IsMatch(email, "^[^@\s]+@[^@\s]+\.[^@\s]+$") Then
                Return Json(New With {.success = False, .message = "Please enter a valid email address."})
            End If

            Dim qty As Integer
            If Not Integer.TryParse(quantity, qty) OrElse qty < minQuantity OrElse qty > 100000 Then
                Return Json(New With {.success = False, .message = "Bulk orders start at 100 pieces. For fewer, please use the personal order page."})
            End If

            Dim istNow As DateTime = DateTime.UtcNow.AddHours(5.5)
            Dim needed As DateTime
            If Not DateTime.TryParseExact(neededBy, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, needed) Then
                Return Json(New With {.success = False, .message = "Please tell us when you need the order."})
            End If
            If needed < istNow.Date.AddDays(minDays) Then
                Return Json(New With {.success = False, .message = "The master copy alone takes at least 1 week. Please choose a later date."})
            End If

            ' Rate limit: max 5 bulk enquiries per IP per hour
            Dim cacheKey As String = String.Format("bulkenquiry_ip_{0}", Request.UserHostAddress)
            Dim cachedValue = HttpContext.Cache(cacheKey)
            Dim requestCount As Integer = If(cachedValue IsNot Nothing, CInt(cachedValue), 0)
            If requestCount >= 5 Then
                Return Json(New With {.success = False, .message = "Too many requests. Please try again later, or send your enquiry on WhatsApp."})
            End If
            HttpContext.Cache.Insert(cacheKey, requestCount + 1, Nothing, DateTime.Now.AddHours(1), System.Web.Caching.Cache.NoSlidingExpiration)

            Dim enc = Function(v As String) System.Web.HttpUtility.HtmlEncode(v)
            Dim row = Function(label As String, v As String) As String
                          Return If(v = "", "", "<tr><td>" & label & "</td><td>" & enc(v) & "</td></tr>")
                      End Function

            Dim body As String =
                "<p>New <strong>bulk order enquiry</strong>.</p>" &
                "<table cellpadding=""4"">" &
                row("Name", name) &
                row("Company", company) &
                row("Mobile", phone) &
                row("Email", email) &
                row("Quantity", qty.ToString()) &
                row("Different designs", designs) &
                row("Kind of design", designType) &
                row("Needed by", needed.ToString("d MMM yyyy")) &
                row("Delivery city", city) &
                row("Notes", idea).Replace(vbLf, "<br />") &
                row("Received", istNow.ToString("d MMM yyyy, h:mm tt") & " IST") &
                "</table>" &
                "<p>The customer has been asked to share photos on WhatsApp or by email.</p>"

            Dim eman As New EmailManager()
            Dim sent As Boolean = eman.SendMail(IndiaBobbles.Utility.NewsletterEmail, "indiabobbles@rudrasofttech.com", IndiaBobbles.Utility.AdminName, "India Bobbles", body,
                          String.Format("Bulk enquiry: {0} pieces – {1}", qty, If(company = "", name, company)),
                          EmailMessageType.Communication, "Bulk enquiry")

            If Not sent Then
                Return Json(New With {.success = False, .message = "We couldn't send your enquiry just now. Please send it on WhatsApp instead."})
            End If

            Dim customerBody As String =
                "<p>Hi " & enc(name) & ",</p>" &
                "<p>Thank you for your bulk order enquiry for <strong>" & qty.ToString() & " bobbleheads</strong>. We'll reply with a price per piece, the master copy cost and a timeline.</p>" &
                "<p>If you haven't shared your photos or design yet, please send them on WhatsApp or email them to <a href=""mailto:indiabobbles@rudrasofttech.com"">indiabobbles@rudrasofttech.com</a>.</p>" &
                "<p>The master copy takes at least 1 week, and full production starts only after you approve it. Shipping is extra. Nothing has been charged.</p>" &
                "<p>Team India Bobbles</p>"
            eman.SendMail(IndiaBobbles.Utility.NewsletterEmail, email, IndiaBobbles.Utility.AdminName, name, customerBody,
                          "Your bulk bobblehead enquiry", EmailMessageType.Communication, "Bulk enquiry")

            Return Json(New With {.success = True, .message = thanks})
        Catch ex As Exception
            System.Diagnostics.Trace.Write(ex.Message)
            System.Diagnostics.Trace.Write(ex.StackTrace)
            Return Json(New With {.success = False, .message = "Something went wrong. Please try again, or send your enquiry on WhatsApp."})
        End Try
    End Function

    ' GET: /contact/whatsapp
    Function WhatsAppRedirect(Optional ByVal message As String = Nothing) As ActionResult
        Dim number As String = "919871500276"
        Dim defaultMessage As String = "Hi, I am interested in a bobblehead"
        Dim finalMessage As String = If(String.IsNullOrWhiteSpace(message), defaultMessage, message.Trim())

        ' Long enough for a full custom order enquiry (the idea box alone allows 500 characters)
        If finalMessage.Length > 1000 Then
            finalMessage = finalMessage.Substring(0, 1000)
        End If

        Dim encodedMessage As String = Uri.EscapeDataString(finalMessage)
        Return Redirect($"https://wa.me/{number}?text={encodedMessage}")
    End Function
End Class
