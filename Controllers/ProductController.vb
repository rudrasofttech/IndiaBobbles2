Imports System.Web.Mvc

Namespace Controllers
    Public Class ProductController
        Inherits Controller
        Private ReadOnly db As New indiabobblesEntities
        ' GET: Product
        Function Detail(ByVal id As Integer, ByVal name As String) As ActionResult
            Dim product = db.Products.FirstOrDefault(Function(t) t.ID = id)
            If product IsNot Nothing Then
                Dim correctSlug = Utility.Slugify(product.Name)
                ' 301 redirect if slug in URL doesn't match canonical slug
                If Not String.Equals(name, correctSlug, StringComparison.OrdinalIgnoreCase) Then
                    Return RedirectToRoutePermanent("ProductRoute", New With {.id = product.ID, .name = correctSlug})
                End If

                ViewBag.CanonicalUrl = String.Format("{0}/product/{1}/{2}", Utility.SiteURL, product.ID, correctSlug)
            Else
                Response.StatusCode = 404
                Return HttpNotFound()
            End If

            ' Live coupons marked "Offer it on the cart page" in admin (cached 5 min, cleared when a coupon is saved)
            ViewBag.Offers = CouponCode.CartOffers()

            Return View(product)
        End Function

        Function OldPageDetail(ByVal id As String) As ActionResult
            Dim product = db.Products.FirstOrDefault(Function(t) t.URL = id)
            If product IsNot Nothing Then
                Return RedirectPermanent("~/product/" & product.ID & "/" & Utility.Slugify(product.Name))
            Else
                Return RedirectPermanent("~/tag/trending")
            End If

        End Function

        ' POST: /product/preorder
        ' A customer asks to pre-order a product that is marked "Out of stock / Pre-order" in admin.
        ' No payment is taken here: we email the team (and the customer) so we can contact them.
        <HttpPost>
        <ValidateAntiForgeryToken>
        Function PreOrder(ByVal productId As Integer, ByVal name As String, ByVal email As String, ByVal phone As String, ByVal honeypot As String) As JsonResult
            Const thanks As String = "Thank you! Your pre-order request is in. We'll contact you as soon as it's available, and pre-orders get first priority."
            Try
                ' Honeypot: bots fill hidden fields, humans don't
                If Not String.IsNullOrEmpty(honeypot) Then
                    Return Json(New With {.success = True, .message = thanks})
                End If

                name = If(name, "").Trim()
                email = If(email, "").Trim().ToLowerInvariant()
                phone = If(phone, "").Trim()
                Dim phoneDigits As String = New String(phone.Where(AddressOf Char.IsDigit).ToArray())

                If name = "" OrElse name.Length > 100 Then
                    Return Json(New With {.success = False, .message = "Please enter your name."})
                End If
                If email = "" OrElse email.Length > 250 OrElse Not System.Text.RegularExpressions.Regex.IsMatch(email, "^[^@\s]+@[^@\s]+\.[^@\s]+$") Then
                    Return Json(New With {.success = False, .message = "Please enter a valid email address."})
                End If
                If phoneDigits.Length < 10 OrElse phoneDigits.Length > 13 OrElse phone.Length > 20 Then
                    Return Json(New With {.success = False, .message = "Please enter a valid 10-digit mobile number."})
                End If

                ' Rate limit: max 3 pre-order requests per IP per hour
                Dim ipAddress As String = Request.UserHostAddress
                Dim cacheKey As String = String.Format("preorder_ip_{0}", ipAddress)
                Dim cachedValue = HttpContext.Cache(cacheKey)
                Dim requestCount As Integer = If(cachedValue IsNot Nothing, CInt(cachedValue), 0)
                If requestCount >= 3 Then
                    Return Json(New With {.success = False, .message = "Too many requests. Please try again later."})
                End If
                HttpContext.Cache.Insert(cacheKey, requestCount + 1, Nothing, DateTime.Now.AddHours(1), System.Web.Caching.Cache.NoSlidingExpiration)

                ' Same email for the same product within 24 hours: accept quietly, don't email again
                Dim dupCacheKey As String = String.Format("preorder_{0}_{1}", productId, email)
                If HttpContext.Cache(dupCacheKey) IsNot Nothing Then
                    Return Json(New With {.success = True, .message = thanks})
                End If

                Dim product = db.Products.FirstOrDefault(Function(t) t.ID = productId)
                If product Is Nothing Then
                    Return Json(New With {.success = False, .message = "Product not found."})
                End If

                ' Only for products that are actually on pre-order
                If Not product.OutofStock Then
                    Return Json(New With {.success = False, .message = "Good news, this bobblehead is available now. You can add it to your cart."})
                End If

                HttpContext.Cache.Insert(dupCacheKey, True, Nothing, DateTime.Now.AddHours(24), System.Web.Caching.Cache.NoSlidingExpiration)

                Dim enc = Function(v As String) System.Web.HttpUtility.HtmlEncode(v)
                Dim productUrl As String = String.Format("{0}/product/{1}/{2}", Utility.SiteURL.TrimEnd("/"c), product.ID, Utility.Slugify(product.Name))
                Dim stamp As String = DateTime.UtcNow.AddHours(5.5).ToString("d MMM yyyy, h:mm tt") & " IST"

                Dim body As String = String.Format(
                    "<p>New <strong>pre-order request</strong>.</p>" &
                    "<table cellpadding=""4"">" &
                    "<tr><td>Product</td><td><a href=""{0}"">{1}</a> (ID {2}, {3})</td></tr>" &
                    "<tr><td>Name</td><td>{4}</td></tr>" &
                    "<tr><td>Email</td><td><a href=""mailto:{5}"">{5}</a></td></tr>" &
                    "<tr><td>Mobile</td><td><a href=""tel:{6}"">{6}</a></td></tr>" &
                    "<tr><td>Received</td><td>{7}</td></tr>" &
                    "</table>" &
                    "<p>Contact the customer when the product is available. Pre-orders get first priority.</p>",
                    enc(productUrl), enc(product.Name), product.ID, enc(If(product.ProductCode, "")),
                    enc(name), enc(email), enc(phone), stamp)

                Dim eman As New EmailManager()
                eman.SendMail(Utility.NewsletterEmail, "indiabobbles@rudrasofttech.com", Utility.AdminName, "India Bobbles", body,
                              String.Format("Pre-order request: {0} – {1}", product.Name, name),
                              EmailMessageType.Communication, "Pre-order")

                Dim customerBody As String = String.Format(
                    "<p>Hi {0},</p>" &
                    "<p>Thank you for pre-ordering <strong><a href=""{1}"">{2}</a></strong>.</p>" &
                    "<p>This bobblehead isn't available right now. As soon as it is, we'll contact you on this email or on {3}. " &
                    "Customers who pre-order get <strong>first priority</strong> when it's ready.</p>" &
                    "<p>Nothing has been charged. We'll confirm the price and delivery time with you before you pay.</p>" &
                    "<p>Team India Bobbles</p>",
                    enc(name), enc(productUrl), enc(product.Name), enc(phone))
                eman.SendMail(Utility.NewsletterEmail, email, Utility.AdminName, name, customerBody,
                              String.Format("Your pre-order for {0}", product.Name),
                              EmailMessageType.Communication, "Pre-order")

                Return Json(New With {.success = True, .message = thanks})
            Catch ex As Exception
                Trace.Write(ex.Message)
                Trace.Write(ex.StackTrace)
                Return Json(New With {.success = False, .message = "Something went wrong. Please try again."})
            End Try
        End Function
    End Class
End Namespace