using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The same land after dark. Moths sleep and fireflies come out (they count like moths, and a few of them follow Flex to wake sleeping flowers
    /// and the Old Tree), glowing butterflies wander about, day creatures snore. The creatures themselves are in RealmCritters.cs (NightLocals),
    /// the fox and the forest folk in RealmFolk.cs, the waterfall in RealmFalls.cs.
    /// </summary>
    public partial class RealmLevel
    {
        const int OldTree = 9; static readonly Color FlyGold = new Color(1f, 0.86f, 0.36f);

        void SetUpNight()
        {
            flyMat = new Material(Resources.Load<Material>("Realm/RealmFly")) { enableInstancing = true }; flyMesh = new Mesh { name = "Firefly", vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(-0.5f, 0.5f), new Vector3(0.5f, 0.5f), new Vector3(0.5f, -0.5f) }, triangles = new[] { 0, 1, 2, 0, 2, 3 } }; flyMesh.bounds = new Bounds(Vector3.zero, Vector3.one * 10f);
            RealmPlants.Get(props, "FlyWing", out wingMesh, out wingLocal); SetUpFlies(); SetUpBuds(); SetUpFolk(); SetUpFalls(); plants.hidden = Night ? "Moth" : null; night = NightNumber;
        }
        int night;

        /// <summary>Sunset or sunrise: one half of the forest goes to bed, the other half gets up.</summary>
        void ShiftChange()
        {
            plants.hidden = Night ? "Moth" : null; if (Night) { night = NightNumber; caught.Clear(); foxWait = 40f; trickWait = 75f; foreach (var b in buds) if (b.awake) SetBud(b, false); } jar = 0;
            foreach (var b in beasts) { if (b.nest != null) b.nest.here = false; b.nest = null; if (Sorts[(int)b.kind].way == Way.Air) { b.doing = Doing.Leave; b.t = 0f; } else b.asleep = true; }
            foreach (var g in greys.all) if (g.group == 101 && g.state == Grey.State.Patrol) g.asleep = Night; if (!Night) FolkGoHome();
        }

        /// <summary>A little z floats up from somebody asleep.</summary>
        void Zzz(Vector3 at, float dt, float offset) { float t = Time.time * 0.8f + offset; if ((int)t != (int)(t - dt * 0.8f)) { var z = zs[zNext++ % zs.Length]; z.at = at + new Vector3(0.15f, 0f, 0f); z.t = 2.4f; } }
        class Z { public Vector3 at; public float t; } readonly Z[] zs = { new Z(), new Z(), new Z(), new Z(), new Z(), new Z(), new Z(), new Z(), new Z(), new Z(), new Z(), new Z() }; int zNext;
        void ZHud(float w, float h) { GUI.color = Color.white; foreach (var z in zs) { if (z.t <= 0f) continue; Vector3 p = z.at + new Vector3(Mathf.Sin(z.t * 2.4f) * 0.12f, (2.4f - z.t) * 0.42f, 0f), v = cam.WorldToViewportPoint(p); if (v.z < 1f || v.z > 32f) continue; button.fontSize = Mathf.Clamp(Mathf.RoundToInt((150f + 50f * (2.4f - z.t)) / (v.z + 3f)), 8, 26); Label(new Rect(v.x * w - 15f, (1f - v.y) * h - 15f, 30f, 30f), "z", button, new Color(0.86f, 0.92f, 1f), Mathf.Clamp01(z.t) * 0.9f); } }

        // ---------------------------------------------------------------- fireflies

        struct Firefly { public Vector3 at; public float size; }
        readonly List<Firefly> flies = new List<Firefly>(); readonly HashSet<int> caught = new HashSet<int>(); readonly Matrix4x4[] flyM = new Matrix4x4[420]; Material flyMat; Mesh flyMesh; int jar; bool toldFlies; const int JarMost = 12;

        /// <summary>Swarms of six beside the paths, near water and round everything that only happens at night. The same places every night; what you catch is back the next night.</summary>
        void SetUpFlies()
        {
            var r = new System.Random(31); float R(float a, float b) => a + (b - a) * (float)r.NextDouble();
            void Swarm(Vector3 c, int n, float wide) { for (int i = 0; i < n; i++) { float a = R(0f, 6.283f), q = wide * Mathf.Sqrt(R(0f, 1f)), x = c.x + Mathf.Cos(a) * q, z = c.z + Mathf.Sin(a) * q, y = Mathf.Max(solids.Ground(x, z), 0f); flies.Add(new Firefly { at = new Vector3(x, y + R(0.8f, 2.3f), z), size = R(0.8f, 1.25f) }); } }
            for (int i = 0; i < moths.Count; i += 4) { var m = moths[i].pos; if (m.y - solids.Ground(m.x, m.z) > 3f) continue; float a = R(0f, 6.283f); Swarm(m + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * R(1f, 6f), 6, 3.6f); }
            foreach (var t in talkers) if (t.i == OldTree) Swarm(t.pos, 9, 9f); if (map.night == null) return; foreach (var b in map.night.buds) Swarm(new Vector3(b.x + R(-7f, 7f), 0f, b.z + R(-7f, 7f)), 8, 5f); Swarm(new Vector3(map.night.folk.x, 0f, map.night.folk.z), 14, 9f); Swarm(FallsSpot(0f, -13f), 14, 13f);
        }

        void StepFlies(Vector3 me, float reach)
        {
            for (int i = 0; i < flies.Count; i++)
            {
                if ((flies[i].at - me).sqrMagnitude > reach * reach || !caught.Add(i)) continue; if (jar < JarMost) jar++; save.fliesCaught++; GameState.AddMoths(1); mothCount++; save.runMoths++; mothFlash = 1.4f; fx.Play("Moth", 0.6f, 0.12f); fx.Burst(flies[i].at, FlyGold, 7, 1.8f, 0.22f, 0.5f);
                if (!toldFlies && save.fliesCaught >= 6 && !Talking && save.blooms == 0) { toldFlies = true; Say("Nyx", "They're following you! Fireflies wake sleeping things. Look for a flower that's still closed."); }
            }
        }

        // ---------------------------------------------------------------- flowers that sleep until somebody brings a light

        class Bud { public int i; public Vector3 pos; public Transform view, bud, bloom; public Renderer glow; public Lamp lamp; public bool awake; public float t; public Vector3[] fly; }
        readonly List<Bud> buds = new List<Bud>(); const int BudNeeds = 5;
        void SetUpBuds()
        {
            if (map.night == null) return; foreach (var s in map.night.buds)
            {
                var b = new Bud { i = buds.Count, pos = Spot3(s) }; b.view = new GameObject("Sleeping flower").transform; b.view.SetParent(transform, false); b.view.position = b.pos; b.view.rotation = Quaternion.Euler(0f, s.x * 37f, 0f); b.bud = Part("SleepBud", b.view, Vector3.zero, 1.25f).transform; b.bloom = Part("SleepBloom", b.view, Vector3.zero, 1.35f, glowMat).transform; b.glow = fx.Glow(b.view, new Color(0.6f, 0.8f, 1f) * 0.7f, 5.5f); b.glow.transform.localPosition = Vector3.up * 1.9f; b.lamp = new Lamp { pos = b.pos + Vector3.up * 2f, reach = 14f, color = new Color(0.55f, 0.75f, 1f), power = 0f }; outLamps.Add(b.lamp); buds.Add(b); SetBud(b, false);
            }
        }
        void SetBud(Bud b, bool on) { b.awake = on; b.bud.gameObject.SetActive(!on); b.bloom.gameObject.SetActive(on); b.glow.enabled = on; b.lamp.power = 0f; b.t = 0f; b.fly = null; }
        void StepBuds(float dt, Vector3 me)
        {
            foreach (var b in buds)
            {
                float d = Vector3.Distance(b.pos + Vector3.up, me); if (d > 90f) continue; b.t += dt; if (b.awake) { float k = Mathf.Clamp01(b.t / 0.7f), s = 1f + 0.18f * Mathf.Sin(k * Mathf.PI); b.view.localScale = Vector3.one * s; b.lamp.power = 0.5f * k * RealmLight.Dark; b.glow.transform.rotation = cam.transform.rotation; if (d < 40f && Mathf.Repeat(b.t, 0.8f) < dt) fx.Mote(b.pos + Vector3.up * 2f + Random.insideUnitSphere * 0.6f, Vector3.up * 0.7f, new Color(0.7f, 0.88f, 1f), 0.28f, 1.8f); continue; }
                b.view.localScale = new Vector3(1f, 1f + 0.02f * Mathf.Sin(b.t * 1.5f), 1f); if (!Night) continue; if (d < 16f) Zzz(b.pos + Vector3.up * 2.1f, dt, b.i * 0.31f);
                if (b.fly != null)
                {
                    // Five fireflies leave Flex and settle on the bud.
                    float k = Mathf.Clamp01(b.t / 1.1f); for (int i = 0; i < b.fly.Length; i++) { Vector3 to = b.pos + Vector3.up * 1.6f; b.fly[i] = Vector3.Lerp(b.fly[i], to + new Vector3(Mathf.Cos(b.t * 6f + i * 1.26f), 0.2f, Mathf.Sin(b.t * 6f + i * 1.26f)) * (1.4f * (1f - k)), k * 0.3f); } if (k >= 1f) WakeBud(b); continue;
                }
                if (d > 4.5f || mode != Mode.Walk) continue; if (jar >= BudNeeds) { jar -= BudNeeds; b.t = 0f; b.fly = new Vector3[BudNeeds]; for (int i = 0; i < BudNeeds; i++) b.fly[i] = me + Random.insideUnitSphere; fx.Play("Moth", 0.7f); } else if (toastT <= 0f) Toast($"It's fast asleep. Bring {BudNeeds} fireflies ({jar} with you)");
            }
        }
        void WakeBud(Bud b)
        {
            SetBud(b, true); bool fresh = (save.blooms & 1 << b.i) == 0; save.blooms |= 1 << b.i; int n = Count(save.blooms); fx.Play("Chime", 0.9f); fx.Play("Star", 0.6f); fx.Burst(b.pos + Vector3.up * 1.8f, new Color(0.65f, 0.85f, 1f), 50, 4f, 0.36f, 1.2f); Moths(fresh ? 15 : 5, b.pos + Vector3.up * 1.8f); if (hearts < maxHearts) Drop(PickKind.Heart, Gun.None, 0, b.pos + new Vector3(1.4f, 1.6f, 0f)); else if (arms.NeedsAmmo) Drop(PickKind.Ammo, Gun.None, 0, b.pos + new Vector3(1.4f, 1.6f, 0f)); nyxRig?.Face("Happy", 1.4f);
            if (fresh && n == buds.Count) { save.golden++; soulFlash = 1.6f; Big("Every flower is awake!"); Toast("They gave you a golden heart"); fx.Play("LevelClear", 0.8f); } else Toast(fresh ? $"The flower wakes up. {n} of {buds.Count}" : "The flower wakes up"); GameState.Save();
        }

        /// <summary>The Old Tree sleeps by day, and at night he needs a little light before he opens his eyes. True = no talking now.</summary>
        bool OldTreeSleeps(Talker t, bool day)
        {
            if (day) { t.busy = true; Say("The Old Tree", "Zzzz... hrrm... zzzz."); Say("Nyx", "He's very old. He only wakes up at night."); return true; }
            if (Knows(OldTree) || jar >= 3) { if (!Knows(OldTree)) { jar -= 3; fx.Burst(t.pos + Vector3.up * 3f, FlyGold, 30, 3f, 0.3f, 1.2f); fx.Play("Chime", 0.7f); } return false; }
            t.busy = true; Say("The Old Tree", "Mmmh... too dark to wake up..."); Say("Nyx", "Bring him some fireflies. Three should do it."); return true;
        }

        // ---------------------------------------------------------------- glowing butterflies

        struct Butterfly { public Vector3 at, go; public float seed; } readonly Butterfly[] butter = new Butterfly[18]; Mesh wingMesh; Matrix4x4 wingLocal; readonly Matrix4x4[] wingM = new Matrix4x4[36];
        void StepButterflies(float dt, Vector3 me)
        {
            for (int i = 0; i < butter.Length; i++)
            {
                var b = butter[i]; if (b.seed == 0f || (b.at - me).sqrMagnitude > 52f * 52f) { float a = Random.Range(0f, 6.283f), q = b.seed == 0f ? Random.Range(6f, 40f) : Random.Range(30f, 46f), x = me.x + Mathf.Cos(a) * q, z = me.z + Mathf.Sin(a) * q; b.at = new Vector3(x, Mathf.Max(solids.Ground(x, z), 0f) + Random.Range(0.8f, 3f), z); b.go = b.at; b.seed = Random.Range(0.1f, 9f); }
                if ((b.go - b.at).sqrMagnitude < 0.6f) { float x = b.at.x + Random.Range(-6f, 6f), z = b.at.z + Random.Range(-6f, 6f); b.go = new Vector3(x, Mathf.Max(solids.Ground(x, z), 0f) + Random.Range(0.7f, 3.4f), z); } Vector3 off = b.at - me; Vector3 v = (b.go - b.at).normalized * 1.7f; if (off.sqrMagnitude < 9f) v += off.normalized * 3f; b.at += (v + Vector3.up * Mathf.Sin(Time.time * 5f + b.seed * 7f) * 0.8f) * dt; butter[i] = b;
            }
        }

        // ---------------------------------------------------------------- each frame

        void StepNight(float dt)
        {
            Vector3 me = Me + (mode == Mode.Walk ? Vector3.up * 0.9f : Vector3.zero); foreach (var z in zs) if (z.t > 0f) z.t -= dt; StepBuds(dt, me); StepFalls(dt, me); if (!Night) return; StepFlies(me, mode == Mode.Fly ? 3.4f : 1.9f); StepButterflies(dt, me); StepFolk(dt, me);
        }

        void DrawNight(float dt)
        {
            if (place != Place.Out || !Night && RealmLight.Dark < 0.3f) return; Vector3 eye = cam.transform.position; int n = 0; float dim = Mathf.InverseLerp(0.25f, 0.6f, RealmLight.Dark);
            void Put(Vector3 at, float size) { if (n < flyM.Length) flyM[n++] = Matrix4x4.TRS(at, Quaternion.identity, Vector3.one * size * dim); }
            float t = Time.time; if (mode != Mode.Rescue && scene <= 0f) for (int i = 0; i < jar; i++) { float a = i * 2.4f + t * (1.1f + 0.1f * (i % 3)); Put(Me + new Vector3(Mathf.Cos(a) * (1.0f + 0.12f * (i % 4)), 1.5f + 0.5f * Mathf.Sin(t * 1.3f + i), Mathf.Sin(a) * (1.0f + 0.12f * (i % 4))), 0.55f); } foreach (var b in buds) if (b.fly != null) foreach (var p in b.fly) Put(p, 0.7f);
            for (int i = 0; i < flies.Count && n < flyM.Length; i++) if ((flies[i].at - eye).sqrMagnitude < 108f * 108f && !caught.Contains(i)) Put(flies[i].at, flies[i].size);
            var box = new Bounds(eye, Vector3.one * 260f); if (n > 0) Graphics.RenderMeshInstanced(new RenderParams(flyMat) { worldBounds = box, shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off }, flyMesh, 0, flyM, n);
            if (wingMesh == null || butter[0].seed == 0f) return; for (int i = 0; i < butter.Length; i++) { var b = butter[i]; Vector3 d = b.go - b.at; float flap = 38f + 40f * Mathf.Sin(t * (7f + b.seed % 2f) + b.seed * 9f); var turn = Quaternion.Euler(-12f, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 0f); float s = 0.62f + 0.05f * (b.seed % 4f); wingM[i * 2] = Matrix4x4.TRS(b.at, turn * Quaternion.Euler(0f, 0f, flap), Vector3.one * s) * wingLocal; wingM[i * 2 + 1] = Matrix4x4.TRS(b.at, turn * Quaternion.Euler(0f, 0f, -flap), new Vector3(-s, s, s)) * wingLocal; }
            Graphics.RenderMeshInstanced(new RenderParams(glowMat) { worldBounds = box, shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off }, wingMesh, 0, wingM, wingM.Length);
        }

        int nightStop;
        /// <summary>Test key shift+E: night, and on to the next thing that only happens then: a sleeping flower, the folk, the Trickster, the fox, sleepy guards, the Old Tree, the note, the waterfall.</summary>
        void NightTour()
        {
            if (map.night == null) return; if (!Night) MoveClock(1500f); void At(Vector3 p, Vector3 look) { p.y = solids.Floor(p.x, p.z, land.Height(p.x, p.z) + 60f); LeaveInside(); StandAt(p, Bearing(p, look)); land.Update(p, true); } int s = nightStop++ % 9; save.welcomed = introDone = true;
            if (s == 0) { jar = 8; At(buds[0].pos + new Vector3(0f, 0f, -7f), buds[0].pos); } if (s == 1) { At(FolkSpot + new Vector3(4f, 0f, -9f), FolkSpot); } if (s == 2) { Hush(); At(buds[8].pos + new Vector3(0f, 0f, -12f), buds[8].pos); trickWait = 0f; GameState.AddMoths(30); } if (s == 3) { Hush(); foxWait = 0f; EndTrick(false); } if (s == 4) { save.campsBeaten &= ~2; posts[1].away = 0f; } if (s == 4) At(posts[1].at + new Vector3(-6f, 0f, -14f), posts[1].at);
            if (s == 5) { jar = 6; foreach (var t in talkers) if (t.i == OldTree) { var p = t.pos + new Vector3(0f, 0f, -8f); p.y = solids.Floor(p.x, p.z, t.pos.y + 3f); StandAt(p, 0f); land.Update(p, true); } } if (s == 6) { var n = Spot3(map.night.note); At(n + new Vector3(-1f, 0f, -6f), n); } if (s == 7) { MoveClock(300f); At(FallsSpot(2f, -34f), FallsSpot(0f, 0f)); } if (s == 8) At(FallsSpot(2f, -34f), FallsSpot(0f, 0f));
        }
    }
}
