using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>Level 1, the second half, Hollow Tree Run: flying through the giant log with its forks, the termite nest on foot, the flight out while it breaks, and the clearing with the doors out. The tunnels are in TrailRoute.cs.</summary>
    public partial class RealmLevel
    {
        class Thorn { public Transform view; public Vector3 at, along; public float half; public bool gone, beam; public float drop; public Quaternion turn; } readonly List<Thorn> thorns = new List<Thorn>();
        Transform logEndL, logEndR; readonly List<GameObject> logOut = new List<GameObject>(); float crack = -1f;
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
            Knot("mouth", 0.75f, 70f); Knot("safeA", 0.3f, 300f); Knot("safeA", 0.65f, 40f); Knot("riskA", 0.6f, 30f); Knot("mid", 0.5f, 340f); Knot("run", 0.2f, 60f); Knot("run", 0.5f, 300f); Knot("run", 0.8f, 40f); Knot("lastL", 0.5f, 300f); Knot("lastR", 0.5f, 60f);
            // Sap that glows runs down the wall on the side with the treasure.
            void Sap(string tube, float u, float turn) { Vector3 p = OnWall(tube, u, turn, out var inn); var s = In(trailRoot, "SapDrip", TRP(p) + inn * 0.25f, Quaternion.LookRotation(inn), 1.6f, glowMat); Lamp_(p + inn * 2f, 9f, SapGold, 1f); var g = fx.Glow(s.transform, SapGold * 0.5f, 5f); g.transform.SetPositionAndRotation(TRP(p) + inn * 0.6f, Quaternion.LookRotation(-inn)); }
            foreach (float u in new[] { 0.14f, 0.24f, 0.34f }) { Sap("riskA", u, 75f); Sap("lastR", u, 75f); }
            // Thorns: half the tunnel is always open. Shoot them, or fly round.
            void Bar(string tube, float u, float turn, string model = "ThornBar") { var t = route.Get(tube); Vector3 p = OnWall(tube, u, turn, out var inn); int i = (int)(u * (t.r.Length - 1)); Vector3 f = (TrailRoute.Along(t, u + 0.02f) - TrailRoute.Along(t, u - 0.02f)).normalized, along = Vector3.Cross(inn, f).normalized; p += inn * (t.r[i] * 0.52f); var q = Quaternion.LookRotation(f, Vector3.Cross(f, along)); var h = new Thorn { at = TRP(p), along = along, half = 5.2f, turn = q, beam = model == "Splinter" }; h.view = In(trailRoot, model, h.at, q, 1f).transform; h.turn = h.view.rotation; thorns.Add(h); }
            Bar("mouth", 0.85f, 180f); Bar("safeA", 0.42f, 0f); Bar("safeA", 0.72f, 90f); Bar("riskA", 0.36f, 180f); Bar("riskA", 0.54f, 0f); Bar("riskA", 0.74f, 270f); Bar("run", 0.22f, 0f, "Splinter"); Bar("run", 0.42f, 90f, "Splinter"); Bar("run", 0.60f, 0f, "Splinter"); Bar("run", 0.80f, 270f, "Splinter"); Bar("lastL", 0.6f, 0f, "Splinter"); Bar("lastR", 0.45f, 180f, "Splinter"); Bar("lastR", 0.7f, 0f, "Splinter");
            void Line(string tube, float a, float b, int n) => Bits(n, u => TrailRoute.Along(route.Get(tube), Mathf.Lerp(a, b, u))); Line("mouth", 0.2f, 0.7f, 5); Line("safeA", 0.2f, 0.9f, 9); Line("riskA", 0.15f, 0.9f, 14); Line("mid", 0.2f, 0.8f, 4); Line("run", 0.1f, 0.95f, 14); Line("lastL", 0.2f, 0.9f, 6); Line("lastR", 0.2f, 0.9f, 9);
            Vector3 low = TrailRoute.Along(route.Get("riskA"), 0.63f) - Vector3.up * 2.2f; AddFind("SeaTreasure", low, 180f, 20, -1, true); AddFind("SeaTreasure", TrailRoute.Along(route.Get("lastR"), 0.6f) - Vector3.up * 2f, 200f, 25, -1, true);
            AirFoes(Critter.BabyOwl, 362f, 2); AirFoes(Critter.BabyOwl, 440f, 3); AirFoes(Critter.BabyOwl, 770f, 2);
            // Where Nyx sets him down: the tunnel closes to a crack.
            for (float z = 516f; z < 556f; z += 12f) Lamp_(TrailRoute.OnWay(z, 0f, 4f), 13f, Amber, 0.55f); foreach (var m in new[] { new Vector3(521f, 0.86f, 20f), new Vector3(531f, -0.85f, 70f), new Vector3(539f, 0.86f, 150f) }) { TrailRoute.Way(m.x, out _, out _, out float w); Vector3 p = TrailRoute.OnWay(m.x, m.y * w, -0.1f); In(trailRoot, "LightShroomC", TRP(p), Quaternion.Euler(0f, m.z, m.y > 0f ? 12f : -12f), 0.9f); Lamp_(p + new Vector3(-m.y * 1.2f, 2.2f, 0f), 9f, new Color(0.35f, 0.95f, 0.95f), 0.6f); } Bits(5, u => TrailRoute.OnWay(Mathf.Lerp(526f, 548f, u), 0f, 1.2f));
            Bits(8, u => TrailRoute.OnWay(Mathf.Lerp(974f, 1006f, u), Mathf.Sin(u * 8f) * 3f, 1.3f));
        }
        void ResetNest()
        {
            foreach (var h in thorns) { var t = h; t.drop = 0f; t.view.SetPositionAndRotation(t.at, t.turn); marks.Add(new Mark { pos = t.at, r = 2.2f, inside = true, live = () => !t.gone && mode == Mode.Fly, hit = (p, d) => { t.gone = true; t.view.gameObject.SetActive(false); fx.Play("Crack", 0.7f, 0.1f); fx.Burst(t.at, t.beam ? new Color(0.85f, 0.6f, 0.35f) : new Color(0.5f, 0.8f, 0.35f), 34, 5f, 0.4f, 0.7f); Moths(1, t.at); } }); } SplitLog(0f);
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
            if (l.z > 384f && l.z < 500f) Save_(0f, 11.6f, 374f, true);  if (l.z > 780f) { if (l.z > 860f) Save_(0f, 12f, 862f, true); }
            if (l.z > 366f && TellOnce(5)) { tip = "Two ways. Golden sap marks the narrow one with the treasure"; tipT = 5f; } if (l.z > 338f && l.z < 420f && TellOnce(6)) Say("Flex", "It's like a whole street in here."); if (l.z > 494f && l.z < 512f && TellOnce(7)) Say("Nyx", "It gets too narrow for me. You go first, on foot.");
            if (l.z > 508f && l.z < 545f && mode == Mode.Fly) { from = sim.Position; to = TL(0f, 4f + tuning.nyxParkHover, 522f); sim.Yaw = 0f; for (int i = beasts.Count - 1; i >= 0; i--) if (beasts[i].air) Forget(beasts[i]); Set(Mode.Landing); fx.Play("Flap", 0.7f); }
            if (l.z > 934f) FilmSunlight();
        }

        // ---------------------------------------------------------------- the nest, and the log breaking

        void StepLog(float dt, Vector3 l, bool foot, bool fly)
        {
            route.minZ = l.z < 800f ? 514f : 958f; route.maxZ = l.z < 800f ? 551f : 1015.5f; if (crack >= 0f) StepCrack(dt, l, fly);
            if (!foot || l.z > 800f) return; if (l.z > 514f && walk.OnGround) Save_(0f, 4f, 521f); if (l.z > 544f && inBlack == null) FilmSqueeze();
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
