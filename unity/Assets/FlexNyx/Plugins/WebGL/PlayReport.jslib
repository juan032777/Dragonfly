// The play report as a page over the game: the text can be copied with a real button (phones only allow that) or selected by hand.
mergeInto(LibraryManager.library, {
  FlexReport: function (ptr) {
    var text = UTF8ToString(ptr), old = document.getElementById('flex-report'); if (old) old.remove();
    var box = document.createElement('div'); box.id = 'flex-report';
    box.style.cssText = 'position:fixed;inset:0;z-index:99;background:rgba(6,14,22,.97);color:#fff;font:16px system-ui,sans-serif;display:flex;flex-direction:column;gap:10px;padding:calc(env(safe-area-inset-top,0px) + 14px) 16px calc(env(safe-area-inset-bottom,0px) + 16px);box-sizing:border-box';
    var head = document.createElement('div'); head.textContent = 'Play report'; head.style.cssText = 'font-weight:700;font-size:20px;text-align:center';
    var area = document.createElement('textarea'); area.value = text; area.readOnly = true; area.style.cssText = 'flex:1;min-height:0;width:100%;box-sizing:border-box;background:#0f2130;color:#e9f3f7;border:1px solid #2d4a5e;border-radius:12px;padding:10px;font:13px ui-monospace,Menlo,monospace;-webkit-user-select:text;user-select:text;-webkit-touch-callout:default;touch-action:pan-y;resize:none';
    var row = document.createElement('div'); row.style.cssText = 'display:flex;gap:10px';
    function button(name, color, act) { var b = document.createElement('button'); b.textContent = name; b.style.cssText = 'flex:1;height:50px;border:0;border-radius:25px;font:700 17px system-ui,sans-serif;color:#fff;background:' + color; b.addEventListener('click', act); row.appendChild(b); return b; }
    var copy = button('Copy', '#45b266', function () {
      function done(ok) { copy.textContent = ok ? 'Copied!' : 'Hold the text to copy'; }
      function byHand() { try { area.focus(); area.setSelectionRange(0, text.length); done(document.execCommand('copy')); } catch (e) { done(false); } }
      if (navigator.clipboard && navigator.clipboard.writeText) navigator.clipboard.writeText(text).then(function () { done(true); }, byHand); else byHand();
    });
    var clear = button('Start new', '#5a6b7d', function () { if (clear.dataset.sure) { window.flexReportGone = 1; box.remove(); } else { clear.dataset.sure = '1'; clear.textContent = 'Sure?'; } });
    button('Close', '#c07a2c', function () { box.remove(); });
    ['touchstart', 'touchmove', 'touchend', 'pointerdown', 'pointerup', 'mousedown', 'mouseup', 'keydown'].forEach(function (n) { box.addEventListener(n, function (e) { e.stopPropagation(); }); });
    box.appendChild(head); box.appendChild(area); box.appendChild(row); document.body.appendChild(box);
  },
  // 1 once after "Start new".
  FlexReportGone: function () { var g = window.flexReportGone ? 1 : 0; window.flexReportGone = 0; return g; }
});
