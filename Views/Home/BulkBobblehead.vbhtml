@Code
    ViewData("Title") = "Bulk Custom Bobbleheads – 100, 1,000 or More for Companies and Events"
    ViewData("OrderMode") = "bulk"
    Dim waBase As String = Url.Action("WhatsAppRedirect", "Home")
    ' The master copy alone needs at least 7 days (India time)
    Dim minDate As String = DateTime.UtcNow.AddHours(5.5).Date.AddDays(7).ToString("yyyy-MM-dd")
End Code

@section meta
    <meta name="description" content="Order custom bobbleheads in bulk: 100, 1,000 or more pieces. Approve a hand-painted master copy before we make the rest. For corporate gifts, mascots, events and merchandise." />
    <style>
        .bulk-steps li { display: flex; gap: 14px; align-items: flex-start; }
        .bulk-num { flex: 0 0 32px; height: 32px; border-radius: 50%; background: #ffc107; color: #103c2c; font-weight: 700; line-height: 32px; text-align: center; }
    </style>
End Section

@section scripts
    <script>
        function ibBulkEnquiry() {
            var val = function (id) { return ($(id).val() || '').trim(); };
            var btn = $('#bBtn');
            var msg = $('#bMsg');
            var label = 'Send bulk enquiry';
            var fail = function (t) { msg.removeClass('ok').addClass('err').text(t); };

            var name = val('#bName'), phone = val('#bPhone'), email = val('#bEmail');
            var quantity = val('#bQty'), date = val('#bDate');

            if (name === '') { fail('Please enter your name.'); return; }
            if (phone.replace(/\D/g, '').length < 10) { fail('Please enter a valid 10-digit mobile number.'); return; }
            if (!/^[^\s@@]+@@[^\s@@]+\.[^\s@@]+$/.test(email)) { fail('Please enter a valid email address.'); return; }
            if (!/^\d+$/.test(quantity) || parseInt(quantity, 10) < 1 || parseInt(quantity, 10) > 100000) { fail('Please enter a quantity from 1 to 100,000.'); return; }
            if (date === '') { fail('Please tell us when you need the order.'); return; }
            if (date < '@minDate') { fail('The master copy alone takes at least 1 week. Please choose a later date.'); return; }

            btn.prop('disabled', true).text('Sending...');
            msg.text('');

            var waText = 'Hi India Bobbles! I would like a bulk order quote.\n' +
                'Name: ' + name + '\n' +
                'Quantity: ' + quantity + '\n' +
                'Kind of design: ' + val('#bType') + '\n' +
                'Needed by: ' + date + '\n' +
                'I will share my photos or design here.';
            $('#bWa').attr('href', '@waBase' + '?message=' + encodeURIComponent(waText));

            var failed = function (t) {
                fail(t);
                btn.prop('disabled', false).text(label);
                $('#bWa').show();
            };

            $.ajax({
                url: '@Url.Action("BulkEnquiry", "Home")',
                type: 'POST',
                data: {
                    name: name,
                    company: '',
                    phone: phone,
                    email: email,
                    quantity: quantity,
                    designs: '',
                    designType: val('#bType'),
                    neededBy: date,
                    city: '',
                    idea: val('#bIdea'),
                    honeypot: $('#bWebsite').val(),
                    __RequestVerificationToken: $('#enquire input[name="__RequestVerificationToken"]').val()
                },
                success: function (response) {
                    if (response.success) {
                        $('#enquire').find('input, select, textarea').prop('disabled', true);
                        msg.removeClass('err').addClass('ok').text(response.message);
                        btn.html('<i class="fa fa-check" aria-hidden="true"></i> Enquiry sent');
                        $('#bWa').show();
                        try { gtag('event', 'generate_lead', { method: 'bulk-enquiry' }); } catch (e) { }
                    } else {
                        failed(response.message);
                    }
                },
                error: function () {
                    failed('Something went wrong. Please try again, or send your enquiry on WhatsApp.');
                }
            });
        }
    </script>
End Section

<div class="ib-cust">

    @Html.Partial("_OrderSwitch")

    <!-- ============ Hero ============ -->
    <section class="hero">
        <div class="container pt-5">
            <div class="row align-items-end g-4">
                <div class="col-lg-6 pb-lg-5">
                    <div class="kick">Bulk orders · Hand-painted in India</div>
                    <h1>Custom bobbleheads in bulk, <em>100, 1,000 or more.</em></h1>
                    <p class="mb-4">Approve a real master copy before we make the rest.</p>
                    <div class="d-flex flex-wrap gap-2 mb-4">
                        <a class="btn btn-iby" href="#enquire">Get a Bulk Quote <i class="fa fa-arrow-right" aria-hidden="true"></i></a>
                        <a class="btn btn-ibw" href="#how">How it works</a>
                    </div>
                </div>
                <div class="col-lg-6">
                    @* Replace with a photo of a real bulk order you have made *@
                    <div class="crowd" role="img" aria-label="One large master copy bobblehead in front of rows of identical pieces">
                        <div class="back">
                            @For i As Integer = 1 To 7
                                @<img src="~/theme/khichdi/img/custom-bobble-bulk.svg" alt="" />
                            Next
                        </div>
                        <div class="mid">
                            @For i As Integer = 1 To 6
                                @<img src="~/theme/khichdi/img/custom-bobble-bulk.svg" alt="" />
                            Next
                        </div>
                        <img class="front" src="~/theme/khichdi/img/custom-bobble-bulk.svg" alt="" />
                    </div>
                </div>
            </div>
        </div>
    </section>

    <!-- ============ How it works ============ -->
    <section class="sec" id="how">
        <div class="container">
            <h2 class="mb-4">How it works</h2>
            <ol class="bulk-steps row row-cols-1 row-cols-md-2 g-4 list-unstyled mb-0">
                <li class="col">
                    <span class="bulk-num" aria-hidden="true">1</span>
                    <div><b>Enquire</b><br />Share your quantity, design and deadline.</div>
                </li>
                <li class="col">
                    <span class="bulk-num" aria-hidden="true">2</span>
                    <div><b>Agree the price</b><br />The price per piece depends on your quantity. The master copy and shipping are extra.</div>
                </li>
                <li class="col">
                    <span class="bulk-num" aria-hidden="true">3</span>
                    <div><b>Approve the master copy</b><br />Pay for it, and we make it in 1 week or more and send it to you to check.</div>
                </li>
                <li class="col">
                    <span class="bulk-num" aria-hidden="true">4</span>
                    <div><b>Get your order</b><br />We agree the dates, then usually make 50 or 100 at a time. You pay for each batch before it ships.</div>
                </li>
            </ol>
        </div>
    </section>

    <!-- ============ What you can order ============ -->
    <section class="sec pt-0">
        <div class="container">
            <h2 class="mb-3">What you can order</h2>
            <p class="mb-2"><b>Popular for:</b> employee gifts, brand mascots, events, licensed merchandise and resale.</p>
            <p class="mb-0"><b>Customise:</b> the figure, outfit, props and base, including your logo.</p>
        </div>
    </section>

    <!-- ============ Enquiry ============ -->
    <section class="sec pt-0" id="enquire">
        <div class="container">
            <div class="enq">
                <div class="row g-4">
                    <div class="col-lg-5">
                        <h2>Get a bulk quote</h2>
                        <p class="sub">We'll reply with your price and timeline, Monday–Saturday, 10 AM–6 PM IST.</p>
                        <p class="note mb-1">Need a smaller quantity? <a href="@(waBase)?message=@Uri.EscapeDataString("Hi India Bobbles! I would like a quote for a smaller quantity of custom bobbleheads.")" target="_blank" rel="noopener">Ask us on WhatsApp</a></p>
                        <p class="note mb-1"><i class="fa fa-envelope" aria-hidden="true"></i> Prefer email? <a href="mailto:indiabobbles@rudrasofttech.com?subject=Bulk%20bobblehead%20enquiry">indiabobbles@rudrasofttech.com</a></p>
                    </div>
                    <div class="col-lg-7">
                        @Html.AntiForgeryToken()
                        <div class="row g-3">
                            <div class="col-md-6">
                                <label for="bName">Your name</label>
                                <input type="text" id="bName" class="form-control" maxlength="100" autocomplete="name" />
                            </div>
                            <div class="col-md-6">
                                <label for="bPhone">WhatsApp number</label>
                                <input type="tel" id="bPhone" class="form-control" maxlength="20" autocomplete="tel" inputmode="tel" />
                            </div>
                            <div class="col-md-6">
                                <label for="bEmail">Email</label>
                                <input type="email" id="bEmail" class="form-control" maxlength="250" autocomplete="email" />
                            </div>
                            <div class="col-md-6">
                                <label for="bQty">Quantity</label>
                                <input type="number" id="bQty" class="form-control" min="1" max="100000" step="1" placeholder="e.g. 100 or 1000" />
                            </div>
                            <div class="col-md-6">
                                <label for="bType">Kind of design</label>
                                <select id="bType" class="form-select">
                                    <option>A real person</option>
                                    <option>A mascot or character</option>
                                    <option>Our own design or artwork</option>
                                    <option>Not sure yet</option>
                                </select>
                            </div>
                            <div class="col-md-6">
                                <label for="bDate">Needed by</label>
                                <input type="date" id="bDate" class="form-control" min="@minDate" />
                            </div>
                            <div class="col-12">
                                <label for="bIdea">Order details (optional)</label>
                                <textarea id="bIdea" class="form-control" rows="3" maxlength="1000" placeholder="e.g. company, city, number of designs"></textarea>
                            </div>
                            <div class="col-12">
                                <input type="text" id="bWebsite" name="website" style="display:none;" tabindex="-1" autocomplete="off" />
                                <button type="button" id="bBtn" class="btn btn-iby w-100" onclick="ibBulkEnquiry()">Send bulk enquiry</button>
                                <div class="note mt-2">Next, you can share photos on WhatsApp.</div>
                                <div id="bMsg" class="form-msg" role="status"></div>
                                <a id="bWa" class="btn btn-wa w-100 mt-2" style="display:none;" href="#" target="_blank" rel="noopener"><i class="fa fa-whatsapp" aria-hidden="true"></i> Share photos on WhatsApp</a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <!-- ============ FAQ ============ -->
    <section class="sec pt-0">
        <div class="container" style="max-width:860px;">
            <h2 class="text-center mb-4">Questions</h2>
            <div class="accordion" id="custFaq">
                <div class="accordion-item">
                    <h3 class="accordion-header"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#f4">What if I want changes to the master copy?</button></h3>
                    <div id="f4" class="accordion-collapse collapse" data-bs-parent="#custFaq"><div class="accordion-body">Tell us what to change and we'll discuss it. Full production starts only after you approve.</div></div>
                </div>
                <div class="accordion-item">
                    <h3 class="accordion-header"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#f5">Will my whole order ship at once?</button></h3>
                    <div id="f5" class="accordion-collapse collapse" data-bs-parent="#custFaq"><div class="accordion-body">An order of 100 may ship together. Larger orders usually ship in batches.</div></div>
                </div>
                <div class="accordion-item">
                    <h3 class="accordion-header"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#f7">Can I order several different designs?</button></h3>
                    <div id="f7" class="accordion-collapse collapse" data-bs-parent="#custFaq"><div class="accordion-body">Tell us how many designs and the quantity of each, and we'll include that in your quote.</div></div>
                </div>
            </div>
        </div>
    </section>
</div>
