// How much of the top of the page the phone's clock or camera covers, in the game's own pixels. The page template has the #safe box.
mergeInto(LibraryManager.library, {
  FlexSafeTop: function () {
    try {
      var c = document.getElementById('unity-canvas'), s = document.getElementById('safe');
      return s && c ? parseFloat(getComputedStyle(s).paddingTop) * c.height / Math.max(1, c.clientHeight) || 0 : 0;
    } catch (e) { return 0; }
  }
});
