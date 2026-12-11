@Imports IndiaBobbles
@* FESTIVAL – offer / greeting bar above the header (every page). Shows nothing when no festival is running. *@
@If Festival.IsOn Then
    @<div class="fx-bar" id="fxBar" role="region" aria-label="@Festival.Name offer">
        <div class="fx-in">
            @If Festival.IsPreview Then
                @<span class="fx-preview">PREVIEW</span>
            End If
            <span class="fx-long">@Festival.Icon @Html.Raw(Festival.BarText)</span>
            <span class="fx-short">@Festival.Icon @Html.Raw(Festival.BarShortText)</span>
            @If Festival.HasOffer Then
                @<span class="fx-code">@Festival.Code</span>
                @<button type="button" class="fx-copy" id="fxCopy">Copy</button>
                If Festival.TillText <> "" Then
                    @<span class="fx-till">@Festival.TillText</span>
                End If
            End If
        </div>
        <button type="button" class="fx-x" id="fxClose" aria-label="Close">&times;</button>
    </div>
    @<script>
        (function () {
            var bar = document.getElementById('fxBar'), k = 'fxBarClosed-@Festival.Key';
            try { if (sessionStorage.getItem(k) === '1') { bar.style.display = 'none'; } } catch (e) { }
            document.getElementById('fxClose').onclick = function () {
                bar.style.display = 'none';
                try { sessionStorage.setItem(k, '1'); } catch (e) { }
            };
            var cp = document.getElementById('fxCopy');
            if (cp) cp.onclick = function () {
                var b = this, code = '@Festival.Code';
                function done() { b.textContent = 'Copied ✓'; setTimeout(function () { b.textContent = 'Copy'; }, 1500); }
                if (navigator.clipboard) { navigator.clipboard.writeText(code).then(done, function () { window.prompt('Copy this code:', code); }); }
                else { window.prompt('Copy this code:', code); }
            };
        })();
    </script>
End If
