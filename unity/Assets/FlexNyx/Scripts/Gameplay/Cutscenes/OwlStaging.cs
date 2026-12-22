using System.Collections.Generic;
using FlexNyx.Data;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FlexNyx.Gameplay.Cutscenes
{
    /// <summary>
    /// Staging for The Great Owl's story scenes (index8.html STORY.before_e7 "The Great Owl" and STORY.after_e7
    /// "The Forest Wakes"). The set is the top of the giant tree, high above the forest roof at night: the owl in her
    /// nest with her wings wrapped around the fallen green Heartglow, Nyx hovering in front with Flex on her back.
    /// The forest has lost its colour until the Heartglow bursts free; then the colour floods back, the owl softens,
    /// and Nyx and Flex fly off toward the orange glow of the Fire Realm.
    /// </summary>
    [NoAutoStaticsCleanup] // only a cached glow texture is static
    public partial class OwlStaging : ICutStaging
    {
        readonly bool after;
        public OwlStaging(string storyId) { after = storyId == "after_e7"; }

        // The nest top sits far from the crash clearing, so the clearing is fogged out of every shot.
        static readonly Vector3 N = new Vector3(400f, 60f, 0f);
        const float OwlScale = 2.2f;
        static readonly Vector3 OwlPos = N + new Vector3(0f, 2.3f, 0.8f);
        static readonly Vector3 OwlFace = N + new Vector3(0f, 4.4f, 0.6f);
        static readonly Vector3 NyxHome = N + new Vector3(2.6f, 3.0f, -5.0f);
        static readonly Quaternion NyxFacing = Quaternion.LookRotation(new Vector3(-2.6f, 0f, 5.8f));   // at the owl
        static readonly Vector3 GlowHome = N + new Vector3(0f, 2.6f, -0.5f);
        static readonly Vector3 FireDir = new Vector3(-0.55f, 0.05f, 0.83f);
        static readonly Color Green = new Color(0.4f, 1f, 0.45f);
        const float GreySat = -30f, FullSat = 22f;

        class State
        {
            public Transform root, owl, wingL, wingR, glow, fireGlow, stern, calm;
            public Light glowLight, fireLight;
            public CharacterRig rider;
            public ColorAdjustments colour;
            public readonly List<Material> owlEyes = new List<Material>();
            public float sat = GreySat, wrap = 1f, lean, nyxSurge;
            public bool glowFree, burst, flying;
            public Vector3 nyxPos;
        }
        State s;

        // ---------------------------------------------------------------- set

        static Material Lit(Color c, float smooth = 0.2f, Color? emit = null)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = c };
            m.SetFloat("_Smoothness", smooth);
            if (emit.HasValue) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", emit.Value); }
            return m;
        }

        static Material Additive(Color c)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 2f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.EnableKeyword("_BLENDMODE_ADD");
            m.SetFloat("_SrcBlend", (int)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (int)BlendMode.One);
            m.SetFloat("_ZWrite", 0f); m.renderQueue = 3100; m.color = c;
            return m;
        }

        static Transform Model(PropSet set, string name, Transform parent, Vector3 pos, Vector3 scale, Quaternion rot)
        {
            var prefab = set != null ? set.Get(name) : null;
            if (prefab == null) return null;
            var holder = new GameObject(name).transform;
            holder.SetParent(parent, false);
            var go = Object.Instantiate(prefab, holder);
            go.transform.localRotation = prefab.transform.localRotation;
            go.transform.localScale = prefab.transform.localScale;
            holder.position = pos; holder.rotation = rot; holder.localScale = scale;
            return holder;
        }

        void Build(CutscenePlayer p)
        {
            s = new State();
            var forest = PropSet.Load("ancientforest");
            var climb = PropSet.Load("climb");
            var owlSet = PropSet.Load("greatowl");
            s.root = new GameObject("Giant tree top").transform;
            s.root.SetParent(p.set.transform, false);

            // The trunk falling away into the dark, a few big limbs, and the nest on top.
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(trunk.GetComponent<Collider>());
            trunk.transform.SetParent(s.root, false);
            trunk.transform.position = N + new Vector3(0f, -30f, 0.8f);
            trunk.transform.localScale = new Vector3(5.5f, 30f, 5.5f);
            trunk.GetComponent<Renderer>().sharedMaterial = Lit(new Color(0.3f, 0.2f, 0.12f), 0.1f);
            var rnd = new System.Random(5);
            for (int i = 0; i < 7; i++)
            {
                float a = i / 7f * 360f + (float)rnd.NextDouble() * 30f;
                var dir = Quaternion.Euler(0f, a, 0f) * Vector3.right;
                Model(climb, i % 2 == 0 ? "ClimbBranch" : "ClimbBranchSmall", s.root, N + new Vector3(0f, -1.5f - i * 1.6f, 0.8f) + dir * 2.4f,
                      Vector3.one * (5f + (float)rnd.NextDouble() * 2f), Quaternion.FromToRotation(Vector3.left, dir));
            }
            Model(climb, "OwlNest", s.root, N + new Vector3(0f, -0.4f, 0.8f), Vector3.one * 3.2f, Quaternion.identity);

            // The forest roof far below: big crowns fading into the fog.
            for (int i = 0; i < 46; i++)
            {
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f, r = 8f + (float)rnd.NextDouble() * 40f;
                Model(forest, i % 2 == 0 ? "BgTree" : "BgTreeTall", s.root, N + new Vector3(Mathf.Cos(a) * r, -34f - (float)rnd.NextDouble() * 6f, Mathf.Sin(a) * r),
                      Vector3.one * (10f + (float)rnd.NextDouble() * 6f), Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f));
            }
            Model(forest, "Moon", s.root, N + new Vector3(12f, 26f, 40f), Vector3.one * 3.5f, Quaternion.identity);
            var moonLight = new GameObject("Moon over the nest").AddComponent<Light>();
            moonLight.type = LightType.Point; moonLight.range = 30f; moonLight.intensity = 2.2f; moonLight.color = new Color(0.75f, 0.85f, 1f);
            moonLight.transform.SetParent(s.root, false); moonLight.transform.position = N + new Vector3(4f, 10f, 8f);

            // The Great Owl: body plus two wings that can wrap around the Heartglow.
            s.owl = new GameObject("The Great Owl").transform;
            s.owl.SetParent(s.root, false);
            s.owl.position = OwlPos;
            var body = Model(owlSet, "GreatOwl", s.owl, OwlPos, Vector3.one * OwlScale, Quaternion.identity);
            // Her gentle face for "The Forest Wakes": raised brows, heavy lids. Swapped in when the Heartglow bursts free.
            s.stern = body;
            s.calm = Model(owlSet, "GreatOwlCalm", s.owl, OwlPos, Vector3.one * OwlScale, Quaternion.identity);
            if (body == null)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Sphere); Object.Destroy(b.GetComponent<Collider>());
                b.transform.SetParent(s.owl, false); b.transform.localScale = new Vector3(2.4f, 3.2f, 2.2f);
                b.GetComponent<Renderer>().sharedMaterial = Lit(new Color(0.36f, 0.25f, 0.1f));
            }
            s.wingR = new GameObject("Wing R").transform; s.wingR.SetParent(s.owl, false); s.wingR.localPosition = new Vector3(0.5f, 0.35f, 0.1f) * OwlScale;
            s.wingL = new GameObject("Wing L").transform; s.wingL.SetParent(s.owl, false); s.wingL.localPosition = new Vector3(-0.5f, 0.35f, 0.1f) * OwlScale;
            var wr = Model(owlSet, "OwlWing", s.wingR, s.wingR.position, new Vector3(-OwlScale * 1.3f, OwlScale * 1.3f, OwlScale * 1.3f), Quaternion.identity);
            var wl = Model(owlSet, "OwlWing", s.wingL, s.wingL.position, Vector3.one * OwlScale * 1.3f, Quaternion.identity);
            foreach (var r in s.owl.GetComponentsInChildren<Renderer>())
            {
                r.shadowCastingMode = ShadowCastingMode.On;
                foreach (var m in r.materials) if (m.name.ToLowerInvariant().Contains("eye")) s.owlEyes.Add(m);
            }

            // The Heartglow: a green light the owl hugs.
            s.glow = new GameObject("Heartglow").transform;
            s.glow.SetParent(s.root, false);
            var core = GameObject.CreatePrimitive(PrimitiveType.Sphere); Object.Destroy(core.GetComponent<Collider>());
            core.transform.SetParent(s.glow, false); core.transform.localScale = Vector3.one * 0.4f;
            core.GetComponent<Renderer>().sharedMaterial = Lit(Color.black, 0.3f, Green * 6f);
            var halo = GameObject.CreatePrimitive(PrimitiveType.Sphere); Object.Destroy(halo.GetComponent<Collider>());
            halo.transform.SetParent(s.glow, false); halo.transform.localScale = Vector3.one * 1.4f;
            var hm = Additive(new Color(Green.r * 1.5f, Green.g * 1.5f, Green.b * 1.5f, 0.6f));
            hm.SetTexture("_BaseMap", SoftGlow()); hm.mainTexture = SoftGlow();
            halo.GetComponent<Renderer>().sharedMaterial = hm;
            halo.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            s.glowLight = new GameObject("Heartglow light").AddComponent<Light>();
            s.glowLight.type = LightType.Point; s.glowLight.color = Green; s.glowLight.range = 9f; s.glowLight.intensity = 4f;
            s.glowLight.transform.SetParent(s.glow, false);
            var tr = s.glow.gameObject.AddComponent<TrailRenderer>();
            tr.time = 0.8f; tr.startWidth = 0.5f; tr.endWidth = 0f; tr.material = Additive(new Color(1f, 2.5f, 1.1f, 1f)); tr.emitting = false;

            // The Fire Realm, a warm glow on the far horizon.
            s.fireGlow = GameObject.CreatePrimitive(PrimitiveType.Quad).transform;
            Object.Destroy(s.fireGlow.GetComponent<Collider>());
            s.fireGlow.SetParent(s.root, false);
            s.fireGlow.position = N + FireDir * 90f + Vector3.down * 6f;
            s.fireGlow.rotation = Quaternion.LookRotation(FireDir);
            s.fireGlow.localScale = new Vector3(120f, 30f, 1f);
            var fm = Additive(new Color(1.6f, 0.55f, 0.12f, 0.7f));
            fm.SetTexture("_BaseMap", SoftGlow()); fm.mainTexture = SoftGlow();
            s.fireGlow.GetComponent<Renderer>().sharedMaterial = fm;
            s.fireLight = new GameObject("Fire Realm light").AddComponent<Light>();
            s.fireLight.type = LightType.Directional; s.fireLight.color = new Color(1f, 0.55f, 0.25f); s.fireLight.intensity = 0f;
            s.fireLight.transform.SetParent(s.root, false); s.fireLight.transform.rotation = Quaternion.LookRotation(-FireDir + Vector3.down * 0.2f);

            // Flex rides Nyx for both scenes; the standing Flex and the crash glow stay in the clearing.
            if (p.set.flex != null) p.set.flex.SetVisible(false);
            if (p.set.emberLight != null) p.set.emberLight.enabled = false;
            // The clearing's green rim light turns everything olive up here: a cool moonlit rim instead.
            foreach (var l in p.set.GetComponentsInChildren<Light>())
                if (l.name == "Rim light") { l.color = new Color(0.65f, 0.78f, 1f); l.intensity = 1.1f; }
            var vol = p.set.GetComponentInChildren<Volume>();
            if (vol != null && vol.sharedProfile != null) vol.sharedProfile.TryGet(out s.colour);
            p.set.cam.farClipPlane = 260f;
            Reset(p);
        }

        static Texture2D softGlow;
        /// <summary>A soft oval of light that fades to nothing at the edges (no hard quad corners).</summary>
        static Texture2D SoftGlow()
        {
            if (softGlow != null) return softGlow;
            const int n = 64; softGlow = new Texture2D(n, n) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n * 2 - 1, dy = (y + 0.5f) / n * 2 - 1, a = Mathf.Clamp01(1 - Mathf.Sqrt(dx * dx + dy * dy));
                softGlow.SetPixel(x, y, new Color(1, 1, 1, a * a * a));
            }
            softGlow.Apply(); return softGlow;
        }

        // ---------------------------------------------------------------- reset

        public void Reset(CutscenePlayer p)
        {
            if (s == null) return;
            s.wrap = after ? 1f : 1f; s.lean = 0f; s.nyxSurge = 0f;
            s.glowFree = false; s.burst = false; s.flying = false;
            s.sat = GreySat;
            s.glow.position = GlowHome;
            s.glow.GetComponent<TrailRenderer>().emitting = false;
            s.glow.gameObject.SetActive(true);
            s.fireGlow.gameObject.SetActive(false);   // shown once they turn toward it
            s.nyxPos = NyxHome;
            p.set.nyxRoot.position = NyxHome;
            p.set.nyxRoot.rotation = NyxFacing;
            if (p.set.nyx != null)
            {
                p.set.nyx.Play("Hover", 0f);
                if (s.rider == null) s.rider = CharacterRig.SeatRider(p.set.nyx, closeUp: true);
            }
        }

        // ---------------------------------------------------------------- shots

        static CutShot Shot(int panel, Vector3 camFrom, Vector3 camTo, Vector3 lookFrom, Vector3 lookTo, float fov, float move, float aperture = 2.6f)
            => new CutShot { panel = panel, camFrom = camFrom, camTo = camTo, lookFrom = lookFrom, lookTo = lookTo, fov = fov, move = move, aperture = aperture, focus = Vector3.Distance(camTo, lookTo) };


        public List<CutShot> Shots(CutscenePlayer p)
        {
            Build(p);
            var list = new List<CutShot>();
            if (!after)
            {
                // 0  At the top of the giant tree, the Great Owl wraps her wings around a fallen Heartglow.
                var a = Shot(0, N + new Vector3(3f, -16f, -15f), N + new Vector3(2.2f, 3.2f, -11.5f), N + new Vector3(0f, -8f, 0.8f), N + new Vector3(0f, 2.8f, 0.6f), 38f, 9f, 3.2f);
                a.start = pl => pl.fx.Play("Whoosh", 0.5f, 0f);
                list.Add(a);
                // 1  OWL: This tree has been empty for so long... (low angle, she looks down at them)
                list.Add(Shot(1, N + new Vector3(-2.2f, 2.0f, -6.6f), N + new Vector3(-1.7f, 2.3f, -5.6f), OwlFace + new Vector3(0f, -0.4f, 0f), OwlFace, 34f, 7f, 2.2f));
                // 2  OWL: ...You smell like this forest. (over Nyx's shoulder; the owl leans in)
                var c = Shot(2, NyxHome + new Vector3(-0.9f, 1.9f, -3.0f), NyxHome + new Vector3(-0.7f, 1.9f, -2.5f), OwlFace, OwlFace + new Vector3(0f, -0.5f, -0.6f), 32f, 6f, 2.4f);
                c.tick = (pl, t) => s.lean = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.5f) / 2.5f));
                list.Add(c);
                // 3  FLEX: No idea. But that light isn't yours. Let's go, Nyx!  (close on Flex, then Nyx surges forward)
                var d = Shot(3, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, 30f, 5f, 1.9f);
                // From the owl's side, a little ahead of Nyx, looking back at the pair.
                d.camFrom = NyxHome + new Vector3(6.5f, 1.6f, 1.2f); d.camTo = NyxHome + new Vector3(5.4f, 1.4f, 1.6f);
                d.lookFrom = NyxHome + new Vector3(-0.6f, 0.8f, 1.2f); d.lookTo = NyxHome + new Vector3(-1.0f, 0.9f, 1.8f);
                d.focus = Vector3.Distance(d.camTo, d.lookTo);
                d.start = pl => s.lean = 0.6f;
                d.tick = (pl, t) =>
                {
                    if (t > 3.8f && !s.flying)
                    {
                        s.flying = true; pl.fx.Play("Flap", 1f, 0f); pl.fx.Play("Whoosh", 0.8f, 0f);
                        if (pl.set.nyx != null) pl.set.nyx.Play("Fly", 0.15f, 1.5f);
                    }
                    s.nyxSurge = s.flying ? Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 3.8f) / 1.4f)) : 0f;
                };
                list.Add(d);
            }
            else
            {
                // 0  The Heartglow bursts free, and the forest floods back into color.
                var a = Shot(0, N + new Vector3(9f, 4f, -9f), N + new Vector3(15f, 9f, -16f), N + new Vector3(0f, 3.5f, 0.5f), N + new Vector3(0f, -2f, 2f), 40f, 9f, 4f);
                a.start = pl => { s.sat = GreySat; s.wrap = 1f; };
                a.tick = (pl, t) =>
                {
                    s.wrap = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.6f) / 1.2f));
                    float rise = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 1.2f) / 1.4f));
                    s.glow.position = GlowHome + new Vector3(0f, rise * 4f, -rise * 1.5f);
                    if (t > 2.6f && !s.burst)
                    {
                        s.burst = true;
                        pl.Flash(1f); pl.Shake(0.4f);
                        pl.fx.Play("Thunder", 0.9f, 0f); pl.fx.Play("Chime", 1f, 0f);
                        pl.fx.Burst(s.glow.position, Green, 60, 8f, 0.25f, 1.6f);
                        pl.fx.Burst(s.glow.position, new Color(1f, 1f, 0.8f), 30, 5f, 0.2f, 1.2f);
                    }
                    if (s.burst) s.sat = Mathf.Lerp(GreySat, FullSat, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 2.7f) / 3f)));
                };
                list.Add(a);
                // 1  OWL: Forgive me. I was lonely... (soft, head bowed; the Heartglow drifts to Nyx)
                var b = Shot(1, N + new Vector3(1.9f, 3.4f, -5.6f), N + new Vector3(1.5f, 3.6f, -4.9f), OwlFace + new Vector3(0f, -0.3f, 0f), OwlFace + new Vector3(0f, -0.2f, 0f), 33f, 7f, 2.2f);
                b.start = pl => { s.sat = FullSat; s.wrap = 0f; s.burst = true; };
                b.tick = (pl, t) =>
                {
                    s.lean = -Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 2f));   // bows
                    float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.5f) / 4f));
                    Vector3 from = GlowHome + new Vector3(0f, 4f, -1.5f), to = NyxHome + new Vector3(-0.9f, 1.3f, 0.3f);
                    s.glow.position = Vector3.Lerp(from, to, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 1.2f;
                };
                list.Add(b);
                // 2  NYX: One Heartglow! Four to go! ...I LEFT THE FOREST.  (they turn toward the Fire Realm glow)
                var side2 = Vector3.Cross(Vector3.up, FireDir).normalized;
                var mid2 = NyxHome + Vector3.up * 0.9f;
                var c = Shot(2, mid2 - FireDir * 3f + side2 * 6.5f + Vector3.up * 1.6f, mid2 - FireDir * 4.5f + side2 * 7.5f + Vector3.up * 2.4f, mid2, mid2 + FireDir * 6f, 38f, 7f, 3.6f);
                c.fog = false;
                c.start = pl => { s.sat = FullSat; s.wrap = 0f; s.burst = true; s.glowFree = true; s.fireGlow.gameObject.SetActive(true); s.glow.GetComponent<TrailRenderer>().emitting = true; };
                c.tick = (pl, t) =>
                {
                    var face = Quaternion.LookRotation(FireDir);
                    pl.set.nyxRoot.rotation = Quaternion.Slerp(NyxFacing, face, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 1.6f)));
                };
                list.Add(c);
                // 3  FLEX: You did. ...Not bad for your first day out.  (gliding toward the warm horizon)
                var d = Shot(3, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, 32f, 7f, 2f);
                d.fog = false;
                d.start = pl =>
                {
                    s.sat = FullSat; s.wrap = 0f; s.burst = true; s.glowFree = true; s.fireGlow.gameObject.SetActive(true);
                    pl.set.nyxRoot.rotation = Quaternion.LookRotation(FireDir);
                    if (pl.set.nyx != null) pl.set.nyx.Play("Glide", 0.3f);
                    var side = Vector3.Cross(Vector3.up, FireDir).normalized;
                    var mid = NyxHome + Vector3.up * 0.95f;
                    d.camFrom = mid + FireDir * 2.0f + side * 6.0f + Vector3.up * 0.8f;
                    d.camTo = mid + FireDir * 1.6f + side * 5.0f + Vector3.up * 0.7f;
                    d.lookFrom = mid; d.lookTo = mid + Vector3.up * 0.05f;
                    d.focus = Vector3.Distance(d.camTo, d.lookTo);
                };
                list.Add(d);
            }
            return list;
        }

        // ---------------------------------------------------------------- acting

        public void Act(CutscenePlayer p, string speaking, float t)
        {
            if (s == null) return;
            float now = Time.time;
            if (s.colour != null)
            {
                s.colour.saturation.value = s.sat;
                s.colour.postExposure.value = Mathf.Lerp(0.55f, 0.95f, Mathf.InverseLerp(GreySat, FullSat, s.sat));   // the world brightens as colour returns
            }
            if (s.fireLight != null) s.fireLight.intensity = s.fireGlow.gameObject.activeSelf ? 0.6f : 0f;

            // The owl breathes, leans in or bows, and her wings hug the Heartglow (wrap 1) or rest at her sides (0).
            bool owlTalks = speaking == "THE GREAT OWL";
            float breathe = Mathf.Sin(now * 1.4f) * 0.03f;
            s.owl.position = OwlPos + new Vector3(0f, breathe + (owlTalks ? Mathf.Abs(Mathf.Sin(now * 6f)) * 0.06f : 0f), 0f);
            float tilt = s.lean * 14f + (owlTalks ? Mathf.Sin(now * 3f) * 3f : 0f);
            s.owl.rotation = Quaternion.Euler(tilt, Mathf.Sin(now * 0.6f) * 6f, owlTalks ? Mathf.Sin(now * 2.2f) * 4f : 0f);
            float wrapDeg = Mathf.Lerp(-10f, 82f, s.wrap), droop = Mathf.Lerp(-55f, -20f, s.wrap);
            s.wingR.localRotation = Quaternion.Euler(0f, wrapDeg, droop);
            s.wingL.localRotation = Quaternion.Euler(0f, -wrapDeg, -droop);
            bool gentle = after && s.burst && s.calm != null;
            if (s.calm != null) s.calm.gameObject.SetActive(gentle);
            if (s.stern != null) s.stern.gameObject.SetActive(!gentle);
            // Amber eyes, gentler once she is calm.
            var eye = after && s.burst ? new Color(1f, 0.8f, 0.45f) : new Color(1f, 0.6f, 0f);
            foreach (var m in s.owlEyes) { m.SetColor("_BaseColor", eye); m.SetColor("_EmissionColor", eye * (after && s.burst ? 1.6f : 3f)); }

            // Heartglow pulse; it floats beside Nyx once it is free.
            float pulse = 1f + Mathf.Sin(now * 3.2f) * 0.12f;
            s.glow.localScale = Vector3.one * pulse;
            s.glowLight.intensity = (s.burst ? 2.4f : 2.2f) * pulse;
            if (s.glowFree) s.glow.position = p.set.nyxRoot.position + p.set.nyxRoot.rotation * new Vector3(-1.3f, 1.5f, -0.5f) + Vector3.up * Mathf.Sin(now * 2f) * 0.15f;

            // Nyx hovers in front of the nest (bobbing; a bounce when she talks) and surges off on "Let's go!".
            float bob = Mathf.Sin(now * 2.1f) * 0.08f + (speaking == "NYX" ? Mathf.Abs(Mathf.Sin(now * 9f)) * 0.05f : 0f);
            var fwd = p.set.nyxRoot.rotation * Vector3.forward;
            p.set.nyxRoot.position = NyxHome + new Vector3(0f, bob, 0f) + (Vector3.up * 1.5f + fwd * 4f) * s.nyxSurge;
            if (p.set.nyxHead != null && speaking == "NYX")
                p.set.nyxHead.localRotation *= Quaternion.Euler(Mathf.Sin(now * 8f) * 6f, Mathf.Sin(now * 3f) * 8f, 0f);
            var riderHead = s.rider != null ? s.rider.Bone("head") : null;
            if (riderHead != null && speaking == "FLEX")
                riderHead.localRotation *= Quaternion.Euler(Mathf.Sin(now * 7f) * 4f, Mathf.Sin(now * 2.5f) * 5f, 0f);
        }
    }
}
