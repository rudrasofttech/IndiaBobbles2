@* FESTIVAL – one-time anar / sparkler animation. Plays once per visit on home, product, collection
   and blog pages, 1.5 s after the page loads, then disappears. Set "fireworks" in festivals.json. *@
@If IndiaBobbles.Festival.Fireworks <> "" Then
    @<script src="@Url.Content("~/theme/khichdi/js/festival-fireworks.js?v=" & IndiaBobbles.Festival.Current.CssVersion)" defer
            data-mode="@IndiaBobbles.Festival.Fireworks"
            data-key="@IndiaBobbles.Festival.BodyClass"
            data-always="@(If(IndiaBobbles.Festival.IsPreview, "1", "0"))"></script>
End If
