@* Personal / Bulk switch shown at the top of both custom order pages.
   Each page sets ViewData("OrderMode") to "personal" or "bulk". *@
@Code
    Dim isBulk As Boolean = String.Equals(CStr(ViewData("OrderMode")), "bulk")
    Dim personalClass As String = If(isBulk, "sw-card", "sw-card on")
    Dim bulkClass As String = If(isBulk, "sw-card on", "sw-card")
    Dim personalTag As String = If(isBulk, "Switch to personal order", "You're on this page")
    Dim bulkTag As String = If(isBulk, "You're on this page", "Switch to bulk order")
    Dim personalCurrent As String = If(isBulk, Nothing, "page")
    Dim bulkCurrent As String = If(isBulk, "page", Nothing)
End Code
<div class="switch">
    <div class="container">
        <p class="sw-q">How many bobbleheads do you need?</p>
        <nav class="row g-3" aria-label="Order size">
            <div class="col-md-6">
                <a class="@personalClass" href="~/order-custom-bobbleheads" aria-current="@personalCurrent">
                    <span class="sw-text">
                        <strong>Personal order</strong>
                        <b>1–3 pieces</b>
                        @*<span>A one-off gift, sculpted from your photos</span>*@
                        <em>@personalTag</em>
                    </span>
                    <img class="sw-one" src="~/theme/khichdi/img/custom-bobble-personal.svg" alt="" />
                </a>
            </div>
            <div class="col-md-6">
                <a class="@bulkClass" href="~/bulk-custom-bobbleheads" aria-current="@bulkCurrent">
                    <span class="sw-text">
                        <strong>Bulk order</strong>
                        <b>100, 1,000 or more</b>
                        @*<span>One design made many times, for companies and events</span>*@
                        <em>@bulkTag</em>
                    </span>
                    <span class="sw-many" aria-hidden="true">
                        @For i As Integer = 1 To 8
                            @<img src="~/theme/khichdi/img/custom-bobble-bulk.svg" alt="" />
                        Next
                    </span>
                </a>
            </div>
        </nav>
        <p class="mt-3 mb-0">Need 4–99 pieces? <a href="@Url.Action("WhatsAppRedirect", "Home", New With {.message = "Hi India Bobbles! I would like a quote for 4–99 custom bobbleheads."})" target="_blank" rel="noopener">Ask us on WhatsApp</a></p>
    </div>
</div>
