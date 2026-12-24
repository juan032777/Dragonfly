using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// How a hand-placed flying level looks (FlyingCourse.cs has the rules): streaks in the wind, cocoons, sketchbook
    /// pages, the frog's running joke, warnings for the swarm, and Ancient Forest's finale, where the forest sinks away
    /// and Nyx comes out above the treetops under a huge moon.
    /// </summary>
    public partial class FlyingTestLevel
    {
        static readonly Color UpCol = new Color(0.55f, 0.88f, 1f), DownCol = new Color(1f, 0.62f, 0.42f), PageCol = new Color(1f, 0.86f, 0.45f);
        static readonly Color ForestSky = new Color(0.025f, 0.075f, 0.035f), OpenSky = new Color(0.035f, 0.06f, 0.17f);

        Transform sceneryRoot, sceneryMoon;
        readonly List<(Transform t, float parallax, float baseY)> treetops = new List<(Transform, float, float)>();
        readonly List<(Transform t, float size)> stars = new List<(Transform, float)>();
        readonly List<Renderer> gustLines = new List<Renderer>();
        float clearT, riseShown = -1f;
        readonly List<Vector3> craterAt = new List<Vector3>();
        bool burstDone, dashSaid;
        Material tongueMat;
        Renderer moonHalo;
        readonly List<Transform> craters = new List<Transform>();

        void WireCourse()
        {
            burstDone = dashSaid = false; clearT = 0f; riseShown = -1f;
            rules.PageFound += (x, y, i) =>
            {
                fx.Play("Chime", 1f, 0f);
                fx.Burst(ToWorld(x, y, -0.4f), PageCol, 34, 3.6f, 0.17f, 0.9f);
                Toast("A page from Flex's sketchbook!  " + CountBits(rules.PagesFound) + " of 3");
            };
            rules.PodOpened += (x, y, page) =>
            {
                fx.Play("Crack", 0.7f, 0.1f);
                fx.Burst(ToWorld(x, y, -0.3f), JungleId ? new Color(1f, 0.6f, 0.2f) : new Color(1f, 0.96f, 0.85f), 22, 2.8f, 0.15f, 0.7f);
            };
            backFade = 0f; backAtLantern = false;
            owletViews.Clear(); owletsMet = false;
            rules.OwletStare += (x, y) =>
            {
                fx.Play("Hoot", 0.8f, 0.08f);
                if (!owletsMet) { owletsMet = true; Toast("Owlets! The Great Owl's little ones"); }
            };
            rules.OwletSwooped += (x, y) => fx.Play("Whoosh", 0.4f, 0.12f);
            rules.OwletHit += (x, y) => { fx.Play("Hoot", 0.6f, 0.3f); fx.Burst(ToWorld(x, y, -0.3f), new Color(1f, 0.95f, 0.85f), 16, 2.2f, 0.14f, 0.8f); };
            rules.TrunksStir += (x, crash) =>
            {
                if (x > gameW + 260f) return;
                if (crash) { fx.Play("Boom", 0.55f, 0.08f); shake = Mathf.Max(shake, 0.2f); }
                else fx.Play("Crack", 0.55f, 0.12f);
                for (int i = 0; i < 2; i++) fx.Burst(ToWorld(x, gameH * (0.25f + 0.5f * i), -0.2f), new Color(0.45f, 0.85f, 0.3f), crash ? 16 : 9, crash ? 4f : 2f, 0.17f, 0.9f);
            };
            rules.LanternLit += w =>
            {
                fx.Play("Chime", 0.9f, 0f); Toast("Checkpoint!");
                fx.Burst(ToWorld(NyxX, LampY, -0.4f), LampLit, 30, 3.4f, 0.16f, 0.9f);
            };
            rules.SentBack += () =>
            {
                // Nyx carries Flex back to the lantern; a short breath before they fly on.
                backFade = 1f; backAtLantern = true; burstDone = dashSaid = false; riseShown = -1f;
                nyx.Reset(gameH); fire.Reset(); accumulator = 0f; readyFrames = 100; phase = Phase.Ready;
            };
            rules.RearWarned += y => fx.Play("Magnet", 0.8f, 0f);
        }

        // ---------------------------------------------------------------- owlets

        readonly Dictionary<FlyingRules.Foe, OwletView> owletViews = new Dictionary<FlyingRules.Foe, OwletView>();
        bool owletsMet;

        void SyncOwlet(FlyingRules.Foe e, float now)
        {
            if (e.view == null) { var made = new OwletView(dynamicRoot, false, fx); owletViews[e] = made; e.view = made.root; }
            float size = e.r * 3.1f / tuning.pixelsPerUnit, stare = e.ty >= 1f && !e.diving ? 1f : 0f;
            float flap = Mathf.Sin(now * 24f + e.ph) * 38f;
            // Head on while it stares; wings swept up and leaning into it when it swoops.
            float roll = e.diving ? Mathf.Clamp(-e.vy * 7f, -30f, 30f) : Mathf.Sin(now * 3f + e.ph) * 5f;
            owletViews[e].Pose(ToWorld(e.x, e.y, -0.12f), size * (1f + 0.12f * stare), e.diving ? 46f : stare > 0f ? 18f : 34f, roll, e.diving ? 62f : flap, 1f, stare);
        }

        // ---------------------------------------------------------------- checkpoint lanterns

        static readonly Color LampLit = new Color(1f, 0.82f, 0.42f);
        PropSet lampSet;
        float backFade; bool backAtLantern;
        float LampY => gameH - 20f - 1.0f * LampSize * tuning.pixelsPerUnit;
        const float LampSize = 3.1f;

        void SyncLanterns(float now)
        {
            foreach (var c in rules.lanterns)
            {
                bool near = c.x > -260f && c.x < gameW + 260f;
                if (!near) { if (c.view != null) { Destroy(c.view.gameObject); c.view = null; } continue; }
                if (c.view == null)
                {
                    c.view = new GameObject("Checkpoint lantern").transform; c.view.SetParent(dynamicRoot, false);
                    lampSet ??= PropSet.Load("bog");
                    var prefab = lampSet != null ? lampSet.Get("CheckPost") : null;
                    if (prefab != null) { var go = Instantiate(prefab, c.view); go.transform.localPosition = Vector3.zero; go.transform.localRotation = prefab.transform.localRotation; go.transform.localScale = prefab.transform.localScale * LampSize; }
                    else { var post = Prim(PrimitiveType.Cylinder, c.view, barkMat); post.localScale = new Vector3(0.18f, LampSize * 0.7f, 0.18f); post.localPosition = Vector3.up * LampSize * 0.7f; }
                    var g = fx.Glow(c.view, LampLit * 0.3f, 2.2f); g.name = "glow"; g.transform.localPosition = new Vector3(0.29f * LampSize, 1.09f * LampSize, -0.5f);
                }
                c.view.position = ToWorld(c.x, gameH - 20f, 0.3f);
                var glow = c.view.Find("glow");
                float flicker = 1f + 0.08f * Mathf.Sin(now * 9f) + 0.05f * Mathf.Sin(now * 23f);
                glow.localScale = Vector3.one * (c.lit ? 3.7f : 2.2f) * flicker;
                LevelFx.SetGlow(glow.GetComponent<Renderer>(), LampLit * (c.lit ? 0.8f : 0.3f));
            }
        }

        static int CountBits(int v) => (v & 1) + (v >> 1 & 1) + (v >> 2 & 1);

        /// <summary>Before Nyx's step: the wind pushes her; against the top edge she only slides along.</summary>
        void StepCourseFlight()
        {
            if (!rules.Course) return;
            nyx.Push(rules.WindPush);
        }

        void ClampCourseFlight()
        {
            if (rules.Course && nyx.OutOfBounds(gameH) && (nyx.Y < gameH * 0.5f || rules.Rise > 0.25f)) nyx.ClampInside(gameH);
        }

        // ---------------------------------------------------------------- making things

        Transform MakeGust(FlyingRules.Gust g)
        {
            var root = new GameObject(g.force < 0f ? "Updraft" : "Downdraft").transform;
            root.SetParent(dynamicRoot, false);
            float wide = (g.w1 - g.w0) / tuning.pixelsPerUnit;
            var col = g.force < 0f ? UpCol : DownCol;
            // A soft column of light, so the wind reads as a place even before the streaks do.
            for (int k = -1; k <= 1 && !JungleId; k++)
            {
                var band = fx.Glow(root, col * 0.3f, 1f);
                band.transform.localScale = new Vector3(wide * 0.9f, 22f, 1f);
                band.transform.localPosition = new Vector3(k * wide * 0.28f, 0f, 0.1f);
            }
            int n = Mathf.RoundToInt(wide * (JungleId ? 2.5f : 9f));
            for (int i = 0; i < n; i++)
            {
                var s = fx.Glow(root, JungleId ? new Color(0.10f, 0.16f, 0.17f) : col * (0.8f + 0.7f * Random.value), 1f);
                s.name = "Streak";
                s.transform.localScale = new Vector3(0.12f + Random.value * 0.08f, 1.3f + Random.value * 1.6f, 1f);
                s.transform.localPosition = new Vector3((i + 0.5f) / n * wide - wide / 2f, Random.Range(-5f, 5f), -0.05f);
            }
            return root;
        }

        void SyncGust(FlyingRules.Gust g, float dt)
        {
            if (g.view == null) g.view = MakeGust(g);
            float mid = (g.x0 + g.x1) / 2f;
            g.view.position = ToWorld(mid, gameH / 2f, 0.35f);
            float v = g.force < 0f ? 9f : -7f;
            for (int i = 0; i < g.view.childCount; i++)
            {
                var c = g.view.GetChild(i);
                if (c.name != "Streak") continue;
                var p = c.localPosition;
                p.y += v * (0.7f + 0.6f * ((i * 37 % 10) / 10f)) * dt * (rules.SlowMo ? 0.4f : 1f);
                if (p.y > 5.5f) p.y -= 11f; else if (p.y < -5.5f) p.y += 11f;
                c.localPosition = p;
            }
            // Leaves caught in it.
            if (phase == Phase.Playing && Random.value < 0.4f)
                fx.Mote(ToWorld(Random.Range(g.x0, g.x1), Random.Range(0f, gameH), 0.1f), new Vector3(Random.Range(-0.6f, 0.6f), v * 0.7f, 0f), new Color(0.45f, 0.85f, 0.3f), 0.17f, 0.8f);
        }

        Transform MakePod(FlyingRules.Pod p)
        {
            var v = Model(p.fruit ? "Fruit" : "Cocoon", dynamicRoot);
            if (v == null) v = Prim(PrimitiveType.Capsule, dynamicRoot, Mat(new Color(0.9f, 0.87f, 0.78f)));
            v.localScale = Vector3.one * (p.r * 2.25f / tuning.pixelsPerUnit);
            if (p.page >= 0) fx.Glow(v, PageCol * 0.55f, 2.1f);
            else if (p.golden) fx.Glow(v, InfCol * 0.4f, 1.8f);
            return v;
        }

        Transform MakePage()
        {
            var v = Model("SketchPage", dynamicRoot);
            if (v == null) { v = Prim(PrimitiveType.Cube, dynamicRoot, Mat(new Color(1f, 0.95f, 0.8f), 0.1f, PageCol * 0.6f)); v.localScale = new Vector3(0.45f, 0.6f, 0.03f); }
            else v.localScale = Vector3.one * 0.72f;
            fx.Glow(v, PageCol * 0.6f, 2.2f);
            return v;
        }

        /// <summary>The frog on his rock with a wasp (two, later) teasing him, or the two of them blown past overhead.</summary>
        Transform MakeJoke(FlyingRules.JokeFrog j)
        {
            var root = new GameObject("Hungry frog").transform; root.SetParent(dynamicRoot, false);
            var frog = Model("Frog", root) ?? Prim(PrimitiveType.Sphere, root, frogMat); frog.name = "frog"; frog.localScale = Vector3.one * 0.95f;
            tongueMat ??= Mat(new Color(1f, 0.25f, 0.42f), 0.6f);
            var tongue = Prim(PrimitiveType.Capsule, root, tongueMat); tongue.name = "tongue";
            for (int i = 0; i < (j.act == 1 ? 2 : 1); i++)
            {
                var wasp = Model("Wasp", root) ?? Prim(PrimitiveType.Sphere, root, waspMat); wasp.name = "wasp" + i; wasp.localScale = Vector3.one * 0.36f;
            }
            if (j.act < 3)
            {
                var rock = Model("Rock", root);
                if (rock != null) { rock.name = "rock"; rock.localScale = new Vector3(1.5f, 0.7f, 1.2f); rock.localPosition = new Vector3(0f, -0.1f, 0.05f); }
            }
            return root;
        }

        void SyncJoke(FlyingRules.JokeFrog j, float now)
        {
            if (j.view == null) j.view = MakeJoke(j);
            var root = j.view; Transform frog = root.Find("frog"), tongue = root.Find("tongue"), w0 = root.Find("wasp0"), w1 = root.Find("wasp1");
            if (j.act == 3)
            {
                // He finally caught it. The wasp is not letting that stop him.
                float bob = Mathf.Sin(now * 5f);
                root.position = ToWorld(j.x, j.y + bob * 22f, -0.25f);
                var tip3 = new Vector3(1.25f, 0.35f + 0.12f * Mathf.Sin(now * 9f), 0f);
                w0.localPosition = tip3; w0.localRotation = Quaternion.Euler(0f, 180f, 20f * bob);
                frog.localPosition = new Vector3(-0.35f, -0.35f, 0f); frog.localRotation = Quaternion.Euler(0f, 180f, 25f + 14f * Mathf.Sin(now * 4f));
                Tongue(tongue, new Vector3(0.02f, 0.18f, -0.05f), tip3);
                return;
            }
            root.position = ToWorld(j.x, j.y, -0.12f); root.localScale = Vector3.one * 1.2f;
            const int cycle = 105;
            int f = j.t % cycle, round = j.t / cycle;
            var home = new Vector3(-1.05f, 1.15f, 0f);
            float dodge = f > 42 && f < 78 ? Mathf.Sin((f - 42) / 36f * Mathf.PI) : 0f;
            var tease = home + new Vector3(Mathf.Sin(now * 4f) * 0.16f, Mathf.Cos(now * 5.3f) * 0.12f, 0f);
            w0.localPosition = tease + new Vector3(0.25f, 0.62f, 0f) * dodge;
            w0.localRotation = Quaternion.Euler(0f, 180f, Mathf.Sin(now * 20f) * 6f);      // facing him, close enough to be rude
            if (w1 != null) { w1.localPosition = new Vector3(-0.2f + Mathf.Sin(now * 3f) * 0.3f, 1.75f + Mathf.Sin(now * 6f) * 0.08f, 0f); w1.localRotation = Quaternion.Euler(0f, Mathf.Sin(now * 3f) > 0f ? 0f : 180f, 0f); }
            var mouth = new Vector3(-0.4f, 0.62f, -0.05f);
            float ext = f < 40 ? 0f : f < 48 ? (f - 40) / 8f : f < 60 ? 1f : Mathf.Max(0f, 1f - (f - 60) / 10f);
            var aim = home + new Vector3(0.05f, -0.03f, 0f);
            // The last time he puts everything into it and falls off the rock; the wasp lands on him.
            bool fell = j.act == 2 && (round > 0 || f > 62);
            if (fell)
            {
                float k = round > 0 ? 1f : Mathf.Clamp01((f - 62) / 16f);
                frog.localPosition = new Vector3(-0.75f * k, 0.12f * k, -0.1f); frog.localRotation = Quaternion.Euler(0f, 0f, 178f * k);
                ext = 0.25f; mouth = new Vector3(-0.6f, 0.05f, -0.1f); aim = new Vector3(-1.5f, -0.02f, -0.1f);
                w0.localPosition = Vector3.Lerp(w0.localPosition, new Vector3(-0.72f, 1.0f + Mathf.Abs(Mathf.Sin(now * 7f)) * 0.08f, -0.1f), k);
            }
            else
            {
                float crouch = f < 40 ? Mathf.Clamp01((f - 18) / 20f) : Mathf.Max(0f, 1f - (f - 40) / 5f);
                frog.localPosition = Vector3.zero; frog.localRotation = Quaternion.Euler(0f, 0f, f > 78 && f < 96 ? Mathf.Sin((f - 78) * 0.9f) * 7f : 0f);   // shakes his head
                frog.localScale = new Vector3(0.95f * (1f + 0.12f * crouch), 0.95f * (1f - 0.2f * crouch), 0.95f);
            }
            tongue.gameObject.SetActive(ext > 0.02f);
            Tongue(tongue, mouth, Vector3.Lerp(mouth, aim, ext));
            if (f == 41 && phase == Phase.Playing && !fell && j.x > 0f && j.x < gameW) fx.Play("Croak", 0.6f, 0.1f, 0.4f);
        }

        static void Tongue(Transform t, Vector3 a, Vector3 b)
        {
            var d = b - a;
            t.localPosition = (a + b) / 2f; t.localScale = new Vector3(0.07f, Mathf.Max(0.02f, d.magnitude / 2f), 0.07f);
            t.localRotation = Quaternion.FromToRotation(Vector3.up, d.sqrMagnitude > 0.0001f ? d : Vector3.up);
        }

        // ---------------------------------------------------------------- the big gust and the sky above the forest

        void BuildOpenSky()
        {
            if (stars.Count > 0) return;
            var rnd = new System.Random(5); float R() => (float)rnd.NextDouble();
            for (int i = 0; i < 90; i++)
            {
                var s = fx.Glow(transform, new Color(0.8f, 0.88f, 1f), 1f);
                s.transform.position = new Vector3(-24f + R() * 48f, -6f + R() * 22f, 34f);
                stars.Add((s.transform, 0.16f + R() * 0.3f));
            }
            var topMats = new Material[8];
            for (int row = 0; row < 4; row++)
            {
                var c = Color.Lerp(new Color(0.035f, 0.12f, 0.09f), new Color(0.09f, 0.26f, 0.21f), row / 3f);
                topMats[row * 2] = Mat(c, 0.08f); topMats[row * 2 + 1] = Mat(c * 1.7f, 0.1f);
            }
            if (sceneryMoon != null)
            {
                moonHalo = fx.Glow(transform, new Color(0.6f, 1f, 0.75f), 1f);
                var dark = Mat(new Color(0.56f, 0.78f, 0.55f), 0.05f, new Color(0.3f, 0.5f, 0.32f) * 0.7f);
                foreach (var (cx, cy, cr) in new[] { (-0.2f, 0.14f, 0.13f), (0.12f, 0.24f, 0.08f), (0.17f, -0.08f, 0.16f), (-0.12f, -0.2f, 0.1f), (-0.32f, -0.05f, 0.06f), (0.04f, 0.05f, 0.05f) })
                {
                    var crater = Prim(PrimitiveType.Sphere, transform, dark);
                    craterAt.Add(new Vector3(cx, cy, cr)); craters.Add(crater);
                }
            }
            for (int row = 0; row < 4; row++)
                for (int i = 0; i < 13; i++)
                {
                    var t = Model("TreeCrown", transform) ?? Prim(PrimitiveType.Sphere, transform, leafMat);
                    t.name = "Treetop";
                    foreach (var r in t.GetComponentsInChildren<Renderer>())
                    {
                        // Moonlit from behind: deep blue-green, darker towards us, with only the leaf tips catching light.
                        var mats = r.sharedMaterials;
                        for (int k = 0; k < mats.Length; k++) mats[k] = topMats[row * 2 + (mats.Length > 1 && k == mats.Length - 1 ? 1 : 0)];
                        r.sharedMaterials = mats;
                    }
                    float size = 2.3f + R() * 1.5f + row * 0.7f;
                    t.localScale = new Vector3(size, size * 0.62f, size * 0.8f);
                    t.localRotation = Quaternion.Euler(0f, R() * 360f, 0f);
                    float y = -4.75f + row * 0.55f + R() * 0.35f;
                    t.position = new Vector3((i - 6 + R() * 0.5f) * (2.5f + row * 0.6f), y, 0.8f + row * 2.6f);
                    treetops.Add((t, 1f - row * 0.17f, y));
                }
            for (int i = 0; i < 26; i++)
            {
                var l = fx.Glow(transform, Color.white, 1f);
                l.transform.position = new Vector3(Random.Range(-12f, 12f), Random.Range(-4.4f, 4.4f), -0.3f + Random.value);
                l.transform.localScale = new Vector3(2.2f + Random.value * 2.4f, 0.05f + Random.value * 0.05f, 1f);
                gustLines.Add(l);
            }
        }

        void SyncSky(float now, float dt)
        {
            float rise = rules.Course ? Mathf.SmoothStep(0f, 1f, rules.Rise) : 0f, wind = rules.Course ? rules.Tailwind : 0f;
            if (rise > 0f || wind > 0f) BuildOpenSky();
            float halfW = gameW / tuning.pixelsPerUnit / 2f + 3f;
            foreach (var l in gustLines)
            {
                l.enabled = wind > 0.02f;
                if (!l.enabled) continue;
                var p = l.transform.position; p.x -= (16f + l.transform.localScale.x * 4f) * wind * dt;
                if (p.x < -halfW) p = new Vector3(halfW + Random.value * 3f, Random.Range(-4.4f, 4.4f), p.z);
                l.transform.position = p;
                LevelFx.SetGlow(l, new Color(0.7f, 0.92f, 1f) * (0.55f * wind));
            }
            if (phase == Phase.Playing && wind > 0.05f)
            {
                shake = Mathf.Max(shake, 0.05f * wind * (1f - rise));
                if (Random.value < wind * 0.8f)
                    fx.Mote(new Vector3(halfW, Random.Range(-4.5f, 4.5f), -0.2f), new Vector3(-15f - Random.value * 6f, Random.Range(-1f, 1.5f), 0f), Random.value < 0.7f ? new Color(0.45f, 0.85f, 0.3f) : new Color(0.95f, 0.75f, 0.3f), 0.15f, 1.4f);
            }
            if (!dashSaid && wind > 0.02f) { dashSaid = true; fx.Play("Wind", 1f, 0f); Toast("Hold on! The big wind is coming!"); }
            if (!burstDone && rules.Rise > 0.3f)
            {
                burstDone = true; fx.Play("Whoosh", 1f, 0f); fx.Play("Chime", 0.8f, 0f);
                for (int i = 0; i < 5; i++) fx.Burst(ToWorld(NyxX + (i - 2) * 90f, gameH * 0.8f, -0.2f), new Color(0.4f, 0.85f, 0.35f), 24, 5f, 0.24f, 1.2f);
            }
            if (treetops.Count > 0)
            {
                float step = phase == Phase.Playing || phase == Phase.Cleared ? (phase == Phase.Cleared ? 1.6f : rules.Speed * 60f / tuning.pixelsPerUnit) * dt : 0f;
                foreach (var (t, parallax, baseY) in treetops)
                {
                    var p = t.position; p.x -= step * parallax;
                    float span = 13f * (2.5f + (1f - parallax) / 0.17f * 0.6f);
                    if (p.x < -span / 2f) p.x += span;
                    p.y = Mathf.Lerp(baseY - 7f, baseY, rise) + Mathf.Sin(now * 0.8f + p.z + baseY * 9f) * 0.04f;
                    t.position = p;
                    if (t.gameObject.activeSelf != rise > 0.01f) t.gameObject.SetActive(rise > 0.01f);
                }
                foreach (var (t, size) in stars) t.localScale = Vector3.one * (size * rise * (0.75f + 0.25f * Mathf.Sin(now * 2.2f + t.position.x * 5f)));
            }
            if (sceneryRoot == null || Mathf.Approximately(rise, riseShown)) return;
            riseShown = rise;
            sceneryRoot.position = Vector3.down * (13f * rise);
            var sky = Color.Lerp(ForestSky, OpenSky, rise);
            cam.backgroundColor = sky; RenderSettings.fogColor = sky;
            if (sceneryMoon != null)
            {
                sceneryMoon.position = Vector3.Lerp(new Vector3(10f, 6.2f, 26f), new Vector3(halfW < 8f ? 1.2f : 5f, 3.2f, 24f), rise);
                sceneryMoon.localScale = Vector3.one * Mathf.Lerp(3.6f, 9.5f, rise);
                float d = sceneryMoon.localScale.x;
                for (int i = 0; i < craters.Count; i++)
                {
                    var c = craterAt[i];
                    float z = Mathf.Sqrt(Mathf.Max(0f, 0.25f - c.x * c.x - c.y * c.y));
                    craters[i].position = sceneryMoon.position + new Vector3(c.x, c.y, -z) * d;
                    craters[i].rotation = Quaternion.LookRotation(new Vector3(c.x, c.y, -z));
                    craters[i].localScale = new Vector3(c.z * 2f, c.z * 2f, 0.012f) * (d * Mathf.Clamp01(rise * 2f));
                }
                if (moonHalo != null)
                {
                    moonHalo.transform.position = sceneryMoon.position + Vector3.forward * 5f;
                    moonHalo.transform.localScale = Vector3.one * d * 3.4f;
                    LevelFx.SetGlow(moonHalo, new Color(0.5f, 0.95f, 0.7f) * (0.75f * rise));
                }
            }
        }

        // ---------------------------------------------------------------- every frame

        void SyncCourse(float now)
        {
            float dt = phase == Phase.Paused ? 0f : Time.deltaTime;
            if (!FireWorldId && !JungleId) SyncSky(now, dt); SyncJungle(now);
            if (!rules.Course) return;
            if (backFade > 0f) backFade = Mathf.Max(0f, backFade - dt * 1.4f);
            SyncLanterns(now);
            foreach (var g in rules.gusts) SyncGust(g, dt);
            foreach (var p in rules.pods)
            {
                if (p.view == null) p.view = MakePod(p);
                p.view.position = ToWorld(p.x + (p.hurt > 0 ? (p.hurt % 2 == 0 ? 4f : -4f) : 0f), p.y, -0.05f);
                p.view.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(p.ph) * 6f);
            }
            foreach (var p in rules.pageItems)
            {
                if (p.view == null) p.view = MakePage();
                p.view.position = ToWorld(p.x, p.y + Mathf.Sin(p.ph) * 7f, -0.25f);
                p.view.rotation = Quaternion.Euler(0f, Mathf.Sin(now * 2f) * 28f, Mathf.Sin(now * 1.5f) * 9f);
                if (Random.value < 0.12f) fx.Mote(p.view.position + (Vector3)Random.insideUnitCircle * 0.5f, Vector3.up * 0.4f, PageCol, 0.08f, 0.6f);
            }
            foreach (var j in rules.jokes) SyncJoke(j, now);
            foreach (var a in rules.warnings)
            {
                if (a.view == null) { a.view = new GameObject("Swarm warning").transform; a.view.SetParent(dynamicRoot, false); fx.Glow(a.view, Color.red, 1f); }
                float pulse = 0.55f + 0.45f * Mathf.Sin(a.t * 0.45f);
                a.view.position = ToWorld(20f, a.y, -0.4f);
                a.view.GetChild(0).localScale = new Vector3(2.4f, 0.75f, 1f) * (0.8f + 0.3f * pulse);
                LevelFx.SetGlow(a.view.GetChild(0).GetComponent<Renderer>(), new Color(1f, 0.25f, 0.15f) * (0.4f + 0.8f * pulse));
            }
            foreach (var e in rules.foes) if (e.rear && e.view != null) e.view.rotation = Quaternion.Euler(0f, 180f, Mathf.Sin(e.ph * 3f) * 6f);

            // Cleared: a happy loop, the way she always does it.
            if (phase == Phase.Cleared)
            {
                clearT += dt;
                float k = Mathf.Clamp01(clearT / 1.25f), a = Mathf.SmoothStep(0f, 1f, k) * Mathf.PI * 2f;
                nyxRoot.position += new Vector3(Mathf.Sin(a) * 1.25f + clearT * 0.5f, 1.25f - Mathf.Cos(a) * 1.25f, 0f);
                nyxRoot.rotation = Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg);
                if (k < 1f) fx.Mote(nyxRoot.position, Vector3.zero, PageCol, 0.16f, 0.9f);
            }
        }

        GUIStyle windNote;

        void CourseGUI(float w)
        {
            if (!rules.Course) return;
            if (backFade > 0.01f)
            {
                var c = GUI.color; GUI.color = new Color(0.02f, 0.03f, 0.05f, Mathf.Clamp01(backFade * 1.3f));
                GUI.DrawTexture(new Rect(0, 0, w, RefScreenHeight), Texture2D.whiteTexture); GUI.color = c;
            }
            if (Mathf.Abs(rules.WindPush) > 0.05f && phase == Phase.Playing)
            {
                // Arrows beside Nyx, so the wind lifting or pressing her never looks like the controls slipping.
                bool up = rules.WindPush < 0f; float px = NyxX / gameW * w, py = nyx.Y / gameH * RefScreenHeight, run = Time.time * 1.5f % 1f;
                var c1 = GUI.color;
                for (int i = 0; i < 3; i++)
                {
                    float k = (i + run) / 3f;
                    GUI.color = (up ? new Color(0.6f, 1f, 0.75f) : new Color(1f, 0.7f, 0.45f)) * new Color(1f, 1f, 1f, Mathf.Sin(k * Mathf.PI));
                    GUI.Label(new Rect(px + 58f, py - 24f + (up ? 44f - 88f * k : 88f * k - 44f), 40, 48), up ? "▲" : "▼", big);
                }
                if (!up)
                {
                    windNote ??= new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold };
                    GUI.color = new Color(1f, 0.82f, 0.62f, 0.95f); GUI.Label(new Rect(px - 40f, py + 46f, 220, 24), "Wind! Tap to fight it", windNote);
                }
                GUI.color = c1;
            }
            foreach (var a in rules.warnings)
            {
                var c0 = GUI.color; GUI.color = new Color(1f, 0.9f, 0.5f, 0.5f + 0.5f * Mathf.Sin(a.t * 0.45f));
                GUI.Label(new Rect(4, a.y / gameH * RefScreenHeight - 24f, 40, 48), "!", big);
                GUI.color = c0;
            }
        }

        /// <summary>Keeps the pages found, even if this run was not the best one.</summary>
        void SavePages() { if (rules.Course && testLevel == null && rules.PagesFound != 0) GameState.RecordFound(LevelId, rules.PagesFound); }
    }
}
