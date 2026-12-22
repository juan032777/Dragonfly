using FlexNyx.Data;
using FlexNyx.Gameplay.Flying;
using UnityEngine;
using UnityEngine.Rendering;

namespace FlexNyx.Gameplay.Flight3D
{
    /// <summary>
    /// The Inferno Drake's chase: up the volcano's throat. It flies like Giant Tree Climb, spiralling round a spire of rock
    /// in the middle of the shaft, but with the crater walls all round and the lava coming up underneath. Every ring strikes
    /// the Drake and holds the lava back; bumping into things lets it catch up. At the top both burst out of the crater and
    /// the side-scroll scene finishes the fight. Editor: 9 starts a chase test from here.
    /// </summary>
    public partial class Flight3DTestLevel
    {
        const float ThroatSeconds = 48f, ShaftR = 470f, LavaGapMax = 235f, LavaGapMin = 32f;
        const int DrakeStrike = 3, DrakeFloorHP = 9;   // rings can't finish the Drake: the last hits are outside the crater
        bool Throat => BossChase.Active && BossChase.Drake;
        string ChaseName => Throat ? "The Inferno Drake" : "The Great Owl";
        PropSet drakeSet, throatFire;
        Transform shaft, spire, throatLava;
        Material shaftMat, spireMat, lavaPoolMat;
        Light lavaLight;
        float lavaGap = LavaGapMax, lavaWarnT;
        Vector3 drakeVel, drakeLast;

        float ThroatTop => sim.ClimbEndY ?? ClimbTopGuess + 60f;

        void BuildThroatWorld()
        {
            drakeSet = PropSet.Load("infernodrake"); throatFire = PropSet.Load("fire");
            var bg = new Color(0.2f, 0.05f, 0.03f);
            cam.backgroundColor = bg; RenderSettings.fogColor = bg;
            RenderSettings.fogStartDistance = 16f; RenderSettings.fogEndDistance = 75f;
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.4f, 0.22f, 0.17f);
            var key = new GameObject("Crater light").AddComponent<Light>();
            key.type = LightType.Directional; key.intensity = 0.9f; key.color = new Color(1f, 0.72f, 0.5f);
            key.transform.rotation = Quaternion.Euler(55f, 40f, 0f); key.transform.SetParent(transform, false);
            var root = new GameObject("Volcano throat").transform; root.SetParent(transform, false);

            var tex = ThroatTexture();
            spireMat = MakeMat(new Color(1f, 0.86f, 0.8f), 0.05f); spireMat.mainTexture = tex;
            shaftMat = MakeMat(new Color(0.62f, 0.45f, 0.42f), 0.02f); shaftMat.mainTexture = tex;
            foreach (var m in new[] { spireMat, shaftMat }) { m.EnableKeyword("_EMISSION"); m.SetTexture("_EmissionMap", ThroatSeams()); m.SetColor("_EmissionColor", new Color(1f, 0.35f, 0.06f) * (m == spireMat ? 2.2f : 1.3f)); }
            shaftMat.SetFloat("_Cull", (float)CullMode.Front);   // seen from inside
            spire = Tube("Spire", root, spireMat); spire.GetComponent<MeshFilter>().sharedMesh = CylinderMesh(48);   // with its top
            shaft = Tube("Crater wall", root, shaftMat);
            FitThroat(ClimbTopGuess + 60f);

            throatLava = GameObject.CreatePrimitive(PrimitiveType.Cylinder).transform; Destroy(throatLava.GetComponent<Collider>());
            throatLava.name = "Rising lava"; throatLava.SetParent(root, false); throatLava.localScale = new Vector3(ShaftR * 2.02f, 1f, ShaftR * 2.02f) / S;
            lavaPoolMat = MakeMat(Color.white, 0.3f); var lt = LavaTexture(); lavaPoolMat.mainTexture = lt; lavaPoolMat.mainTextureScale = new Vector2(3f, 3f);
            lavaPoolMat.EnableKeyword("_EMISSION"); lavaPoolMat.SetTexture("_EmissionMap", lt); lavaPoolMat.SetColor("_EmissionColor", new Color(1.6f, 1.2f, 0.9f));
            throatLava.GetComponent<Renderer>().sharedMaterial = lavaPoolMat;
            lavaLight = new GameObject("Lava light").AddComponent<Light>();
            lavaLight.type = LightType.Point; lavaLight.range = 34f; lavaLight.intensity = 9f; lavaLight.color = new Color(1f, 0.42f, 0.12f);
            lavaLight.transform.SetParent(root, false);

            chaseOwl = new GameObject("The Inferno Drake").transform; chaseOwl.SetParent(transform, false);
            const float D = 0.82f;
            DrakePart("InfernoDrake", chaseOwl, Vector3.one * D);
            chaseWingR = new GameObject("Wing R").transform; chaseWingR.SetParent(chaseOwl, false); chaseWingR.localPosition = new Vector3(0.3f, 0.35f, 0.2f) * D;
            chaseWingL = new GameObject("Wing L").transform; chaseWingL.SetParent(chaseOwl, false); chaseWingL.localPosition = new Vector3(-0.3f, 0.35f, 0.2f) * D;
            DrakePart("DrakeWing", chaseWingR, new Vector3(-D, D, D)); DrakePart("DrakeWing", chaseWingL, Vector3.one * D);
            MakeBolt();
        }

        Transform DrakePart(string name, Transform parent, Vector3 scale)
        {
            var t = Model(drakeSet, name, parent);
            if (t != null) t.localScale = scale;
            return t;
        }

        Transform Tube(string name, Transform root, Material m)
        {
            var t = new GameObject(name).transform; t.SetParent(root, false);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh = SideMesh(48);
            var r = t.gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off;
            return t;
        }

        /// <summary>The trunk's cylinder without its cap, so the crater stays open to the sky.</summary>
        static Mesh SideMesh(int n)
        {
            var m = CylinderMesh(n); var tri = m.triangles; var side = new int[n * 6];
            System.Array.Copy(tri, side, side.Length); m.triangles = side; m.name = "Shaft"; return m;
        }

        void FitThroat(float top)
        {
            foreach (var (t, r, m, u) in new[] { (spire, NyxFlight3D.ClimbRT, spireMat, 3f), (shaft, ShaftR, shaftMat, 9f) })
            {
                t.localPosition = new Vector3(0f, TrunkBottom / S, 0f);
                t.localScale = new Vector3(r * 2f / S, (top - TrunkBottom) / S, r * 2f / S);
                m.mainTextureScale = new Vector2(u, (top - TrunkBottom) / 300f); m.SetTextureScale("_EmissionMap", m.mainTextureScale);
            }
        }

        /// <summary>Tiling noise from whole-number waves, used for the rock and its glowing seams.</summary>
        static float ThroatNoise(float u, float v, float p)
        {
            const float T = Mathf.PI * 2f;
            return Mathf.Sin(T * (2f * u + v) + p) * 0.35f + Mathf.Sin(T * (5f * u - 2f * v) + p * 2.3f) * 0.3f + Mathf.Sin(T * (3f * u + 4f * v) + p * 3.1f) * 0.2f + Mathf.Sin(T * (9f * u + 7f * v) + p * 4.7f) * 0.15f;
        }
        static Texture2D ThroatTexture() => ThroatTex((u, v) =>
        {
            float n = ThroatNoise(u, v, 1f), ledge = Mathf.Pow(Mathf.Abs(Mathf.Sin(Mathf.PI * (4f * v + n * 0.35f))), 0.4f);
            return Color.Lerp(new Color(0.24f, 0.105f, 0.09f), new Color(0.66f, 0.34f, 0.28f), Mathf.Clamp01((n * 0.5f + 0.5f) * ledge));
        });
        static Texture2D ThroatSeams() => ThroatTex((u, v) =>
        {
            // Fissures running up the rock: jagged near-vertical lines, broken up, with a faint heat halo.
            const float T = Mathf.PI * 2f;
            float best = 0f;
            for (int k = 0; k < 4; k++)
            {
                float x0 = 0.13f + k * 0.25f + 0.05f * Mathf.Sin(k * 2.1f);
                float zig = Mathf.Abs(Mathf.Repeat(v * (5 + k) + k * 0.3f, 1f) - 0.5f) * 0.05f + Mathf.Sin(T * v + k * 1.7f) * 0.035f + Mathf.Abs(Mathf.Repeat(v * 13f, 1f) - 0.5f) * 0.02f;
                float d = Mathf.Abs(Mathf.Repeat(u - x0 - zig + 0.5f, 1f) - 0.5f);
                float len = Mathf.Clamp01(Mathf.Sin(T * (v * (1 + k % 2) + k * 0.37f)) * 2.2f - 0.5f);
                best = Mathf.Max(best, (Mathf.Clamp01(1f - d / (0.009f * len + 0.0001f)) + 0.12f * Mathf.Clamp01(1f - d / 0.05f)) * len);
            }
            return new Color(best, best * 0.9f, best * 0.8f);
        });
        static Texture2D ThroatTex(System.Func<float, float, Color> f)
        {
            const int N = 256; var px = new Color[N * N];
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) px[y * N + x] = f(x / (float)N, y / (float)N);
            var t = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, name = "Throat" };
            t.SetPixels(px); t.Apply(true); return t;
        }

        bool MakeThroatView(Obj3D o)
        {
            switch (o.kind)
            {
                case Obj3DKind.Branch:
                {
                    var t = Model(drakeSet, o.small ? "ThroatSpikeSmall" : "ThroatSpike", transform) ?? Prim(PrimitiveType.Cube, transform, new Color(0.3f, 0.14f, 0.12f));
                    t.localScale = Vector3.one * ((o.small ? 74f : 112f) / S);
                    t.position = CP(o.angle, NyxFlight3D.ClimbRT - 6f, o.y);
                    t.rotation = Quaternion.FromToRotation(Vector3.left, Outward(o.angle));
                    o.view = t; return true;
                }
                case Obj3DKind.Web:
                {
                    var t = Model(drakeSet, "FlameVeil", transform) ?? Prim(PrimitiveType.Quad, transform, new Color(1f, 0.5f, 0.1f));
                    t.localScale = new Vector3(72f / S, 92f / S, 72f / S);
                    t.position = CP(o.angle, NyxFlight3D.ClimbRT + 36f, o.y);
                    t.rotation = Quaternion.LookRotation(Tangent(o.angle), Vector3.up);
                    fx.Glow(t, new Color(1f, 0.4f, 0.1f) * 0.5f, 1.8f);
                    o.view = t; return true;
                }
                case Obj3DKind.Acorn:
                {
                    var t = Model(throatFire, "Magmite", transform) ?? Prim(PrimitiveType.Sphere, transform, new Color(1f, 0.4f, 0.1f));
                    t.localScale = Vector3.one * (24f / S);
                    t.position = CP(o.angle, NyxFlight3D.ClimbRF, o.y);
                    fx.Glow(t, new Color(1f, 0.45f, 0.1f) * 0.6f, 2.2f);
                    o.view = t; return true;
                }
            }
            return false;   // rings and moths as in the tree
        }

        // ---------------------------------------------------------------- rules

        void StartThroat()
        {
            lavaGap = LavaGapMax; lavaWarnT = 0f;
            Toast("🐉 The Drake flees up the volcano! After it!");
        }

        float LavaY => sim.ClimbY - lavaGap;

        /// <summary>The lava gains on Nyx all the time; true when it burns her this step.</summary>
        bool StepThroatLava()
        {
            if (chaseEndT >= 0f) return false;
            if (hits.Count > 0 && invincible <= 0) lavaGap -= 32f;
            lavaGap = Mathf.Clamp(lavaGap - 7f * Dt, LavaGapMin, LavaGapMax);
            if (lavaWarnT > 0f) lavaWarnT -= Dt;
            float above = sim.ClimbPY - LavaY;
            if (above < 45f && lavaWarnT <= 0f) { lavaWarnT = 4f; Toast("🌋 Lava! Climb!"); fx.Play("Boom", 0.5f, 0.05f); }
            if (above > 14f || invincible > 0) return false;
            lavaGap = 170f; fx.Burst(nyxView.position, new Color(1f, 0.45f, 0.1f), 26, 3.5f, 0.16f, 0.6f);
            return true;
        }

        /// <summary>A ring: pushes the lava down and strikes the Drake, until only the last few hits are left for outside.</summary>
        bool ThroatStrike()
        {
            lavaGap = Mathf.Min(LavaGapMax, lavaGap + 26f);
            if (BossChase.HP <= DrakeFloorHP) return false;
            BossChase.HP = Mathf.Max(DrakeFloorHP, BossChase.HP - DrakeStrike);
            if (BossChase.HP > DrakeFloorHP) return true;
            DrakeReels();
            return false;
        }

        void DrakeReels()
        {
            boltT = 0.6f; owlHurtT = 0.4f; fx.Play("Thunder", 0.9f, 0f); fx.Burst(chaseOwl.position, new Color(1f, 0.6f, 0.2f), 30, 4f, 0.16f, 0.6f);
            Toast("🐉 The Drake is reeling! Race for the crater!");
        }

        void EndThroat()
        {
            chaseEndT = 1.1f; invincible = Mathf.Max(invincible, 90);
            fx.Play("Boom", 1f, 0f); fx.Play("Whoosh", 0.9f, 0f);
            fx.Burst(nyxView.position + Vector3.down * 2f, new Color(1f, 0.5f, 0.12f), 60, 7f, 0.25f, 1f);
            Toast("💥 OUT OF THE CRATER!");
        }

        // ---------------------------------------------------------------- views

        void StepThroatViews()
        {
            // Dark red down below, dusk light pouring in as the crater's rim gets near.
            float top = ThroatTop, near = sim.ClimbEndY == null ? 0f : Mathf.Clamp01(1f - (top - sim.ClimbY) / 420f);
            var bg = Color.Lerp(new Color(0.2f, 0.05f, 0.03f), new Color(0.5f, 0.17f, 0.1f), near);
            cam.backgroundColor = bg; RenderSettings.fogColor = Color.Lerp(new Color(0.2f, 0.05f, 0.03f), bg, 0.6f);
            FitThroat(top);
            throatLava.position = new Vector3(0f, (LavaY - S) / S, 0f);
            lavaLight.transform.position = CP(sim.ClimbPA, NyxFlight3D.ClimbRF + 40f, LavaY + 30f);
            lavaLight.intensity = 9f + Mathf.Sin(Time.time * 7f) * 1.5f;
            lavaPoolMat.mainTextureOffset = new Vector2(Time.time * 0.015f, Time.time * 0.03f);
            lavaPoolMat.SetTextureOffset("_EmissionMap", lavaPoolMat.mainTextureOffset);
            if (Random.value < 0.25f)
                fx.Mote(CP(sim.ClimbAng + Random.Range(-0.8f, 0.8f), Random.Range(100f, 230f), LavaY), new Vector3(0f, Random.Range(3f, 7f), 0f), new Color(1f, 0.5f, 0.15f), 0.14f, 1.6f);
        }

        /// <summary>The Drake climbs just ahead and above, weaving, and leans into the turn.</summary>
        void SyncThroatDrake()
        {
            float t = Time.time, a = sim.ClimbAng + 0.5f + Mathf.Sin(t * 0.8f) * 0.1f, exit = chaseEndT >= 0f ? (1.1f - Mathf.Min(1.1f, chaseEndT)) * 160f : 0f;
            float dy = camFrameY + 34f + Mathf.Sin(t * 1.3f) * 9f + exit;
            chaseOwl.position = CP(a, NyxFlight3D.ClimbRF + 8f, dy);
            PlaceBoss(0f, dy, a);
            // Face the camera with the head turned back down at Nyx.
            chaseOwl.rotation = Quaternion.LookRotation(-Outward(sim.ClimbAng), Vector3.up) * Quaternion.Euler(0f, 0f, -10f + Mathf.Sin(t * 1.1f) * 8f);
        }
    }
}
