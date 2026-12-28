using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEngine;
using UnityEngine.Networking;

namespace FlexNyx.Gameplay.Movies
{
    /// <summary>
    /// The files of the story movies (StreamingAssets/Movies/*.gz), written by unity/Tools/movies from the design chat's film scripts.
    /// Each file is fetched when a movie needs it, so the game itself starts as fast as before.
    /// </summary>
    public static class MovieFiles
    {
        static readonly Dictionary<string, byte[]> got = new Dictionary<string, byte[]>(); static readonly HashSet<string> asked = new HashSet<string>();
#if UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { got.Clear(); asked.Clear(); }      // a changed film file shows on the next Play
#endif
        public static bool Has(string n) => got.ContainsKey(n);
        public static byte[] Get(string n) => got.TryGetValue(n, out var b) ? b : null;
        public static void Forget(string n) { got.Remove(n); asked.Remove(n); }
        /// <summary>Fetches one file; three tries, so a short hiccup on the phone doesn't end the story.</summary>
        public static IEnumerator Fetch(string n)
        {
            if (got.ContainsKey(n)) yield break; if (asked.Contains(n)) { while (asked.Contains(n) && !got.ContainsKey(n)) yield return null; yield break; } asked.Add(n);
            string path = Path.Combine(Application.streamingAssetsPath, "Movies/" + n + ".gz"); byte[] raw = null;
            if (!path.Contains("://")) { if (File.Exists(path)) raw = File.ReadAllBytes(path); }
            else for (int k = 0; k < 3 && raw == null; k++) using (var q = UnityWebRequest.Get(path)) { yield return q.SendWebRequest(); if (q.result == UnityWebRequest.Result.Success) raw = q.downloadHandler.data; else yield return new WaitForSecondsRealtime(0.6f); }
            if (raw == null) { asked.Remove(n); Debug.LogWarning("[Movies] could not fetch " + n); yield break; }
            if (raw.Length > 2 && raw[0] == 0x1f && raw[1] == 0x8b) using (var i = new GZipStream(new MemoryStream(raw), CompressionMode.Decompress)) using (var o = new MemoryStream(raw.Length * 3)) { i.CopyTo(o); raw = o.ToArray(); }      // some servers unpack it on the way
            got[n] = raw; asked.Remove(n);
        }
    }

    /// <summary>Numbers that change with the picture number: straight lines between a few points, with marks where they jump.</summary>
    public class Track
    {
        public int from, to, dim; ushort[] f; float[] v; int at;
        public Track(BinaryReader r)
        {
            dim = r.ReadByte(); bool full = r.ReadByte() == 1; from = r.ReadUInt16(); to = r.ReadUInt16(); int n = r.ReadUInt16(); f = new ushort[n]; for (int i = 0; i < n; i++) f[i] = r.ReadUInt16(); v = new float[n * dim];
            if (full) for (int i = 0; i < v.Length; i++) v[i] = r.ReadSingle(); else for (int i = 0; i < v.Length; i++) v[i] = Mathf.HalfToFloat(r.ReadUInt16());
        }
        public bool On(float t) => t >= from - 0.001f && t < to + 1;
        public void Read(float t, float[] o)
        {
            int n = f.Length; if (at >= n || (f[at] & 32767) > t) at = 0; while (at + 1 < n && (f[at + 1] & 32767) <= t) at++; int a = at * dim;
            if (at + 1 >= n || (f[at + 1] & 32768) != 0) { System.Array.Copy(v, a, o, 0, dim); return; }
            float x = f[at] & 32767, y = f[at + 1] & 32767, k = (t - x) / (y - x); for (int i = 0; i < dim; i++) o[i] = v[a + i] + (v[a + dim + i] - v[a + i]) * k;
        }
    }

    /// <summary>Something that comes and goes: one track for each stretch it is there.</summary>
    public class Spans
    {
        public Track[] t; int at;
        public Spans(BinaryReader r) { t = new Track[r.ReadUInt16()]; for (int i = 0; i < t.Length; i++) t[i] = new Track(r); }
        public bool Read(float f, float[] o) { if (t.Length == 0) return false; if (t[at].On(f)) { t[at].Read(f, o); return true; } for (int i = 0; i < t.Length; i++) if (t[i].On(f)) { at = i; t[i].Read(f, o); return true; } return false; }
    }

    /// <summary>One movie: everything the film drew, by picture number (24 a second), in Unity metres.</summary>
    public class MovieData
    {
        public class Thing { public string mesh; public Spans place; }
        public class Actor { public string who, look; public Spans place, times, baby, sleep, sock, egg; public string[] clips; public ushort[] cf; public byte[] ca, cb; public string[] mats; public Spans[] mat; public int at; }
        public class Fx { public int kind; public string name; public Spans head, one; public Spans[] items; }
        public class Line { public float a, b; public int who; public string text; }
        public int frames; public float end; public HashSet<int> cuts = new HashSet<int>(); public float[] cam;
        public Track lens, light, amb, haze, post, flash, sky; public Spans[] lamps; public Thing[] things; public Actor[] actors; public Spans eggPlace, egg, burstPlace, burst, sockets; public Fx[] fx; public Line[] lines;

        static string S(BinaryReader r) => System.Text.Encoding.UTF8.GetString(r.ReadBytes(r.ReadByte()));
        public MovieData(byte[] raw)
        {
            using (var r = new BinaryReader(new MemoryStream(raw)))
            {
                r.ReadBytes(4); frames = r.ReadUInt16(); end = r.ReadSingle(); int n = r.ReadUInt16(); for (int i = 0; i < n; i++) cuts.Add(r.ReadUInt16()); cam = new float[frames * 10]; for (int i = 0; i < cam.Length; i++) cam[i] = r.ReadSingle();
                lens = new Track(r); light = new Track(r); amb = new Track(r); haze = new Track(r); post = new Track(r); flash = new Track(r); sky = new Track(r); lamps = new Spans[r.ReadByte()]; for (int i = 0; i < lamps.Length; i++) lamps[i] = new Spans(r);
                things = new Thing[r.ReadUInt16()]; for (int i = 0; i < things.Length; i++) things[i] = new Thing { mesh = S(r), place = new Spans(r) };
                actors = new Actor[r.ReadUInt16()]; for (int i = 0; i < actors.Length; i++)
                {
                    var a = actors[i] = new Actor { who = S(r), look = S(r), place = new Spans(r) }; a.clips = new string[r.ReadByte()]; for (int k = 0; k < a.clips.Length; k++) a.clips[k] = S(r); n = r.ReadUInt16(); a.cf = new ushort[n]; a.ca = new byte[n]; a.cb = new byte[n];
                    for (int k = 0; k < n; k++) { a.cf[k] = r.ReadUInt16(); a.ca[k] = r.ReadByte(); a.cb[k] = r.ReadByte(); } a.times = new Spans(r); a.baby = new Spans(r); a.sleep = new Spans(r); a.sock = new Spans(r); a.egg = new Spans(r); a.mats = new string[r.ReadByte()]; a.mat = new Spans[a.mats.Length]; for (int k = 0; k < a.mats.Length; k++) { a.mats[k] = S(r); a.mat[k] = new Spans(r); }
                }
                if (r.ReadByte() == 1) { eggPlace = new Spans(r); egg = new Spans(r); } if (r.ReadByte() == 1) { burstPlace = new Spans(r); burst = new Spans(r); } sockets = new Spans(r);
                fx = new Fx[r.ReadUInt16()]; for (int i = 0; i < fx.Length; i++) { var f = fx[i] = new Fx { kind = r.ReadByte() }; if (f.kind <= 4) { f.head = new Spans(r); f.items = new Spans[r.ReadUInt16()]; for (int k = 0; k < f.items.Length; k++) f.items[k] = new Spans(r); } else { if (f.kind == 9) f.name = S(r); f.one = new Spans(r); } }
                lines = new Line[r.ReadUInt16()]; for (int i = 0; i < lines.Length; i++) { var l = lines[i] = new Line { a = r.ReadSingle(), b = r.ReadSingle(), who = r.ReadByte() }; l.text = System.Text.Encoding.UTF8.GetString(r.ReadBytes(r.ReadUInt16())); }
            }
        }
        /// <summary>All the files this movie draws with.</summary>
        public IEnumerable<string> Needs()
        {
            var s = new HashSet<string>(); foreach (var t in things) { s.Add("m_" + t.mesh); if (t.mesh.StartsWith("Nest")) s.Add("m_NestBoth"); } foreach (var a in actors) s.Add("c_" + MovieCast.File(a.who, a.look)); if (egg != null || burst != null) s.Add("Egg"); return s;
        }
    }
}
