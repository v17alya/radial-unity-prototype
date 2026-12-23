// Page logic for the Radial web build: layout, loader, rotate screen, QR and full screen.
(function () {
  "use strict";

  var PHONE_W = 390, PHONE_H = 844;     // the design frame's phone, CSS px
  var DESK_MARGIN = 40;                 // canvas gap above and below on desktop
  var DEFAULT_DPR_CAP = 2;
  var DOWNLOAD_SHARE = 60;              // the bar's share of the download, %
  // The rest of the bar is the start, which reports nothing: [ms, %] of a made-up progress that slows down
  // and never stands still.
  var START_STEPS = [[0, 60], [1000, 74], [2500, 84], [5000, 91], [9000, 96], [15000, 99]];
  var FINISH_TIME = 200;                // the bar's run to 100% once the game is ready, ms
  var READY_TIMEOUT = 20000;            // the loader leaves by itself if the game never says it is ready, ms

  var build = window.RADIAL_BUILD;
  var body = document.body;
  var stage = document.getElementById("stage");
  var screenEl = document.getElementById("screen");
  var canvas = document.getElementById("unity-canvas");
  var loader = document.getElementById("loader");
  var loaderFill = document.getElementById("loader-fill");
  var loaderText = document.getElementById("loader-text");
  var info = document.getElementById("info");
  var rotate = document.getElementById("rotate");
  var unity = null;
  var paused = false;
  var starting = null;                  // the start's running animations
  var failed = false;                   // an error is on the loader and stays there
  var gameReady = false;                // the game has drawn its first frames

  var params = new URLSearchParams(location.search);
  var ua = navigator.userAgent;
  var isPhone = /iPhone|iPod|Android|Mobile/i.test(ua) ||
    (navigator.maxTouchPoints > 1 && /Macintosh/.test(ua)) || // iPadOS reports a Mac
    params.get("phone") === "1";
  body.classList.add(isPhone ? "phone" : "desktop");

  // Render resolution: the device's pixel ratio, capped (2 by default, ?dpr=<n> to measure other caps).
  var cap = parseFloat(params.get("dpr"));
  if (!(cap > 0)) cap = DEFAULT_DPR_CAP;
  build.config.devicePixelRatio = Math.min(window.devicePixelRatio || 1, cap);

  function layout() {
    var vw = window.innerWidth, vh = window.innerHeight;
    if (isPhone) {
      stage.style.width = stage.style.height = "";
      loader.style.setProperty("--s", Math.min(1, vw / PHONE_W));
      rotate.style.setProperty("--s", Math.min(1, vh / 300));
      var landscape = vw > vh;
      if (landscape !== body.classList.contains("landscape")) {
        body.classList.toggle("landscape", landscape);
        setPaused(landscape);
      }
      return;
    }
    if (document.fullscreenElement === stage) {
      loader.style.setProperty("--s", screenEl.clientHeight / PHONE_H);
      return;
    }
    var h = Math.max(200, vh - 2 * DESK_MARGIN);
    var w = Math.round(h * PHONE_W / PHONE_H);
    stage.style.height = h + "px";
    stage.style.width = w + "px";
    stage.style.left = (vw - w) / 2 + "px";
    stage.style.setProperty("--radius", (22 * h / PHONE_H).toFixed(2) + "px");
    loader.style.setProperty("--s", h / PHONE_H);
    // The left column needs about 400 px beside the canvas; a narrow window shows the canvas alone.
    info.classList.toggle("hidden", (vw - w) / 2 < 400);
  }

  // The engine keeps its AudioContext private: remember every one it makes, so the pause can suspend them.
  var audioContexts = [];
  ["AudioContext", "webkitAudioContext"].forEach(function (name) {
    var Base = window[name];
    if (typeof Base !== "function") return;
    var Wrapped = function (options) {
      var ctx = options === undefined ? new Base() : new Base(options);
      audioContexts.push(ctx);
      return ctx;
    };
    Wrapped.prototype = Base.prototype;
    window[name] = Wrapped;
  });

  // Pauses the game's main loop and audio while the phone is in landscape.
  function setPaused(value) {
    paused = value;
    audioContexts.forEach(function (ctx) {
      try { (value ? ctx.suspend() : ctx.resume()).catch(function () {}); } catch (e) { /* closed context */ }
    });
    // Until the first frames are drawn the main loop runs on, or the game would never get ready.
    if (!unity || !unity.Module || !gameReady) return;
    var m = unity.Module;
    try {
      if (value && typeof m.pauseMainLoop === "function") m.pauseMainLoop();
      if (!value && typeof m.resumeMainLoop === "function") m.resumeMainLoop();
    } catch (e) {
      console.warn("Pause failed", e);
    }
  }

  function drawQr() {
    var el = document.getElementById("qr");
    if (!el || typeof qrcode !== "function") return;
    var url = location.origin + location.pathname;
    var qr = qrcode(0, "M");
    qr.addData(url);
    qr.make();
    var n = qr.getModuleCount(), d = "";
    for (var r = 0; r < n; r++)
      for (var c = 0; c < n; c++)
        if (qr.isDark(r, c)) d += "M" + c + " " + r + "h1v1h-1z";
    el.innerHTML = '<svg viewBox="0 0 ' + n + " " + n + '" shape-rendering="crispEdges" role="img" aria-label="QR code: ' + url +
      '"><path fill="#1f3f42" d="' + d + '"/></svg>';
    el.title = url;
    el.dataset.url = url;
  }

  // A window onto a strip with one line per number; shows the first. One number sits in the same strip as many,
  // so the text doesn't shift between the two. Returns the strip.
  function showPercents(from, to) {
    var lines = [];
    for (var n = from; n <= to; n++) lines.push("LOADING " + n + "%");
    loaderText.innerHTML = '<div class="l-window"><div class="l-strip">' + lines.join("<br>") + "</div></div>";
    return loaderText.querySelector(".l-strip");
  }

  function setProgress(p) {
    if (starting || failed) return;
    // The engine reports 0.9 when everything is downloaded.
    var pct = Math.round(Math.max(0, Math.min(1, p / 0.9)) * DOWNLOAD_SHARE);
    loaderFill.style.transform = "translateX(" + (pct - 100) + "%)";
    showPercents(pct, pct);
    if (p >= 0.9) animateStart();
  }

  // The engine keeps the main thread busy while it starts, so neither a timer nor a text change would show. The
  // bar and a strip of ready-made numbers move by transform animations, which the browser runs off that thread.
  function animateStart() {
    var from = START_STEPS[0][1], last = START_STEPS[START_STEPS.length - 1];
    var stripEl = showPercents(from, last[1]), count = last[1] - from + 1;
    var bar = [], strip = [];
    START_STEPS.forEach(function (step, i) {
      var next = START_STEPS[i + 1], offset = step[0] / last[0];
      bar.push({ offset: offset, transform: "translateX(" + (step[1] - 100) + "%)" });
      strip.push({
        offset: offset,
        transform: "translateY(" + (-100 * (step[1] - from) / count) + "%)",
        easing: next ? "steps(" + (next[1] - step[1]) + ")" : "linear"
      });
    });
    var options = { duration: last[0], fill: "forwards" };
    starting = [loaderFill.animate(bar, options), stripEl.animate(strip, options)];
  }

  // Runs the bar to its end from wherever the start has brought it.
  function finishProgress() {
    if (!starting) return;
    var at = getComputedStyle(loaderFill).transform;
    starting.forEach(function (animation) { animation.cancel(); });
    loaderFill.style.transform = "none";
    loaderFill.animate([{ transform: at }, { transform: "none" }], { duration: FINISH_TIME, easing: "ease-out" });
    showPercents(100, 100);
  }

  function showError(message) {
    failed = true;
    if (starting) starting.forEach(function (animation) { animation.pause(); });
    loaderText.textContent = "FAILED TO LOAD. " + String(message).toUpperCase();
    loaderText.classList.add("error");
    loader.hidden = false;
    loader.removeAttribute("aria-hidden");
    loader.classList.remove("done");
  }

  // Fades the loader out, then takes it out of the layout and the accessibility tree,
  // so a screen reader doesn't read "LOADING 100%" over the game.
  function hideLoader() {
    if (failed) return;
    var removed = false;
    function remove() {
      if (removed || !loader.classList.contains("done")) return;
      removed = true;
      loader.hidden = true;
      loader.setAttribute("aria-hidden", "true");
    }
    loader.addEventListener("transitionend", remove, { once: true });
    setTimeout(remove, 400); // no transitionend in a hidden tab or with the transition off
    loader.classList.add("done");
  }

  // The engine is up well before the game's first frame: the scene and the level are still being built, and the
  // canvas is blank until then. The loader covers it until the game has drawn.
  function onGameReady() {
    if (gameReady || failed) return;
    gameReady = true;
    finishProgress();
    setTimeout(hideLoader, FINISH_TIME);
    if (paused) setPaused(true);
  }

  function openFullscreen() {
    if (document.fullscreenElement) return document.exitFullscreen();
    if (stage.requestFullscreen) stage.requestFullscreen().catch(function () {});
  }

  function start() {
    var script = document.createElement("script");
    script.src = build.loaderUrl;
    script.onerror = function () { showError("network error"); };
    script.onload = function () {
      build.config.showBanner = function (msg, type) {
        if (type === "error") showError(msg); else console.warn(msg);
      };
      createUnityInstance(canvas, build.config, setProgress).then(function (instance) {
        unity = instance;
        window.unityInstance = instance;
        setProgress(1);
        if (gameReady && paused) setPaused(true);
        setTimeout(onGameReady, READY_TIMEOUT);
        if (build.diagnostics && window.unityDiagnostics) {
          var b = document.createElement("button");
          b.id = "diag-button";
          b.type = "button";
          b.textContent = "DIAG";
          b.onclick = function () { unityDiagnostics.openDiagnosticsDiv(instance.GetMetricsInfo); };
          body.appendChild(b);
        }
      }).catch(showError);
    };
    body.appendChild(script);
  }

  window.addEventListener("radial-game-ready", onGameReady);
  window.addEventListener("resize", layout);
  window.addEventListener("orientationchange", function () { setTimeout(layout, 100); });
  document.addEventListener("fullscreenchange", layout);
  document.getElementById("fullscreen").addEventListener("click", openFullscreen);
  // No page scroll, pinch or double-tap zoom on the game.
  document.addEventListener("touchmove", function (e) { e.preventDefault(); }, { passive: false });
  document.addEventListener("gesturestart", function (e) { e.preventDefault(); });

  layout();
  if (!isPhone) drawQr();
  start();
})();
