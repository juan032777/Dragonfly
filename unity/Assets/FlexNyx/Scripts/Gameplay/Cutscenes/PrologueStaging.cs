using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Cutscenes
{
    /// <summary>
    /// Staging for STORY.intro ("Prologue: The Fall"), panels 0-10. The Greys' ship half is shown from the forest
    /// floor for now (the ship high in the night sky, Flex falling as a light, the Heartglows scattering) until the
    /// ship and lab sets exist; the forest half is the crash, Nyx's practice flight, the meeting and the ride.
    /// </summary>
    public static class PrologueStaging
    {
        class State : MonoBehaviour
        {
            public Transform ship, comet, cometLight;
            public readonly List<Transform> heartglows = new List<Transform>();
            public readonly List<Vector3> glowDirs = new List<Vector3>();
            public CharacterRig rider;
            public bool landed, scattered, onBoard, hovering;
            public float getUp = -1f;   // time the get-up started (-1 = lying / not started)
            public bool lying = true;
        }

        static readonly Vector3 ShipPos = new Vector3(-3f, 34f, 14f);   // high over the clearing, seen through the canopy gap
        static readonly Vector3 Crater = new Vector3(0.2f, 0.3f, 0.3f);
        static readonly Vector3 SkyCam = new Vector3(0.8f, 1.2f, -2.2f);
        static readonly Color[] GlowColors =
        {
            new Color(0.4f, 1f, 0.45f), new Color(1f, 0.5f, 0.15f), new Color(0.25f, 0.65f, 1f),
            new Color(0.75f, 0.95f, 1f), new Color(0.75f, 0.35f, 1f),
        };

        static State S(CutscenePlayer p)
        {
            var s = p.GetComponent<State>();
            if (s == null) { s = p.gameObject.AddComponent<State>(); Build(p, s); }
            return s;
        }

        // ---------------------------------------------------------------- props

        static Material Lit(Color c, float smooth, float metal, Color? emit = null)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = c };
            m.SetFloat("_Smoothness", smooth); m.SetFloat("_Metallic", metal);
            if (emit.HasValue) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", emit.Value); }
            return m;
        }

        static Material Additive(Color c)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 2f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.EnableKeyword("_BLENDMODE_ADD");
            m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
            m.SetInt("_ZWrite", 0); m.renderQueue = 3100; m.color = c;
            return m;
        }

        static Transform Ball(Transform parent, Material m, float size)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localScale = Vector3.one * size;
            var r = go.GetComponent<Renderer>(); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go.transform;
        }

        static void Trail(Transform t, Color c, float width, float time)
        {
            var tr = t.gameObject.AddComponent<TrailRenderer>();
            tr.time = time; tr.startWidth = width; tr.endWidth = 0f; tr.minVertexDistance = 0.05f;
            tr.material = Additive(new Color(c.r * 2.5f, c.g * 2.5f, c.b * 2.5f, 1f));
            tr.colorGradient = new Gradient
            {
                colorKeys = new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(c, 1f) },
                alphaKeys = new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) },
            };
            tr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        static void Build(CutscenePlayer p, State s)
        {
            var root = p.set.transform;
            // The Greys' mothership: a dark saucer with a ring of lights and a glowing belly.
            s.ship = new GameObject("Greys mothership").transform;
            s.ship.SetParent(root, false);
            s.ship.position = ShipPos;
            var hull = Ball(s.ship, Lit(new Color(0.16f, 0.17f, 0.2f), 0.75f, 0.85f), 1f);
            hull.localScale = new Vector3(18f, 2.6f, 18f);
            var dome = Ball(s.ship, Lit(new Color(0.12f, 0.13f, 0.16f), 0.8f, 0.9f), 1f);
            dome.localScale = new Vector3(7f, 3.4f, 7f); dome.localPosition = new Vector3(0f, 0.9f, 0f);
            var ringMat = Lit(Color.black, 0.2f, 0f, new Color(0.45f, 1f, 0.7f) * 1.6f);
            for (int i = 0; i < 16; i++)
            {
                float a = i / 16f * Mathf.PI * 2f;
                Ball(s.ship, ringMat, 0.55f).localPosition = new Vector3(Mathf.Cos(a) * 8.2f, -0.4f, Mathf.Sin(a) * 8.2f);
            }
            var belly = Ball(s.ship, Lit(Color.black, 0.2f, 0f, new Color(0.35f, 0.9f, 0.6f) * 1.6f), 1f);
            belly.localScale = new Vector3(4f, 0.6f, 4f); belly.localPosition = new Vector3(0f, -1.2f, 0f);
            // Five Heartglows humming in a row in the lab window (the belly), as small lights.
            for (int i = 0; i < 5; i++)
            {
                var g = Ball(s.ship, Lit(Color.black, 0.2f, 0f, GlowColors[i] * 2.5f), 0.7f);
                g.localPosition = new Vector3(-1.6f + i * 0.8f, -1.45f, -1.6f);
                Trail(g, GlowColors[i], 0.6f, 1.4f);
                g.GetComponent<TrailRenderer>().emitting = false;
                s.heartglows.Add(g);
                s.glowDirs.Add(Quaternion.Euler(0f, i * 72f + 20f, 0f) * new Vector3(1f, 0.35f, 0f));
            }

            // Flex, falling: a bright light with a long trail.
            s.comet = Ball(root, Lit(Color.black, 0.2f, 0f, new Color(0.8f, 1f, 0.9f) * 8f), 0.6f);
            s.comet.name = "Falling Flex";
            Trail(s.comet, new Color(0.7f, 1f, 0.9f), 0.9f, 1.1f);
            var l = new GameObject("Falling light").AddComponent<Light>();
            l.type = LightType.Point; l.color = new Color(0.75f, 1f, 0.9f); l.range = 14f; l.intensity = 4f;
            l.transform.SetParent(s.comet, false);
            s.cometLight = l.transform;
            s.comet.gameObject.SetActive(false);
        }

        public static void Reset(CutscenePlayer p)
        {
            var s = p.GetComponent<State>();
            if (s == null) return;
            s.landed = s.scattered = s.onBoard = s.hovering = false;
            s.getUp = -1f; s.lying = true;
            s.comet.gameObject.SetActive(false);
            for (int i = 0; i < s.heartglows.Count; i++)
            {
                var g = s.heartglows[i];
                g.SetParent(s.ship, false);
                g.localPosition = new Vector3(-1.6f + i * 0.8f, -1.45f, -1.6f);
                g.GetComponent<TrailRenderer>().emitting = false;
                g.gameObject.SetActive(true);
            }
            if (s.rider != null) { Object.Destroy(s.rider.gameObject); s.rider = null; }
            if (p.set.flex != null) p.set.flex.SetVisible(true);
            p.set.nyxRoot.position = p.set.nyxHome;
            p.set.nyxRoot.rotation = Quaternion.Euler(0f, 35f, 0f);
        }

        // ---------------------------------------------------------------- shots

        public static List<CutShot> Shots(CutscenePlayer p)
        {
            var set = p.set;
            S(p);
            Vector3 flexFace = ForestCrashSet.FlexSpot + new Vector3(0f, 1.45f, 0f);
            Vector3 nyxFace = ForestCrashSet.NyxSpot + new Vector3(0.6f, 0.15f, 0.5f);
            Vector3 shipLook = ShipPos + new Vector3(0f, -1f, 0f);
            var list = new List<CutShot>();

            // 0  Far above the Wild drifts the mothership...
            list.Add(new CutShot
            {
                panel = 0, fog = false, fov = 36f, focus = 40f, aperture = 16f, move = 8f,
                camFrom = SkyCam, camTo = SkyCam + new Vector3(-0.3f, 0.2f, 0.3f),
                lookFrom = shipLook + new Vector3(10f, -6f, 0f), lookTo = shipLook,
                start = pl => { var s = S(pl); s.lying = true; s.hovering = false; if (pl.set.flex != null) pl.set.flex.SetVisible(false); if (pl.set.nyx != null) pl.set.nyx.SetVisible(false); },
                tick = (pl, t) => S(pl).ship.position = ShipPos + new Vector3(Mathf.Sin(t * 0.2f) * 0.6f, Mathf.Sin(t * 0.5f) * 0.25f, 0f),
            });
            // 1  Strapped to a table... five Heartglows hum
            list.Add(new CutShot
            {
                panel = 1, fog = false, fov = 22f, focus = 50f, aperture = 16f, move = 7f,
                camFrom = SkyCam, camTo = SkyCam + new Vector3(0f, 0.05f, 0f),
                lookFrom = shipLook + new Vector3(0f, -0.6f, -1.2f), lookTo = shipLook + new Vector3(0f, -0.4f, -1.4f),
                start = pl => pl.fx.Play("Chime", 0.5f, 0f),
                tick = (pl, t) =>
                {
                    var s = S(pl);
                    for (int i = 0; i < s.heartglows.Count; i++)
                        s.heartglows[i].localScale = Vector3.one * (0.7f + 0.15f * Mathf.Sin(t * 4f + i));
                },
            });
            // 2  FLEX: Okay. Not today.
            list.Add(new CutShot
            {
                panel = 2, fog = false, fov = 13f, focus = 50f, aperture = 16f, move = 3f,
                camFrom = SkyCam, camTo = SkyCam,
                lookFrom = shipLook + new Vector3(0f, -0.5f, -1.5f), lookTo = shipLook + new Vector3(0f, -0.5f, -1.5f),
                tick = (pl, t) => { if (t > 1.0f && t < 1.05f) pl.Flash(0.25f); },
            });
            // 3  He grabs the Heartglows, smashes a window, and jumps.
            list.Add(new CutShot
            {
                panel = 3, fog = false, fov = 30f, focus = 40f, aperture = 16f, move = 6f,
                camFrom = SkyCam, camTo = SkyCam + new Vector3(0f, -0.2f, 0f),
                lookFrom = shipLook, lookTo = Vector3.Lerp(shipLook, Crater, 0.35f),
                start = pl =>
                {
                    var s = S(pl);
                    pl.Flash(0.6f); pl.fx.Play("Crack", 0.8f, 0f); pl.fx.Play("Whoosh", 0.9f, 0f);
                    s.comet.gameObject.SetActive(true);
                    s.comet.position = ShipPos + new Vector3(0f, -1.5f, -1.6f);
                    foreach (var g in s.heartglows) g.SetParent(s.comet, true);
                },
                tick = (pl, t) =>
                {
                    var s = S(pl);
                    float k = Mathf.Clamp01(t / 6f);
                    s.comet.position = Vector3.Lerp(ShipPos + new Vector3(0f, -1.5f, -1.6f), Vector3.Lerp(ShipPos, Crater, 0.5f), k * k * 0.9f + k * 0.1f);
                    for (int i = 0; i < s.heartglows.Count; i++)
                        s.heartglows[i].localPosition = Quaternion.Euler(0f, t * 220f + i * 72f, 0f) * new Vector3(1.4f, 0f, 0f);
                },
            });
            // 4  Halfway down, the Heartglows tear loose and scatter across the five realms.
            list.Add(new CutShot
            {
                panel = 4, fog = false, fov = 34f, focus = 30f, aperture = 16f, move = 6f,
                camFrom = SkyCam + new Vector3(0f, -0.2f, 0f), camTo = SkyCam + new Vector3(0.4f, -0.3f, 0.2f),
                lookFrom = Vector3.Lerp(ShipPos, Crater, 0.5f), lookTo = Vector3.Lerp(ShipPos, Crater, 0.62f),
                start = pl =>
                {
                    var s = S(pl);
                    pl.fx.Play("Chime", 0.9f, 0f); pl.Flash(0.35f);
                    foreach (var g in s.heartglows) { g.SetParent(pl.set.transform, true); g.GetComponent<TrailRenderer>().emitting = true; }
                    s.scattered = true;
                },
                tick = (pl, t) =>
                {
                    var s = S(pl);
                    s.comet.position = Vector3.Lerp(Vector3.Lerp(ShipPos, Crater, 0.5f), Vector3.Lerp(ShipPos, Crater, 0.72f), Mathf.Clamp01(t / 6f));
                    for (int i = 0; i < s.heartglows.Count; i++)
                    {
                        var g = s.heartglows[i];
                        g.position += (s.glowDirs[i] * 9f + Vector3.up * (2.5f - t * 1.5f)) * Time.deltaTime;
                        if (t > 4.5f) g.gameObject.SetActive(false);   // gone over the horizon
                    }
                },
            });
            // 5  He crashes into a forest no map has ever shown.
            list.Add(new CutShot
            {
                panel = 5, fov = 40f, focus = 7.5f, aperture = 5.6f, move = 7f,
                camFrom = new Vector3(3.6f, 3.4f, -4.8f), camTo = new Vector3(2.8f, 1.8f, -4.0f),
                lookFrom = new Vector3(0f, 1.2f, 0f), lookTo = new Vector3(-0.4f, 0.8f, -0.4f),
                start = pl =>
                {
                    var s = S(pl);
                    s.landed = false; s.lying = true;
                    s.comet.gameObject.SetActive(true);
                    s.comet.position = Crater + new Vector3(-6f, 14f, 10f);
                    if (pl.set.flex != null) pl.set.flex.SetVisible(false);
                },
                tick = (pl, t) =>
                {
                    var s = S(pl);
                    if (!s.landed)
                    {
                        float k = Mathf.Clamp01(t / 0.7f);
                        s.comet.position = Vector3.Lerp(Crater + new Vector3(-6f, 14f, 10f), Crater, k * k);
                        if (k >= 1f)
                        {
                            s.landed = true;
                            s.comet.gameObject.SetActive(false);
                            pl.Flash(1f); pl.Shake(1f);
                            pl.fx.Play("Boom", 1f, 0f);
                            pl.fx.Burst(Crater + Vector3.up * 0.3f, new Color(1f, 0.65f, 0.3f), 40, 4.5f, 0.16f, 1.1f);
                            if (pl.set.flex != null) pl.set.flex.SetVisible(true);
                        }
                    }
                },
            });
            // 6  Nearby, a small dragonfly was out alone, practicing her flying under the stars...
            Vector3 loopC = new Vector3(-0.5f, 6.5f, 2.5f);   // high over the clearing
            list.Add(new CutShot
            {
                panel = 6, fov = 38f, focus = 9f, aperture = 4f, move = 8f,
                camFrom = new Vector3(2.6f, 1.2f, -3.6f), camTo = new Vector3(2.3f, 1.4f, -3.2f),
                lookFrom = loopC + new Vector3(0f, -0.5f, 0f), lookTo = loopC,
                start = pl => { if (pl.set.nyx != null) { pl.set.nyx.SetVisible(true); pl.set.nyx.Play("Fly", 0.1f, 1.3f); } },
                tick = (pl, t) =>
                {
                    float a = t * 1.3f;
                    var pos = loopC + new Vector3(Mathf.Cos(a) * 3f, Mathf.Sin(a * 2f) * 0.7f, Mathf.Sin(a) * 2f);
                    var vel = new Vector3(-Mathf.Sin(a) * 3f, Mathf.Cos(a * 2f) * 1.4f, Mathf.Cos(a) * 2f);
                    pl.set.nyxRoot.position = pos;
                    pl.set.nyxRoot.rotation = Quaternion.LookRotation(vel.normalized) * Quaternion.Euler(0f, 0f, -25f);
                },
            });
            // 7  She saw a light fall from the sky. Everyone else stayed hidden. She followed it.
            list.Add(new CutShot
            {
                panel = 7, fov = 36f, focus = 6f, aperture = 3.2f, move = 7f,
                camFrom = new Vector3(-3.2f, 2.4f, -4.4f), camTo = new Vector3(-2.2f, 2.0f, -4.6f),
                lookFrom = loopC, lookTo = ForestCrashSet.NyxSpot,
                tick = (pl, t) =>
                {
                    float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.8f) / 4.5f));
                    var from = loopC + new Vector3(3f, 0f, 0f);
                    var mid = (from + ForestCrashSet.NyxSpot) * 0.5f + Vector3.up * 1.5f;
                    var a = Vector3.Lerp(from, mid, k); var b = Vector3.Lerp(mid, ForestCrashSet.NyxSpot, k);
                    var pos = Vector3.Lerp(a, b, k);
                    var dir = (ForestCrashSet.NyxSpot - from).normalized;
                    pl.set.nyxRoot.position = pos;
                    pl.set.nyxRoot.rotation = Quaternion.Slerp(Quaternion.LookRotation(dir), Quaternion.Euler(0f, 35f, 0f), Mathf.Clamp01((k - 0.7f) / 0.3f));
                    if (k >= 1f && pl.set.nyx != null) pl.set.nyx.Play("Hover", 0.3f);
                },
            });
            // 8  NYX: You fell out of the SKY...   (Flex sits up and gets to his feet)
            list.Add(new CutShot
            {
                panel = 8, fov = 30f, focus = 3.1f, aperture = 2.0f, move = 6f,
                camFrom = flexFace + new Vector3(1.15f, 0.3f, 1.0f), camTo = flexFace + new Vector3(1.0f, 0.25f, 0.8f),
                lookFrom = nyxFace, lookTo = nyxFace + new Vector3(0f, -0.05f, 0f),
                start = pl =>
                {
                    var s = S(pl);
                    pl.set.nyxRoot.position = pl.set.nyxHome; pl.set.nyxRoot.rotation = Quaternion.Euler(0f, 35f, 0f);
                    if (pl.set.nyx != null) pl.set.nyx.Play("Hover", 0.2f);
                    if (s.lying) s.getUp = 0.2f;
                    s.hovering = true;
                },
            });
            // 9  FLEX: First time. Hopefully the last...
            list.Add(new CutShot
            {
                panel = 9, fov = 30f, focus = 1.6f, aperture = 1.8f, move = 6f,
                camFrom = flexFace + new Vector3(-1.1f, -0.5f, -1.5f), camTo = flexFace + new Vector3(-0.85f, -0.4f, -1.1f),
                lookFrom = flexFace + new Vector3(0f, -0.05f, 0f), lookTo = flexFace,
                start = pl => { var s = S(pl); s.lying = false; s.getUp = -1f; },
            });
            // 10 NYX: I'm Nyx! ... Hop on, Fell-From-The-Sky.  (she dips, he hops on, they lift off)
            list.Add(new CutShot
            {
                panel = 10, fov = 34f, focus = 3.8f, aperture = 2.4f, move = 9f,
                // behind Nyx's shoulder so both line up on a tall phone screen; they fly away from us
                camFrom = new Vector3(-3.4f, 1.6f, -4.2f), camTo = new Vector3(-3.8f, 1.3f, -4.6f),
                lookFrom = new Vector3(-0.7f, 1.0f, -0.8f), lookTo = new Vector3(0.4f, 3.6f, 0.4f),
                start = pl => { var s = S(pl); s.lying = false; s.getUp = -1f; s.hovering = false; },
                tick = (pl, t) =>
                {
                    var s = S(pl);
                    float dip = Mathf.SmoothStep(0f, -0.6f, Mathf.Clamp01((t - 2.2f) / 1.2f));
                    if (t > 4.2f && !s.onBoard && pl.set.nyx != null)
                    {
                        s.onBoard = true;
                        s.rider = CharacterRig.SeatRider(pl.set.nyx, closeUp: true);
                        if (pl.set.flex != null) pl.set.flex.SetVisible(false);
                        pl.fx.Play("Flap", 1f, 0f); pl.fx.Play("Chime", 0.6f, 0f);
                        pl.fx.Burst(pl.set.nyxRoot.position, new Color(0.7f, 1f, 0.6f), 14, 2f, 0.1f, 0.6f);
                    }
                    float lift = t > 5f ? Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 5f) / 3f)) : 0f;
                    if (pl.set.nyx != null && t > 5f) pl.set.nyx.Play("Fly", 0.2f, 1.4f);
                    pl.set.nyxRoot.position = pl.set.nyxHome + new Vector3(lift * 3f, dip * (1f - lift) + lift * 5f, lift * 3.5f);
                    pl.set.nyxRoot.rotation = Quaternion.Slerp(Quaternion.Euler(0f, 35f, 0f), Quaternion.Euler(-25f, 40f, 0f), lift);
                },
            });
            return list;
        }

        // ---------------------------------------------------------------- acting (after the animation pose)

        public static void Act(CutscenePlayer p, string speaking, float t)
        {
            var s = p.GetComponent<State>();
            var set = p.set;
            if (s == null || set == null) return;

            // Flex lying in the crater, sitting up and standing (pivot at his feet).
            if (set.flexRoot != null)
            {
                var standing = Quaternion.Euler(0f, -150f, 0f);
                var lyingRot = Quaternion.Euler(-82f, -150f, 0f);
                if (s.lying && s.getUp < 0f) { set.flexRoot.rotation = lyingRot; set.flexRoot.position = ForestCrashSet.FlexSpot + new Vector3(0f, 0.18f, 0f); }
                else if (s.lying)
                {
                    float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - s.getUp) / 1.6f));
                    set.flexRoot.rotation = Quaternion.Slerp(lyingRot, standing, k);
                    set.flexRoot.position = ForestCrashSet.FlexSpot + new Vector3(0f, 0.18f * (1f - k), 0f);
                    if (k >= 1f) s.lying = false;
                }
                else { set.flexRoot.rotation = standing; set.flexRoot.position = ForestCrashSet.FlexSpot; }
            }

            // Speakers nod and tilt; Nyx bobs while hovering and bounces when she talks.
            if (set.flexHead != null && speaking == "FLEX")
                set.flexHead.localRotation *= Quaternion.Euler(Mathf.Sin(Time.time * 7f) * 4f, Mathf.Sin(Time.time * 2.5f) * 5f, 0f);
            if (set.nyxHead != null && speaking == "NYX")
                set.nyxHead.localRotation *= Quaternion.Euler(Mathf.Sin(Time.time * 8f) * 6f, Mathf.Sin(Time.time * 3f) * 8f, 0f);
            if (s.hovering && set.nyxRoot != null)
            {
                float bob = Mathf.Sin(Time.time * 2.1f) * 0.08f + (speaking == "NYX" ? Mathf.Abs(Mathf.Sin(Time.time * 9f)) * 0.05f : 0f);
                set.nyxRoot.position = set.nyxHome + new Vector3(0f, bob, 0f);
            }
            if (set.emberLight != null) set.emberLight.intensity = s.landed ? 1.9f + Mathf.PerlinNoise(Time.time * 3f, 0f) * 0.8f : 0f;
        }
    }
}
