Imports System.Configuration
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Web
Imports System.Web.Caching
Imports Newtonsoft.Json

' ==========================================================================================
'  FESTIVAL THEMES
'
'  One festival look at a time (Diwali, Holi, Independence Day…), switched on and off by dates.
'  A festival can also have DAYS inside it (Diwali: Dhanteras → Choti Diwali → Diwali →
'  Govardhan Puja → Bhai Dooj): the look stays the same, but greetings and headlines change
'  for each day. Nothing in the shop works differently. When the dates pass, the site is normal.
'
'  Festivals are listed in  ~/App_Data/festivals.json   (edit it, the site picks it up at once)
'  Each festival has a CSS file  ~/theme/khichdi/css/festivals/{key}.css
'  Shared festival CSS:          ~/theme/khichdi/css/festival.css
'
'  Kill switch (web.config <appSettings>):  <add key="FestivalThemes" value="off" />
'  Preview (needs <add key="FestivalPreviewKey" value="some-secret" />):
'      /?festival=holi&key=some-secret                 show a festival now
'      /?festivaldate=2026-11-10&key=some-secret       pretend today is that date (see any day of any festival)
'      /?festival=off&key=some-secret                  stop previewing
' ==========================================================================================

''' <summary>A named day inside a festival (e.g. Dhanteras inside Diwali). Any text left empty uses the festival's text.</summary>
Public Class FestivalDay
    Public Property [Date] As Date                ' the day
    Public Property Until As Date?                ' optional last day, for a day that spans more than one date
    Public Property Key As String                 ' "dhanteras" – adds body class "fest-day-dhanteras" for optional CSS
    Public Property Name As String                ' "Dhanteras" – used for {name}
    Public Property Icon As String

    Public Property Bar As String
    Public Property BarShort As String
    Public Property BarNoOffer As String
    Public Property HeroTitle As String
    Public Property HeroText As String
    Public Property HeroButton As String
    Public Property GiftTitle As String
    Public Property GiftText As String
    Public Property PhotoTag As String
    Public Property ProductNote As String
    Public Property PriceLabel As String
    Public Property GiftLabel As String
    Public Property Fireworks As String           ' "anar", "sparkler", "both" or "none" – overrides the festival for this day

    Public Function Covers(d As Date) As Boolean
        Return d >= [Date].Date AndAlso d <= If(Until, [Date]).Date
    End Function
End Class

''' <summary>One festival from festivals.json. Texts may use {name} {festival} {icon} {off} {code} {till}.</summary>
Public Class FestivalTheme
    Public Property Key As String                 ' "diwali" – also the CSS file name
    Public Property Name As String                ' "Diwali"
    Public Property Active As Boolean = True      ' false = ignore this entry
    Public Property Start As Date?                ' first day (inclusive)
    Public Property [End] As Date?                ' last day (inclusive)
    Public Property Coupon As String              ' optional, e.g. "DIWALI2026" – offer text shows only while it is live
    Public Property Icon As String = "🎉"
    Public Property CssVersion As String = "1"    ' bump to bust browser cache after editing the CSS
    Public Property Days As List(Of FestivalDay) = New List(Of FestivalDay)()

    ' What to show
    Public Property ShowDecor As Boolean = True   ' strip under the header
    Public Property ShowHero As Boolean = True    ' homepage hero takeover
    Public Property ShowGifts As Boolean = True   ' homepage gifting band
    Public Property Gifting As Boolean = True     ' false = celebration only: no gift wording on blog, cart or homepage band
    Public Property Fireworks As String           ' one-time animation: "anar", "sparkler", "both"; leave out = none

    ' Texts (with offer)
    Public Property Bar As String = "Happy {name}! <b>{off}</b> every hand-painted bobblehead"
    Public Property BarShort As String = "<b>{name}: {off}</b>"
    Public Property HeroTitle As String           ' leave out for a default (gift style, or a greeting when "gifting" is false)
    Public Property HeroText As String
    Public Property HeroButton As String
    Public Property GiftTitle As String = "Gift something<br />they'll keep."
    Public Property GiftText As String = "Hand-painted, gift-ready and delivered free across India."
    Public Property GiftChips As List(Of String) = New List(Of String) From {"🏢 For the office", "🏠 For the family", "🎁 Under ₹1,000", "✏️ Custom faces"}
    Public Property GiftBox As String = "{off} gifts"
    Public Property PriceLabel As String = "{festival} price"
    Public Property GiftLabel As String = "Sending a {festival} gift?"
    Public Property PhotoTag As String            ' default "{icon} {name} gift pick" or "{icon} Happy {name}"
    Public Property ProductNote As String         ' line under the price on the product page when there is no offer
    Public Property PromoTitle As String = "{festival} gifts, {off}"
    Public Property PromoText As String = "Gift Daku Sambhar Singh, Chhote Bachchan and friends this {festival}. Use {code} at checkout."
    Public Property SideTitle As String = "{festival} sale: {off}"
    Public Property SideText As String = "Hand-painted bobbleheads with code {code}. Free shipping across India."

    ' Texts used when there is no live coupon (greeting only)
    Public Property BarNoOffer As String = "Happy {name} from India Bobbles!"
    Public Property PromoTitleNoOffer As String = "{festival} gifts"
    Public Property PromoTextNoOffer As String = "Gift Daku Sambhar Singh, Chhote Bachchan and friends this {festival}. Hand-painted and shipped free."
    Public Property SideTitleNoOffer As String = "{festival} gifts"
    Public Property SideTextNoOffer As String = "Hand-painted bobbleheads, shipped free across India."
    Public Property GiftBoxNoOffer As String = "Gift-ready"

    Public Function IsRunning(today As Date) As Boolean
        If Not Active OrElse String.IsNullOrWhiteSpace(Key) Then Return False
        If Start.HasValue AndAlso today < Start.Value.Date Then Return False
        If [End].HasValue AndAlso today > [End].Value.Date Then Return False
        Return Start.HasValue OrElse [End].HasValue   ' a festival without any dates never runs on its own
    End Function

    Public Function DayFor(today As Date) As FestivalDay
        If Days Is Nothing Then Return Nothing
        Return Days.FirstOrDefault(Function(d) d IsNot Nothing AndAlso d.Covers(today))
    End Function
End Class

Public Class FestivalConfig
    Public Property Enabled As Boolean = True
    Public Property Themes As List(Of FestivalTheme) = New List(Of FestivalTheme)()
End Class

Public NotInheritable Class Festival

    Private Const ConfigPath As String = "~/App_Data/festivals.json"
    Private Const ConfigCacheKey As String = "ib-fest-config"
    Private Const PreviewSessionKey As String = "ib-fest-preview"
    Private Const PreviewDateSessionKey As String = "ib-fest-preview-date"
    Private Shared ReadOnly Inr As New CultureInfo("en-IN")

    ' ---------------------------------------------------------------- config

    Private Shared Function LoadConfig() As FestivalConfig
        Dim cached = TryCast(HttpRuntime.Cache(ConfigCacheKey), FestivalConfig)
        If cached IsNot Nothing Then Return cached

        Dim cfg As New FestivalConfig()
        Dim path As String = Nothing
        Try
            path = HttpContext.Current.Server.MapPath(ConfigPath)
            If File.Exists(path) Then
                cfg = If(JsonConvert.DeserializeObject(Of FestivalConfig)(File.ReadAllText(path)), New FestivalConfig())
                If cfg.Themes Is Nothing Then cfg.Themes = New List(Of FestivalTheme)()
            End If
        Catch ex As Exception
            ' A typo in the JSON must never break the shop – just show no festival
            System.Diagnostics.Trace.TraceError("festivals.json: " & ex.Message)
            cfg = New FestivalConfig()
        End Try

        ' Re-read automatically when the file changes
        Dim dep As CacheDependency = If(path IsNot Nothing AndAlso File.Exists(path), New CacheDependency(path), Nothing)
        HttpRuntime.Cache.Insert(ConfigCacheKey, cfg, dep, DateTime.UtcNow.AddHours(1), Cache.NoSlidingExpiration)
        Return cfg
    End Function

    ''' <summary>All festivals in the config (for an admin list, if you build one later).</summary>
    Public Shared Function All() As List(Of FestivalTheme)
        Return LoadConfig().Themes
    End Function

    ' ---------------------------------------------------------------- which festival / day is on

    Private Class State
        Public Theme As FestivalTheme
        Public Day As FestivalDay
        Public Preview As Boolean
    End Class

    Private Shared ReadOnly Property S As State
        Get
            Dim ctx = HttpContext.Current
            If ctx Is Nothing Then Return New State()
            Const reqKey As String = "ib-fest-state"
            Dim st = TryCast(ctx.Items(reqKey), State)
            If st Is Nothing Then
                Try
                    st = Resolve(ctx)
                Catch ex As Exception
                    st = New State()
                End Try
                ctx.Items(reqKey) = st
            End If
            Return st
        End Get
    End Property

    Private Shared Function Resolve(ctx As HttpContext) As State
        Dim st As New State()
        If String.Equals(ConfigurationManager.AppSettings("FestivalThemes"), "off", StringComparison.OrdinalIgnoreCase) Then Return st
        Dim cfg = LoadConfig()
        Dim today As Date = DateTime.Now.Date
        Dim forcedKey As String = Nothing

        ' Preview (needs FestivalPreviewKey in web.config)
        Dim secret As String = ConfigurationManager.AppSettings("FestivalPreviewKey")
        Dim session = ctx.Session
        If Not String.IsNullOrEmpty(secret) AndAlso session IsNot Nothing Then
            Dim q = ctx.Request.QueryString
            If q("key") = secret Then
                Dim fk As String = q("festival")
                If fk IsNot Nothing Then
                    If fk.Equals("off", StringComparison.OrdinalIgnoreCase) Then
                        session.Remove(PreviewSessionKey)
                        session.Remove(PreviewDateSessionKey)
                    Else
                        session(PreviewSessionKey) = fk.Trim().ToLowerInvariant()
                    End If
                End If
                Dim fd As Date
                If q("festivaldate") IsNot Nothing AndAlso Date.TryParseExact(q("festivaldate"), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, fd) Then
                    session(PreviewDateSessionKey) = fd
                End If
            End If
            If session(PreviewDateSessionKey) IsNot Nothing Then
                today = CDate(session(PreviewDateSessionKey)).Date
                st.Preview = True
            End If
            forcedKey = TryCast(session(PreviewSessionKey), String)
        End If

        If Not String.IsNullOrEmpty(forcedKey) Then
            st.Theme = cfg.Themes.FirstOrDefault(Function(t) String.Equals(t.Key, forcedKey, StringComparison.OrdinalIgnoreCase))
            If st.Theme IsNot Nothing Then st.Preview = True
        End If
        If st.Theme Is Nothing AndAlso cfg.Enabled Then
            st.Theme = cfg.Themes.FirstOrDefault(Function(t) t.IsRunning(today))   ' first match in the file wins
        End If
        If st.Theme IsNot Nothing Then st.Day = st.Theme.DayFor(today)
        Return st
    End Function

    ''' <summary>The festival showing for this request, or Nothing (normal site).</summary>
    Public Shared ReadOnly Property Current As FestivalTheme
        Get
            Return S.Theme
        End Get
    End Property

    ''' <summary>Today's named day inside the festival (e.g. Dhanteras), or Nothing.</summary>
    Public Shared ReadOnly Property Today As FestivalDay
        Get
            Return S.Day
        End Get
    End Property

    Public Shared ReadOnly Property IsOn As Boolean
        Get
            Return Current IsNot Nothing
        End Get
    End Property

    Public Shared ReadOnly Property IsPreview As Boolean
        Get
            Return IsOn AndAlso S.Preview
        End Get
    End Property

    Public Shared ReadOnly Property ShowHero As Boolean
        Get
            Return IsOn AndAlso Current.ShowHero
        End Get
    End Property

    ''' <summary>
    ''' True when the festival is about gifts / shopping (it has a live coupon, or "gifting" is not false).
    ''' False for a celebration-only festival (e.g. Independence Day): the look changes, no gift wording is added.
    ''' </summary>
    Public Shared ReadOnly Property Gifting As Boolean
        Get
            Return IsOn AndAlso (HasOffer OrElse Current.Gifting)
        End Get
    End Property

    Public Shared ReadOnly Property ShowGifts As Boolean
        Get
            Return Gifting AndAlso Current.ShowGifts
        End Get
    End Property

    Public Shared ReadOnly Property ShowDecor As Boolean
        Get
            Return IsOn AndAlso Current.ShowDecor
        End Get
    End Property

    ''' <summary>Today's one-time fireworks animation: "anar", "sparkler", "both" or "" (none).</summary>
    Public Shared ReadOnly Property Fireworks As String
        Get
            If Not IsOn Then Return ""
            Dim f As String = If(DayOr(D().Fireworks, Current.Fireworks), "").Trim().ToLowerInvariant()
            If f = "anar" OrElse f = "sparkler" OrElse f = "both" Then Return f
            Return ""
        End Get
    End Property

    Public Shared ReadOnly Property Key As String
        Get
            Return If(IsOn, Current.Key.Trim().ToLowerInvariant(), "")
        End Get
    End Property

    ''' <summary>Today's name: the day's name if there is one (Dhanteras), else the festival's (Diwali).</summary>
    Public Shared ReadOnly Property Name As String
        Get
            If Not IsOn Then Return ""
            If Today IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(Today.Name) Then Return Today.Name
            Return Current.Name
        End Get
    End Property

    ''' <summary>The festival's own name (Diwali), even on Dhanteras.</summary>
    Public Shared ReadOnly Property FestivalName As String
        Get
            Return If(IsOn, Current.Name, "")
        End Get
    End Property

    Public Shared ReadOnly Property Icon As String
        Get
            If Not IsOn Then Return ""
            If Today IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(Today.Icon) Then Return Today.Icon
            Return Current.Icon
        End Get
    End Property

    ''' <summary>"fest fest-diwali fest-day-dhanteras" for the &lt;body&gt; tag, or "".</summary>
    Public Shared ReadOnly Property BodyClass As String
        Get
            If Not IsOn Then Return ""
            Dim c As String = "fest fest-" & Key
            If Today IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(Today.Key) Then c &= " fest-day-" & Today.Key.Trim().ToLowerInvariant()
            Return c
        End Get
    End Property

    Public Shared ReadOnly Property CssUrl As String
        Get
            Return If(IsOn, "~/theme/khichdi/css/festivals/" & Key & ".css?v=" & Current.CssVersion, "")
        End Get
    End Property

    ' ---------------------------------------------------------------- the coupon

    ''' <summary>The festival's coupon if it can be used now (in preview: if it is Active, dates ignored).</summary>
    Public Shared ReadOnly Property Coupon As CouponCode
        Get
            If Not IsOn OrElse String.IsNullOrWhiteSpace(Current.Coupon) Then Return Nothing
            Dim cacheKey As String = "ib-fest-coupon-" & Current.Coupon.Trim().ToUpperInvariant()
            Dim box = TryCast(HttpRuntime.Cache(cacheKey), Tuple(Of CouponCode))
            If box Is Nothing Then
                Dim c As CouponCode = Nothing
                Try
                    c = CouponCode.Find(Current.Coupon)
                Catch
                End Try
                box = Tuple.Create(c)
                HttpRuntime.Cache.Insert(cacheKey, box, Nothing, DateTime.UtcNow.AddMinutes(5), Cache.NoSlidingExpiration)
            End If
            Dim cc = box.Item1
            If cc Is Nothing Then Return Nothing
            If cc.IsLive OrElse (IsPreview AndAlso cc.Status = 0) Then Return cc
            Return Nothing
        End Get
    End Property

    Public Shared ReadOnly Property HasOffer As Boolean
        Get
            Return Coupon IsNot Nothing
        End Get
    End Property

    Public Shared ReadOnly Property Code As String
        Get
            Return If(HasOffer, Coupon.Code, "")
        End Get
    End Property

    ''' <summary>"20% off"</summary>
    Public Shared ReadOnly Property OffText As String
        Get
            Return If(HasOffer, Coupon.Label(), "")
        End Get
    End Property

    ''' <summary>"20%" / "₹200"</summary>
    Public Shared ReadOnly Property BigText As String
        Get
            Return OffText.Replace(" off", "")
        End Get
    End Property

    ''' <summary>"Till 13 Nov" – from the coupon's end date, else the festival's end date.</summary>
    Public Shared ReadOnly Property TillText As String
        Get
            If Not IsOn Then Return ""
            Dim d As Date? = If(HasOffer AndAlso Coupon.ValidTo.HasValue, Coupon.ValidTo, Current.End)
            Return If(d.HasValue, "Till " & d.Value.ToString("d MMM", Inr), "")
        End Get
    End Property

    ''' <summary>Price of ONE piece with the festival coupon, or Nothing.</summary>
    Public Shared Function PriceAfter(price As Decimal) As Decimal?
        If price <= 0 OrElse Not HasOffer Then Return Nothing
        Dim c = Coupon
        If c.FirstOrderOnly OrElse c.ReturningOnly OrElse Not c.FitsCart(1, price) Then Return Nothing
        Dim after As Decimal = price - c.DiscountOn(price)
        Return If(after < price, after, CType(Nothing, Decimal?))
    End Function

    ' ---------------------------------------------------------------- texts

    ''' <summary>Replaces {name} {festival} {icon} {off} {code} {till} in a festival text.</summary>
    Public Shared Function Fill(text As String) As String
        If String.IsNullOrEmpty(text) OrElse Not IsOn Then Return ""
        Return text.Replace("{name}", Name).Replace("{festival}", FestivalName).Replace("{icon}", Icon) _
                   .Replace("{off}", OffText).Replace("{code}", Code).Replace("{till}", TillText)
    End Function

    ''' <summary>Today's text if the day sets it, else the festival's.</summary>
    Private Shared Function DayOr(dayText As String, festivalText As String) As String
        Return If(Today IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(dayText), dayText, festivalText)
    End Function

    Private Shared Function D() As FestivalDay
        Return If(Today, New FestivalDay())
    End Function

    Public Shared ReadOnly Property BarText As String
        Get
            If Not IsOn Then Return ""
            Return Fill(If(HasOffer, DayOr(D().Bar, Current.Bar), DayOr(D().BarNoOffer, Current.BarNoOffer)))
        End Get
    End Property

    Public Shared ReadOnly Property BarShortText As String
        Get
            If Not IsOn Then Return ""
            Return Fill(If(HasOffer, DayOr(D().BarShort, Current.BarShort), DayOr(D().BarNoOffer, Current.BarNoOffer)))
        End Get
    End Property

    Public Shared ReadOnly Property HeroTitle As String
        Get
            If Not IsOn Then Return ""
            Dim t As String = DayOr(D().HeroTitle, Current.HeroTitle)
            If String.IsNullOrWhiteSpace(t) Then t = If(Gifting, "This {name}, gift a little <em>desi magic.</em>", "Happy <em>{name}!</em>")
            Return Fill(t)
        End Get
    End Property

    Public Shared ReadOnly Property HeroText As String
        Get
            If Not IsOn Then Return ""
            Dim t As String = DayOr(D().HeroText, Current.HeroText)
            If String.IsNullOrWhiteSpace(t) Then t = If(Gifting,
                "Bollywood legends and national icons, each one hand-painted by master artists. Free shipping across India.",
                "Celebrating {name} with you. Every India Bobbles piece is hand-painted by master artists in India.")
            Return Fill(t)
        End Get
    End Property

    Public Shared ReadOnly Property HeroButton As String
        Get
            If Not IsOn Then Return ""
            Dim t As String = DayOr(D().HeroButton, Current.HeroButton)
            If String.IsNullOrWhiteSpace(t) Then t = If(Gifting, "Shop {festival} Gifts", "Shop Bobbleheads")
            Return Fill(t)
        End Get
    End Property

    Public Shared ReadOnly Property GiftTitle As String
        Get
            Return If(IsOn, Fill(DayOr(D().GiftTitle, Current.GiftTitle)), "")
        End Get
    End Property

    Public Shared ReadOnly Property GiftText As String
        Get
            Return If(IsOn, Fill(DayOr(D().GiftText, Current.GiftText)), "")
        End Get
    End Property

    Public Shared ReadOnly Property GiftChips As List(Of String)
        Get
            If Not IsOn OrElse Current.GiftChips Is Nothing Then Return New List(Of String)()
            Return Current.GiftChips.Select(Function(c) Fill(c)).ToList()
        End Get
    End Property

    Public Shared ReadOnly Property GiftBox As String
        Get
            Return If(IsOn, Fill(If(HasOffer, Current.GiftBox, Current.GiftBoxNoOffer)), "")
        End Get
    End Property

    Public Shared ReadOnly Property PriceLabel As String
        Get
            Return If(IsOn, Fill(DayOr(D().PriceLabel, Current.PriceLabel)), "")
        End Get
    End Property

    ''' <summary>Small tag on the product photo, e.g. "🪔 Diwali gift pick" / "🇮🇳 Happy Independence Day".</summary>
    Public Shared ReadOnly Property PhotoTag As String
        Get
            If Not IsOn Then Return ""
            Dim t As String = DayOr(D().PhotoTag, Current.PhotoTag)
            If String.IsNullOrWhiteSpace(t) Then t = If(Gifting, "{icon} {name} gift pick", "{icon} Happy {name}")
            Return Fill(t)
        End Get
    End Property

    ''' <summary>Festive line under the price when there is no festival price box.</summary>
    Public Shared ReadOnly Property ProductNote As String
        Get
            If Not IsOn Then Return ""
            Dim t As String = DayOr(D().ProductNote, Current.ProductNote)
            If String.IsNullOrWhiteSpace(t) Then t = If(Gifting, "Ships gift-ready for {name}, free across India.", "Celebrating {name} with you. Hand-painted in India.")
            Return Fill(t)
        End Get
    End Property

    Public Shared ReadOnly Property GiftLabel As String
        Get
            Return If(IsOn, Fill(DayOr(D().GiftLabel, Current.GiftLabel)), "")
        End Get
    End Property

    Public Shared ReadOnly Property PromoTitle As String
        Get
            Return If(IsOn, Fill(If(HasOffer, Current.PromoTitle, Current.PromoTitleNoOffer)), "")
        End Get
    End Property

    Public Shared ReadOnly Property PromoText As String
        Get
            Return If(IsOn, Fill(If(HasOffer, Current.PromoText, Current.PromoTextNoOffer)), "")
        End Get
    End Property

    Public Shared ReadOnly Property SideTitle As String
        Get
            Return If(IsOn, Fill(If(HasOffer, Current.SideTitle, Current.SideTitleNoOffer)), "")
        End Get
    End Property

    Public Shared ReadOnly Property SideText As String
        Get
            Return If(IsOn, Fill(If(HasOffer, Current.SideText, Current.SideTextNoOffer)), "")
        End Get
    End Property

    ''' <summary>True when this coupon code is the running festival's coupon.</summary>
    Public Shared Function IsFestivalCode(couponCode As String) As Boolean
        Return HasOffer AndAlso String.Equals(If(couponCode, "").Trim(), Code, StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>Forget cached config and coupons (call after admin edits, if you like).</summary>
    Public Shared Sub ClearCache()
        HttpRuntime.Cache.Remove(ConfigCacheKey)
        Dim keys As New List(Of String)
        Dim en = HttpRuntime.Cache.GetEnumerator()
        While en.MoveNext()
            Dim k = CStr(en.Key)
            If k.StartsWith("ib-fest-coupon-") Then keys.Add(k)
        End While
        keys.ForEach(Sub(k) HttpRuntime.Cache.Remove(k))
    End Sub

    Private Sub New()
    End Sub
End Class
