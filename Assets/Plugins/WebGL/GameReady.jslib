mergeInto(LibraryManager.library, {
  // Tells the page the game is on screen: the page's loader waits for this event (TemplateData/loader.js).
  RadialGameReady: function () {
    window.dispatchEvent(new Event("radial-game-ready"));
  },
});
