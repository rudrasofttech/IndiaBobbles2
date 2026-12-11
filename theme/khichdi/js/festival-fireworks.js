/* =====================================================================
   FESTIVAL FIREWORKS – a one-time anar (flower pot) / sparkler animation
   Put in /theme/khichdi/js/festival-fireworks.js
   Loaded by Views/Shared/Festival/_Fireworks.vbhtml only when the running festival
   (or today's festival day) has "fireworks" set in festivals.json.

   - Starts once the page has loaded AND the visitor has had the tab open for 1.5 seconds.
   - Plays about 4 seconds, then the canvas is removed. Nothing stays on the page.
   - Once per browser session per page type (home / product / collections-blog).
   - Never on cart or checkout. Skipped for "reduce motion" users.
   - Clicks pass straight through; it never blocks the page.
   ===================================================================== */
(function () {
    'use strict';

    var script = document.currentScript;
    var MODE = (script && script.getAttribute('data-mode')) || 'both';      // anar | sparkler | both
    var KEY = (script && script.getAttribute('data-key')) || 'fest';       // festival + day
    var ALWAYS = script && script.getAttribute('data-always') === '1';      // preview: play every time
    var DELAY = 1500;       // ms the visitor must spend on the page first
    var BURN = 3600;        // ms the crackers burn

    if (!window.requestAnimationFrame || !document.createElement('canvas').getContext) return;
    if (window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;

    var page = document.querySelector('.ib-home') ? 'home'
             : document.querySelector('.ib-pdp') ? 'pdp'
             : document.querySelector('.ib-list, .ib-blog, .ib-post, .ib-coll') ? 'list'
             : null;
    if (!page) return;   // cart, checkout, account… stay calm

    var FLAG = 'fxfire:' + KEY.replace(/\s+/g, '.') + ':' + page;
    if (!ALWAYS) {
        try { if (sessionStorage.getItem(FLAG)) return; } catch (e) { /* storage blocked: just play */ }
    }

    /* ---------- wait: page loaded + 1.5 s of the tab being visible ---------- */
    var timer = null, started = false;
    function arm() {
        clearTimeout(timer);
        if (!document.hidden) timer = setTimeout(start, DELAY);
    }
    document.addEventListener('visibilitychange', arm);
    if (document.readyState === 'complete') arm();
    else window.addEventListener('load', arm);

    /* ---------- helpers ---------- */
    function rnd(a, b) { return a + Math.random() * (b - a); }
    function pick(a) { return a[(Math.random() * a.length) | 0]; }
    function visible(el) {
        if (!el) return false;
        var r = el.getBoundingClientRect();
        return r.width > 20 && r.bottom > 40 && r.top < window.innerHeight - 40;
    }
    // point on an element (fx, fy = 0..1) plus offset; follows the element while scrolling
    function onEl(el, fx, fy, dx, dy) {
        return function () {
            var r = el.getBoundingClientRect();
            return { x: r.left + r.width * fx + dx, y: r.top + r.height * fy + dy };
        };
    }
    // bottom corner of an element, but never below the bottom of the screen (tall heroes on phones)
    function onElBottom(el, fx, dx) {
        return function () {
            var r = el.getBoundingClientRect();
            return { x: r.left + r.width * fx + dx, y: Math.min(r.bottom, window.innerHeight) - 4 };
        };
    }
    function onScreen(fx, dy) {
        return function () { return { x: window.innerWidth * fx, y: window.innerHeight + dy }; };
    }

    /* colours come from the festival CSS:  --fx-fire: #fff8d6, #ffd54f, #ff9800; */
    var colours = (getComputedStyle(document.body).getPropertyValue('--fx-fire') || '')
        .split(',').map(function (c) { return c.trim(); }).filter(Boolean);
    if (!colours.length) colours = ['#fffbe6', '#ffe082', '#ffc107', '#ff9800', '#ff6d00'];

    /* ---------- where the crackers go ---------- */
    function plan() {
        var small = window.innerWidth < 576;
        var sc = small ? 0.7 : 1;
        var list = [];
        var anar = MODE !== 'sparkler', sparkler = MODE !== 'anar';
        var el;

        if (page === 'home') {
            el = document.querySelector('.fx-hero') || document.querySelector('.ib-home .hero');
            if (visible(el)) {
                var inset = small ? 26 : 70;
                var t = anar ? 'anar' : 'sparkler';
                list.push({ type: t, sc: sc, at: onElBottom(el, 0, inset) });
                list.push({ type: t, sc: sc, at: onElBottom(el, 1, -inset) });
                if (anar && sparkler && !small) list.push({ type: 'sparkler', sc: sc, at: onElBottom(el, .5, 0), delay: 500 });
            }
        } else if (page === 'pdp') {
            el = document.querySelector('.fx-photo') || document.getElementById('ibMainWrap');
            if (visible(el)) {
                if (sparkler) list.push({ type: 'sparkler', sc: 1, at: onEl(el, 1, 1, small ? -30 : -46, small ? -18 : -26) });
                else list.push({ type: 'anar', sc: sc * .8, at: onEl(el, 1, 1, -36, -8) });
            }
        } else {
            el = document.querySelector('.ib-list .ib-hero, .ib-blog .hero');
            var t2 = anar ? 'anar' : 'sparkler';
            if (visible(el)) {
                list.push({ type: t2, sc: sc * .65, at: onEl(el, 0, 1, small ? 20 : 34, -4) });
                list.push({ type: t2, sc: sc * .65, at: onEl(el, 1, 1, small ? -20 : -34, -4) });
            }
        }

        if (!list.length) {   // nothing suitable on screen: two small ones at the bottom corners
            var t3 = anar ? 'anar' : 'sparkler';
            list.push({ type: t3, sc: sc * .6, at: onScreen(small ? .1 : .06, -6) });
            list.push({ type: t3, sc: sc * .6, at: onScreen(small ? .9 : .94, -6) });
        }
        return list;
    }

    /* ---------- the animation ---------- */
    function start() {
        if (started) return;
        started = true;
        document.removeEventListener('visibilitychange', arm);
        try { sessionStorage.setItem(FLAG, '1'); } catch (e) { }

        var emitters = plan();
        var cv = document.createElement('canvas');
        cv.setAttribute('aria-hidden', 'true');
        cv.style.cssText = 'position:fixed;inset:0;width:100%;height:100%;pointer-events:none;z-index:1036;transition:opacity .5s';
        document.body.appendChild(cv);
        var ctx = cv.getContext('2d');
        var dpr = Math.min(window.devicePixelRatio || 1, 2);
        function size() {
            cv.width = window.innerWidth * dpr;
            cv.height = window.innerHeight * dpr;
            ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
        }
        size();
        window.addEventListener('resize', size);

        var parts = [];
        var MAX = window.innerWidth < 576 ? 700 : 1200;
        var SHARE = Math.floor(MAX * .85 / emitters.length);   // each cracker gets its own share of sparks
        emitters.forEach(function (e) { e.n = 0; });
        var t0 = performance.now(), last = t0, done = false;

        function strength(e, t) {          // 0..1 : light up, burn, die down
            t -= (e.delay || 0);
            if (t < 0 || t > BURN) return 0;
            if (t < 350) return t / 350;
            if (t > BURN - 900) return (BURN - t) / 900;
            return 0.85 + Math.random() * 0.15;   // flicker
        }

        function emitAnar(e, p, k, dt) {
            var n = Math.round(16 * k * dt);
            var mouth = { x: p.x, y: p.y - 27 * e.sc };
            for (var i = 0; i < n && e.n < SHARE; i++, e.n++) {
                var a = -Math.PI / 2 + rnd(-.32, .32);
                var v = rnd(5.5, 11) * e.sc * (0.75 + .25 * k);
                parts.push({ x: mouth.x + rnd(-2, 2), y: mouth.y, vx: Math.cos(a) * v, vy: Math.sin(a) * v,
                    g: .17 * e.sc, o: e, life: rnd(38, 64), age: 0, c: pick(colours), w: 2.2 * e.sc, pop: Math.random() < .2 });
            }
        }

        function tipOf(e, p, t) {          // sparkler burns down from the top of the stick
            var len = 95 * e.sc, ang = -Math.PI / 2 - .55;            // leaning left
            var burnt = Math.min(1, Math.max(0, (t - (e.delay || 0)) / BURN)) * .7;
            var along = len * (1 - burnt);
            return { x: p.x + Math.cos(ang) * along + Math.cos(t / 90) * 2, y: p.y + Math.sin(ang) * along + Math.sin(t / 70) * 2,
                     ang: ang, len: len };
        }

        function emitSparkler(e, p, k, dt, t) {
            var tip = tipOf(e, p, t);
            var n = Math.round(26 * k * dt);
            for (var i = 0; i < n && e.n < SHARE; i++, e.n++) {
                var a = rnd(0, Math.PI * 2), v = rnd(2, 6) * e.sc;
                parts.push({ x: tip.x, y: tip.y, vx: Math.cos(a) * v, vy: Math.sin(a) * v, g: .05 * e.sc, o: e,
                    life: rnd(10, 26), age: 0, c: Math.random() < .25 ? '#ffffff' : pick(colours.slice(1)),
                    w: 1.6 * e.sc, branch: Math.random() < .3 });
            }
        }

        function drawPot(p, s) {
            ctx.save();
            ctx.translate(p.x, p.y);
            ctx.scale(s * 1.25, s * 1.25);
            var g = ctx.createLinearGradient(-10, 0, 10, 0);
            g.addColorStop(0, '#5a2410'); g.addColorStop(.5, '#b5562a'); g.addColorStop(1, '#5a2410');
            ctx.fillStyle = g;
            ctx.beginPath();                       // clay pot: wide base, narrow mouth
            ctx.moveTo(-11, 0); ctx.quadraticCurveTo(-13, -12, -4, -22);
            ctx.lineTo(4, -22); ctx.quadraticCurveTo(13, -12, 11, 0); ctx.closePath();
            ctx.fill();
            ctx.fillStyle = '#ffc107';             // gold band
            ctx.fillRect(-10, -9, 20, 3);
            ctx.restore();
        }

        function drawStick(e, p, t) {
            var tip = tipOf(e, p, t);
            var endX = p.x + Math.cos(tip.ang) * tip.len, endY = p.y + Math.sin(tip.ang) * tip.len;
            ctx.lineCap = 'round';
            ctx.strokeStyle = '#4a4a4a'; ctx.lineWidth = 1.6 * e.sc;          // bare wire (handle + burnt part)
            ctx.beginPath(); ctx.moveTo(p.x, p.y); ctx.lineTo(endX, endY); ctx.stroke();
            ctx.strokeStyle = '#9a9a9a'; ctx.lineWidth = 3.4 * e.sc;          // unburnt coating
            var cx = p.x + Math.cos(tip.ang) * tip.len * .35, cy = p.y + Math.sin(tip.ang) * tip.len * .35;
            ctx.beginPath(); ctx.moveTo(cx, cy); ctx.lineTo(tip.x, tip.y); ctx.stroke();
            return tip;
        }

        function glow(x, y, r, a) {
            var g = ctx.createRadialGradient(x, y, 0, x, y, r);
            g.addColorStop(0, 'rgba(255,250,220,' + a + ')');
            g.addColorStop(.35, 'rgba(255,193,7,' + (a * .45) + ')');
            g.addColorStop(1, 'rgba(255,152,0,0)');
            ctx.fillStyle = g;
            ctx.beginPath(); ctx.arc(x, y, r, 0, Math.PI * 2); ctx.fill();
        }

        function frame(now) {
            var dt = Math.min(2.5, (now - last) / 16.67);
            last = now;
            var t = now - t0;
            ctx.clearRect(0, 0, window.innerWidth, window.innerHeight);

            var anyLit = false;
            emitters.forEach(function (e) {
                var p = e.at(), k = strength(e, t);
                if (k > 0) anyLit = true;
                if (e.type === 'anar') {
                    if (k > 0) emitAnar(e, p, k, dt);
                } else if (k > 0) {
                    emitSparkler(e, p, k, dt, t);
                }
                e._p = p; e._k = k;
            });

            // sparks (normal blending so they also show on white product photos)
            ctx.globalCompositeOperation = 'source-over';
            for (var i = parts.length - 1; i >= 0; i--) {
                var s = parts[i];
                s.age += dt;
                if (s.age >= s.life) {
                    if (s.pop && parts.length < MAX) {          // anar glitter: tiny burst at the end
                        for (var j = 0; j < 4; j++) {
                            var a = rnd(0, Math.PI * 2);
                            parts.push({ x: s.x, y: s.y, vx: Math.cos(a) * 1.4, vy: Math.sin(a) * 1.4, g: .03, life: rnd(8, 14), age: 0, c: '#ffffff', w: 1 });
                        }
                    }
                    if (s.o) s.o.n--;
                    parts.splice(i, 1);
                    continue;
                }
                if (s.branch && s.age > s.life / 2 && parts.length < MAX) {   // sparkler crackle
                    s.branch = false;
                    var base = Math.atan2(s.vy, s.vx), sp = Math.hypot(s.vx, s.vy) * .8;
                    [-.7, .7].forEach(function (d) {
                        parts.push({ x: s.x, y: s.y, vx: Math.cos(base + d) * sp, vy: Math.sin(base + d) * sp, g: s.g, life: s.life * .4, age: 0, c: s.c, w: s.w * .8 });
                    });
                }
                var px = s.x, py = s.y;
                s.vy += s.g * dt;
                s.vx *= Math.pow(.99, dt);
                s.x += s.vx * dt;
                s.y += s.vy * dt;
                ctx.globalAlpha = Math.max(0, 1 - s.age / s.life);
                ctx.strokeStyle = s.c;
                ctx.lineWidth = s.w;
                ctx.lineCap = 'round';
                ctx.beginPath();
                ctx.moveTo(px - s.vx * 1.5, py - s.vy * 1.5);
                ctx.lineTo(s.x, s.y);
                ctx.stroke();
            }
            ctx.globalAlpha = 1;

            // glows, then pots / sticks on top
            emitters.forEach(function (e) {
                if (e.type === 'anar' && e._k > 0) glow(e._p.x, e._p.y - 27 * e.sc, 34 * e.sc, .55 * e._k);
            });
            ctx.globalCompositeOperation = 'source-over';
            emitters.forEach(function (e) {
                if (t < (e.delay || 0)) return;
                if (e.type === 'anar') drawPot(e._p, e.sc);
                else {
                    var tip = drawStick(e, e._p, t);
                    if (e._k > 0) { ctx.globalCompositeOperation = 'lighter'; glow(tip.x, tip.y, 16 * e.sc, .9 * e._k); ctx.globalCompositeOperation = 'source-over'; }
                }
            });

            if (!anyLit && !parts.length && t > 600) {
                if (!done) {
                    done = true;
                    cv.style.opacity = '0';                       // pots/sticks fade, then vanish
                    setTimeout(function () {
                        window.removeEventListener('resize', size);
                        if (cv.parentNode) cv.parentNode.removeChild(cv);
                    }, 600);
                }
                return;
            }
            requestAnimationFrame(frame);
        }
        requestAnimationFrame(frame);
    }
})();
