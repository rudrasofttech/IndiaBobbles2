@ModelType Decimal
@* FESTIVAL – "₹800 with DIWALI2026" line on a product card. Model = the card's price (0 = don't show). *@
@Code
    Dim after As Decimal? = IndiaBobbles.Festival.PriceAfter(Model)
End Code
@If after.HasValue Then
    @<div class="fx-price">@IndiaBobbles.Festival.Icon <b>&#8377;@(after.Value.ToString("#,##0", New System.Globalization.CultureInfo("en-IN")))</b> <span class="fx-cl">with <code>@IndiaBobbles.Festival.Code</code></span><span class="fx-cs">with code</span></div>
End If
