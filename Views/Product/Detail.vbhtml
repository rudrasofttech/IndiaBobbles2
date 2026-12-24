@ModelType IndiaBobbles.Product

@Code
    ViewData("Title") = Model.Name

    ' Photos in display order (safe even if no photo has Sequence = 1)
    Dim photos = Model.ProductPhotoes.OrderBy(Function(t) t.Sequence).ToList()
    Dim mainPhoto As String = If(photos.Count > 0, photos(0).ImagePath, "")

    ' Alt text for each photo: what the admin typed, or the product name as a fallback
    Dim altFor As Func(Of Integer, String) = Function(i)
                                                 Dim a As String = photos(i).AltText
                                                 If Not String.IsNullOrWhiteSpace(a) Then Return a.Trim()
                                                 Return If(i = 0, Model.Name, Model.Name & " - photo " & (i + 1))
                                             End Function
    Dim mainAlt As String = If(photos.Count > 0, altFor(0), Model.Name)

    ' Indian number format: 1,000 / 1,00,000
    Dim inr = New System.Globalization.CultureInfo("en-IN")
    Dim salePrice As String = Model.SalePrice.ToString("#,##0.##", inr)
    Dim hasDiscount As Boolean = Model.MRP > Model.SalePrice
    Dim discountPct As Integer = If(hasDiscount AndAlso Model.MRP > 0, CInt(Math.Round((Model.MRP - Model.SalePrice) * 100 / Model.MRP)), 0)

    ' Short teaser from the description (HTML tags removed)
    Dim plainDesc As String = System.Text.RegularExpressions.Regex.Replace(If(Model.Description, ""), "<[^>]+>", " ")
    plainDesc = System.Web.HttpUtility.HtmlDecode(System.Text.RegularExpressions.Regex.Replace(plainDesc, "\s+", " ")).Trim()
    Dim teaser As String = If(plainDesc.Length > 170, plainDesc.Substring(0, 170).TrimEnd() & "…", plainDesc)

    Dim waUrl As String = Url.Action("WhatsAppRedirect", "Home", New With {.message = "Hi, I have a question about " & Model.Name})

    ' ---- Coupon offers (coupons marked "Offer it on the cart page" in admin) ----
    Dim offers As List(Of IndiaBobbles.CouponCode) = If(TryCast(ViewBag.Offers, List(Of IndiaBobbles.CouponCode)), New List(Of IndiaBobbles.CouponCode)())
    If Model.OutofStock Then offers = New List(Of IndiaBobbles.CouponCode)()
    offers = offers.Where(Function(o) Not o.ReturningOnly) _
                   .OrderBy(Function(o) Math.Max(o.MinItems, 1)) _
                   .ThenByDescending(Function(o) o.DiscountOn(Model.SalePrice * Math.Max(o.MinItems, 1))) _
                   .ToList()
    Dim offerCount As Integer = offers.Count
    ' Best price for ONE piece (e.g. FIRST100 → ₹900)
    Dim bestOne = offers.Where(Function(o) o.FitsCart(1, Model.SalePrice)) _
                        .OrderByDescending(Function(o) o.DiscountOn(Model.SalePrice)) _
                        .FirstOrDefault()
    Dim bestOnePrice As Decimal = If(bestOne Is Nothing, Model.SalePrice, Model.SalePrice - bestOne.DiscountOn(Model.SalePrice))
    ' Biggest saving any offer gives (each at its own minimum quantity), for "Up to ₹400 off"
    Dim maxSave As Decimal = If(offerCount = 0, 0D, offers.Max(Function(x) x.DiscountOn(Model.SalePrice * Math.Max(x.MinItems, 1))))

    ' SEO + social
    Dim siteUrl As String = IndiaBobbles.Utility.SiteURL.TrimEnd("/"c)
    Dim productPath As String = Url.Content("~/product/" & Model.ID & "/" & IndiaBobbles.Utility.Slugify(Model.Name))
    Dim productUrl As String = siteUrl & productPath
    ViewBag.CanonicalUrl = productUrl

    Dim metaTitle As String = Model.Name & " | India Bobbles"
    Dim metaDescription As String = If(String.IsNullOrWhiteSpace(teaser), "Buy hand-painted bobbleheads from India Bobbles.", teaser)
    Dim metaImage As String = siteUrl & "/theme/khichdi/img/ib-logo.png"

    If Not String.IsNullOrWhiteSpace(mainPhoto) Then
        If mainPhoto.StartsWith("//") Then
            metaImage = "https:" & mainPhoto
        ElseIf mainPhoto.StartsWith("http://", StringComparison.OrdinalIgnoreCase) OrElse mainPhoto.StartsWith("https://", StringComparison.OrdinalIgnoreCase) Then
            metaImage = mainPhoto
        Else
            metaImage = siteUrl & If(mainPhoto.StartsWith("/"), mainPhoto, "/" & mainPhoto)
        End If
    End If
End Code

@Functions
    ' True when a field has something worth showing
    Public Shared Function Has(v As Object) As Boolean
        Return v IsNot Nothing AndAlso v.ToString().Trim() <> ""
    End Function
End Functions

@section head

    @* Product info for Google search results *@
    <script type="application/ld+json">
    {
      "@@context": "https://schema.org",
      "@@type": "Product",
      "name": "@Html.Raw(System.Web.HttpUtility.JavaScriptStringEncode(Model.Name))",
      "image": "@Html.Raw(System.Web.HttpUtility.JavaScriptStringEncode(metaImage))",
      "description": "@Html.Raw(System.Web.HttpUtility.JavaScriptStringEncode(teaser))",
      "brand": { "@@type": "Brand", "name": "India Bobbles" },
      "offers": {
        "@@type": "Offer",
        "priceCurrency": "INR",
        "price": "@(Model.SalePrice.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture))",
        "availability": "@(If(Model.OutofStock, "https://schema.org/PreOrder", "https://schema.org/InStock"))"
      }
    }
    </script>
End Section

@section scripts
    <script>
        // Thumbnails: swap the main photo (and its alt text)
        $(document).on('click', '.ib-pdp .thumbs button', function () {
            var src = $(this).data('src');
            $('#ibMainImg').attr('src', src).attr('alt', $(this).data('alt') || '');
            $('.ib-pdp .thumbs button').removeClass('sel');
            $(this).addClass('sel');
        });

        // Click main photo: open large view
        $(document).on('click', '#ibMainWrap', function () {
            $('#ibZoomImg').attr('src', $('#ibMainImg').attr('src')).attr('alt', $('#ibMainImg').attr('alt'));
            bootstrap.Modal.getOrCreateInstance(document.getElementById('ibZoom')).show();
        });

        // "Read the full story" link: open the Story tab and scroll to it
        $(document).on('click', '.js-open-story', function (e) {
            e.preventDefault();
            bootstrap.Tab.getOrCreateInstance(document.getElementById('tab-story-btn')).show();
            document.getElementById('ibTabs').scrollIntoView({ behavior: 'smooth' });
        });

        // "{n} coupon codes" (mobile bar / price line): scroll to the offers box and highlight it
        $(document).on('click', '.js-offers', function (e) {
            var box = document.getElementById('ibOffers');
            if (!box) return;
            e.preventDefault();
            box.scrollIntoView({ behavior: 'smooth', block: 'center' });
            box.classList.add('flash');
            setTimeout(function () { box.classList.remove('flash'); }, 1600);
        });

        // Mobile bar "Pre-order" / cards linking to #preorder: scroll to the form and focus the name box
        function focusPreorder() {
            var box = document.getElementById('preorder');
            if (!box) return;
            box.scrollIntoView({ behavior: 'smooth', block: 'center' });
            setTimeout(function () { $('#poName').trigger('focus'); }, 400);
        }
        $(document).on('click', '.js-preorder', function (e) { e.preventDefault(); focusPreorder(); });
        if (location.hash === '#preorder') { $(focusPreorder); }

        function preOrder(productId) {
            var name = $('#poName').val().trim();
            var email = $('#poEmail').val().trim();
            var phone = $('#poPhone').val().trim();
            var btn = $('#poBtn');
            var msg = $('#poMsg');
            var fail = function (t) { msg.removeClass('text-success').addClass('text-danger').text(t); };

            if (name === '') { fail('Please enter your name.'); return; }
            if (phone.replace(/\D/g, '').length < 10) { fail('Please enter a valid 10-digit mobile number.'); return; }
            if (!/^[^\s@@]+@@[^\s@@]+\.[^\s@@]+$/.test(email)) { fail('Please enter a valid email address.'); return; }

            btn.prop('disabled', true).text('Sending...');
            msg.text('');

            $.ajax({
                url: '@Url.Action("PreOrder", "Product")',
                type: 'POST',
                data: {
                    productId: productId,
                    name: name,
                    email: email,
                    phone: phone,
                    honeypot: $('#poWebsite').val(),
                    __RequestVerificationToken: $('#preorder input[name="__RequestVerificationToken"]').val()
                },
                success: function (response) {
                    if (response.success) {
                        $('#preorder .row input').prop('disabled', true);
                        var first = name.split(' ')[0];
                        msg.removeClass('text-danger').addClass('text-success')
                           .text('Thanks, ' + first + '! We\'ll contact you on ' + phone + ' or ' + email + ' as soon as ' + $('#preorder').data('name') + ' is ready.');
                        btn.html('<i class="fa fa-check" aria-hidden="true"></i> Pre-order request sent');
                        try { gtag('event', 'generate_lead', { item_id: String(productId), method: 'pre-order' }); } catch (e) { }

                        // Offer a ready-made WhatsApp message so the request also lands in our WhatsApp chats
                        var box = $('#preorder');
                        var waText = "Hi, I've pre-ordered " + box.data('name') + ". Name: " + name + ", Mobile: " + phone;
                        $('#poWa').attr('href', box.data('wa') + '?message=' + encodeURIComponent(waText)).show();
                        $('.js-wa-help').hide();
                    } else {
                        fail(response.message);
                        btn.prop('disabled', false).html('<i class="fa fa-bookmark" aria-hidden="true"></i> Pre-order now');
                    }
                },
                error: function () {
                    fail('Something went wrong. Please try again.');
                    btn.prop('disabled', false).html('<i class="fa fa-bookmark" aria-hidden="true"></i> Pre-order now');
                }
            });
        }
    </script>
    <script>
        gtag('event', 'view_item', {
    item_id: '@Model.ID',
    item_name: '@Model.Name'
});
    </script>
End Section

@section meta
    <meta name="description" content="@metaDescription" />
    <meta name="robots" content="index,follow,max-image-preview:large" />
    <meta name="keywords" content="@Model.Name, bobblehead, collectible, India Bobbles" />

    <meta property="og:locale" content="en_IN" />
    <meta property="og:type" content="product" />
    <meta property="og:site_name" content="India Bobbles" />
    <meta property="og:title" content="@metaTitle" />
    <meta property="og:description" content="@metaDescription" />
    <meta property="og:url" content="@productUrl" />
    <meta property="og:image" content="@metaImage" />
    <meta property="og:image:alt" content="@mainAlt" />

    <meta property="product:price:amount" content="@Model.SalePrice.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)" />
    <meta property="product:price:currency" content="INR" />
    <meta property="product:availability" content="@(If(Model.OutofStock, "preorder", "in stock"))" />

    <meta name="twitter:card" content="summary_large_image" />
    <meta name="twitter:title" content="@metaTitle" />
    <meta name="twitter:description" content="@metaDescription" />
    <meta name="twitter:image" content="@metaImage" />
    <meta name="twitter:image:alt" content="@mainAlt" />
End Section

<div class="ib-pdp container bg-white py-4 px-3 px-md-4">

    <!-- Breadcrumb -->
    <nav class="crumb mb-3" aria-label="breadcrumb">
        <a href="~/">Home</a> &rsaquo; <a href="~/tag/collectibles">Bobbles</a> &rsaquo; <span>@Model.Name</span>
    </nav>

    <div class="row g-4 g-lg-5">

        <!-- ============ Photos ============ -->
        <div class="col-md-6">
            @If photos.Count > 0 Then
                @<div>
                    <div class="main-img @(If(IndiaBobbles.Festival.IsOn, "fx-photo", ""))" id="ibMainWrap" title="Click to enlarge">  @* FESTIVAL: fx-photo *@
                        @If IndiaBobbles.Festival.IsOn Then
                            @<span class="fx-tag">@(IndiaBobbles.Festival.PhotoTag)</span>
                        End If
                        @If Model.Handmade Then
                            @<span class="img-badge badge-hp"><i class="fa fa-paint-brush" aria-hidden="true"></i> Hand-painted</span>
                        End If
                        @If Model.OutofStock Then
                            @<span class="img-badge badge-oos">Available soon</span>
                        End If
                        <img id="ibMainImg" src="@mainPhoto" alt="@mainAlt" />
                        <span class="zoom-hint"><i class="fa fa-search-plus" aria-hidden="true"></i> Click to zoom</span>
                    </div>

                    @If photos.Count > 1 Then
                        @<div class="thumbs">
                            @For i As Integer = 0 To photos.Count - 1
                                Dim pp = photos(i)
                                Dim ppAlt As String = altFor(i)
                                @<button type="button" class="@(If(i = 0, "sel", ""))" data-src="@pp.ImagePath" data-alt="@ppAlt" aria-label="Show photo @(i + 1): @ppAlt">
                                    <img src="@pp.ImagePath" alt="@ppAlt" loading="lazy" />
                                </button>
                            Next
                        </div>
                    End If
                </div>
            End If
        </div>

        <!-- ============ Buy box ============ -->
        <div class="col-md-6">
            @If Has(Model.Material) Then
                @<span class="chip">@Model.Material</span>
            End If
            @If Model.Handmade Then
                @<span class="chip">Hand-painted</span>
            End If

            <h1 class="mt-1 mb-2">@Model.Name</h1>

            @If teaser <> "" Then
                @<p class="teaser mb-3">@teaser <a href="#ibTabs" class="js-open-story">Read the full story</a></p>
            End If

            <div class="mb-1">
                <span class="price">₹@(salePrice)</span>
                @If hasDiscount Then
                    @<s class="mrp">₹@(Model.MRP.ToString("#,##0.##", inr))</s>
                    @<span class="off">@discountPct% off</span>
                End If
            </div>
            @*@If bestOne IsNot Nothing AndAlso bestOnePrice < Model.SalePrice Then
                    @<div class="lowest"><i class="fa fa-tag" aria-hidden="true"></i> Get it for <b>₹@(bestOnePrice.ToString("#,##0", inr))</b> with @bestOne.Code</div>
                End If*@
            <div class="tax mb-3">Inclusive of all taxes · Free shipping across India</div>
            @Html.Partial("~/Views/Shared/Festival/_Pdp.vbhtml", If(Model.OutofStock, 0D, Model.SalePrice)) @* FESTIVAL *@
            @* FESTIVAL: greeting line when there is no festival price *@
            @If IndiaBobbles.Festival.IsOn AndAlso Not IndiaBobbles.Festival.PriceAfter(Model.SalePrice).HasValue Then
                @<div class="fx-note"><span aria-hidden="true">@(IndiaBobbles.Festival.Icon)</span> @(IndiaBobbles.Festival.ProductNote)</div>
            End If

            <!-- Offers -->
            @If offerCount > 0 Then
                @<div class="offers" id="ibOffers">
                    <div class="oh"><i class="fa fa-ticket" aria-hidden="true"></i> @offerCount @(If(offerCount = 1, "offer", "offers")) for you</div>
                    @For Each o In offers
                        Dim qty As Integer = Math.Max(o.MinItems, 1)
                        Dim cartValue As Decimal = Model.SalePrice * qty
                        Dim save As Decimal = o.DiscountOn(cartValue)
                        Dim pitchText As String = If(String.IsNullOrWhiteSpace(o.Pitch), If(qty > 1, "when you buy " & qty & " or more", "on your order"), o.Pitch)
                        Dim note As String
                        If qty = 1 Then
                            note = "You pay ₹" & (Model.SalePrice - save).ToString("#,##0", inr)
                        Else
                            note = "Save ₹" & save.ToString("#,##0", inr) & " on " & qty & " bobbleheads"
                        End If
                        If o.MinAmount > 0 AndAlso cartValue < o.MinAmount Then note = "On orders of ₹" & o.MinAmount.ToString("#,##0", inr) & " or more"
                        If o.ValidTo.HasValue Then note &= " · till " & o.ValidTo.Value.ToString("d MMM", inr)
                        @<div class="of @(If(IndiaBobbles.Festival.IsFestivalCode(o.Code), "fx-of", ""))">  @* FESTIVAL: fx-of *@
                            <span class="cd">@o.Code</span>
                            <div class="tx"><b>@o.Label()</b> @pitchText<small>@note</small></div>
                        </div>
                    Next
                    <div class="ft"><i class="fa fa-info-circle" aria-hidden="true"></i> Apply in one tap on the cart page. One coupon per order.</div>
                </div>
            End If

            <div class="trust mb-4">
                <div><i class="fa fa-truck" aria-hidden="true"></i>Free delivery across India</div>
                @If Model.OutofStock Then
                    @<div><i class="fa fa-star" aria-hidden="true"></i>Pre-orders get first priority</div>
                Else
                    @<div><i class="fa fa-clock-o" aria-hidden="true"></i>Dispatched in 2 business days</div>
                End If
                <div><i class="fa fa-paint-brush" aria-hidden="true"></i>Hand-painted by artists</div>
                <div><i class="fa fa-lock" aria-hidden="true"></i>UPI, cards, net banking</div>
            </div>

            @If Not Model.OutofStock Then
                @<form method="get" action="@Url.Content("~/cart/add/" & Model.ID)" class="mb-3">
                    <button class="btn btn-ib w-100"><i class="fa fa-shopping-cart" aria-hidden="true"></i> Add to Cart</button>
                </form>
            Else
                @<div class="ib-preorder mb-3" id="preorder" data-name="@Model.Name" data-wa="@Url.Action("WhatsAppRedirect", "Home")">
                    @Html.AntiForgeryToken()
                    <div class="po-head"><i class="fa fa-hourglass-half" aria-hidden="true"></i> Available soon</div>
                    <p class="small mb-2">This bobblehead isn't available right now, but you can pre-order it. Leave your details and we'll contact you as soon as it's ready.</p>
                    <div class="row g-2">
                        <div class="col-12">
                            <input type="text" id="poName" class="form-control" placeholder="Your name" maxlength="100" autocomplete="name" aria-label="Your name" />
                        </div>
                        <div class="col-sm-6">
                            <input type="tel" id="poPhone" class="form-control" placeholder="Mobile number" maxlength="20" autocomplete="tel" inputmode="tel" aria-label="Mobile number" />
                        </div>
                        <div class="col-sm-6">
                            <input type="email" id="poEmail" class="form-control" placeholder="Email address" maxlength="250" autocomplete="email" aria-label="Email address" />
                        </div>
                        <div class="col-12">
                            <button type="button" class="btn btn-ib w-100" id="poBtn" onclick="preOrder(@Model.ID)"><i class="fa fa-bookmark" aria-hidden="true"></i> Pre-order now</button>
                        </div>
                    </div>
                    <input type="text" id="poWebsite" name="website" style="display:none;" tabindex="-1" autocomplete="off" />
                    <div id="poMsg" class="mt-2 small" role="status"></div>
                    <a id="poWa" class="btn btn-wa po-wa w-100 mt-2" target="_blank" rel="noopener" href="#" style="display:none;">
                        <i class="fa fa-whatsapp" aria-hidden="true"></i> Also confirm on WhatsApp
                    </a>
                    <p class="po-note mb-0">No payment now. We'll confirm the price and delivery time with you first.</p>
                </div>
            End If

            <a target="_blank" rel="noopener" class="btn btn-wa js-wa-help w-100 mb-3" href="@waUrl">
                <i class="fa fa-whatsapp" aria-hidden="true"></i> Questions? Chat with us on WhatsApp
            </a>

            @If Not Model.OutofStock Then
                @<p class="small-links mb-0">
                    <i class="fa fa-undo" aria-hidden="true"></i> 7-day returns (store credit) ·
                    <a href="~/shipping-policy">Shipping &amp; Returns</a> ·
                    <a href="https://indiabobbles.tawk.help" target="_blank" rel="noopener">Help Centre</a>
                </p>
            End If
        </div>
    </div>

    <!-- ============ Tabs ============ -->
    <div class="mt-5" id="ibTabs">
        <ul class="nav nav-tabs" role="tablist">
            <li class="nav-item" role="presentation">
                <button class="nav-link active" data-bs-toggle="tab" data-bs-target="#tab-details" type="button" role="tab">Details</button>
            </li>
            <li class="nav-item" role="presentation">
                <button class="nav-link" id="tab-story-btn" data-bs-toggle="tab" data-bs-target="#tab-story" type="button" role="tab">The Story</button>
            </li>
            <li class="nav-item" role="presentation">
                <button class="nav-link" data-bs-toggle="tab" data-bs-target="#tab-shipping" type="button" role="tab">Shipping &amp; Returns</button>
            </li>
            @If Has(Model.CareInstructions) Then
                @<li class="nav-item" role="presentation">
                    <button class="nav-link" data-bs-toggle="tab" data-bs-target="#tab-care" type="button" role="tab">Care</button>
                </li>
            End If
        </ul>

        <div class="tab-content pt-4">
            <!-- Details -->
            <div class="tab-pane fade show active" id="tab-details" role="tabpanel">
                <div class="spec">
                    @If Has(Model.Dimension) Then
                        @<div><span>Dimensions</span><span>@Model.Dimension</span></div>
                    End If
                    @If Has(Model.Material) Then
                        @<div><span>Material</span><span>@Model.Material</span></div>
                    End If
                    @If Has(Model.Weight) Then
                        @<div><span>Weight</span><span>@Model.Weight</span></div>
                    End If
                    @If Has(Model.Color) Then
                        @<div><span>Colour</span><span>@Model.Color</span></div>
                    End If
                    <div><span>Handmade</span><span>@(If(Model.Handmade, "Yes, hand-painted", "No"))</span></div>
                    <div><span>Fragile</span><span>@(If(Model.Fragile, "Yes, packed with care", "No"))</span></div>
                    @If Has(Model.RecommendedAge) Then
                        @<div><span>Recommended age</span><span>@Model.RecommendedAge</span></div>
                    End If
                    @If Has(Model.Manufacturer) Then
                        @<div><span>Manufacturer</span><span>@Model.Manufacturer</span></div>
                    End If
                    @If Has(Model.CountryofOrigin) Then
                        @<div><span>Country of origin</span><span>@Model.CountryofOrigin</span></div>
                    End If
                    @If Model.OutofStock Then
                        @<div><span>Shipping time</span><span>Ships once it's ready</span></div>
                    ElseIf Has(Model.ShippingTime) Then
                        @<div><span>Shipping time</span><span>@Model.ShippingTime</span></div>
                    End If
                </div>
            </div>

            <!-- Story (full description, HTML allowed) -->
            <div class="tab-pane fade" id="tab-story" role="tabpanel">
                <div class="story">@Html.Raw(Model.Description)</div>
            </div>

            <!-- Shipping & returns -->
            <div class="tab-pane fade" id="tab-shipping" role="tabpanel">
                <ul class="story ps-3">
                    @If Model.OutofStock Then
                        @<li><b>Pre-order:</b> this bobblehead ships once it's ready. We'll confirm the delivery date with you before you pay, and pre-orders are dispatched first.</li>
                    End If
                    <li><b>Free shipping</b> on every order across India.</li>
                    @If Model.OutofStock Then
                        @<li>Once dispatched, delivery takes 2–3 days to metro cities, up to 8–10 working days elsewhere.</li>
                    Else
                        @<li>Dispatched within <b>2 business days</b>. Delivery in 2–3 days to metro cities, up to 8–10 working days elsewhere.</li>
                    End If
                    <li><b>7-day returns</b> from shipment, refunded as store credit. Items must be unused and in original packaging.</li>
                    <li><b>Damaged in transit?</b> Email photos to <a href="mailto:indiabobbles@rudrasofttech.com">indiabobbles@rudrasofttech.com</a> within 4 hours of delivery for a replacement or refund.</li>
                </ul>
                <a href="~/shipping-policy">Read the full Shipping &amp; Refund policy &rsaquo;</a>
            </div>

            @If Has(Model.CareInstructions) Then
                @<div class="tab-pane fade" id="tab-care" role="tabpanel">
                    <p class="story">@Model.CareInstructions</p>
                </div>
            End If
        </div>
    </div>
</div>

<!-- Zoom modal -->
<div class="modal fade" id="ibZoom" tabindex="-1" aria-label="@Model.Name photo" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered modal-lg">
        <div class="modal-content border-0">
            <div class="modal-header border-0 pb-0">
                <h5 class="modal-title">@Model.Name</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
            </div>
            <div class="modal-body text-center">
                <img id="ibZoomImg" src="" alt="@mainAlt" style="max-width:100%; max-height:75vh;" />
            </div>
        </div>
    </div>
</div>

<!-- Mobile sticky Add to Cart (price + coupon count) -->
@Code
    ' FESTIVAL: festival price for the phone bar (Nothing when no festival offer is running)
    Dim festPrice As Decimal? = Nothing
    If Not Model.OutofStock Then festPrice = IndiaBobbles.Festival.PriceAfter(Model.SalePrice)
    Dim festIcon As String = IndiaBobbles.Festival.Icon
    Dim festName As String = IndiaBobbles.Festival.Name
End Code
<div class="ib-mbar">
    <div class="pb">
        <span class="price">₹@(salePrice)</span>
        @If festPrice.HasValue Then
            @<a href="#ibOffers" class="mcoup js-offers">@(festIcon) <u>₹@(festPrice.Value.ToString("#,##0", inr)) with @(festName) code</u></a>
        ElseIf offerCount > 0 Then
            @<a href="#ibOffers" class="mcoup js-offers"><i class="fa fa-ticket" aria-hidden="true"></i><u>Up to ₹@(maxSave.ToString("#,##0", inr)) off via @(offerCount) coupon @(If(offerCount = 1, "code", "codes"))</u></a>
        End If
    </div>
    @If Not Model.OutofStock Then
        @<form method="get" action="@Url.Content("~/cart/add/" & Model.ID)" class="m-0">
            <button class="btn btn-ib" style="background:#330B3F;color:#fff;font-weight:700;border-radius:8px;padding:.6rem 1.4rem;">Add to Cart</button>
        </form>
    Else
        @<a href="#preorder" class="btn btn-ib js-preorder" style="background:#330B3F;color:#fff;font-weight:700;border-radius:8px;padding:.6rem 1.4rem;">Pre-order</a>
    End If
</div>