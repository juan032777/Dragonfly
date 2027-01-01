using System.Collections.Generic;
using System.Text;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The play report (claude/fix-list-dec-28.md, number 7), only in the test version: writes down by itself where P is, how long, on which difficulty, what cost him hearts, falls, game overs, skipped
    /// scenes and how smoothly it ran. Pause, "Copy play report" shows it as short text to paste into the chat. Nothing is ever sent by itself.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- change these
        /// <summary>Parts kept (older ones go), and below how many pictures a second it counts as slow.</summary>
        const int PartsKept = 40; const float SlowBelow = 45f; const string ReportKey = "PlayReport";
        // ----------------------------------------------------------------

        /// <summary>One stay in one part: seconds, seconds that were slow, lowest second, and what happened (what @ where -> how often).</summary>
        class Part_ { public string name, hard; public float time, slow, low = 99f; public readonly List<string> what = new List<string>(); public readonly List<int> n = new List<int>(); public void Add(string s) { int i = what.IndexOf(s); if (i < 0) { what.Add(s); n.Add(1); } else n[i]++; } }
        Part_ part_; float secT; int secN; string oldParts; string lostTo = ""; bool Reports => WebPilot.Active || Application.isEditor;

        string PartName()
        {
            if (place == Place.Trail) return sideOn ? $"L1 tree, lantern {lanternLit}" : Me.z < TrailRoute.O.z + 320f ? "L1 valley" : Me.z < TrailRoute.O.z + 950f ? "L1 flight" : "L1 end";
            if (place == Place.Beach) { if (tunnelOn) return runOn ? "L2 tunnel, the water" : "L2 glass tunnel"; if (shaftOn) return shaftHalf ? "L2 shaft, 2nd half" : "L2 shaft"; if (gloomOn) return denRound > 0 ? $"L2 Echo's hall, round {denRound}" : songOn ? "L2 song" : seaOn ? "L2 rising sea" : SX < GloomMap.HuntA ? "L2 dark cave" : SX < GloomMap.HuntB ? "L2 Echo's rooms" : SX < GloomMap.Sea0 ? "L2 song hall" : "L2 before Echo's hall"; if (waveS == Wave_.Fly) return waveHalf ? "L2 wave flight, 2nd half" : "L2 wave flight"; float z = Me.z - BeachRoute.O.z; return z < 186f ? "L2 beach" : z < 262f ? "L2 rocks" : z < 338f ? "L2 far shore" : "L2 castle"; }
            if (place == Place.Ceibah) return $"L5 {(Ce)cePart}"; if (place == Place.Woods) return $"L4 {(OnHeru ? "ride" : "on foot")}, lantern {woodsFrom}"; return place == Place.Out ? mode == Mode.Fly ? "Open world, flying" : "Open world" : "Open world: " + place;
        }
        string Spot_() { if (sideOn) return $"x{Mathf.Round(SX / 10f) * 10f:0}"; if (place == Place.Beach) return shaftOn ? $"{shaftX:0} m" : waveS == Wave_.Fly ? $"{waveX:0} m" : $"z{Me.z - BeachRoute.O.z:0}"; if (place == Place.Trail) return $"z{Me.z - TrailRoute.O.z:0}"; return $"{Me.x:0},{Me.z:0}"; }

        /// <summary>A heart (or half of one) is gone. why: what the game told him; lostTo says it better where somebody set it.</summary>
        void RepLost(string why, bool half = false) { if (!Reports || part_ == null) return; string w = lostTo != "" ? lostTo : string.IsNullOrEmpty(why) ? "an enemy" : why.TrimEnd('!'); lostTo = ""; part_.Add((half ? "half heart: " : "heart: ") + w + " @" + Spot_()); }
        void RepFall(bool cost) { if (Reports) part_?.Add((cost ? "fall @" : "fall (free) @") + (sideOn ? $"x{Mathf.Round(sf.SafeX / 10f) * 10f:0}" : Spot_())); }
        void RepOver() { if (!Reports || part_ == null) return; part_.Add("GAME OVER @" + Spot_()); KeepReport(); }
        void RepSkip(string id) { if (Reports) part_?.Add("skipped " + id); }

        void StepReport()
        {
            if (!Reports) return; float dt = Time.unscaledDeltaTime; if (paused || dt > 1f) { secT = 0f; secN = 0; return; } string name = PartName(), hard = Difficulty.Names[Difficulty.Level]; if (part_ == null || part_.name != name || part_.hard != hard) { ClosePart(); part_ = new Part_ { name = name, hard = hard }; }
            part_.time += dt; secT += dt; secN++; if (secT < 1f) return; float f = secN / secT; secT = 0f; secN = 0; if (part_.time < 2.5f) return; part_.low = Mathf.Min(part_.low, f); if (f < SlowBelow) part_.slow += 1f;
        }
        static string Line_(Part_ p) { var b = new StringBuilder($"{p.name} ({p.hard}) {(int)p.time / 60}:{(int)p.time % 60:00}"); if (p.low < 98f) b.Append($", fps low {p.low:0}{(p.slow > 0f ? $" slow {p.slow:0}s" : "")}"); for (int i = 0; i < p.what.Count; i++) b.Append($"\n  {p.what[i]}{(p.n[i] > 1 ? " x" + p.n[i] : "")}"); return b.ToString(); }
        void ClosePart() { if (part_ == null) return; if (part_.time >= 4f || part_.what.Count > 0) { oldParts ??= PlayerPrefs.GetString(ReportKey, ""); oldParts += (oldParts == "" ? "" : "\n") + Line_(part_); var lines = oldParts.Split('\n'); int parts = 0, from = 0; for (int i = lines.Length - 1; i >= 0; i--) if (!lines[i].StartsWith("  ") && ++parts > PartsKept) { from = i + 1; while (from < lines.Length && lines[from].StartsWith("  ")) from++; break; } if (from > 0) oldParts = string.Join("\n", lines, from, lines.Length - from); PlayerPrefs.SetString(ReportKey, oldParts); } part_ = null; }
        /// <summary>So that a closed page loses nothing.</summary>
        void KeepReport() { ClosePart(); PlayerPrefs.Save(); }

        string ReportText() { oldParts ??= PlayerPrefs.GetString(ReportKey, ""); string all = oldParts + (part_ != null && (part_.time > 1f || part_.what.Count > 0) ? (oldParts == "" ? "" : "\n") + Line_(part_) : ""); return $"Flex & Nyx play report, version {WebPilot.Version}, {System.DateTime.Now:MMM d HH:mm}, {Screen.width}x{Screen.height}\n" + (all == "" ? "(nothing yet)" : all); }
        void ShowReport()
        {
            string s = ReportText();
#if UNITY_WEBGL && !UNITY_EDITOR
            FlexReport(s); PlayerPrefs.Save();
#else
            GUIUtility.systemCopyBuffer = s; Toast("Play report copied"); Debug.Log("[Report]\n" + s);
#endif
        }
        /// <summary>A new page to write on: after he has sent it.</summary>
        public void ForgetReport() { oldParts = ""; part_ = null; PlayerPrefs.DeleteKey(ReportKey); PlayerPrefs.Save(); }
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void FlexReport(string text); [System.Runtime.InteropServices.DllImport("__Internal")] static extern int FlexReportGone();
        void ReportGone() { if (FlexReportGone() == 1) ForgetReport(); }
#else
        void ReportGone() { }
#endif
    }
}
