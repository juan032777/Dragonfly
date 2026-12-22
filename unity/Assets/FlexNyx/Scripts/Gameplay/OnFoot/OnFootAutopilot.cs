#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>
    /// Editor test autopilot for the on-foot levels. B plays the current level; 0 plays all five World 1 levels in a row
    /// at 3x speed and prints a report (Console + screen): time, moths, hits, falls, where it got stuck, which puzzles it
    /// had to skip. It runs with no damage. It is a simple bot, so "stuck" means "the bot needed help here", not always a bug.
    /// </summary>
    public partial class OnFootTestLevel
    {
        bool auto, autoAll, autoTimedOut;
        int autoHold, autoAirJumps, autoLayoutIdx;
        float autoBestX, autoStuckT, autoRunT;
        readonly List<string> autoLines = new List<string>();
        Dictionary<string, int> autoHits, autoFalls, autoStuck;
        HashSet<string> autoSolved;
        static readonly string[] AutoNames = { "Mossy Trail", "Frog Bog", "Crab Cove", "Glowshroom Caves", "Enchanted Forest", "Cinder Path", "Scorched Dunes", "Obsidian Bridges", "Ember Mines", "Magma Falls", "The Inferno Drake (on foot)" };

        void AutoKeys(UnityEngine.InputSystem.Keyboard kb)
        {
            if (kb == null) return;
            if (kb.bKey.wasPressedThisFrame) { if (auto) AutoStop("stopped"); else AutoBegin(false); }
            if (kb.digit0Key.wasPressedThisFrame && !FromLevel) { autoLines.Clear(); try { System.IO.File.WriteAllText(ReportPath, "World 1 autopilot run " + System.DateTime.Now + "\n"); } catch (System.Exception) { } autoLayoutIdx = 0; testLayout = 0; StartLevel(true); AutoBegin(true); }
        }

        void AutoBegin(bool all)
        {
            auto = true; autoAll = all; god = true; Time.timeScale = all ? 3f : 1f;
            autoHold = 0; autoAirJumps = 0; autoTimedOut = false; autoBestX = flex.X; autoStuckT = 0f; autoRunT = 0f;
            autoHits = new Dictionary<string, int>(); autoFalls = new Dictionary<string, int>(); autoStuck = new Dictionary<string, int>(); autoSolved = new HashSet<string>();
            Toast(all ? "Autopilot: all World 1 levels (0)" : "Autopilot on (B)");
        }

        void AutoStop(string why)
        {
            auto = false; autoAll = false; Time.timeScale = 1f; Toast("Autopilot off");
            if (why != null) Debug.Log("[Autopilot] " + why);
        }

        string ChunkAt(float x)
        {
            string name = "start";
            foreach (var c in map.chunkStarts) if (c.x <= x) name = c.name; else break;
            return name;
        }

        void AutoNote(string kind)
        {
            if (!auto) return;
            var d = kind == "hit" ? autoHits : kind == "fall" ? autoFalls : autoStuck;
            string c = ChunkAt(flex.X);
            d[c] = d.TryGetValue(c, out var n) ? n + 1 : 1;
        }

        static string Fmt(Dictionary<string, int> d)
        {
            if (d.Count == 0) return "0";
            int tot = 0; var sb = new StringBuilder();
            foreach (var kv in d) { tot += kv.Value; sb.Append(sb.Length > 0 ? ", " : "").Append(kv.Key).Append(kv.Value > 1 ? " x" + kv.Value : ""); }
            return tot + " (" + sb + ")";
        }

        /// <summary>Called from SimStep when the level ended (goal or game over).</summary>
        void AutoLevelEnded()
        {
            string name = AutoNames[Mathf.Clamp(testLayout, 0, 10)];
            string line = $"{name}: {(phase == Phase.Goal ? "GOAL" : autoTimedOut ? "OUT OF TIME" : "GAME OVER")} in {autoRunT:0} s, moths {moths}, hits {Fmt(autoHits)}, falls {Fmt(autoFalls)}, " +
                          $"bot stuck {Fmt(autoStuck)}, puzzles skipped {(autoSolved.Count == 0 ? "none" : string.Join(", ", autoSolved))}";
            autoLines.Add(line); Debug.Log("[Autopilot] " + line);
            try { System.IO.File.AppendAllText(ReportPath, line + "\n"); } catch (System.Exception) { }
            if (autoAll && autoLayoutIdx < 4)
            {
                autoLayoutIdx++; testLayout = autoLayoutIdx; StartLevel(true); AutoBegin(true);
                return;
            }
            AutoStop(autoAll ? "World 1 run finished" : null);
        }

        float SurfaceTop(float x, float y)
        {
            float best = float.NaN;
            foreach (var so in map.solids) if (map.IsSolid(so) && x > so.x && x < so.x + so.w && so.y >= y - 4f && (float.IsNaN(best) || so.y < best)) best = so.y;
            foreach (var o in map.oneWays) if (x > o.x && x < o.x + o.w && o.y >= y - 4f && (float.IsNaN(best) || o.y < best)) best = o.y;
            foreach (var m in map.movers) if (x > m.x && x < m.x + m.w && m.y >= y - 4f && (float.IsNaN(best) || m.y < best)) best = m.y;
            return best;
        }

        bool WallAhead(out float height)
        {
            height = 0f;
            foreach (var so in map.solids)
            {
                if (!map.IsSolid(so)) continue;
                if (so.x > flex.X + 6f && so.x < flex.X + 64f && so.y < flex.Y - 8f && so.y + so.h > flex.Y - 70f) height = Mathf.Max(height, flex.Y - so.y);
            }
            return height > 0f;
        }

        bool FoeAhead()
        {
            foreach (var b in map.beetles) if (b.alive && b.x - flex.X > 30f && b.x - flex.X < 110f && Mathf.Abs(b.y - flex.Y) < 50f) return true;
            foreach (var f in map.frogs) if (f.alive && f.x - flex.X > 30f && f.x - flex.X < 120f && Mathf.Abs(f.baseY - flex.Y) < 60f) return true;
            foreach (var o in map.owlets) if (o.alive && o.older && o.x - flex.X > 30f && o.x - flex.X < 120f && Mathf.Abs(o.hy - flex.Y) < 60f) return true;
            foreach (var w in map.waves) if (w.state == 1 && w.wx - flex.X > 0f && w.wx - flex.X < 130f) return true;
            foreach (var f in map.fireFoes) if (f.alive && f.kind != FireFoe.Kind.Spark && f.kind != FireFoe.Kind.BabyDragon && f.x - flex.X > 30f && f.x - flex.X < 120f && Mathf.Abs(f.y - flex.Y) < 60f) return true;
            foreach (var z in map.fireZones) if (z.kind != FireZone.Kind.Fall && (z.on || z.warn) && z.x - flex.X > 20f && z.x - flex.X < 110f) return true;
            foreach (var c in map.coconuts) if (c.alive && c.x - flex.X > 0f && c.x - flex.X < 90f && Mathf.Abs(c.y - flex.Y) < 40f) return true;
            return false;
        }

        /// <summary>The bot "skips" a puzzle it can't solve by solving it, and notes it in the report.</summary>
        void AutoPuzzles()
        {
            foreach (var p in map.puzzles)
                if (!p.solved && p.gate.x - flex.X < 160f && p.gate.x > flex.X) { p.boulder.x = p.plateX0 + 20f; p.boulder.y = map.groundY - p.boulder.h; autoSolved.Add("boulder gate"); }
            foreach (var p in map.shroomPuzzles)
                if (p.step < 4 && p.gate.x - flex.X < 160f && p.gate.x > flex.X) { p.step = 4; foreach (var m in p.sh) m.lit = true; autoSolved.Add("glowshroom door"); }
            foreach (var p in map.runePuzzles)
                if (!p.solved && p.door.x - flex.X < 160f && p.door.x > flex.X) { foreach (var r2 in p.runes) r2.lit = true; autoSolved.Add("rune door"); }
            foreach (var p in map.frogLogs)
                if (!p.solved && p.gate.x - flex.X < 90f && p.gate.x > flex.X && flex.OnGround)
                {
                    foreach (var f in p.frogs) if (!f.following) autoSolved.Add("frog log");
                    foreach (var f in p.frogs) if (!f.onLog) { f.onLog = f.following = true; f.slot = p.On - 1; f.jumpT = 0f; f.jx = f.x; f.jy = f.y; }
                }
            foreach (var r in map.fairyRings)
                if (!r.solved && r.gate.x - flex.X < 160f && r.gate.x > flex.X) { for (int i = 0; i < 3; i++) r.lit[i] = 9f; autoSolved.Add("fairy rings"); }
        }

        /// <summary>One sim step of the bot: returns the stick and queues jump press/release events.</summary>
        Vector2 AutoStep()
        {
            autoRunT += Dt;
            if (autoRunT > map.TimeLimit(240f) || timeLeft <= 0f) { autoTimedOut = true; phase = Phase.GameOver; return Vector2.zero; }
            AutoPuzzles();
            bool press = false, holdNow = autoHold > 0;
            if (autoHold > 0) { autoHold--; if (autoHold == 0) input.JumpEvents.Add(false); }

            if (flex.OnGround) autoAirJumps = 0;
            if (flex.SwingOn != null)
            {
                // Let go on the forward upswing.
                if (flex.SwingOn.th > 0.45f && flex.SwingOn.w > 0f && flex.SwingOn.age > 0.4f) { input.JumpEvents.Add(true); input.JumpEvents.Add(false); }
                return new Vector2(1f, 0f);
            }
            if (flex.Ride > 0f)
            {
                // Riding Nyx: stay a little above the highest ground ahead.
                float top = flex.Y;
                for (float dx = 0f; dx < 450f; dx += 30f) { float s = SurfaceTop(flex.X + dx, -2000f); if (!float.IsNaN(s)) top = Mathf.Min(top, s); }
                bool want = flex.Y > top - 120f;
                if (want && !holdNow) { input.JumpEvents.Add(true); autoHold = 6; }
                return new Vector2(1f, 0f);
            }
            var bogStick = AutoBog(holdNow);
            if (bogStick.HasValue) return bogStick.Value;
            var drakeStick = AutoDrake(holdNow);
            if (drakeStick.HasValue) return drakeStick.Value;
            var magmaStick = AutoMagma(holdNow);
            if (magmaStick.HasValue) return magmaStick.Value;
            if (!holdNow)
            {
                if (flex.OnGround)
                {
                    float ahead = SurfaceTop(flex.X + 55f, flex.Y);
                    bool gap = float.IsNaN(ahead) || ahead > flex.Y + 60f;
                    if (WallAhead(out float h)) { press = true; autoHold = h > 110f ? 22 : 14; }
                    else if (gap || FoeAhead()) { press = true; autoHold = gap ? 22 : 10; }
                }
                else
                {
                    bool falling = flex.VY > 60f;
                    float below = SurfaceTop(flex.X + 30f, flex.Y);
                    bool wallStill = WallAhead(out _);
                    bool nearAnchor = false;
                    if (flex.Silk > 0f) foreach (var a in map.anchors) { float dx = a.x - flex.X, dy = (flex.Y - 40f) - a.y; if (dx > -60f && dx < 240f && dy > 40f && dx * dx + dy * dy < 90000f) nearAnchor = true; }
                    if (nearAnchor) press = true;
                    else if (falling && autoAirJumps == 0 && (wallStill || float.IsNaN(below) || below > flex.Y + 150f)) { press = true; autoAirJumps++; autoHold = 14; }
                }
            }
            if (press) { input.JumpEvents.Add(true); if (autoHold == 0) input.JumpEvents.Add(false); }

            // Stuck watchdog: no progress for 2.5 s -> note it and move the bot to the next ground ahead.
            if (flex.X > autoBestX + 10f) { autoBestX = flex.X; autoStuckT = 0f; }
            else if ((autoStuckT += Dt) > 2.5f)
            {
                AutoNote("stuck");
                for (float x = flex.X + 80f; x < flex.X + 900f; x += 10f)
                {
                    float s = SurfaceTop(x, -2000f);
                    if (float.IsNaN(s) || s > map.groundY + 50f) continue;
                    flex.X = x + 20f; flex.Y = s - 1f; flex.VY = 0f; flex.VX = 0f; flex.Climb = null; flex.SwingOn = null; flex.SafeX = flex.X; flex.SafeY = flex.Y;
                    break;
                }
                autoBestX = flex.X; autoStuckT = 0f;
            }
            return new Vector2(1f, 0f);
        }

        void AutoGUI(float w)
        {
            if (!auto && autoLines.Count == 0) return;
            var sb = new StringBuilder(auto ? $"AUTOPILOT{(autoAll ? $"  level {autoLayoutIdx + 1}/5" : "")}  —  {ChunkAt(flex.X)}\n" : "AUTOPILOT REPORT (0 to run again)\n");
            foreach (var l in autoLines) sb.Append(l).Append('\n');
            GUI.Box(new Rect(16, 112, Mathf.Min(w - 32f, 900f), 24f + 34f * autoLines.Count), sb.ToString(), autoBox ??= new GUIStyle(GUI.skin.box) { fontSize = 11, alignment = TextAnchor.UpperLeft, wordWrap = true, normal = { textColor = Color.white } });
        }
        GUIStyle autoBox;
        static string ReportPath => System.IO.Path.Combine(Application.dataPath, "../Logs/autopilot.txt");   // Logs/ is git-ignored
    }
}
#endif
