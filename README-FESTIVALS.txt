INDIA BOBBLES – FESTIVAL THEMES
================================

What it does
  While a festival is running, the site gets an offer bar, a decoration strip under the
  header, a festival homepage hero and gifting band, festival prices on product cards and
  small touches on blog, cart and checkout pages. Nothing about how the shop works changes.
  When the festival's end date passes, every page is back to the normal design by itself.

FILES (copy into the project)
  Helpers/Festival.vb                        the engine – no need to touch it again
  App_Data/festivals.json                    the list of festivals (dates, coupon, texts)
  Content/festival.css                       -> /theme/khichdi/css/festival.css
  Content/festivals/diwali.css               -> /theme/khichdi/css/festivals/diwali.css
  Content/festivals/holi.css                 -> /theme/khichdi/css/festivals/holi.css  (example with a coupon)
  Content/festivals/independence-day.css     -> /theme/khichdi/css/festivals/independence-day.css  (celebration only)
  Views/Shared/Festival/_Bar, _Decor, _Hero, _Gifts, _Price, _Pdp .vbhtml

  Views changed once (lines marked FESTIVAL, they stay in place for all future festivals):
  Views/Shared/_Layout.vbhtml, Views/Home/Index.vbhtml, Views/Home/Tag.vbhtml,
  Views/Product/Detail.vbhtml, Views/Article/Index.vbhtml, Views/Article/Detail.vbhtml,
  Views/Cart/Index.vbhtml, Views/Cart/Checkout.vbhtml, Views/Cart/Address.vbhtml

  If you installed the earlier Diwali-only kit, delete: Helpers/Diwali.vb,
  Views/Shared/_Diwali*.vbhtml and /theme/khichdi/css/diwali.css, then use these views instead.

  Make sure App_Data/festivals.json is deployed: in Visual Studio set its
  "Build Action" = Content (Properties window).

HOW A FESTIVAL SWITCHES ON AND OFF
  festivals.json -> the first entry with "active": true whose start/end dates include today.
  "end" is the last day it shows (inclusive). No running festival = normal site.
  If the festival has a "coupon", the offer parts (code, ₹ prices, ticket) only show while that
  coupon is Active and inside its dates in Admin › Coupon Codes. Without a live coupon the
  festival still shows its look and a greeting ("Happy Holi from India Bobbles!").
  Discount amounts (20% off, ₹800) are always read from the coupon.

ADD A NEW FESTIVAL (e.g. Christmas)
  1. Admin › Coupon Codes: create the coupon (e.g. XMAS2026), tick "Offer it on the cart page",
     set Starts / Ends.
  2. Copy Content/festivals/holi.css to christmas.css, change the colours at the top and
     redraw the decoration (.fx-decor strip, .fx-l1 / .fx-l2 hero layers, .fx-d row of 6 items).
     Upload it to /theme/khichdi/css/festivals/christmas.css
  3. Add an entry to festivals.json:
        {
          "key": "christmas",            <- must match the CSS file name
          "name": "Christmas",
          "active": true,
          "start": "2026-12-15",
          "end": "2026-12-31",
          "coupon": "XMAS2026",
          "icon": "🎄",
          "heroTitle": "Merry Christmas, <em>Bobble style.</em>",
          "heroText": "…",
          "heroButton": "Shop Christmas Gifts",
          "giftTitle": "…",
          "giftText": "…"
        }
     Any text left out uses a sensible default. Texts can use {name} {icon} {off} {code} {till}.
     Optional switches: "showHero", "showGifts", "showDecor" (true/false).
     Other texts you can override: bar, barShort, barNoOffer, giftChips, giftBox, priceLabel,
     giftLabel, promoTitle, promoText, sideTitle, sideText (and the …NoOffer versions).
  No code or view changes, no rebuild – the site reads festivals.json as soon as it changes.

CELEBRATE WITHOUT A COUPON OR SALE (e.g. Independence Day, Republic Day, Eid, Christmas greeting)
  Leave out "coupon" and add  "gifting": false  (and usually "showGifts": false).
  You get the festival colours, decoration strip, greeting bar and festival hero only.
  No prices, codes or "gift" wording are added anywhere; blog, cart and checkout text stay normal.
  See the "independence-day" entry in festivals.json as a ready example.
  ("gifting": true without a coupon = festive look + gift wording, but no prices or codes.)

PREVIEW BEFORE IT GOES LIVE
  web.config <appSettings>:  <add key="FestivalPreviewKey" value="pick-a-secret" />
  Open  https://www.indiabobbles.com/?festival=christmas&key=pick-a-secret
  A red PREVIEW tag shows in the bar; it stays on for your browser session only.
  Stop with  ?festival=off&key=pick-a-secret

EMERGENCY OFF SWITCH
  festivals.json: "enabled": false     or     web.config: <add key="FestivalThemes" value="off" />

TIP
  After editing a festival's CSS, raise its "cssVersion" in festivals.json so browsers fetch
  the new file (your server caches CSS strongly).
