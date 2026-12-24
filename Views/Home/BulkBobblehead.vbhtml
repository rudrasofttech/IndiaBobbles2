@Code
    ViewData("Title") = "Bulk Custom Bobbleheads – 100+ Pieces for Companies and Events"
    ViewData("OrderMode") = "bulk"
    Dim waBase As String = Url.Action("WhatsAppRedirect", "Home")
    ' The master copy alone needs at least 7 days (India time)
    Dim minDate As String = DateTime.UtcNow.AddHours(5.5).Date.AddDays(7).ToString("yyyy-MM-dd")
End Code

@section meta
    <meta name="description" content="Order custom bobbleheads in bulk, from 100 pieces. Approve a hand-painted master copy before we make the rest. For corporate gifts, mascots, events and merchandise." />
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
            if (!/^\d+$/.test(quantity) || parseInt(quantity, 10) < 100) { fail('Bulk orders start at 100 pieces. For fewer, please use the personal order page.'); return; }
            if (date === '') { fail('Please tell us when you need the order.'); return; }
            if (date < '@minDate') { fail('The master copy alone takes at least 1 week. Please choose a later date.'); return; }

            btn.prop('disabled', true).text('Sending...');
            msg.text('');

            var waText = 'Hi India Bobbles! I would like a bulk order quote.\n' +
                'Name: ' + name + '\n' +
                (val('#bCompany') ? 'Company: ' + val('#bCompany') + '\n' : '') +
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
                    company: val('#bCompany'),
                    phone: phone,
                    email: email,
                    quantity: quantity,
                    designs: val('#bDesigns'),
                    designType: val('#bType'),
                    neededBy: date,
                    city: val('#bCity'),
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
                    <h1>Custom bobbleheads in bulk, <em>from 100 pieces.</em></h1>
                    <p class="mb-4">Hold the master copy in your hand and approve it before we make the rest.</p>
                    <div class="d-flex flex-wrap gap-2 mb-4">
                        <a class="btn btn-iby" href="#enquire">Get a Bulk Quote <i class="fa fa-arrow-right" aria-hidden="true"></i></a>
                        <a class="btn btn-ibw" href="#how">How it works</a>
                    </div>
                    <p class="lead-time mb-0"><i class="fa fa-clock-o" aria-hidden="true"></i><span><b>The master copy takes at least 1 week.</b> Complex designs take longer. Production starts after you approve it.</span></p>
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

    <div class="strip">
        <div class="container d-flex flex-wrap justify-content-around gap-3 py-3">
            <span><i class="fa fa-cubes" aria-hidden="true"></i>Minimum 100 pieces</span>
            <span><i class="fa fa-star" aria-hidden="true"></i>Master copy first</span>
            <span><i class="fa fa-th-large" aria-hidden="true"></i>Made in batches</span>
            <span><i class="fa fa-truck" aria-hidden="true"></i>Shipping quoted separately</span>
        </div>
    </div>

    <!-- ============ How it works ============ -->
    <section class="sec" id="how">
        <div class="container">
            <div class="text-center mb-5">
                <h2>How a bulk order works</h2>
                <p class="lead-sm mb-0">Steps 1 to 4 are the same for every order. After that, we agree the plan with you.</p>
            </div>
            <div class="row g-4 gy-5">
                <div class="col-sm-6 col-lg-4"><div class="step"><span class="num">1</span><i class="fa fa-envelope" aria-hidden="true"></i><h5>Send your enquiry</h5><p>Tell us the quantity, the kind of design and when you need it. Then share photos of the person or design.</p></div></div>
                <div class="col-sm-6 col-lg-4"><div class="step"><span class="num">2</span><i class="fa fa-inr" aria-hidden="true"></i><h5>Agree on the price</h5><p>We settle the price per piece and the master copy cost. Shipping is extra and is not part of this price.</p></div></div>
                <div class="col-sm-6 col-lg-4"><div class="step key"><span class="num">3</span><i class="fa fa-paint-brush" aria-hidden="true"></i><h5>We make the master copy</h5><p>You pay for the master copy and we make one or two pieces. This takes at least 1 week, depending on the design.</p></div></div>
                <div class="col-sm-6 col-lg-4"><div class="step key"><span class="num">4</span><i class="fa fa-check-circle" aria-hidden="true"></i><h5>You approve it in hand</h5><p>We send the master copy to you. Check the likeness, colours and finish on the real piece.</p></div></div>
                <div class="col-sm-6 col-lg-4"><div class="step"><span class="num">5</span><i class="fa fa-calendar" aria-hidden="true"></i><h5>We agree the plan</h5><p>Together we settle the batches, dates, payments and shipping for your quantity.</p></div></div>
                <div class="col-sm-6 col-lg-4"><div class="step"><span class="num">6</span><i class="fa fa-truck" aria-hidden="true"></i><h5>Pay per batch, then we ship</h5><p>You release the payment for each finished batch and we send it out.</p></div></div>
            </div>
        </div>
    </section>

    <!-- ============ After approval ============ -->
    <section class="sec plan">
        <div class="container">
            <h2>After you approve the master copy</h2>
            <p class="lead-sm mb-4">Every bulk order is different, so we settle these points with you before production starts.</p>
            <div class="row g-4">
                <div class="col-lg-4"><div class="plan-card"><h5>Production</h5><p>We usually work in batches of 50 or 100, even for large orders. This helps us keep every piece close to your approved master copy.</p></div></div>
                <div class="col-lg-4"><div class="plan-card"><h5>Payment</h5><p>Our usual plan is batch by batch. You pay for each batch when it is ready, before we ship it.</p></div></div>
                <div class="col-lg-4"><div class="plan-card"><h5>Shipping</h5><p>Smaller orders can ship together. Larger orders usually ship as each batch is finished. Shipping is always extra.</p></div></div>
            </div>
        </div>
    </section>

    <!-- ============ Uses + options ============ -->
    <section class="sec">
        <div class="container">
            <div class="row gy-5 gx-lg-5">
                <div class="col-lg-6">
                    <h2>What people order in bulk</h2>
                    <ul class="opt ps-0 mt-3">
                        <li><i class="fa fa-trophy" aria-hidden="true"></i> <b>Employee gifts and awards:</b> farewells, milestones, annual days</li>
                        <li><i class="fa fa-smile-o" aria-hidden="true"></i> <b>Brand mascots:</b> your character as a desk piece</li>
                        <li><i class="fa fa-bullhorn" aria-hidden="true"></i> <b>Launches and events:</b> giveaways people keep on display</li>
                        <li><i class="fa fa-film" aria-hidden="true"></i> <b>Film and sports merchandise:</b> for licensed characters and teams</li>
                        <li><i class="fa fa-shopping-bag" aria-hidden="true"></i> <b>Retail and resale:</b> stock for shops and online stores</li>
                    </ul>
                </div>
                <div class="col-lg-6">
                    <h2>What you can customise</h2>
                    <ul class="opt ps-0 mt-3">
                        <li><i class="fa fa-user" aria-hidden="true"></i> <b>The figure:</b> a person, mascot or character</li>
                        <li><i class="fa fa-black-tie" aria-hidden="true"></i> <b>Outfit:</b> uniforms, jerseys, suits, sarees</li>
                        <li><i class="fa fa-music" aria-hidden="true"></i> <b>Props:</b> products, equipment, tools of the trade</li>
                        <li><i class="fa fa-font" aria-hidden="true"></i> <b>The base:</b> your logo, a name or a message</li>
                    </ul>
                </div>
            </div>
        </div>
    </section>

    <!-- ============ Enquiry ============ -->
    <section class="sec pt-0" id="enquire">
        <div class="container">
            <div class="enq">
                <div class="row g-4">
                    <div class="col-lg-5">
                        <h2>Get a bulk quote</h2>
                        <p class="sub">Tell us about your order. We'll reply with a price per piece, the master copy cost and a timeline.</p>
                        <div class="heads-up"><b>Good to know</b>Minimum 100 pieces. The master copy alone takes at least 1 week. Shipping is extra.</div>
                        <p class="note mb-1">Need fewer than 100? <a href="~/order-custom-bobbleheads">Use the personal order page</a></p>
                        <p class="note mb-1"><i class="fa fa-envelope" aria-hidden="true"></i> Prefer email? Write to <a href="mailto:indiabobbles@rudrasofttech.com?subject=Bulk%20bobblehead%20enquiry">indiabobbles@rudrasofttech.com</a></p>
                        <p class="note"><i class="fa fa-clock-o" aria-hidden="true"></i> We reply Monday–Saturday, 10 AM–6 PM IST.</p>
                    </div>
                    <div class="col-lg-7">
                        @Html.AntiForgeryToken()
                        <div class="row g-3">
                            <div class="col-md-6">
                                <label for="bName">Your name</label>
                                <input type="text" id="bName" class="form-control" maxlength="100" autocomplete="name" />
                            </div>
                            <div class="col-md-6">
                                <label for="bCompany">Company (optional)</label>
                                <input type="text" id="bCompany" class="form-control" maxlength="150" autocomplete="organization" />
                            </div>
                            <div class="col-md-6">
                                <label for="bPhone">Mobile or WhatsApp number</label>
                                <input type="tel" id="bPhone" class="form-control" maxlength="20" autocomplete="tel" inputmode="tel" />
                            </div>
                            <div class="col-md-6">
                                <label for="bEmail">Email</label>
                                <input type="email" id="bEmail" class="form-control" maxlength="250" autocomplete="email" />
                            </div>
                            <div class="col-md-6">
                                <label for="bQty">Total quantity</label>
                                <input type="number" id="bQty" class="form-control" min="100" max="100000" step="1" placeholder="100 or more" />
                            </div>
                            <div class="col-md-6">
                                <label for="bDesigns">Different designs (optional)</label>
                                <input type="number" id="bDesigns" class="form-control" min="1" max="1000" step="1" placeholder="e.g. 1" />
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
                                <input type="date" id="bDate" class="form-control" min="@minDate" aria-describedby="bDateHelp" />
                                <div id="bDateHelp" class="note mt-1">Allow time for the master copy, your approval, production and delivery.</div>
                            </div>
                            <div class="col-12">
                                <label for="bCity">Delivery city (optional, for the shipping cost)</label>
                                <input type="text" id="bCity" class="form-control" maxlength="100" />
                            </div>
                            <div class="col-12">
                                <label for="bIdea">About your order (optional)</label>
                                <textarea id="bIdea" class="form-control" rows="3" maxlength="1000" placeholder="e.g. Mascot for our annual day, logo on the base"></textarea>
                            </div>
                            <div class="col-12">
                                <input type="text" id="bWebsite" name="website" style="display:none;" tabindex="-1" autocomplete="off" />
                                <button type="button" id="bBtn" class="btn btn-iby w-100" onclick="ibBulkEnquiry()">Send bulk enquiry</button>
                                <div class="note mt-2">You can share your photos or design on WhatsApp in the next step.</div>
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
            <h2 class="text-center mb-4">Bulk order questions</h2>
            <div class="accordion" id="custFaq">
                <div class="accordion-item">
                    <h3 class="accordion-header"><button class="accordion-button" type="button" data-bs-toggle="collapse" data-bs-target="#f1">How long does a bulk order take?</button></h3>
                    <div id="f1" class="accordion-collapse collapse show" data-bs-parent="#custFaq"><div class="accordion-body">The master copy takes at least 1 week, and longer for complex designs. Production starts after you approve it. We then agree the dates with you, based on the quantity and design. Delivery time is extra.</div></div>
                </div>
                <div class="accordion-item">
                    <h3 class="accordion-header"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#f2">What is the minimum order?</button></h3>
                    <div id="f2" class="accordion-collapse collapse" data-bs-parent="#custFaq"><div class="accordion-body">100 pieces. For smaller quantities, please use our <a href="~/order-custom-bobbleheads">personal order page</a>.</div></div>
                </div>
                <div class="accordion-item">
                    <h3 class="accordion-header"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#f3">How do payments work?</button></h3>
                    <div id="f3" class="accordion-collapse collapse" data-bs-parent="#custFaq"><div class="accordion-body">You pay for the master copy first. After you approve it, we agree a payment plan with you. Usually, each batch is paid for before it ships.</div></div>
                </div>
                <div class="accordion-item">
                    <h3 class="accordion-header"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#f4">What if I want changes to the master copy?</button></h3>
                    <div id="f4" class="accordion-collapse collapse" data-bs-parent="#custFaq"><div class="accordion-body">Tell us what you'd like to change and we'll discuss it with you. Full production starts only after you approve the master copy.</div></div>
                </div>
                <div class="accordion-item">
                    <h3 class="accordion-header"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#f5">Will my whole order ship at once?</button></h3>
                    <div id="f5" class="accordion-collapse collapse" data-bs-parent="#custFaq"><div class="accordion-body">It depends on the quantity. An order of 100 may ship together, while larger orders usually ship in batches. We agree this with you after the master copy is approved.</div></div>
                </div>
                <div class="accordion-item">
                    <h3 class="accordion-header"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#f6">Is shipping included?</button></h3>
                    <div id="f6" class="accordion-collapse collapse" data-bs-parent="#custFaq"><div class="accordion-body">No. Shipping is always extra and is not part of the agreed price per piece.</div></div>
                </div>
                <div class="accordion-item">
                    <h3 class="accordion-header"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#f7">Can I order several different designs?</button></h3>
                    <div id="f7" class="accordion-collapse collapse" data-bs-parent="#custFaq"><div class="accordion-body">Tell us how many designs you have in mind and the quantity of each, and we'll include that in your quote.</div></div>
                </div>
            </div>
        </div>
    </section>
</div>
