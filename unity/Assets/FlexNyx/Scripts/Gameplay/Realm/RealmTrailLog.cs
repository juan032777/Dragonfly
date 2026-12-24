using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>Level 1, the second half, Hollow Tree Run: flying through the giant log with its forks, the termite nest on foot, the flight out while it breaks, and the clearing with the doors out. The tunnels are in TrailRoute.cs.</summary>
    public partial class RealmLevel
    {
        class Thorn { public Transform view; public Vector3 at, along; public float half; public bool gone, beam; public float drop; public Quaternion turn; } readonly List<Thorn> thorns = new List<Thorn>();
        Transform logEndL, logEndR, plugHole, moundView, pecker; Loose plug; RealmLayout.Deck moundWall; Lamp plugLamp; Transform plugShaft; readonly List<GameObject> logOut = new List<GameObject>(); float plugT = -1f, crack = -1f, woodT = -1f; bool nestTold, logMusic;
        static readonly Vector3 PlugAt = new Vector3(8.6f, 9.5f, 703.4f), PlugWay = new Vector3(-0.66f, -0.52f, -0.54f), MoundAt = new Vector3(2f, 5f, 707.5f), PeckAt = new Vector3(10.9f, 8.2f, 683f);
        static readonly Color Amber = new Color(1f, 0.66f, 0.30f), DayIn = new Color(1f, 0.93f, 0.70f), SapGold = new Color(1f, 0.62f, 0.12f);

        void Lamp_(Vector3 local, float reach, Color c, float power = 1f) => trailLamps.Add(new Lamp { pos = TRP(local), reach = reach, color = c, power = power });
        /// <summary>A place on the wall of a tunnel: u along it, turn 0 = the roof, 90 = right. Returns the spot and the way to the middle.</summary>
        Vector3 OnWall(string tube, float u, float turn, out Vector3 inward) { var t = route.Get(tube); Vector3 p = TrailRoute.Along(t, u), f = (TrailRoute.Along(t, u + 0.02f) - TrailRoute.Along(t, u - 0.02f)).normalized, side = Vector3.Cross(Vector3.up, f).normalized, up = Vector3.Cross(f, side), o = side * Mathf.Sin(turn * Mathf.Deg2Rad) + up * Mathf.Cos(turn * Mathf.Deg2Rad); inward = -o; int i = Mathf.Clamp((int)(u * (t.r.Length - 1)), 0, t.r.Length - 1); return p + o * (t.r[i] - 0.15f); }

        void BuildLog()
        {
            Put_("TrailLog", new Vector3(0f, 10f, TrailRoute.MouthZ)); Vector3 hinge = TRP(new Vector3(0f, -23f, 922f)); logEndL = new GameObject("Log end, left").transform; logEndR = new GameObject("Log end, right").transform; foreach (var h in new[] { logEndL, logEndR }) { h.SetParent(trailRoot.transform, false); h.position = hinge; } Put_("TrailLogEndL", new Vector3(0f, 10f, 922f)).SetParent(logEndL, true); Put_("TrailLogEndR", new Vector3(0f, 10f, 922f)).SetParent(logEndR, true); foreach (Transform t in trailRoot.transform) if (t.name == "Tunnel out") logOut.Add(t.gameObject);
            // Light: knot holes where the sun comes in, and warm lamps so you always see the wall in time.
            foreach (var t in route.tubes) { if (t.open || t.name == "window") continue; int n = Mathf.Max(1, Mathf.RoundToInt(t.at.Length * 2.6f / 26f)); for (int i = 0; i < n; i++) Lamp_(TrailRoute.Along(t, (i + 0.5f) / n) + Vector3.up * 2f, 22f, t.name.StartsWith("risk") ? new Color(1f, 0.72f, 0.36f) : Amber, 0.62f); }
            void Knot(string tube, float u, float turn) { Vector3 p = OnWall(tube, u, turn, out var inn); var k = In(trailRoot, "KnotHole", TRP(p) + inn * 0.3f, Quaternion.LookRotation(inn), 1.5f); Lamp_(p + inn * 3f, 15f, DayIn, 1.1f); var g = fx.Glow(k.transform, DayIn * 0.55f, 9f); g.transform.SetPositionAndRotation(TRP(p) + inn * 0.8f, Quaternion.LookRotation(-inn)); }
            Knot("mouth", 0.75f, 70f); Knot("safeA", 0.3f, 300f); Knot("safeA", 0.65f, 40f); Knot("riskA", 0.6f, 30f); Knot("mid", 0.5f, 340f); Knot("safeB", 0.3f, 60f); Knot("safeB", 0.75f, 290f); Knot("riskB", 0.25f, 320f); Knot("run", 0.2f, 60f); Knot("run", 0.5f, 300f); Knot("run", 0.8f, 40f); Knot("lastL", 0.5f, 300f); Knot("lastR", 0.5f, 60f);
            // Sap that glows runs down the wall on the side with the treasure.
            void Sap(string tube, float u, float turn) { Vector3 p = OnWall(tube, u, turn, out var inn); var s = In(trailRoot, "SapDrip", TRP(p) + inn * 0.25f, Quaternion.LookRotation(inn), 1.6f, glowMat); Lamp_(p + inn * 2f, 9f, SapGold, 1f); var g = fx.Glow(s.transform, SapGold * 0.5f, 5f); g.transform.SetPositionAndRotation(TRP(p) + inn * 0.6f, Quaternion.LookRotation(-inn)); }
            foreach (float u in new[] { 0.14f, 0.24f, 0.34f }) { Sap("riskA", u, 75f); Sap("riskB", u, 285f); Sap("lastR", u, 75f); }
            // Thorns: half the tunnel is always open. Shoot them, or fly round.
            void Bar(string tube, float u, float turn, string model = "ThornBar") { var t = route.Get(tube); Vector3 p = OnWall(tube, u, turn, out var inn); int i = (int)(u * (t.r.Length - 1)); Vector3 f = (TrailRoute.Along(t, u + 0.02f) - TrailRoute.Along(t, u - 0.02f)).normalized, along = Vector3.Cross(inn, f).normalized; p += inn * (t.r[i] * 0.52f); var q = Quaternion.LookRotation(f, Vector3.Cross(f, along)); var h = new Thorn { at = TRP(p), along = along, half = 5.2f, turn = q, beam = model == "Splinter" }; h.view = In(trailRoot, model, h.at, q, 1f).transform; h.turn = h.view.rotation; thorns.Add(h); }
            Bar("mouth", 0.85f, 180f); Bar("safeA", 0.42f, 0f); Bar("safeA", 0.72f, 90f); Bar("riskA", 0.36f, 180f); Bar("riskA", 0.54f, 0f); Bar("riskA", 0.74f, 270f); Bar("safeB", 0.34f, 180f); Bar("safeB", 0.62f, 90f); Bar("riskB", 0.30f, 0f); Bar("riskB", 0.52f, 180f); Bar("riskB", 0.74f, 90f); Bar("run", 0.22f, 0f, "Splinter"); Bar("run", 0.42f, 90f, "Splinter"); Bar("run", 0.60f, 0f, "Splinter"); Bar("run", 0.80f, 270f, "Splinter"); Bar("lastL", 0.6f, 0f, "Splinter"); Bar("lastR", 0.45f, 180f, "Splinter"); Bar("lastR", 0.7f, 0f, "Splinter");
            void Line(string tube, float a, float b, int n) => Bits(n, u => TrailRoute.Along(route.Get(tube), Mathf.Lerp(a, b, u))); Line("mouth", 0.2f, 0.7f, 5); Line("safeA", 0.2f, 0.9f, 9); Line("riskA", 0.15f, 0.9f, 14); Line("mid", 0.2f, 0.8f, 4); Line("safeB", 0.2f, 0.9f, 9); Line("riskB", 0.15f, 0.9f, 14); Line("run", 0.1f, 0.95f, 14); Line("lastL", 0.2f, 0.9f, 6); Line("lastR", 0.2f, 0.9f, 9);
            Vector3 low = TrailRoute.Along(route.Get("riskA"), 0.63f) - Vector3.up * 2.2f; AddFind("Carving", low, 180f, 10, 2); AddFind("SeaTreasure", TrailRoute.Along(route.Get("riskB"), 0.62f) - Vector3.up * 2f, 160f, 20, -1, true); AddFind("SeaTreasure", TrailRoute.Along(route.Get("lastR"), 0.6f) - Vector3.up * 2f, 200f, 25, -1, true);
            AirFoes(Critter.BabyOwl, 362f, 2); AirFoes(Critter.BabyOwl, 484f, 3); AirFoes(Critter.BabyOwl, 556f, 2); AirFoes(Critter.BabyOwl, 770f, 2);
            // The nest.
            for (float z = 622f; z < 726f; z += 13f) { Vector3 p = TrailRoute.OnWay(z, 0f, 4.4f); Lamp_(p, 13f, Amber, 0.5f); }
            foreach (var m in new[] { new Vector4(648f, -5f, 1.1f, 20f), new Vector4(657f, 5.5f, 1.4f, 80f), new Vector4(690f, -4.5f, 1.2f, 140f), new Vector4(702f, -6.5f, 1.5f, 200f), new Vector4(659f, -6.5f, 0.8f, 260f) }) Put_("TermiteMound", TrailRoute.OnWay(m.x, m.y), m.w, m.z); foreach (var m in new[] { new Vector3(630f, 0.86f, 20f), new Vector3(645f, -0.85f, 70f), new Vector3(660f, 0.9f, 150f), new Vector3(671f, -0.86f, 220f), new Vector3(686f, 0.85f, 10f), new Vector3(694f, -0.86f, 90f), new Vector3(710f, 0.84f, 200f), new Vector3(716f, -0.84f, 300f) }) { TrailRoute.Way(m.x, out _, out _, out float w); Vector3 p = TrailRoute.OnWay(m.x, m.y * w, -0.1f); In(trailRoot, "LightShroomC", TRP(p), Quaternion.Euler(0f, m.z, m.y > 0f ? 12f : -12f), 0.9f, glowMat); Lamp_(p + new Vector3(-m.y * 1.2f, 2.2f, 0f), 9f, new Color(0.35f, 0.95f, 0.95f), 0.95f); } 
            moundView = Put_("TermiteMound", MoundAt, 40f, 2.6f); moundWall = Step_("box", MoundAt.x, MoundAt.z, MoundAt.y + 6f, 6f, 1.4f, 7f); trailDecks.Remove(moundWall);
            plugHole = In(trailRoot, "KnotHole", TRP(PlugAt) - PlugWay * 0.7f, Quaternion.LookRotation(PlugWay), 2.4f).transform; plugShaft = fx.Glow(plugHole, DayIn, 16f).transform; plugShaft.SetPositionAndRotation(TRP(PlugAt) + PlugWay * 0.8f, Quaternion.LookRotation(-PlugWay)); plugLamp = new Lamp { pos = TRP(PlugAt) + PlugWay * 4f, reach = 22f, color = DayIn, power = 0f }; trailLamps.Add(plugLamp);
            pecker = new GameObject("Woodpecker").transform; pecker.SetParent(trailRoot.transform, false); pecker.SetPositionAndRotation(TRP(PeckAt), Quaternion.Euler(0f, 250f, 0f)); var wp = In(trailRoot, "Woodpecker", TRP(PeckAt), Quaternion.Euler(0f, 250f, 0f), 1.5f); wp.transform.SetParent(pecker, true); wp.name = "bird"; Lamp_(PeckAt + new Vector3(-3f, 0f, -1f), 9f, DayIn, 0.7f);
            Bits(10, u => TrailRoute.OnWay(Mathf.Lerp(628f, 690f, u), Mathf.Sin(u * 11f) * 1.5f, 1.2f)); Bits(4, u => TrailRoute.OnWay(Mathf.Lerp(710f, 719f, u), 0f, 1.2f));
            Dangle(TrailRoute.OnWay(637f, -1f), 5.6f); Dangle(TrailRoute.OnWay(653f, 3f), 7.5f); Dangle(TrailRoute.OnWay(672f, -1.5f), 5.6f); Dangle(TrailRoute.OnWay(681f, 1.5f), 5.6f); Foes(Critter.Termite, 638f, TrailRoute.OnWay(651f, -4f), TrailRoute.OnWay(655f, 3f), TrailRoute.OnWay(657f, -1f)); Foes(Critter.Termite, 660f, TrailRoute.OnWay(674f, 1f), TrailRoute.OnWay(676f, -1.5f)); Foes(Critter.Termite, 684f, TrailRoute.OnWay(696f, 3f), TrailRoute.OnWay(699f, -3f), TrailRoute.OnWay(702f, 1f), TrailRoute.OnWay(701f, 5f));
            Bits(8, u => TrailRoute.OnWay(Mathf.Lerp(974f, 1006f, u), Mathf.Sin(u * 8f) * 3f, 1.3f));
        }
        void ResetNest()
        {
            plugT = -1f; plugHole.gameObject.SetActive(false); plugLamp.power = 0f; moundView.localScale = Vector3.one * moundView.localScale.magnitude / 1.7320508f; moundView.gameObject.SetActive(true); moundView.position = TRP(MoundAt); if (!walls.Contains(moundWall)) { solids.Add(moundWall); walls.Add(moundWall); } plug = AddLoose("WoodPlug", TRP(PlugAt), 0.8f, 1.5f, false, true); plug.view.rotation = Quaternion.LookRotation(PlugWay) * props.Get("WoodPlug").transform.localRotation;
            foreach (var h in thorns) { var t = h; t.drop = 0f; t.view.SetPositionAndRotation(t.at, t.turn); marks.Add(new Mark { pos = t.at, r = 2.2f, inside = true, live = () => !t.gone && mode == Mode.Fly, hit = (p, d) => { t.gone = true; t.view.gameObject.SetActive(false); fx.Play("Crack", 0.7f, 0.1f); fx.Burst(t.at, t.beam ? new Color(0.85f, 0.6f, 0.35f) : new Color(0.5f, 0.8f, 0.35f), 34, 5f, 0.4f, 0.7f); Moths(1, t.at); } }); } SplitLog(0f); pecker.gameObject.SetActive(false); woodT = -1f;
        }

        // ---------------------------------------------------------------- flying in the log

        /// <summary>In the tunnels the camera stays behind Nyx by sliding along the wall, never by jumping close.</summary>
        void TunnelCamera(Vector3 want, Vector3 look, float quick, float dt)
        {
            camPos = Vector3.Lerp(camPos, want, 1f - Mathf.Exp(-quick * 1.3f * dt)); Vector3 back = camPos - sim.Position; if (back.magnitude > 9.5f) camPos = sim.Position + back.normalized * 9.5f; Vector3 p = camPos - TrailRoute.O; route.Outside(p, out var m, out float r); float most = r * 0.84f - 0.75f; Vector3 d = p - m; if (d.magnitude > most) camPos = TRP(m + d.normalized * most);
            // The dividing wall of a fork must never come between them.
            for (int i = 1; i < 8; i++) { Vector3 q = Vector3.Lerp(sim.Position, camPos, i / 8f); if (route.Outside(q - TrailRoute.O, out _, out _) > -0.6f) { camPos = Vector3.Lerp(sim.Position, camPos, Mathf.Max(0.45f, (i - 1) / 8f)); break; } }
            cam.transform.SetPositionAndRotation(camPos + (shake > 0f ? new Vector3(Mathf.Sin(Time.time * 61f), Mathf.Sin(Time.time * 53f + 1f), 0f) * 0.12f * shake : Vector3.zero), Quaternion.LookRotation(look - camPos));
        }

        float bumpT, forkTold;
        void StepLogFlight(float dt, Vector3 l)
        {
            if (inBlack != null) return; route.Choose(l.z, l.x + input.Steer.x * 5f); Vector3 p = l; float o = route.Outside(p, out var mid, out float r); Vector3 dir = route.WayAlong(p); if (bumpT > 0f) bumpT -= dt; float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg, off = Mathf.DeltaAngle(yaw, sim.Yaw), slope = Mathf.Asin(Mathf.Clamp(dir.y, -1f, 1f)) * Mathf.Rad2Deg;
            // Nyx keeps to the tunnel by herself a little; the thumb decides the rest. She never turns round.
            float ease = input.Steer.sqrMagnitude < 0.03f ? 60f : 16f; sim.Yaw = Mathf.MoveTowardsAngle(sim.Yaw, yaw, ease * dt); if (input.Steer.sqrMagnitude < 0.03f) sim.Pitch = Mathf.MoveTowards(sim.Pitch, slope + Mathf.Clamp((mid.y - p.y) * 3f, -14f, 14f), 50f * dt); if (Mathf.Abs(off) > 58f) sim.Yaw = yaw + Mathf.Sign(off) * 58f;
            if (o > -1.5f) { Vector3 n = (mid - p).normalized; sim.Position = Vector3.MoveTowards(sim.Position, TRP(mid - n * (r - 1.5f)), Mathf.Max(22f * dt, o > 0.5f ? 40f * dt : 0f)); Vector3 f = Vector3.Slerp(sim.Forward, (dir * 1.6f + n).normalized, 1f - Mathf.Exp(-7f * dt)); sim.Yaw = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg; sim.Pitch = Mathf.Asin(Mathf.Clamp(f.y, -1f, 1f)) * Mathf.Rad2Deg; if (bumpT <= 0f) { bumpT = 0.5f; fx.Play("Pop", 0.35f, 0.2f); fx.Burst(TRP(mid - n * r), new Color(0.7f, 0.5f, 0.3f), 10, 3f, 0.25f, 0.4f); } }
            foreach (var b in beasts) if (b.air) { Vector3 q = b.pos - TrailRoute.O; if (route.Outside(q, out var m, out float w) > -0.8f) b.pos = TRP(m + (q - m).normalized * (w - 0.8f)); }
            foreach (var t in thorns)
            {
                if (t.gone) continue; Vector3 d = sim.Position - t.at; if (Mathf.Abs(d.z) > 60f) continue; if (t.beam) { if (d.z > -34f) t.drop = Mathf.Min(1f, t.drop + dt * 1.6f); float k = 1f - t.drop; t.view.SetPositionAndRotation(t.at + Vector3.up * k * k * 7f, Quaternion.Euler(0f, 0f, 60f * k) * t.turn); if (t.drop < 0.7f) continue; }
                float a = Mathf.Clamp(Vector3.Dot(d, t.along), -t.half, t.half); if ((d - t.along * a).sqrMagnitude < 1.5f * 1.5f) { if (safeT <= 0f) { Hurt(t.beam ? "Ouch! Falling wood" : "Ouch! Thorns"); if (inBlack != null) return; } }
            }
            if (Mathf.Repeat(Time.time, 0.2f) < dt) fx.Mote(sim.Position + sim.Forward * Random.Range(10f, 26f) + Random.insideUnitSphere * 5f, Vector3.down * 0.3f, new Color(1f, 0.85f, 0.55f), 0.16f, 2f);
            if (l.z > 384f && l.z < 500f) Save_(0f, 11.6f, 374f, true); if (l.z > 486f && l.z < 560f) Save_(3f, 11f, 488f, true); if (l.z > 780f) { if (l.z > 860f) Save_(0f, 12f, 862f, true); }
            if (l.z > 366f && TellOnce(5)) { tip = "Two ways. Golden sap marks the narrow one with the treasure"; tipT = 5f; } if (l.z > 338f && l.z < 420f && TellOnce(6)) Say("Flex", "It's like a whole street in here."); if (l.z > 592f && l.z < 612f && TellOnce(7)) Say("Nyx", "It gets too narrow for me. You go first, on foot.");
            if (l.z > 608f && l.z < 640f && mode == Mode.Fly) { from = sim.Position; to = TL(0f, 4f + tuning.nyxParkHover, 623f); sim.Yaw = 0f; for (int i = beasts.Count - 1; i >= 0; i--) if (beasts[i].air) Forget(beasts[i]); Set(Mode.Landing); fx.Play("Flap", 0.7f); }
            if (l.z > 934f) FilmSunlight();
        }

        // ---------------------------------------------------------------- the nest, and the log breaking

        void StepLog(float dt, Vector3 l, bool foot, bool fly)
        {
            route.minZ = l.z < 800f ? 618.5f : 958f; route.maxZ = l.z < 800f ? 722f : 1015.5f; if (crack >= 0f) StepCrack(dt, l, fly);
            if (!foot || l.z > 800f) return; if (l.z > 619f && walk.OnGround) { Save_(0f, 4f, 624f); if (l.z > 654f) Save_(TrailRoute.OnWay(656f).x, 4.4f, 656f); if (l.z > 690f) Save_(TrailRoute.OnWay(690f).x, 5f, 690f); }
            if (l.z > 626f && !nestTold) { nestTold = true; Say("Flex", "Something is chewing. A lot of somethings."); } if (l.z > 672f && woodT < 0f) woodT = 0f; StepPecker(dt); if (l.z > 690f && plugT < 0f && TellOnce(8)) { Say("Nyx", "Termites can't stand the sun. See that wooden plug, up ahead on the right?"); tip = "BEAM pulls the plug"; tipT = 9f; }
            if (plugT < 0f)
            {
                if (load == plug && load != null || (plug.pos - TRP(PlugAt)).sqrMagnitude > 1f) { plugT = 0f; plugHole.gameObject.SetActive(true); fx.Play("Pop", 1f); fx.Play("Boom", 0.6f); fx.Play("Star", 0.9f); shake = 0.6f; Big("Sunlight!"); fx.Burst(TRP(PlugAt), DayIn, 80, 9f, 0.5f, 1.2f); }
                // As long as it is dark they keep coming, a few at a time.
                else if (l.z > 690f && Mathf.Repeat(Time.time, 5f) < dt && beasts.Count < 3) { var b = AddBeast(Critter.Termite, TRP(TrailRoute.OnWay(703f, Random.Range(-5f, 5f))), null); b.life = 9999f; b.wait = 1f; fx.Burst(b.pos + Vector3.up * 0.4f, new Color(0.8f, 0.6f, 0.4f), 14, 3f, 0.25f, 0.5f); }
                return;
            }
            float was = plugT; plugT += dt; plugLamp.power = Mathf.Min(0.75f, plugT * 1.5f); if (Mathf.Repeat(Time.time, 0.06f) < dt) fx.Mote(TRP(PlugAt) + PlugWay * Random.Range(1f, 11f) + Random.insideUnitSphere * 1.6f, PlugWay * 0.7f, DayIn, 0.22f, 1.6f);
            for (int i = beasts.Count - 1; i >= 0; i--) { var b = beasts[i]; if (b.kind != Critter.Termite && b.kind != Critter.Spider) continue; Vector3 away = b.pos - TRP(PlugAt); away.y = 0f; b.doing = Doing.Calm; b.wait = 3f; b.pos += away.normalized * 9f * dt; b.yaw = Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg; if (plugT > 1.8f) { fx.Burst(b.pos + Vector3.up * 0.3f, new Color(0.8f, 0.6f, 0.4f), 12, 2f, 0.25f, 0.5f); Forget(b); } }
            if (plugT > 1.4f && walls.Contains(moundWall)) { Unwall(moundWall); fx.Play("Crack", 1f); shake = 0.8f; for (int i = 0; i < 8; i++) Smoke(TRP(MoundAt) + new Vector3(Random.Range(-3f, 3f), Random.Range(0f, 3f), 0f), Vector3.up, 2.4f, 1.6f); Say("Nyx", "They're running! And... did the wall just crack?"); } if (plugT > 1.4f) { moundView.position = TRP(MoundAt) - Vector3.up * (plugT - 1.4f) * 7f; moundView.gameObject.SetActive(plugT < 3.2f); }
            if (plugT > 2f && Mathf.Repeat(plugT, 0.9f) < dt) { shake = 0.4f; fx.Play("Crack", 0.4f, 0.2f); Smoke(Me + new Vector3(Random.Range(-4f, 4f), 5f, Random.Range(-2f, 7f)), Vector3.down, 1.4f, 1.2f); } if (l.z > 716.5f && walk.OnGround) FilmCrack();
        }
        /// <summary>A sleepy woodpecker knocks through the wall, sees what is going on in here, and slowly backs out.</summary>
        void StepPecker(float dt)
        {
            if (woodT < 0f || woodT > 9f) return; float t = woodT; woodT += dt; Vector3 back = pecker.rotation * Vector3.back; float outBy = t < 1.3f ? 2.2f + 0.35f * Mathf.Abs(Mathf.Sin(t * 14f)) : t < 1.6f ? Mathf.Lerp(2.2f, 0f, (t - 1.3f) / 0.3f) : t < 4.4f ? 0f : Mathf.Lerp(0f, 3.4f, (t - 4.4f) / 2.6f); if (t < 1.3f && Mathf.Repeat(t, 0.22f) < dt) { fx.Play("Ting", 0.6f, 0.05f); fx.Play("Crack", 0.25f, 0.2f); fx.Burst(pecker.position, new Color(0.85f, 0.6f, 0.35f), 6, 2.5f, 0.2f, 0.4f); } if (t < 1.6f && woodT >= 1.6f) { fx.Play("Pop", 0.9f); fx.Burst(pecker.position, new Color(0.85f, 0.6f, 0.35f), 30, 4f, 0.3f, 0.7f); }
            pecker.gameObject.SetActive(t > 1.3f && t < 7f); if (pecker.childCount == 0) return; pecker.position = TRP(PeckAt) + back * outBy; float look = t < 1.9f ? 0f : t < 3f ? -26f * Mathf.Sin((t - 1.9f) * 2.6f) : t < 4.4f ? 20f * Mathf.Sin((t - 3f) * 2.4f) : 0f; pecker.rotation = Quaternion.Euler(0f, 250f + look, 0f); if (t < 4.4f && woodT >= 4.4f) Say("Flex", "...He saw everything he needed to see.");
        }
        void StartCrack() { crack = Mathf.Max(712f, point.at.z - TrailRoute.O.z - 34f); if (thorns != null) foreach (var t in thorns) if (t.beam && t.at.z > TrailRoute.O.z + crack) { t.gone = false; t.drop = 0f; t.view.gameObject.SetActive(true); } }
        /// <summary>The log closes behind them: always close, never unfair.</summary>
        void StepCrack(float dt, Vector3 l, bool fly)
        {
            if (!fly) return; float gap = l.z - crack; crack += dt * (gap > 46f ? 24f : gap > 24f ? 13.5f : 10.5f) * Difficulty.Of(0.9f, 1f, 1.06f); shake = Mathf.Max(shake, Mathf.InverseLerp(40f, 8f, gap) * 0.6f); if (Mathf.Repeat(Time.time, 0.12f) < dt) { Vector3 p = new Vector3(0f, 0f, crack + Random.Range(0f, 8f)); route.Outside(new Vector3(l.x, l.y, crack + 4f), out var m, out float r); fx.Burst(TRP(m) + Random.insideUnitSphere * r, new Color(0.85f, 0.6f, 0.35f), 14, 6f, 0.6f, 0.9f); Smoke(TRP(m) + Random.insideUnitSphere * r * 0.8f, Vector3.forward * 5f, 4.5f, 1.3f); Smoke(sim.Position + sim.Forward * Random.Range(14f, 40f) + Vector3.up * 5f, Vector3.down * 4f, 1.6f, 0.9f); fx.Burst(sim.Position + sim.Forward * Random.Range(16f, 34f) + new Vector3(Random.Range(-4f, 4f), 5f, 0f), new Color(0.75f, 0.5f, 0.3f), 8, 3f, 0.7f, 1f); }
            if (Mathf.Repeat(Time.time, 1.1f) < dt) { fx.Play("Crack", 0.7f, 0.2f); fx.Play("Boom", 0.35f, 0.2f); } if (gap < 5f) { crack = l.z - 26f; sim.Speed = tuning.cruiseSpeed * 1.7f; Hurt("Go, go, go!"); }
        }
        void SplitLog(float k) { logEndL.rotation = Quaternion.Euler(0f, 0f, 38f * k); logEndR.rotation = Quaternion.Euler(0f, 0f, -38f * k); foreach (var g in logOut) g.SetActive(k <= 0f); }

        // ---------------------------------------------------------------- the clearing

        void StepClearing(float dt, Vector3 l, bool foot)
        {
            if (endT < 0f && l.z > 996f && foot) { endT = 0f; fx.Play("Chime", 1f); } if (endT >= 0f && !inOut.lit) { endT += dt; if (Mathf.Repeat(endT, 0.05f) < dt) { Vector3 to = inOut.Spot(Random.Range(-4f, 4f), Random.Range(1f, 9f), -1f); fx.Mote(to + new Vector3(Random.Range(-3f, 3f), 3f, -4f), new Vector3(0f, -2f, 3f), new Color(0.85f, 0.75f, 1f), 0.5f, 1.2f); } DoorGlow(inOut, Mathf.Clamp01(endT - 0.4f)); if (endT > 1.6f) { Light(inOut, true); fx.Play("LevelStart", 0.9f); fx.Burst(inOut.Spot(0f, 5f, -1f), new Color(0.4f, 1f, 0.55f), 70, 7f, 0.4f, 1.1f); } }
            StepDoors(inOut, dt, Vector3.Distance(Me, inOut.at)); if (foot && inOut.lit && l.z > TrailRoute.DoorZ + 0.8f && Mathf.Abs(l.x) < 3.4f) FinishTrail();
        }
    }
}
