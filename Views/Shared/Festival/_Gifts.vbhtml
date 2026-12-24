@Imports IndiaBobbles
@* FESTIVAL – gifting band on the homepage *@
@If Festival.ShowGifts Then
    @<section class="sec pt-0">
        <div class="container">
            <div class="fx-gift">
                <div>
                    <h3>@Html.Raw(Festival.GiftTitle)</h3>
                    <p>@Html.Raw(Festival.GiftText)</p>
                    <div class="fx-chips">
                        @For Each c In Festival.GiftChips
                            @<span>@c</span>
                        Next
                    </div>
                </div>
                <div class="fx-box">
                    <div class="fx-bow" aria-hidden="true"><i class="fa fa-gift"></i></div>
                    <b>@Festival.GiftBox</b>
                    @If Festival.HasOffer Then
                        @<small>Use @Festival.Code at checkout@(If(Festival.TillText <> "", " · " & Festival.TillText, ""))</small>
                    Else
                        @<small>Hand-painted · free shipping across India</small>
                    End If
                    <a class="btn" href="~/tag/collectibles">Shop gifts <i class="fa fa-arrow-right" aria-hidden="true"></i></a>
                </div>
            </div>
        </div>
    </section>
End If
