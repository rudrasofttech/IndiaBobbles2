@Code
    ViewData("Title") = "Custom Bobbleheads from Your Photo – Hand-painted | India Bobbles"
    ViewData("OrderMode") = "personal"
    Dim waBase As String = Url.Action("WhatsAppRedirect", "Home")
    ' Nothing can be made in less than 7 days (India time)
    Dim earliest As DateTime = DateTime.UtcNow.AddHours(5.5).Date.AddDays(7)
    Dim minDate As String = earliest.ToString("yyyy-MM-dd")
    Dim minDateText As String = earliest.ToString("d MMMM yyyy")
End Code

@section meta
    <meta name="description" content="Order a custom bobblehead made from your photo. Hand-painted by master artists in India. Perfect for weddings, anniversaries, birthdays and gifts. Approve your bobblehead on video before it ships." />
End Section

@section scripts
    <script>
        function ibCustomEnquiry() {
            var name = $('#cName').val().trim();
            var occasion = $('#cOccasion').val();
            var people = $('#cPeople').val();
            var pieces = $('#cPieces').val();
            var date = $('#cDate').val();
            var noDate = $('#cNoDate').prop('checked');
            var idea = $('#cIdea').val().trim();
            var msg = $('#cMsg');
            var fail = function (t) { msg.removeClass('ok').addClass('err').text(t); };

            if (name === '') { fail('Please enter your name.'); return; }
            if (pieces === '100+ pieces') { fail('For 100 or more pieces, please use the bulk order page.'); return; }
            if (!noDate && date === '') { fail('Please choose a date, or tick "No fixed date".'); return; }
            if (!noDate && date < '@minDate') { fail('We need at least 1 week to make your bobblehead. Please choose @minDateText or later.'); return; }

            var text = 'Hi India Bobbles! I would like a custom bobblehead.\n' +
                'Name: ' + name + '\n' +
                'Occasion: ' + occasion + '\n' +
                'People in each bobblehead: ' + people + '\n' +
                'Quantity: ' + pieces + '\n' +
                'Needed by: ' + (noDate ? 'No fixed date' : date) + '\n' +
                (idea ? 'My idea: ' + idea + '\n' : '') +
                'I will share my photos here.';

            msg.removeClass('err').addClass('ok').text('Opening WhatsApp… please attach your photos there.');
            window.open('@waBase' + '?message=' + encodeURIComponent(text), '_blank');
        }

        $(function () {
            // 100+ pieces: point to the bulk page. 4–99: tell them we'll confirm.
            $('#cPieces').on('change', function () {
                $('#cToBulk').toggle(this.value === '100+ pieces');
                $('#cMid').toggle(this.value === '4–99 pieces');
                $('#cMsg').text('');
            });
            $('#cNoDate').on('change', function () { $('#cDate').prop('disabled', this.checked); });
        });
    </script>
End Section

<div class="ib-cust">

    @Html.Partial("_OrderSwitch")

    <!-- ============ Hero ============ -->
    <section class="hero">
        <div class="container py-5">
            <div class="row align-items-center g-4">
                <div class="col-lg-6">
                    <div class="kick">Custom bobbleheads · Hand-painted in India</div>
                    <h1>Your face. Our artists. <em>One-of-a-kind.</em></h1>
                    <p class="mb-4">Send us a photo and our master artists will sculpt and hand-paint a bobblehead of you, your partner, your parents or your boss. A gift nobody else can give.</p>
                    <div class="d-flex flex-wrap gap-2">
                        <a class="btn btn-iby" href="#enquire">Get a Free Quote <i class="fa fa-arrow-right" aria-hidden="true"></i></a>
                        <a class="btn btn-ibw" href="#how">How it works</a>
                    </div>
                    <p class="lead-time mt-4 mb-0"><i class="fa fa-clock-o" aria-hidden="true"></i><span><b>Please allow at least 1 week to make your bobblehead,</b> plus delivery time. We can't take rush orders.</span></p>
                </div>
                <div class="col-lg-6">
                    <div class="transform">
                        <div class="photo"><i class="fa fa-camera" aria-hidden="true"></i>Your photo</div>
                        <div class="arrow"><i class="fa fa-long-arrow-right" aria-hidden="true"></i></div>
                        @* Replace with a photo of a real custom bobblehead you have made *@
                        <div class="bobble"><img src="/drive/theme/khichdi/img/daku-product-thumbnail.jpg" alt="Hand-painted bobblehead" /></div>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <div class="strip">
        <div class="container d-flex flex-wrap justify-content-around gap-3 py-3">
            <span><i class="fa fa-paint-brush" aria-hidden="true"></i>Sculpted &amp; hand-painted</span>
            <span><i class="fa fa-comments" aria-hidden="true"></i>Free quote, no obligation</span>
            <span><i class="fa fa-check-circle" aria-hidden="true"></i>You approve it on video</span>
            <span><i class="fa fa-clock-o" aria-hidden="true"></i>Takes at least 1 week to make</span>
        </div>
    </div>

    <!-- ============ How it works ============ -->
    <section class="sec" id="how">
        <div class="container">
            <div class="text-center mb-5">
                <h2>How a personal order works</h2>
                <p class="lead-sm mb-0">From your photo to a finished piece, with your approval before it ships.</p>
            </div>
            <div class="row row-cols-1 row-cols-sm-2 row-cols-lg-5 g-4 gy-5 gx-lg-3">
                <div class="col"><div class="step"><span class="num">1</span><i class="fa fa-camera" aria-hidden="true"></i><h5>Send your enquiry</h5><p>Share 2–3 clear photos, your idea, how many you need and by when.</p></div></div>
                <div class="col"><div class="step"><span class="num">2</span><i class="fa fa-inr" aria-hidden="true"></i><h5>Agree on the price</h5><p>We send a free quote. Shipping is extra and is quoted separately.</p></div></div>
                <div class="col"><div class="step"><span class="num">3</span><i class="fa fa-paint-brush" aria-hidden="true"></i><h5>We sculpt &amp; paint</h5><p>Made by hand, so it takes at least 1 week. Complex designs take longer.</p></div></div>
                <div class="col"><div class="step key"><span class="num">4</span><i class="fa fa-video-camera" aria-hidden="true"></i><h5>Approve it on video</h5><p>We send an all-round video of your finished bobblehead on WhatsApp.</p></div></div>
                <div class="col"><div class="step"><span class="num">5</span><i class="fa fa-gift" aria-hidden="true"></i><h5>Pay, then we ship</h5><p>Once you approve and payment is complete, we pack and ship it to you.</p></div></div>
            </div>
        </div>
    </section>

    <!-- ============ Video approval ============ -->
    <section class="approve sec">
        <div class="container">
            <div class="row gy-5 gx-lg-5 align-items-center">
                <div class="col-lg-5">
                    @* Replace with a real approval video when you have one to show *@
                    <div class="screen" role="img" aria-label="A video of a finished bobblehead with its head wobbling">
                        <div class="clip">
                            <img src="~/theme/khichdi/img/custom-bobble-personal.svg" alt="" />
                            <svg viewBox="0 0 400 300" aria-hidden="true"><g fill="none" stroke="#ffc107" stroke-width="6" stroke-linecap="round"><path d="M102 40q-22 44 0 92" /><path d="M78 26q-32 58 0 120" /><path d="M298 40q22 44 0 92" /><path d="M322 26q32 58 0 120" /></g></svg>
                        </div>
                        <div class="player" aria-hidden="true"><i class="fa fa-play"></i><span></span></div>
                    </div>
                </div>
                <div class="col-lg-7">
                    <h2>See every side before it ships</h2>
                    <p class="mb-4">When your bobblehead is ready, we film it all the way round and send you the video on WhatsApp. You can check:</p>
                    <div class="row g-3 mb-4">
                        <div class="col-sm-6"><div class="check"><i class="fa fa-check" aria-hidden="true"></i><div><b>Likeness and design</b>The face, hairstyle, outfit and props</div></div></div>
                        <div class="col-sm-6"><div class="check"><i class="fa fa-check" aria-hidden="true"></i><div><b>Colour and paint</b>The shades, finish and small painted details</div></div></div>
                        <div class="col-sm-6"><div class="check"><i class="fa fa-check" aria-hidden="true"></i><div><b>Every side</b>Front, sides and back, in one all-round video</div></div></div>
                        <div class="col-sm-6"><div class="check"><i class="fa fa-check" aria-hidden="true"></i><div><b>The wobble</b>The head moving, so you know it bobbles properly</div></div></div>
                    </div>
                    <p class="fw-bold mb-0">We ship only after you approve the video and payment is complete.</p>
                </div>
            </div>
        </div>
    </section>

    <!-- ============ Occasions ============ -->
    <section class="sec pt-0">
        <div class="container">
            <h2>Perfect for every occasion</h2>
            <p class="lead-sm mb-4">A bobblehead is a gift people keep on display for years.</p>
            <div class="row g-3">
                <div class="col-6 col-md-4 col-lg-2"><div class="occ"><span class="e">💍</span><b>Weddings</b><span>Couple bobbleheads</span></div></div>
                <div class="col-6 col-md-4 col-lg-2"><div class="occ"><span class="e">❤️</span><b>Anniversaries</b><span>Celebrate together</span></div></div>
                <div class="col-6 col-md-4 col-lg-2"><div class="occ"><span class="e">🎂</span><b>Birthdays</b><span>A gift with a face</span></div></div>
                <div class="col-6 col-md-4 col-lg-2"><div class="occ"><span class="e">👨‍👩‍👧</span><b>Parents</b><span>For Mom &amp; Dad</span></div></div>
                <div class="col-6 col-md-4 col-lg-2"><a class="occ" href="~/bulk-custom-bobbleheads"><span class="e">🏢</span><b>Corporate</b><span>100+ pieces? See bulk orders</span></a></div>
                <div class="col-6 col-md-4 col-lg-2"><div class="occ"><span class="e">🪔</span><b>Festivals</b><span>Diwali &amp; more</span></div></div>
            </div>
        </div>
    </section>

    <!-- ============ What you can customise + photo tips ============ -->
    <section class="sec pt-0">
        <div class="container">
            <div class="row g-4 align-items-start">
                <div class="col-lg-6">
                    <h2>What you can customise</h2>
                    <ul class="opt ps-0 mt-3">
                        <li><i class="fa fa-user" aria-hidden="true"></i> The face, hairstyle, beard and glasses</li>
                        <li><i class="fa fa-black-tie" aria-hidden="true"></i> Outfit: suit, sherwani, saree, uniform, jersey</li>
                        <li><i class="fa fa-music" aria-hidden="true"></i> Props: cricket bat, guitar, laptop, stethoscope</li>
                        <li><i class="fa fa-users" aria-hidden="true"></i> One person, a couple or a whole group</li>
                        <li><i class="fa fa-font" aria-hidden="true"></i> A name or message on the base</li>
                    </ul>
                </div>
                <div class="col-lg-6">
                    <div class="tips">
                        <h5 class="fw-bold mb-3"><i class="fa fa-lightbulb-o" aria-hidden="true"></i> Photo tips for the best likeness</h5>
                        <ul class="mb-0 ps-3">
                            <li>Send <b>2–3 photos</b>: one from the front, one from the side.</li>
                            <li>Use <b>good lighting</b> with the face clearly visible.</li>
                            <li>No sunglasses, hats over the face or heavy filters.</li>
                            <li>Higher resolution works best. Send the original, not a screenshot.</li>
                            <li>Send a separate photo of any outfit or prop you want.</li>
                        </ul>
                    </div>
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
                        <h2>Get your free quote</h2>
                        <p class="sub">Fill in a few details, tap the button, and WhatsApp opens with your message ready. Just attach your photos and send.</p>
                        <div class="heads-up"><b>Before you order</b>We need at least 1 week to make it, plus delivery time. Shipping is extra.</div>
                        <p class="note mb-1"><i class="fa fa-envelope" aria-hidden="true"></i> Prefer email? Send your photos and idea to <a href="mailto:indiabobbles@rudrasofttech.com?subject=Custom%20bobblehead%20enquiry">indiabobbles@rudrasofttech.com</a></p>
                        <p class="note"><i class="fa fa-clock-o" aria-hidden="true"></i> We reply Monday–Saturday, 10 AM–6 PM IST.</p>
                    </div>
                    <div class="col-lg-7">
                        <div class="row g-3">
                            <div class="col-md-6">
                                <label for="cName">Your name</label>
                                <input type="text" id="cName" class="form-control" maxlength="100" placeholder="e.g. Priya Sharma" />
                            </div>
                            <div class="col-md-6">
                                <label for="cOccasion">Occasion</label>
                                <select id="cOccasion" class="form-select">
                                    <option>Wedding</option>
                                    <option>Anniversary</option>
                                    <option>Birthday</option>
                                    <option>Gift for parents</option>
                                    <option>Farewell or award</option>
                                    <option>Festival gift</option>
                                    <option>Just for me</option>
                                </select>
                            </div>
                            <div class="col-md-6">
                                <label for="cPeople">People in each bobblehead</label>
                                <select id="cPeople" class="form-select">
                                    <option>1 person</option>
                                    <option>2 people (couple)</option>
                                    <option>3 or more</option>
                                </select>
                            </div>
                            <div class="col-md-6">
                                <label for="cPieces">How many pieces?</label>
                                <select id="cPieces" class="form-select">
                                    <option>1 piece</option>
                                    <option>2 pieces</option>
                                    <option>3 pieces</option>
                                    <option>4–99 pieces</option>
                                    <option>100+ pieces</option>
                                </select>
                            </div>
                            <div class="col-12" id="cToBulk" style="display:none;" role="status">
                                <div class="to-bulk">Orders of 100 or more have their own process and pricing. <a href="~/bulk-custom-bobbleheads">Go to the bulk order page</a></div>
                            </div>
                            <div class="col-12" id="cMid" style="display:none;" role="status">
                                <div class="heads-up mb-0">We'll confirm the price and timeline for this quantity when we reply.</div>
                            </div>
                            <div class="col-12">
                                <label for="cDate">Needed by</label>
                                <input type="date" id="cDate" class="form-control" min="@minDate" aria-describedby="cDateHelp" />
                                <div class="form-check mt-2">
                                    <input type="checkbox" id="cNoDate" class="form-check-input" />
                                    <label for="cNoDate" class="form-check-label">No fixed date</label>
                                </div>
                                <div id="cDateHelp" class="note">Choose @minDateText or later. We need at least 1 week to make it, and delivery takes extra time.</div>
                            </div>
                            <div class="col-12">
                                <label for="cIdea">Your idea (optional)</label>
                                <textarea id="cIdea" class="form-control" rows="3" maxlength="500" placeholder="e.g. Husband in a cricket jersey holding a bat, 'Happy 10th Anniversary' on the base"></textarea>
                            </div>
                            <div class="col-12">
                                <button type="button" class="btn btn-wa w-100" onclick="ibCustomEnquiry()"><i class="fa fa-whatsapp" aria-hidden="true"></i> Send enquiry on WhatsApp</button>
                                <div id="cMsg" class="form-msg" role="status"></div>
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
            <h2 class="text-center mb-4">Questions? We've got answers</h2>
            <div class="accordion" id="custFaq">
                <div class="accordion-item">
                    <h3 class="accordion-header"><button class="accordion-button" type="button" data-bs-toggle="collapse" data-bs-target="#f1">How much does a custom bobblehead cost?</button></h3>
                    <div id="f1" class="accordion-collapse collapse show" data-bs-parent="#custFaq"><div class="accordion-body">The price depends on the number of people, outfit and props. Send us your photos and idea for a free quote. Shipping is extra, and we tell you the cost separately.</div></div>
                </div>
                <div class="accordion-item">
                    <h3 class="accordion-header"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#f2">How long does it take?</button></h3>
                    <div id="f2" class="accordion-collapse collapse" data-bs-parent="#custFaq"><div class="accordion-body">At least 1 week from the day your order is confirmed, plus delivery time. Detailed outfits, props and groups can take longer. We can't finish any order in less than a week, so please order early for birthdays, weddings and festivals.</div></div>
                </div>
                <div class="accordion-item">
                    <h3 class="accordion-header"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#f3">Will I see it before it ships?</button></h3>
                    <div id="f3" class="accordion-collapse collapse" data-bs-parent="#custFaq"><div class="accordion-body">Yes. We send an all-round video of the finished bobblehead on WhatsApp, showing the likeness, paint, details and the head wobbling. We ship it once you approve and payment is complete.</div></div>
                </div>
                <div class="accordion-item">
                    <h3 class="accordion-header"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#f4">Can I return a custom bobblehead?</button></h3>
                    <div id="f4" class="accordion-collapse collapse" data-bs-parent="#custFaq"><div class="accordion-body">Custom bobbleheads are made just for you, so they can't be returned. If it arrives damaged, email photos to <a href="mailto:indiabobbles@rudrasofttech.com">indiabobbles@rudrasofttech.com</a> within 4 hours of delivery and we'll make it right.</div></div>
                </div>
                <div class="accordion-item">
                    <h3 class="accordion-header"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#f5">Do you take bulk or corporate orders?</button></h3>
                    <div id="f5" class="accordion-collapse collapse" data-bs-parent="#custFaq"><div class="accordion-body">Yes, from 100 pieces. We make a master copy for you to approve before full production. <a href="~/bulk-custom-bobbleheads">See how bulk orders work</a>.</div></div>
                </div>
            </div>
            <p class="text-center mt-4 mb-0">Not ready for custom? <a href="~/tag/collectibles" style="color:#330B3F;font-weight:700;">Browse our ready-made bobbleheads <i class="fa fa-arrow-right" aria-hidden="true"></i></a></p>
        </div>
    </section>
</div>