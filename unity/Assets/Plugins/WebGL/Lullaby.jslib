// Put in Assets/Plugins/WebGL. Shows the tested hum screen (hum/index.html, copied next to the game's index.html) over the game and hands the tune back.
// C#: [DllImport("__Internal")] static extern void Lullaby_Open(string gameObject, string method);  -> method(string json)
mergeInto(LibraryManager.library, {
  Lullaby_Open: function (objPtr, methodPtr) {
    var obj = UTF8ToString(objPtr), method = UTF8ToString(methodPtr), f = document.createElement('iframe');
    f.src = 'hum/index.html?game=1'; f.allow = 'microphone; autoplay'; f.title = 'Your lullaby'; f.style.cssText = 'position:fixed;inset:0;width:100%;height:100%;border:0;z-index:9999;background:#070b24';
    function got(e) {
      if (e.source !== f.contentWindow || e.origin !== location.origin || !e.data || !e.data.fnLullaby) return;
      window.removeEventListener('message', got); f.remove();
      try { window.focus(); var cv = Module.canvas || document.querySelector('canvas'); if (cv) { if (!cv.hasAttribute('tabindex')) cv.tabIndex = -1; cv.focus(); } window.dispatchEvent(new Event('focus')); } catch (x) { }      // Unity sleeps while the other page has the focus
      try { var ac = Module.WEBAudio && Module.WEBAudio.audioContext || (typeof WEBAudio !== 'undefined' && WEBAudio.audioContext); if (ac) ac.resume(); } catch (x) { }
      SendMessage(obj, method, JSON.stringify(e.data.fnLullaby));
    }
    window.addEventListener('message', got); document.body.appendChild(f);
  }
});
