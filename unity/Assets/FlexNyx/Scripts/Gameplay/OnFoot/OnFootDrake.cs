using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Gameplay.Flying;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    public partial class OnFootMap
    {
        /// <summary>The Inferno Drake's lair (boss f6, on-foot phase): one flat arena with three ledges and no goal flag.</summary>
        public bool lair;
        public float lairX0, lairX1;
        public readonly List<OneWay> lairLedges = new List<OneWay>();

        bool LairChunk(string type)
        {
            if (type != "drakelair") return false;
            lairX0 = 60f; lairX1 = lairX0 + 1640f;
            foreach (float lx in new[] { 300f, 720f, 1140f })
            {
                var o = new OneWay { x = lx, y = groundY - DrakeGround.LedgeH, w = 190f };
                oneWays.Add(o); lairLedges.Add(o); AddMoths(lx + 45f, groundY - DrakeGround.LedgeH - 44f, 3, false, 50f);
            }
            Ground(1000f);
            return true;
        }
    }

    /// <summary>
    /// The Inferno Drake on foot: views, input to the rules (DrakeGround) and the hand-off. When the floor goes Nyx swoops in,
    /// catches Flex and the flying scene picks the fight up from the same health. Test scene key: N.
    /// </summary>
    public partial class OnFootTestLevel
    {
        public string[] lairChunks = { "drakelair" };
        bool Lair => level != null && level.bossType == "dragon" || !FromLevel && testLayout == 10;
        DrakeGround drake;
        PropSet drakeSet;
        Transform drakeRoot, drakeWingL, drakeWingR;
        readonly List<Renderer> drakeRenderers = new List<Renderer>(), drakeFlames = new List<Renderer>();
        readonly List<(DrakeGround.Ledge l, Transform v)> ledgeViews = new List<(DrakeGround.Ledge, Transform)>();
        readonly Dictionary<DrakeGround.Wave, List<Renderer>> waveGlows = new Dictionary<DrakeGround.Wave, List<Renderer>>();
        Renderer drakeMaw, drakeLine, drakeCore, slamMark;
        float drakeBanner, camShake;
        bool drakeLeaving;

        void ClearDrakeViews()
        {
            drake = null; drakeRoot = null; drakeLeaving = false; camShake = 0f;
            drakeRenderers.Clear(); drakeFlames.Clear(); ledgeViews.Clear(); waveGlows.Clear();
        }

        void StepDrake(float prevY)
        {
            if (drake == null) return;
            // On a wide screen he keeps his distance; on a phone he stays close enough to be seen.
            float reach = Mathf.Clamp(screenW * 0.42f, 330f, 520f);
            if (drake.Step(flex, prevY, tuning.bodyWidth, tuning.bodyHeight, reach) && flex.Carry <= 0f && Hurt() && phase != Phase.Playing) return;
            if (drake.mode != DrakeGround.Mode.Collapse) return;
            invincible = Mathf.Max(invincible, 2);
            if (drake.FloorGone && flex.Ride <= 0f && flex.Y > map.groundY + 60f)
            {
                flex.StartRide(); flex.Hold = true; flex.VY = -340f;
                Toast("💜 Nyx catches you! Take to the air!"); fx.Play("Chime", 1f, 0f);
                fx.Burst(W(flex.X, flex.Y - 20f), new Color(0.8f, 0.6f, 1f), 26, 3f, 0.14f, 0.7f);
            }
            if (flex.Ride > 0f) flex.Hold = flex.Y > map.groundY - 260f;
            if (drake.Done && !drakeLeaving) { drakeLeaving = true; BossChase.StartFlight(drake.HP, lives, moths, !FromHubLevel); }
        }
        bool FromHubLevel => HubSession.FromHub;

        bool BoltHitsDrake(float bx, float by)
        {
            if (drake == null) return false;
            for (int i = 0; i < map.fireBits.Count; i++)
            {
                // Water puts his fireballs out in the air.
                var b = map.fireBits[i];
                if (b.kind != FireBit.Kind.Ball || b.life <= 0f || Mathf.Abs(b.x - bx) > 24f || Mathf.Abs(b.y - by) > 24f) continue;
                b.life = 0f; fx.Play("Pop", 0.6f, 0.1f); return true;
            }
            return drake.Shot(bx, by);
        }

        // ---------------------------------------------------------------- views

        void BuildDrakeViews()
        {
            if (!map.lair) return;
            drakeSet ??= PropSet.Load("infernodrake");
            drake = new DrakeGround(map.groundY, map.lairX0, map.lairX1, OwlBoss.DrakeHP)
            {
                Toast = Toast, Sound = (s, v) => fx.Play(s, v, 0.05f),
                Impact = (x, y) => { camShake = 0.35f; fx.Burst(W(x, y - 10f), new Color(0.5f, 0.3f, 0.25f), 34, 4.5f, 0.2f, 0.8f); fx.Burst(W(x, y - 10f), FireCol, 20, 3.5f, 0.15f, 0.6f); },
                Struck = (x, y) => { camShake = Mathf.Max(camShake, 0.15f); fx.Play("Crack", 0.9f, 0.05f); fx.Burst(W(x, y), new Color(1f, 0.85f, 0.5f), 22, 3.5f, 0.15f, 0.5f); },
                Shield = () => { fx.Play("Armor", 0.6f, 0.05f); Toast("SHIELDED · wait until his head is down"); },
                Ball = (x, y, vx, vy) => map.fireBits.Add(new FireBit { kind = FireBit.Kind.Ball, x = x, y = y, vx = vx, vy = vy, life = 3f }),
                FloorBroke = BreakFloor,
            };
            foreach (var o in map.lairLedges)
            {
                var l = new DrakeGround.Ledge { o = o, y0 = o.y }; drake.ledges.Add(l);
                ledgeViews.Add((l, Stretch("MagmaSlab", levelRoot, o.x, o.y, o.w, 30f, 0.8f) ?? Box(levelRoot, o.x, o.y, o.w, 24f, 0.8f, new Color(0.35f, 0.18f, 0.16f))));
            }
            const float S = DrakeGround.Scale, up = 1.08f;   // the model's origin is the chest; his feet are 1.08 below it
            drakeRoot = new GameObject("The Inferno Drake").transform; drakeRoot.SetParent(levelRoot, false);
            Part("InfernoDrake", drakeRoot, new Vector3(0f, up * S, 0f), Vector3.one * S);
            drakeWingR = new GameObject("Wing R").transform; drakeWingR.SetParent(drakeRoot, false); drakeWingR.localPosition = new Vector3(0.3f, up + 0.35f, 0.2f) * S;
            drakeWingL = new GameObject("Wing L").transform; drakeWingL.SetParent(drakeRoot, false); drakeWingL.localPosition = new Vector3(-0.3f, up + 0.35f, 0.2f) * S;
            Part("DrakeWing", drakeWingR, Vector3.zero, new Vector3(-S, S, S)); Part("DrakeWing", drakeWingL, Vector3.zero, Vector3.one * S);
            drakeRenderers.AddRange(drakeRoot.GetComponentsInChildren<Renderer>());
            drakeMaw = fx.Glow(levelRoot, FireCol, 1f); drakeLine = fx.Glow(levelRoot, FireCol, 1f); drakeCore = fx.Glow(levelRoot, HotCol, 1f); slamMark = fx.Glow(levelRoot, FireCol, 1f);
            for (int i = 0; i < 40; i++) drakeFlames.Add(fx.Glow(levelRoot, FireCol, 1f));
            drakeBanner = 3f; fx.Play("Thunder", 0.9f, 0f);
        }

        void Part(string name, Transform parent, Vector3 pos, Vector3 scale)
        {
            var prefab = drakeSet != null ? drakeSet.Get(name) : null;
            if (prefab == null) return;
            var h = new GameObject(name).transform; h.SetParent(parent, false); h.localPosition = pos; h.localScale = scale;
            var go = Instantiate(prefab, h);
            go.transform.localPosition = Vector3.zero; go.transform.localRotation = prefab.transform.localRotation; go.transform.localScale = prefab.transform.localScale;
            foreach (var r in go.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        void BreakFloor()
        {
            camShake = 0.8f;
            foreach (var l in drake.ledges) l.o.y = map.groundY + 3000f;
            map.solids.Clear();
            for (float x = cam - 60f; x < cam + screenW + 60f; x += 70f) fx.Burst(W(x, map.groundY + 10f), Random.value < 0.4f ? FireCol : new Color(0.32f, 0.2f, 0.2f), 10, 4f, 0.24f, 0.9f);
            foreach (Transform t in levelRoot)
                if (t.position.z < 2f && t.position.y < 0.35f && t != drakeRoot && t.name != "Glow" && t.name != "LavaPool" && t.name != "Backdrop") falling.Add((t, 1f + Random.value * 1.4f));
            foreach (var (_, v) in ledgeViews) if (v != null) falling.Add((v, 1.2f + Random.value));
        }
        readonly List<(Transform t, float s)> falling = new List<(Transform, float)>();

        void SyncDrakeViews()
        {
            if (drake == null) { falling.Clear(); return; }
            float t = Time.time, dt = Time.deltaTime, gy = map.groundY;
            drakeBanner = Mathf.Max(0f, drakeBanner - dt); camShake = Mathf.Max(0f, camShake - dt);
            if (camShake > 0f) mainCam.transform.position += (Vector3)(Random.insideUnitCircle * camShake * 0.22f);
            foreach (var (tr, s) in falling) if (tr != null) { tr.position += Vector3.down * (drake.T - DrakeGround.FloorBreak) * 9f * s * dt; tr.Rotate(0f, 0f, 25f * s * dt); }

            // He lands from above at the start, then leans from the feet: that's what carries his head to the floor.
            float drop = drake.mode == DrakeGround.Mode.Enter ? Mathf.Pow(1f - Mathf.Clamp01(drake.T / 1.1f), 2f) * 9f : 0f;
            float leave = drake.FloorGone ? (drake.T - DrakeGround.FloorBreak) * 3.2f : 0f;   // takes off as the floor goes
            drakeRoot.position = ToWorld(drake.X, gy, 0.75f) + Vector3.up * (drop + leave);
            drakeRoot.rotation = Quaternion.Euler(0f, 0f, drake.Tilt + Mathf.Sin(t * 1.4f) * 1.5f);
            float rate = drop > 0.05f || leave > 0f ? 13f : drake.Open ? 1.5f : 3.2f, amp = drop > 0.05f || leave > 0f ? 40f : 10f, flap = Mathf.Sin(t * rate) * amp + (drake.Open ? -22f : 4f);
            drakeWingR.localRotation = Quaternion.Euler(0f, 0f, flap); drakeWingL.localRotation = Quaternion.Euler(0f, 0f, -flap);
            bool vis = drake.Hurt <= 0f || (int)(drake.Hurt * 24f) % 2 == 0;
            foreach (var r in drakeRenderers) r.enabled = vis;

            var m = drake.Mouth; bool warn = drake.Warning, burn = drake.Burning, spit = drake.mode == DrakeGround.Mode.Balls;
            float k = warn ? drake.T / DrakeGround.WarnTime : 0f, my = warn || burn ? drake.LineY : m.y;
            drakeMaw.transform.position = ToWorld(m.x, my, -0.55f); drakeMaw.transform.localScale = Vector3.one * (burn ? 2.8f : spit ? 1.8f : 0.8f + k * 2f);
            LevelFx.SetGlow(drakeMaw, FireCol * (burn ? 1.2f : spit ? 0.9f : 0.2f + k)); drakeMaw.enabled = drop < 0.05f && !drake.FloorGone && !drake.Open;
            drakeLine.enabled = warn;
            if (warn)
            {
                drakeLine.transform.position = ToWorld(m.x - 900f, drake.LineY, -0.5f); drakeLine.transform.localScale = new Vector3(26f, 0.9f, 1f);
                LevelFx.SetGlow(drakeLine, new Color(1f, 0.2f, 0.05f) * (0.6f + 0.4f * Mathf.Sin(t * (14f + k * 24f))));
            }
            drakeCore.enabled = burn;
            if (burn)
            {
                float len = Mathf.Min(drake.BreathLength, 1900f);
                drakeCore.transform.position = ToWorld(m.x - len * 0.45f, drake.LineY, -0.6f); drakeCore.transform.localScale = new Vector3(len / Ppu * 1.3f, 0.6f + 0.1f * Mathf.Sin(t * 47f), 1f);
                LevelFx.SetGlow(drakeCore, HotCol * 1.5f);
            }
            for (int i = 0; i < drakeFlames.Count; i++)
            {
                var g = drakeFlames[i]; float span = drakeFlames.Count * 48f, d = Mathf.Repeat(i * 48f + t * 1600f, span), f = d / span;
                g.enabled = burn && d < drake.BreathLength;
                if (!g.enabled) continue;
                g.transform.position = ToWorld(m.x - d, drake.LineY + Mathf.Sin(i * 2.4f + t * 22f) * (3f + 12f * f), -0.52f);
                g.transform.localScale = Vector3.one * (1.1f + Mathf.Min(1f, f * 4f) * 0.4f) * (0.9f + 0.2f * Mathf.Sin(t * 31f + i * 1.7f));
                LevelFx.SetGlow(g, Color.Lerp(HotCol, FireCol, Mathf.Clamp01(f * 1.6f)) * 1.3f);
            }
            // A glowing patch shows where the slam will land.
            slamMark.enabled = drake.mode == DrakeGround.Mode.Rear || drake.mode == DrakeGround.Mode.Slam;
            if (slamMark.enabled)
            {
                slamMark.transform.position = ToWorld(drake.SlamX, gy - 6f, -0.7f); slamMark.transform.localScale = new Vector3(2.6f, 0.7f, 1f);
                LevelFx.SetGlow(slamMark, new Color(1f, 0.25f, 0.05f) * (0.7f + 0.4f * Mathf.Sin(t * 26f)));
            }
            foreach (var w in drake.waves)
            {
                if (!waveGlows.TryGetValue(w, out var gl)) { gl = new List<Renderer>(); for (int i = 0; i < 4; i++) gl.Add(fx.Glow(levelRoot, FireCol, 1f)); waveGlows[w] = gl; }
                for (int i = 0; i < gl.Count; i++)
                {
                    gl[i].transform.position = ToWorld(w.x - w.dir * i * 16f, gy - 16f + i * 4f, -0.6f);
                    gl[i].transform.localScale = new Vector3(0.75f - i * 0.1f, (1.15f - i * 0.2f) * (0.9f + 0.2f * Mathf.Sin(t * 30f + i)), 1f);
                    LevelFx.SetGlow(gl[i], Color.Lerp(HotCol, FireCol, i / 3f) * 1.2f);
                }
            }
            foreach (var kv in waveGlows) if (!drake.waves.Contains(kv.Key)) foreach (var r in kv.Value) r.enabled = false;
            foreach (var (l, v) in ledgeViews) if (v != null && !drake.FloorGone) v.gameObject.SetActive(l.gone <= 0f);
        }

        /// <summary>The lair behind the arena: dark spikes above and below, slow lava falls, matching the flying fight's cavern.</summary>
        void BuildLairBackdrop(Transform root, System.Random rnd)
        {
            EnsureFalls();
            for (int layer = 0; layer < 2; layer++)
            {
                float z = 8f + layer * 9f, len = map.length / Ppu + 14f;
                var rock = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = layer == 0 ? new Color(0.085f, 0.03f, 0.055f) : new Color(0.13f, 0.045f, 0.065f) };
                if (rock.HasProperty("_Smoothness")) rock.SetFloat("_Smoothness", 0f);
                for (float x = -12f; x < len; x += 1.6f + (float)rnd.NextDouble() * 2f + layer)
                    for (int hang = 0; hang < 2; hang++)
                    {
                        var s = Model("CaveSpike", root); if (s == null) break;
                        float h = 2f + (float)rnd.NextDouble() * 4.5f + layer * 2f;
                        s.localScale = new Vector3(1.3f + (float)rnd.NextDouble(), h, 1.3f); s.position = new Vector3(x + (float)rnd.NextDouble(), hang == 0 ? -1.6f : 8.6f + layer * 2f, z);
                        if (hang == 1) s.rotation = Quaternion.Euler(0f, 0f, 180f);
                        foreach (var r in s.GetComponentsInChildren<Renderer>()) { var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) ms[i] = rock; r.sharedMaterials = ms; }
                    }
            }
            for (float x = -4f; x < map.length / Ppu + 6f; x += 6.5f)
            {
                var fall = FallView(root, bgFallMesh, bgFallMat, 1.6f, 20f); fall.position = new Vector3(x, 14f, 21f);
                fx.Glow(root, FireCol * 0.4f, 9f).transform.position = new Vector3(x, -0.6f, 20.5f);
            }
        }

        void DrakeGUI(float w)
        {
            if (drake == null) return;
            float bw = Mathf.Min(420f, w - 160f), bx = (w - bw) / 2f, by = 60f;
            GUI.Label(new Rect(bx, by - 24, bw, 22), "THE INFERNO DRAKE", center);
            var prev = GUI.color; GUI.color = new Color(0f, 0f, 0f, 0.6f); GUI.DrawTexture(new Rect(bx - 2, by - 2, bw + 4, 14), Texture2D.whiteTexture);
            GUI.color = new Color(1f, 0.6f, 0.1f); GUI.DrawTexture(new Rect(bx, by, bw * drake.HP / drake.Full, 10), Texture2D.whiteTexture);
            GUI.color = new Color(1f, 1f, 1f, 0.8f); GUI.DrawTexture(new Rect(bx + bw * DrakeGround.EndFraction, by - 2, 2, 14), Texture2D.whiteTexture);   // where this phase ends
            GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(drakeBanner)); if (drakeBanner > 0f) GUI.Label(new Rect(0, H * 0.3f, w, 60), "<color=#ffcf6a>THE INFERNO DRAKE</color>", big);
            GUI.color = prev;
        }

#if UNITY_EDITOR
        /// <summary>The bot's part: up for low fire, down for high fire, away from the slam, over the waves, then stomp.</summary>
        Vector2? AutoDrake(bool holdNow)
        {
            if (drake == null) return null;
            autoStuckT = 0f;
            void Jump(int hold) { if (holdNow || !flex.OnGround) return; input.JumpEvents.Add(true); autoHold = hold; }
            Vector2 To(float x, float slack = 12f) => new Vector2(Mathf.Abs(x - flex.X) < slack ? 0f : Mathf.Sign(x - flex.X), 0f);
            bool up = flex.OnGround && flex.Y < map.groundY - 60f;
            foreach (var w in drake.waves) if (!up && Mathf.Abs(w.x - flex.X) < 85f && (flex.X - w.x) * w.dir > 0f) Jump(8);
            if (drake.mode == DrakeGround.Mode.LowBreath)
            {
                if (up) return Vector2.zero;
                DrakeGround.Ledge best = null;
                foreach (var l in drake.ledges) if (l.gone <= 0f && l.o.x + l.o.w < drake.X - 170f && (best == null || Mathf.Abs(l.o.x + 95f - flex.X) < Mathf.Abs(best.o.x + 95f - flex.X))) best = l;
                float gap = best == null ? 999f : Mathf.Abs(best.o.x + 95f - flex.X);
                if (gap < 130f) Jump(17);
                else if (best == null || drake.T > 0.9f) Jump(26);
                return best == null ? Vector2.zero : To(best.o.x + 95f);
            }
            if (drake.mode == DrakeGround.Mode.HighBreath || drake.mode == DrakeGround.Mode.Rear)
            {
                if (up) return new Vector2(-1f, 0f);
                if (drake.mode == DrakeGround.Mode.HighBreath) return Vector2.zero;
                return drake.T > DrakeGround.RearTime - 0.35f ? new Vector2(flex.X < drake.SlamX && flex.X > 160f ? -1f : 1f, 0f) : Vector2.zero;
            }
            if (drake.mode == DrakeGround.Mode.Slam) return new Vector2(flex.X < drake.SlamX && flex.X > 160f ? -1f : 1f, 0f);
            if (drake.Open)
            {
                float hx = drake.Head.x, d = Mathf.Abs(hx - flex.X);
                if (drake.waves.Exists(w => Mathf.Abs(w.x - flex.X) < 140f)) return Vector2.zero;
                if (d < 120f) Jump(12);
                return To(hx, 8f);
            }
            foreach (var b in map.fireBits) if (b.kind == FireBit.Kind.Ball && b.vy > 0f && Mathf.Abs(b.x + b.vx * 0.3f - flex.X) < 45f) return new Vector2(b.x + b.vx * 0.3f > flex.X && flex.X > 160f ? -1f : 1f, 0f);
            return up ? new Vector2(-1f, 0f) : To(Mathf.Clamp(flex.X, 420f, 900f));
        }
#endif
    }
}
