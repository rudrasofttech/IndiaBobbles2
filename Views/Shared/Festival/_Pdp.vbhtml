@ModelType Decimal
@Imports IndiaBobbles
@* FESTIVAL – price box on the product page. Model = sale price (0 = don't show, e.g. out of stock). *@
@Code
    Dim after As Decimal? = Festival.PriceAfter(Model)
    Dim inr = New System.Globalization.CultureInfo("en-IN")
End Code
@If after.HasValue Then
    @<div class="fx-pdp">
        <span class="fx-ic" aria-hidden="true">@Festival.Icon</span>
        <div class="fx-tx">
            <b>
                @Festival.PriceLabel @Html.Raw("&#8377;")@(after.Value.ToString("#,##0", inr))
                <s>@Html.Raw("&#8377;")@(Model.ToString("#,##0", inr))</s>
            </b>
            <small>Use <code>@Festival.Code</code> at cart@(If(Festival.TillText <> "", " . " & Festival.TillText, ""))</small>
        </div>
        <button type="button" class="fx-cp" onclick="(function(b){var c='@Festival.Code';function d(){b.textContent='Copied';setTimeout(function(){b.textContent='Copy code';},1500);}if(navigator.clipboard){navigator.clipboard.writeText(c).then(d,function(){window.prompt('Copy this code:',c);});}else{window.prompt('Copy this code:',c);}})(this)">Copy code</button>
    </div>
End If
