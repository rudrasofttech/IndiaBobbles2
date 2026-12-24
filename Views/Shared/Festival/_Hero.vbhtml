@ModelType List(Of IndiaBobbles.Product)
@Imports IndiaBobbles
@* FESTIVAL – homepage hero. Same layout and photo collage as the normal hero; colours and
   decoration (.fx-l1 .fx-l2 .fx-s .fx-d) come from the festival's CSS file. *@
<section class="hero fx-hero">
    <div class="fx-l1" aria-hidden="true"></div>
    <div class="fx-l2" aria-hidden="true"></div>
    <span class="fx-s" style="left:44%;top:16%" aria-hidden="true"></span>
    <span class="fx-s" style="left:6%;top:70%" aria-hidden="true"></span>
    <span class="fx-s" style="left:92%;top:58%" aria-hidden="true"></span>

    <div class="container py-5">
        <div class="row align-items-center g-4">
            <div class="col-lg-6">
                <h1 class="fx-seo">IndiaBobbles - Collectible Figurines and Bobbleheads</h1>
                <div class="fx-title">@Html.Raw(Festival.HeroTitle)</div>
                <p class="mb-4">@Html.Raw(Festival.HeroText)</p>

                @If Festival.HasOffer Then
                    @<div class="fx-ticket">
                        <div class="fx-l"><b>@Festival.BigText</b><small>OFF</small></div>
                        <div class="fx-r">
                            <span class="fx-c">@Festival.Code</span>
                            <span>Apply in one tap at cart@(If(Festival.TillText <> "", " · " & Festival.TillText, ""))</span>
                        </div>
                    </div>
                End If

                <div class="d-flex flex-wrap gap-2">
                    <a class="btn btn-iby" href="~/tag/collectibles">@Festival.HeroButton <i class="fa fa-arrow-right" aria-hidden="true"></i></a>
                </div>
            </div>
            @If Model IsNot Nothing AndAlso Model.Count > 0 Then
                @<div class="col-lg-6">
                    <div class="trio">
                        @For i As Integer = 0 To Model.Count - 1
                            Dim hp = Model(i)
                            Dim link As String = Url.Content("~/product/" & hp.ID & "/" & IndiaBobbles.Utility.Slugify(hp.Name))
                            @<a class="t@(i)" href="@link" title="@hp.Name"><img src="@hp.ThumbPath" alt="@hp.Name" /></a>
                        Next
                    </div>
                </div>
            End If
        </div>
    </div>

    <div class="fx-row" aria-hidden="true">
        <span class="fx-d"></span><span class="fx-d"></span><span class="fx-d"></span><span class="fx-d"></span><span class="fx-d"></span><span class="fx-d"></span>
    </div>
</section>
