// Talks to the page around the game (WebGLTemplates/FlexNyxPilot/index.html).
mergeInto(LibraryManager.library, {
  // 1 when the logo film is over (or the page has none).
  FlexFilmDone: function () { return !window.flexOpening || window.flexOpening.done ? 1 : 0; },
  // The title screen is drawn: the page may take its black curtain away.
  FlexTitleReady: function () { if (window.flexOpening) window.flexOpening.ready(); },
  // Writes the save files to the phone now instead of a little later.
  FlexKeepFiles: function () { try { FS.syncfs(false, function () {}); } catch (e) {} }
});
