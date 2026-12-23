mergeInto(LibraryManager.library, {
  // pattern: a pointer to `length` ints, milliseconds of vibration and pause in turn.
  // Browsers without navigator.vibrate (Safari on iPhone) ignore the call.
  // Chrome refuses a vibration before the page's first user activation, and a touch activates the page only
  // when the finger lifts. A pattern asked for before that waits for the first release and plays then; a
  // newer one replaces it.
  RadialVibrate: function (pattern, length) {
    try {
      if (typeof navigator === "undefined" || typeof navigator.vibrate !== "function") {
        return;
      }

      var milliseconds = [];
      var start = pattern >>> 2;
      for (var i = 0; i < length; i++) {
        milliseconds.push(HEAP32[start + i]);
      }

      var activation = navigator.userActivation;
      if (!activation || activation.hasBeenActive) {
        navigator.vibrate(milliseconds);
        return;
      }

      var pending = Module.radialPendingVibration;
      Module.radialPendingVibration = milliseconds;
      if (pending) {
        return;
      }

      var events = ["pointerup", "touchend", "click", "keydown"];
      var playPending = function () {
        for (var e = 0; e < events.length; e++) {
          window.removeEventListener(events[e], playPending, true);
        }
        var waiting = Module.radialPendingVibration;
        Module.radialPendingVibration = null;
        try {
          if (waiting) {
            navigator.vibrate(waiting);
          }
        } catch (err) {
          // A refused vibration is not worth a crash.
        }
      };
      for (var k = 0; k < events.length; k++) {
        window.addEventListener(events[k], playPending, true);
      }
    } catch (e) {
      // A refused vibration is not worth a crash.
    }
  },
});
