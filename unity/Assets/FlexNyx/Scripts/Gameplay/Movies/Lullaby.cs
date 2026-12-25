using System.Collections.Generic;
using System.Globalization;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Movies
{
    /// <summary>The song of the story: the player's own tune when they hummed one, else the original. Notes are [pitch, start, length]; Nyx only knows the ones before the split.</summary>
    public static class Lullaby
    {
        public struct Note { public float midi, at, len; }
        public static readonly int[] Midi = { 69, 66, 67, 69, 71, 69, 66, 62, 64, 66, 67, 66, 64, 62 }; public static readonly float[] Beats = { 2, 1, 1, 1, 1, 3, 2, 1, 1, 1, 1, 2, 1, 3 };
        public static List<Note> Notes { get { Read(); return notes; } } public static int Split { get { Read(); return split; } } public static bool Own { get { Read(); return own; } }
        static List<Note> notes; static int split; static bool own; static string from;
        static void Read()
        {
            string s = GameState.Data.lullaby ?? ""; if (notes != null && from == s) return; from = s; notes = new List<Note>(); own = false; split = 7;
            try
            {
                int i = s.IndexOf("\"notes\"", System.StringComparison.Ordinal); if (i > 0)
                {
                    i = s.IndexOf('[', i) + 1; var v = new List<float>(); int dep = 1; string n = ""; void Num() { if (n != "") { v.Add(float.Parse(n, CultureInfo.InvariantCulture)); n = ""; } } for (; i < s.Length && dep > 0; i++) { char c = s[i]; if (char.IsDigit(c) || c == '.' || c == '-' || c == 'e' || c == 'E') { n += c; continue; } Num(); if (c == '[') dep++; else if (c == ']') dep--; }
                    for (int k = 0; k + 2 < v.Count && notes.Count < 24; k += 3) if (v[k] > 20f && v[k] < 110f && v[k + 1] >= 0f && v[k + 2] > 0f) notes.Add(new Note { midi = v[k], at = v[k + 1], len = v[k + 2] }); int q = s.IndexOf("\"split\"", System.StringComparison.Ordinal); if (q > 0) { q = s.IndexOf(':', q) + 1; string m = ""; while (q < s.Length && (char.IsDigit(s[q]) || s[q] == ' ')) m += s[q++]; int.TryParse(m.Trim(), out split); } own = s.Contains("\"own\":true") && notes.Count >= 3;
                }
            }
            catch (System.Exception) { own = false; }
            if (!own) { notes.Clear(); float t = 0f; for (int k = 0; k < Midi.Length; k++) { notes.Add(new Note { midi = Midi[k], at = t, len = Beats[k] * 0.5f }); t += Beats[k] * 0.5f; } split = 7; }
            else { float mean = 0f; foreach (var n in notes) mean += n.midi; mean /= notes.Count; int oct = Mathf.RoundToInt((66.5f - mean) / 12f) * 12; for (int k = 0; k < notes.Count; k++) { var n = notes[k]; n.midi += oct; n.at -= k == 0 ? 0f : notes[0].at; notes[k] = n; } var z = notes[0]; z.at = 0f; notes[0] = z; split = Mathf.Clamp(split, 1, notes.Count - 1); }
        }
        /// <summary>The part of the song the films play in one place: which of the original's notes (first, how many), fitted into this many seconds.</summary>
        public static List<Note> Part(int first, int count, float secs)
        {
            Read(); var o = new List<Note>(); if (first >= 14) { first = 7; count = 7; } bool all = first == 0 && count > 7; int a = all || first < 7 ? 0 : split, b = all ? notes.Count : first < 7 ? split : notes.Count; float t0 = notes[a].at, len = notes[b - 1].at + notes[b - 1].len - t0; float whole = 0f, asked = 0f; int of = all ? 14 : 7;
            for (int i = 0; i < of; i++) { float q = Beats[Mathf.Min(13, (all ? 0 : first) + i)]; whole += q; if (i < count) asked += q; } float k = secs * whole / Mathf.Max(0.5f, asked) / Mathf.Max(0.3f, len); k = Mathf.Clamp(k, 0.35f, 3f); for (int i = a; i < b; i++) { float at = (notes[i].at - t0) * k; if (at > secs - 0.05f) break; o.Add(new Note { midi = notes[i].midi, at = at, len = notes[i].len * k }); } return o;
        }

        // ---------------------------------------------------------------- the hum screen (claude/opening-script.md): the tested page, over the game

#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void Lullaby_Open(string gameObject, string method);
#endif
        class Ear : MonoBehaviour { public System.Action then; public bool was; public void Heard(string json) { Application.runInBackground = was; AudioListener.pause = false; if (!string.IsNullOrEmpty(json) && json.Contains("notes")) { GameState.Data.lullaby = json.Contains("\"own\":true") ? json : ""; GameState.Save(); } var q = then; Destroy(gameObject); q?.Invoke(); } }
        /// <summary>Opens the screen where the player hums or taps a lullaby. The game goes on with `then` when it closes. Nothing is recorded or sent.</summary>
        public static void Ask(System.Action then)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            var g = new GameObject("Lullaby ear"); Object.DontDestroyOnLoad(g); var ear = g.AddComponent<Ear>(); ear.then = then; ear.was = Application.runInBackground; Application.runInBackground = true; AudioListener.pause = true; Lullaby_Open(g.name, "Heard");
#else
            then?.Invoke();
#endif
        }
    }
}
