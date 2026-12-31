using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Everything as big as Flex's knee or bigger is solid (claude/safe-houses-and-scope.md, step 1b): bushes, big leaves, rocks and glowing mushrooms of the open world,
    /// the trees and bushes of levels 1 and 2, posts, signs and statues. Grass, flowers, ferns and small shells stay soft. Also TURBO, Flex's sprint (step 4b), and Nyx
    /// flying round solid things while she follows him.
    /// </summary>
    public partial class RealmLevel
    {
        /// <summary>How thick (m) and how high a model is at size 1. leaf: stops feet, not shots, looks or the camera. flat: something to stand on.</summary>
        struct Body_ { public float r, high; public bool leaf, flat; public Body_(float r, float high, bool leaf = false, bool flat = false) { this.r = r; this.high = high; this.leaf = leaf; this.flat = flat; } }
        static readonly Dictionary<string, Body_> Bodies = new Dictionary<string, Body_>
        {
            { "Bush", new Body_(0.92f, 1.35f, true) }, { "BushGold", new Body_(0.92f, 1.3f, true) }, { "BushViolet", new Body_(0.92f, 1.3f, true) }, { "JungleLeaf", new Body_(0.85f, 0.75f, true) }, { "GlowCluster", new Body_(0.52f, 1.05f, true) }, { "Reeds", new Body_(0.36f, 2f, true) },
            { "Rock", new Body_(0.72f, 0.76f, true, true) }, { "Stump", new Body_(1.1f, 0.95f, true, true) }, { "Boulder", new Body_(2.0f, 2.4f, false, true) },
            { "Oak", new Body_(0.5f, 6f) }, { "OakLight", new Body_(0.46f, 5.5f) }, { "Pine", new Body_(0.45f, 8f) }, { "Palm", new Body_(0.42f, 5f) }, { "Jungle", new Body_(0.75f, 8f) }, { "ElderOlive", new Body_(1.45f, 14f) }, { "MoonBlue", new Body_(0.45f, 7f) }, { "MoonPurple", new Body_(0.5f, 7f) },
        };
        /// <summary>Makes a model solid where it stands. true if there is something now.</summary>
        bool Solid_(string model, Vector3 at, float size)
        {
            if (model.EndsWith("_Far")) model = model.Substring(0, model.Length - 4); if (!Bodies.TryGetValue(model, out var b) || b.high * size < 0.45f) return false; float r = b.r * size, top = at.y + b.high * size;
            if (Skirt(model, size)) solids.Add(new RealmLayout.Solid { x = at.x, z = at.z, r = 2.4f * size, y0 = at.y - 1f, y1 = at.y + 7f * size, leaf = true });
            if (b.flat) solids.Add(new RealmLayout.Deck { kind = "disc", x = at.x, z = at.z, y = top, y2 = top, a = r, b = r, thick = b.high * size + 0.8f, soft = b.leaf }); else solids.Add(new RealmLayout.Solid { x = at.x, z = at.z, r = r, y0 = at.y - 1f, y1 = top, leaf = b.leaf }); return true;
        }
        /// <summary>A small fir: its lowest branches are at the height of his head, so he can't go in under them.</summary>
        static bool Skirt(string model, float size) => size < 0.98f && (model == "Pine" || model == "MoonBlue");
        void LampPost(Vector3 p) => solids.Add(new RealmLayout.Solid { x = p.x, z = p.z, r = 0.16f, y0 = p.y - 1f, y1 = p.y + 2.4f, leaf = true });
        int bodiesOn, bodiesOff;
        /// <summary>The open world, once everything else stands: what has no body yet gets one. A bush in the way of something he has to reach is taken away.</summary>
        void SetUpBodies()
        {
            var keep = new List<Vector2>(); void Spot(Vector3 p) => keep.Add(new Vector2(p.x, p.z)); foreach (var l in lanterns) { Spot(LanternSpot(l)); Spot(new Vector3(l.area.lx, 0f, l.area.lz)); } keep.Add(new Vector2(map.start.x, map.start.z)); foreach (var d in new[] { doorIn, beachIn }) if (d != null) for (float z = -9f; z <= 1f; z += 2.5f) Spot(d.Spot(0f, 0f, z));
            foreach (var it in plants.loose)
            {
                var b = Bodies[it.kind]; var me = new Vector2(it.pos.x, it.pos.z); Vector3 p = it.pos + Vector3.up * 0.3f, q = p; if (it.kind == "Pine" || it.kind == "MoonBlue") { bool near = false; foreach (var k in keep) near |= (k - me).sqrMagnitude < Sq(2.4f * it.scale + 1.1f); if (!near) { solids.Add(new RealmLayout.Solid { x = p.x, z = p.z, r = 2.4f * it.scale, y0 = p.y - 1.3f, y1 = p.y + 7f * it.scale, leaf = true }); bodiesOn++; } else bodiesOff++; continue; }
                bool here = solids.Push(ref q, 0.1f, 0.6f) || b.flat && solids.Floor(p.x, p.z, p.y + 1f) > p.y + 0.25f; if (here) continue;
                bool inWay = false; foreach (var k in keep) if ((k - me).sqrMagnitude < Sq(b.r * it.scale + 1.1f)) { inWay = true; break; } if (inWay) { plants.Show(it, false); bodiesOff++; continue; } if (Solid_(it.kind, it.pos, it.scale)) bodiesOn++;
            }
            plants.loose.Clear();
            // Walls the scan found open (RealmScan.cs): castles, temple, cave mouth, door frames, huts.
            var more = Resources.Load<TextAsset>("Realm/MoreWalls"); if (more != null) { keep.Add(new Vector2(CaveDoorAt.x, CaveDoorAt.z)); var b = more.bytes; for (int i = 0; i + 16 <= b.Length; i += 16) { float x = System.BitConverter.ToSingle(b, i), z = System.BitConverter.ToSingle(b, i + 4), y0 = System.BitConverter.ToSingle(b, i + 8), y1 = System.BitConverter.ToSingle(b, i + 12); bool way = false; if (y0 < 500f) foreach (var k in keep) way |= (k - new Vector2(x, z)).sqrMagnitude < 1.5f; if (!way) solids.Add(new RealmLayout.Solid { x = x, z = z, r = 0.22f, y0 = y0 - 0.2f, y1 = y1, leaf = true }); } }
            // Posts, signs, towers.
            void Post(Vector3 p, float r, float high) => solids.Add(new RealmLayout.Solid { x = p.x, z = p.z, r = r, y0 = p.y - 1f, y1 = p.y + high, leaf = true });
            foreach (var s in sketches) if (s.view != null) Post(s.at, 0.34f, 1.2f); foreach (var l in looks) Post(l.at, 1.35f, 2.2f); for (int i = -1; i <= 1; i += 2) Post(bellAt + Quaternion.Euler(0f, Bearing(bellAt, Vector3.zero), 0f) * new Vector3(i * 1.75f, 0f, 0f), 0.25f, 3.5f);
        }
        static float Sq(float v) => v * v;

        /// <summary>Is this thing between the camera and Flex? Then it isn't drawn, so he can always be seen.</summary>
        bool Hides(Vector3 mid, float r)
        {
            Vector3 a = cam.transform.position, v = Me + Vector3.up * 1.1f - a; float l = v.sqrMagnitude; if (l < 0.01f) return false; float t = Vector3.Dot(mid - a, v) / l; if (t > 0.86f || t < -0.25f) return false; return (a + v * Mathf.Clamp01(t) - mid).sqrMagnitude < r * r;
        }
        readonly List<(Renderer r, Vector3 mid, float wide)> cloths = new List<(Renderer, Vector3, float)>();
        /// <summary>An umbrella he can walk under: the cloth bounces him from above.</summary>
        void Cloth(Transform v) { if (v == null) return; Vector3 p = v.position; cloths.Add((v.GetComponentInChildren<Renderer>(), p + Vector3.up * 3.3f, 2.4f)); solids.Add(new RealmLayout.Deck { kind = "disc", x = p.x, z = p.z, y = p.y + 3.5f, y2 = p.y + 3.5f, a = 2.4f, b = 2.4f, thick = 0.25f, bounce = BrollyUp, soft = true }); }
        /// <summary>Umbrella cloth between him and the camera goes away as long as it is in the way.</summary>
        void StepCloths() { foreach (var c in cloths) if (c.r != null) { bool on = !((c.mid - Me).sqrMagnitude < 400f && Hides(c.mid, c.wide)); if (c.r.enabled != on) c.r.enabled = on; } }

        // ---------------------------------------------------------------- Nyx flies round walls, rocks and trunks

        /// <summary>The pegs over the big shell's groove are solid until they break.</summary>
        readonly RealmLayout.Deck[] pegDecks = new RealmLayout.Deck[2];
        void NyxRound()
        {
            if (sideOn || gloomOn || shaftOn || ride != null) return; Vector3 p = nyxView.position, b = p - Vector3.up * 0.8f;
            if (place == Place.Beach && bigShell != null && bigShell.gameObject.activeInHierarchy)
            {
                Vector3 s = bigShell.position, d = p - s; if (d.sqrMagnitude < 16f) { Vector3 q = Quaternion.Inverse(bigShell.rotation) * d; float side = 2.5f - Mathf.Abs(q.x), out_ = 3.9f - new Vector2(q.y, q.z).magnitude; if (side > 0f && out_ > 0f) { if (out_ < side) { Vector2 o = new Vector2(q.y, q.z).normalized; if (o.sqrMagnitude < 0.1f) o = Vector2.right; q.y = o.x * 3.9f; q.z = o.y * 3.9f; } else q.x = 2.5f * (q.x < 0f ? -1f : 1f); p = s + bigShell.rotation * q; b = p - Vector3.up * 0.8f; } }
            }
            for (int i = 0; i < 2; i++) if (!solids.Push(ref b, 0.95f, 1.5f)) break; float floor = Mathf.Max(solids.Floor(b.x, b.z, b.y + 0.9f), 0f) + 0.55f; if (b.y < floor) b.y = floor; nyxView.position = b + Vector3.up * 0.8f;
        }
        /// <summary>Beside him: slowly when she is near, fast when a wall has held her up.</summary>
        float NyxCatch(Vector3 want) => 3.6f + Mathf.Clamp((nyxView.position - want).magnitude - 3f, 0f, 9f) * 0.9f;

        // ---------------------------------------------------------------- TURBO: Flex sprints as long as it is held

        const float TurboTimes = 1.6f, TurboAir = 1.35f, TurboMost = 17.5f; float turboT, turboDust, turboWind; bool turboPad;
        /// <summary>On foot in the open world and the 3D parts of the levels. Not next to the rolling shell and not on the run to the wave: those are timed to his normal speed.</summary>
        bool CanTurbo => mode == Mode.Walk && !Seated && !sideOn && !gloomOn && !shaftOn && !climbing && swing < 0 && slingNext == null && mount == null && calmT <= 0f && !(place == Place.Beach && (waveS == Wave_.Film || shellS == Big_Shell.Push && pushHeld));
        /// <summary>For the picture tour.</summary>
        bool holdTurbo; bool Turbo => turboT > 0f && mode == Mode.Walk; Vector2 TurboAt => new Vector2(W - 238f, H - 60f); const float TurboR = 28f;
        void StepTurbo(float dt)
        {
            if (!CanTurbo) { turboT = 0f; turboPad = false; walk.turbo = 1f; return; } bool still = input.Steer.sqrMagnitude < 0.05f; if (input.TurboPadPressed) turboPad = !turboPad; if (still) turboPad = false;
            bool was = Turbo; if ((input.Turbo || turboPad || holdTurbo) && !still) turboT = 0.3f; else turboT = walk.OnGround ? Mathf.Max(0f, turboT - dt) : turboT;      // the thumb may leave TURBO for JUMP: the speed stays until he has landed
            walk.turbo = !Turbo ? 1f : Mathf.Min(walk.OnGround ? TurboTimes : TurboAir, TurboMost / walk.runSpeed); if (!Turbo) return; if (!was) { fx.Play("Whoosh", 0.55f, 0.08f); turboWind = 0.5f; turboDust = 0f; }
            if ((turboWind -= dt) <= 0f) { turboWind = 0.85f; fx.Play("Wind", 0.3f, 0.12f, 0f); } if (!walk.OnGround || walk.Velocity.magnitude < 6f || (turboDust -= dt) > 0f) return; turboDust = 0.09f; Vector3 heel = walk.Position + Vector3.up * 0.12f - Dir_(bodyYaw) * 0.35f;
            if (walk.Position.y - (place == Place.Beach ? BeachRoute.O.y : 0f) >= 0f) fx.Burst(heel, place == Place.Beach ? new Color(1f, 0.92f, 0.7f) * 0.8f : new Color(0.8f, 0.75f, 0.55f) * 0.55f, 5, 1.7f, 0.24f, 0.4f); if (walk.Position.y - (place == Place.Beach ? BeachRoute.O.y : 0f) < 0f) fx.Burst(heel + Vector3.up * 0.3f, new Color(0.7f, 0.95f, 1f), 5, 2.4f, 0.2f, 0.35f);
        }
        float turboLean, turboView;
        /// <summary>He leans into it.</summary>
        float TurboLean(float dt) { turboLean = Mathf.MoveTowards(turboLean, Turbo && walk.OnGround && walk.Velocity.magnitude > 6f ? 11f : 0f, 60f * dt); turboView = Mathf.MoveTowards(turboView, Turbo ? 1f : 0f, 2.5f * dt); return turboLean; }
    }
}
