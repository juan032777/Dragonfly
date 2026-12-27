// Your own lullaby: hum it (or tap it) and get it back as notes for a music box.
// Used by the test page (index.html) and by the game through Lullaby.jslib. No libraries. Nothing is ever sent anywhere: the recording lives in memory and is thrown away.
(function (root) {
  'use strict';
  // The original: [midi, beats], 3/4, beat = 0.5 s. Nyx only knows the first 7 notes; the player answers with the rest.
  var ORIGINAL = { v: 1, own: false, split: 7, notes: toTimes([[69, 2], [66, 1], [67, 1], [69, 1], [71, 1], [69, 3], [66, 2], [62, 1], [64, 1], [66, 1], [67, 1], [66, 2], [64, 1], [62, 3]], 0.5) };
  function toTimes(list, beat) { var t = 0; return list.map(function (n) { var o = [n[0], round(t), round(n[1] * beat)]; t += n[1] * beat; return o; }); }
  function round(x) { return Math.round(x * 1000) / 1000; }

  // ------------------------------------------------------------ from sound to pitch (YIN)
  function downsample(x, rate, to) { // average, so it doesn't alias much
    var k = rate / to, n = Math.floor(x.length / k), o = new Float32Array(n); for (var i = 0; i < n; i++) { var a = Math.floor(i * k), b = Math.min(x.length, Math.floor((i + 1) * k)), s = 0; for (var j = a; j < b; j++) s += x[j]; o[i] = s / Math.max(1, b - a); } return o;
  }
  function pitchAt(x, at, rate, win, maxLag, minLag) {
    var d = new Float32Array(maxLag + 2), e = 0; for (var i = 0; i < win; i++) e += x[at + i] * x[at + i];
    var sum = 0, best = -1; d[0] = 1;
    for (var lag = 1; lag <= maxLag; lag++) { var s = 0; for (i = 0; i < win; i++) { var q = x[at + i] - x[at + i + lag]; s += q * q; } sum += s; d[lag] = sum > 0 ? s * lag / sum : 1; }
    for (lag = minLag; lag < maxLag; lag++) if (d[lag] < 0.16) { while (lag + 1 < maxLag && d[lag + 1] < d[lag]) lag++; best = lag; break; }
    if (best < 0) { var m = 0.32; for (lag = minLag; lag < maxLag; lag++) if (d[lag] < m) { m = d[lag]; best = lag; } }
    if (best < 0) return { f: 0, rms: Math.sqrt(e / win) };
    var a = d[best - 1], b = d[best], c = d[best + 1], sh = (a + c - 2 * b) ? (a - c) / (2 * (a + c - 2 * b)) : 0;
    return { f: rate / (best + Math.max(-1, Math.min(1, sh))), rms: Math.sqrt(e / win) };
  }
  var midi = function (f) { return 69 + 12 * Math.log(f / 440) / Math.LN2; };
  function median(a) { var b = a.slice().sort(function (p, q) { return p - q; }); return b.length ? b[b.length >> 1] : 0; }

  /** samples (mono) -> list of [midi (not rounded), start, length] */
  function hear(samples, rate) {
    var R = 11025, x = downsample(samples, rate, R), hop = 0.012, win = 420, maxLag = Math.floor(R / 75), minLag = Math.floor(R / 1100), F = [], i, t;
    var mean = 0; for (i = 0; i < x.length; i++) mean += x[i]; mean /= x.length || 1; for (i = 0; i < x.length; i++) x[i] -= mean;
    for (t = 0; ; t += hop) { var at = Math.floor(t * R); if (at + win + maxLag + 2 >= x.length) break; var p = pitchAt(x, at, R, win, maxLag, minLag); F.push(p); }
    if (!F.length) return [];
    var loud = F.map(function (p) { return p.rms; }).sort(function (a, b) { return a - b; }), top = loud[Math.floor(loud.length * 0.92)], gate = Math.max(0.0025, top * 0.13);
    var m = F.map(function (p) { return p.f && p.rms > gate ? midi(p.f) : null; });
    // octave slips: pull single frames back to their neighbours; then a running median
    var s = m.map(function (v, k) { if (v === null) return null; var near = []; for (var j = Math.max(0, k - 4); j <= Math.min(m.length - 1, k + 4); j++) if (m[j] !== null) near.push(m[j]); var c = median(near); while (v - c > 7) v -= 12; while (c - v > 7) v += 12; return v; });
    s = s.map(function (v, k) { if (v === null) return null; var near = []; for (var j = Math.max(0, k - 3); j <= Math.min(s.length - 1, k + 3); j++) if (s[j] !== null) near.push(s[j]); return median(near); });
    // notes: a run of frames that stay near the note's own middle; a gap, a dip in loudness or a step ends it
    var N = [], cur = null; function close(end) { if (cur && end - cur.a >= 6) { var mid = cur.v.slice(Math.floor(cur.v.length * 0.2), Math.max(1, Math.ceil(cur.v.length * 0.9))); N.push([median(mid), cur.a * hop, (end - cur.a) * hop]); } cur = null; }
    var gap = 0, off = 0;
    for (i = 0; i < s.length; i++) {
      if (s[i] === null) { gap++; if (cur && gap > 2) close(i - gap + 1); continue; }
      gap = 0; if (!cur) { cur = { a: i, v: [s[i]], pk: F[i].rms }; off = 0; continue; }
      var c2 = median(cur.v.slice(-14)); cur.pk = Math.max(cur.pk * 0.995, F[i].rms);
      // a new "hm" on the same note: the sound dips, then swells again
      var dip = i > 5 && i + 5 < F.length && F[i].rms < cur.pk * 0.5 && F[i].rms <= F[i - 1].rms && F[i].rms < F[i + 5].rms * 0.7 && i - cur.a > 9;
      if (dip) { close(i); cur = { a: i, v: [s[i]], pk: F[i].rms }; off = 0; continue; }
      if (Math.abs(s[i] - c2) > 0.62) { off++; if (off >= 5) { var from = i - off + 1; close(from); cur = { a: from, v: s.slice(from, i + 1).filter(function (v) { return v !== null; }), pk: F[i].rms }; off = 0; } } else { off = 0; cur.v.push(s[i]); }
    }
    close(s.length - gap); return N;
  }

  // ------------------------------------------------------------ from pitches to a tune
  var MAJOR = [0, 2, 4, 5, 7, 9, 11], MINOR = [0, 2, 3, 5, 7, 8, 10];
  /** Nobody hums exactly in tune: find how far off the whole tune sits, then the key it fits best, and put every note on it. The tune is moved so its home note is D, like the original. */
  function tune(raw, own) {
    var i, k; raw = raw.filter(function (n) { return n[2] >= 0.09; }); if (raw.length < 3) return null; if (raw.length > 24) raw = raw.slice(0, 24);
    var sx = 0, sy = 0; raw.forEach(function (n) { var a = 2 * Math.PI * n[0]; sx += Math.cos(a) * n[2]; sy += Math.sin(a) * n[2]; }); var shift = Math.atan2(sy, sx) / (2 * Math.PI);
    var best = { s: -1e9 }; for (k = 0; k < 12; k++) [MAJOR, MINOR].forEach(function (S, minor) { var s = 0; raw.forEach(function (n, j) { var pc = ((n[0] - shift - k) % 12 + 12) % 12, d = 9; S.concat(12).forEach(function (q) { d = Math.min(d, Math.abs(q - pc)); }); var w = Math.min(1, n[2]); s -= w * Math.min(1, d) * 2; if (Math.round(pc) % 12 === 0) s += w * 0.35 + (j === raw.length - 1 ? 0.7 : 0) + (j === 0 ? 0.25 : 0); if (Math.round(pc) === 7) s += w * 0.15; }); if (!minor) s += 0.1; if (s > best.s) best = { s: s, k: k, S: S }; });
    var out = raw.map(function (n) { var v = n[0] - shift - best.k, o = Math.floor(v / 12), pc = v - o * 12, q = 0, d = 99; best.S.concat(12).forEach(function (z) { if (Math.abs(z - pc) < d) { d = Math.abs(z - pc); q = z; } }); return [o * 12 + q, n[1], n[2]]; });
    // into the music box's best range (about D5 to D6), whole octaves at a time
    var mid = median(out.map(function (n) { return n[0]; })), up = 12 * Math.round((66 - 62 - mid) / 12); out.forEach(function (n) { n[0] += 62 + up; });
    // start at zero, tidy the timing a little: starts snap gently to an even pulse when there is one
    var t0 = out[0][1], gaps = []; out.forEach(function (n) { n[1] -= t0; }); for (i = 1; i < out.length; i++) gaps.push(out[i][1] - out[i - 1][1]);
    var beat = 0, bs = -1; for (var b = 0.22; b <= 0.75; b += 0.01) { var sc = 0; gaps.forEach(function (g) { var r = g / b, e = Math.abs(r - Math.max(1, Math.round(r))); sc += Math.max(0, 1 - e * 4); }); sc += b * 0.6; if (sc > bs) { bs = sc; beat = b; } }
    var steady = gaps.length && bs / gaps.length > 0.5, at = 0, notes = out.map(function (n, j) { if (j) { var g = gaps[j - 1], r = Math.max(1, Math.round(g / beat)); at += steady ? g * 0.25 + r * beat * 0.75 : g; at = Math.max(at, 0); } return [n[0], round(at), 0]; });
    notes.forEach(function (n, j) { n[2] = round(j + 1 < notes.length ? Math.min(notes[j + 1][1] - n[1], Math.max(0.25, out[j][2])) : Math.max(0.8, out[j][2])); });
    return { v: 1, own: own !== false, split: splitAt(notes), notes: notes };
  }
  /** Where Nyx falls asleep: the longest breath near the middle. */
  function splitAt(N) { var n = N.length, best = Math.max(1, Math.round(n / 2)), s = -1; for (var i = Math.max(1, Math.floor(n * 0.33)); i <= Math.min(n - 1, Math.ceil(n * 0.67)); i++) { var g = N[i][1] - N[i - 1][1] - 0.15 * Math.abs(i - n / 2); if (g > s) { s = g; best = i; } } return best; }
  function fromSamples(samples, rate) { return tune(hear(samples, rate)); }
  /** taps: [midi, time in seconds] */
  function fromTaps(taps) { if (taps.length < 3) return null; var N = taps.slice(0, 24).map(function (p, i) { return [p[0], round(p[1] - taps[0][1]), round(i + 1 < taps.length ? Math.min(1.6, taps[i + 1][1] - p[1]) : 1)]; }); for (var i = 1, cut = 0; i < N.length; i++) { var g = N[i][1] - cut - N[i - 1][1]; if (g > 1.6) cut += g - 1.6; N[i][1] = round(N[i][1] - cut); } return { v: 1, own: true, split: splitAt(N), notes: N }; }

  // ------------------------------------------------------------ the music box
  function ding(ac, out, m, at, v) { var f = 440 * Math.pow(2, (m - 69) / 12); [[1, 0.5, 1.4], [2, 0.22, 0.7], [5.4, 0.12, 0.28]].forEach(function (p) { var o = ac.createOscillator(), g = ac.createGain(); o.frequency.value = f * p[0]; g.gain.setValueAtTime(0.0001, at); g.gain.exponentialRampToValueAtTime(p[1] * v, at + 0.004); g.gain.exponentialRampToValueAtTime(0.0001, at + p[2]); o.connect(g); g.connect(out); o.start(at); o.stop(at + p[2] + 0.05); }); }
  /** which: 'all', 'first' (Nyx's half) or 'second' (the player's half). Calls each(i) as every note sounds. Returns its length in seconds. */
  function play(ac, song, which, each) {
    var a = which === 'second' ? song.split : 0, b = which === 'first' ? song.split : song.notes.length, t0 = song.notes[a][1], now = ac.currentTime + 0.08, out = ac.createGain(), dl = ac.createDelay(1), fb = ac.createGain(), wet = ac.createGain(); out.gain.value = 0.55; dl.delayTime.value = 0.27; fb.gain.value = 0.34; wet.gain.value = 0.30; out.connect(ac.destination); out.connect(dl); dl.connect(fb); fb.connect(dl); dl.connect(wet); wet.connect(ac.destination);
    for (var i = a; i < b; i++) (function (n, i) { ding(ac, out, n[0] + 12, now + n[1] - t0, 1); if (each) setTimeout(function () { each(i); }, Math.max(0, (n[1] - t0 + 0.08) * 1000)); })(song.notes[i], i);
    var L = song.notes[b - 1]; return L[1] + L[2] - t0;
  }

  /** iPhone: web sound is silent when the phone is in silent mode, unless the page says it plays music. 'playback', 'play-and-record' (while the mic is on) or 'auto'. */
  function session(type) { try { if (root.navigator && root.navigator.audioSession) root.navigator.audioSession.type = type; } catch (e) { } }
  /** The same music box as numbers, 22,050 a second, echo included. */
  function render(song, which) {
    var R = 22050, a = which === 'second' ? song.split : 0, b = which === 'first' ? song.split : song.notes.length, t0 = song.notes[a][1], L = song.notes[b - 1], n = Math.ceil((L[1] + L[2] - t0 + 2.2) * R), x = new Float32Array(n), P = [[1, 0.5, 1.4], [2, 0.22, 0.7], [5.4, 0.12, 0.28]], i, k;
    for (i = a; i < b; i++) P.forEach(function (p) {
      var w = 2 * Math.PI * 440 * Math.pow(2, (song.notes[i][0] + 12 - 69) / 12) * p[0] / R, at = Math.round((song.notes[i][1] - t0 + 0.08) * R), up = Math.round(0.004 * R), len = Math.round(p[2] * R), fall = Math.pow(0.0001 / p[1], 1 / (len - up)), v = p[1];
      for (var j = 0; j < len && at + j < n; j++) { if (j > up) v *= fall; x[at + j] += Math.sin(w * j) * (j < up ? p[1] * j / up : v) * 0.55; }
    });
    var d = Math.round(0.27 * R), e = new Float32Array(n); for (k = d; k < n; k++) e[k] = x[k - d] + 0.34 * e[k - d]; var top = 0; for (k = 0; k < n; k++) { x[k] += 0.30 * e[k]; top = Math.max(top, Math.abs(x[k])); } if (top > 0.95) for (k = 0; k < n; k++) x[k] *= 0.95 / top;
    return { rate: R, samples: x };
  }
  function wav(song, which) {
    var q = render(song, which), n = q.samples.length, v = new DataView(new ArrayBuffer(44 + n * 2)), t = function (o, s) { for (var i = 0; i < s.length; i++) v.setUint8(o + i, s.charCodeAt(i)); };
    t(0, 'RIFF'); v.setUint32(4, 36 + n * 2, true); t(8, 'WAVEfmt '); v.setUint32(16, 16, true); v.setUint16(20, 1, true); v.setUint16(22, 1, true); v.setUint32(24, q.rate, true); v.setUint32(28, q.rate * 2, true); v.setUint16(32, 2, true); v.setUint16(34, 16, true); t(36, 'data'); v.setUint32(40, n * 2, true); for (var i = 0; i < n; i++) v.setInt16(44 + i * 2, q.samples[i] * 32767, true); return v.buffer;
  }

  // ------------------------------------------------------------ the microphone
  /** Must be called from a tap. level(rms, midi or 0) runs while recording, first with (0, 0) the moment the mic opens. Resolves to { samples, rate }.
   *  Two recorders run side by side: Web Audio (gives the live meter) and MediaRecorder. On an iPhone, Web Audio may never start; the other one still gets the tune. */
  function record(seconds, level) {
    var md = root.navigator.mediaDevices, AC = root.AudioContext || root.webkitAudioContext, ac = null; if (!md || !md.getUserMedia) return Promise.reject(new Error('no microphone here'));
    session('play-and-record'); try { ac = new AC(); var q = ac.resume(); if (q && q.catch) q.catch(function () { }); } catch (e) { ac = null; }   // inside the tap, before the question about the mic
    return md.getUserMedia({ audio: { echoCancellation: false, noiseSuppression: false, autoGainControl: false } }).then(function (stream) {
      return new Promise(function (done, fail) {
        var parts = [], n = 0, over = false, src = null, sp = null, mr = null, bits = [], began = performance.now(), timer = 0;
        function quiet() { stream.getTracks().forEach(function (t) { t.stop(); }); if (ac && ac.state !== 'closed') try { var c = ac.close(); if (c && c.catch) c.catch(function () { }); } catch (e) { } session('playback'); }
        function finish() {
          if (over) return; over = true; clearTimeout(timer); if (sp) { sp.onaudioprocess = null; src.disconnect(); sp.disconnect(); }
          var rate = ac ? ac.sampleRate : 44100, want = (performance.now() - began) / 1000;
          function live() { quiet(); var x = new Float32Array(n), at = 0; parts.forEach(function (p) { x.set(p, at); at += p.length; }); parts = null; done({ samples: x, rate: rate, how: 'live' }); }
          if (n > 0.8 * want * rate || !mr) { if (mr) try { mr.ondataavailable = mr.onstop = null; mr.stop(); } catch (e) { } live(); return; }
          var sent = false, go = function () { if (sent) return; sent = true; quiet(); decode(new Blob(bits, { type: mr.mimeType || 'audio/mp4' })).then(done, fail); }; mr.onstop = go; try { mr.stop(); } catch (e) { go(); } setTimeout(go, 1500);
        }
        try { if (root.MediaRecorder) { mr = new root.MediaRecorder(stream); mr.ondataavailable = function (e) { if (e.data && e.data.size) bits.push(e.data); }; mr.start(); } } catch (e) { mr = null; }
        if (ac) try {
          src = ac.createMediaStreamSource(stream); sp = ac.createScriptProcessor(2048, 1, 1); var mute = ac.createGain(); mute.gain.value = 0;
          sp.onaudioprocess = function (e) { var d = new Float32Array(e.inputBuffer.getChannelData(0)); parts.push(d); n += d.length; if (level) { var R = 11025, y = downsample(d, ac.sampleRate, R), w = Math.min(260, y.length - 160), p = w > 100 ? pitchAt(y, 0, R, w, 147, 10) : { f: 0, rms: 0 }; level(p.rms, p.f && p.rms > 0.004 ? midi(p.f) : 0); } };
          src.connect(sp); sp.connect(mute); mute.connect(ac.destination);
        } catch (e) { src = sp = null; }
        record.stop = finish; timer = setTimeout(finish, seconds * 1000); if (level) level(0, 0);
      });
    }).catch(function (e) { if (ac && ac.state !== 'closed') try { ac.close(); } catch (x) { } session('playback'); throw e; });
  }
  /** A recorded file to samples. An offline context needs no tap and no running sound. */
  function decode(blob) {
    return new Promise(function (ok, no) { var f = new FileReader(); f.onload = function () { ok(f.result); }; f.onerror = function () { no(f.error); }; f.readAsArrayBuffer(blob); }).then(function (buf) {
      return new Promise(function (ok, no) { var O = root.OfflineAudioContext || root.webkitOfflineAudioContext, o = new O(1, 44100, 44100), p = o.decodeAudioData(buf, ok, no); if (p && p.then) p.then(ok, no); });
    }).then(function (b) { return { samples: new Float32Array(b.getChannelData(0)), rate: b.sampleRate, how: 'file' }; });
  }
  var api = { ORIGINAL: ORIGINAL, hear: hear, tune: tune, fromSamples: fromSamples, fromTaps: fromTaps, play: play, ding: ding, session: session, render: render, wav: wav, record: record };
  if (typeof module !== 'undefined' && module.exports) module.exports = api; else root.Lullaby = api;
})(typeof window !== 'undefined' ? window : this);
