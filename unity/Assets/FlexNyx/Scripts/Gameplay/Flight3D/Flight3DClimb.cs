using System.Collections.Generic;
using FlexNyx.Data;
using UnityEngine;
using UnityEngine.Rendering;

namespace FlexNyx.Gameplay.Flight3D
{
    /// <summary>
    /// Giant Tree Climb (index8.html theme 'climb'): spiral up a giant trunk to the Great Owl's nest. The camera orbits the
    /// tree and rises with Nyx; branches, spider webs and falling acorns stick out of the bark; the sky warms to sunset.
    /// </summary>
    public partial class Flight3DTestLevel
    {
        PropSet climbSet, mossySet;
        Transform trunk, nest;
        Material trunkMat;
        const float TrunkBottom = -400f;

        static Vector3 ClimbPos(float A, float r, float Y, float S) => new Vector3(r * Mathf.Sin(A), Y, -r * Mathf.Cos(A)) / S;
        Vector3 CP(float A, float r, float Y) => ClimbPos(A, r, Y, S);
        static Vector3 Tangent(float A) => new Vector3(Mathf.Cos(A), 0f, Mathf.Sin(A));
        static Vector3 Outward(float A) => new Vector3(Mathf.Sin(A), 0f, -Mathf.Cos(A));

        float ClimbTopGuess => 55f * sim.SpeedMultiplier * LevelSeconds * 1.11f;

        void BuildClimbWorld()
        {
            climbSet = PropSet.Load("climb"); mossySet = PropSet.Load("mossytrail"); skySet = PropSet.Load("sky"); hollow ??= PropSet.Load("hollowtree");
            RenderSettings.fogStartDistance = 18f; RenderSettings.fogEndDistance = 90f;
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.45f, 0.45f, 0.42f);
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.intensity = 1.2f; sun.color = new Color(1f, 0.9f, 0.75f);
            sun.transform.rotation = Quaternion.Euler(25f, 60f, 0f); sun.transform.SetParent(transform, false);
            var root = new GameObject("Climb world").transform; root.SetParent(transform, false);

            // The trunk: a tall bark cylinder (its height is set to the nest once the top is known).
            trunkMat = MakeMat(Color.white, 0.12f); var bark = BarkTexture(); bark.wrapModeV = TextureWrapMode.Mirror; trunkMat.mainTexture = bark;
            trunk = new GameObject("Trunk").transform; trunk.SetParent(root, false);
            trunk.gameObject.AddComponent<MeshFilter>().sharedMesh = CylinderMesh(48);
            var mr = trunk.gameObject.AddComponent<MeshRenderer>(); mr.sharedMaterial = trunkMat; mr.shadowCastingMode = ShadowCastingMode.Off;
            SetTrunkTop(ClimbTopGuess + 60f);

            var rnd = new System.Random(31);
            // Moss and glowing shelf mushrooms on the bark.
            for (float y = TrunkBottom + 100f; y < ClimbTopGuess; y += 45f)
            {
                float a = (float)rnd.NextDouble() * 6.2832f;
                var m = Model(hollow, rnd.NextDouble() < 0.5 ? "WallShroom" : "WallShroomGreen", root);
                if (m == null) break;
                m.position = CP(a, NyxFlight3D.ClimbRT - 1f, y);
                m.rotation = Quaternion.FromToRotation(Vector3.up, Outward(a));
                m.localScale = Vector3.one * (1.2f + (float)rnd.NextDouble());
            }
            // The forest roof far below, dropping away as you climb.
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Destroy(ground.GetComponent<Collider>());
            ground.transform.SetParent(root, false); ground.transform.localScale = new Vector3(4000f, 1f, 4000f) / S;
            ground.transform.position = new Vector3(0f, -260f / S, 0f);
            var gm = MakeMat(Color.white, 0f); gm.mainTexture = CanopyTexture(); gm.mainTextureScale = new Vector2(30f, 30f);
            ground.GetComponent<Renderer>().sharedMaterial = gm;
            for (int i = 0; i < 360; i++)
            {
                var t = Model(skySet, "Canopy", root);
                if (t == null) break;
                float a = (float)rnd.NextDouble() * 6.2832f, r = 260f + (float)rnd.NextDouble() * 1500f;
                t.localScale = Vector3.one * ((40f + (float)rnd.NextDouble() * 50f) / S);
                t.position = CP(a, r, -255f);
            }
            // Clouds at every height round the tree.
            for (int i = 0; i < 80; i++)
            {
                var c = Model(skySet, "Cloud", root);
                if (c == null) break;
                float a = (float)rnd.NextDouble() * 6.2832f;
                c.localScale = Vector3.one * ((60f + (float)rnd.NextDouble() * 80f) / S);
                c.position = CP(a, 500f + (float)rnd.NextDouble() * 700f, (float)rnd.NextDouble() * (ClimbTopGuess + 600f));
                clouds.Add(c);
            }
        }

        void SetTrunkTop(float top)
        {
            trunk.localPosition = new Vector3(0f, TrunkBottom / S, 0f);
            trunk.localScale = new Vector3(NyxFlight3D.ClimbRT * 2f / S, (top - TrunkBottom) / S, NyxFlight3D.ClimbRT * 2f / S);
            trunkMat.mainTextureScale = new Vector2(6f, (top - TrunkBottom) / 260f);
        }

        /// <summary>Open cylinder, radius 0.5, from y 0 to 1, with a top cap; UV u runs round it.</summary>
        static Mesh CylinderMesh(int n)
        {
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int i = 0; i <= n; i++)
            {
                float a = i / (float)n * Mathf.PI * 2f, x = Mathf.Sin(a) * 0.5f, z = -Mathf.Cos(a) * 0.5f;
                v.Add(new Vector3(x, 0f, z)); uv.Add(new Vector2(i / (float)n, 0f));
                v.Add(new Vector3(x, 1f, z)); uv.Add(new Vector2(i / (float)n, 1f));
            }
            for (int i = 0; i < n; i++) { int b = i * 2; tri.AddRange(new[] { b, b + 1, b + 2, b + 1, b + 3, b + 2 }); }
            int c = v.Count; v.Add(new Vector3(0f, 1f, 0f)); uv.Add(new Vector2(0.5f, 0.5f));
            for (int i = 0; i < n; i++) tri.AddRange(new[] { c, i * 2 + 3, i * 2 + 1 });
            var m = new Mesh { name = "Trunk" }; m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(tri, 0); m.RecalculateNormals(); m.RecalculateBounds();
            // Make sure the side faces outward.
            if (Vector3.Dot(m.normals[0], new Vector3(m.vertices[0].x, 0f, m.vertices[0].z)) < 0f)
            {
                var t = m.triangles; for (int i = 0; i < t.Length; i += 3) { int s2 = t[i + 1]; t[i + 1] = t[i + 2]; t[i + 2] = s2; }
                m.triangles = t; m.RecalculateNormals();
            }
            return m;
        }

        bool MakeClimbView(Obj3D o)
        {
            if (Throat && MakeThroatView(o)) return true;
            switch (o.kind)
            {
                case Obj3DKind.Branch:
                {
                    var t = Model(climbSet, o.small ? "ClimbBranchSmall" : "ClimbBranch", transform) ?? Prim(PrimitiveType.Cube, transform, new Color(0.42f, 0.25f, 0.12f));
                    float len = (o.small ? 70f : 105f) / S;
                    t.localScale = Vector3.one * len;
                    t.position = CP(o.angle, NyxFlight3D.ClimbRT - 4f, o.y);
                    t.rotation = Quaternion.FromToRotation(Vector3.left, Outward(o.angle));   // Blender +X (the tip) is Unity -X
                    o.view = t; return true;
                }
                case Obj3DKind.Web:
                {
                    var t = Model(climbSet, "Web", transform) ?? Prim(PrimitiveType.Quad, transform, new Color(0.9f, 0.92f, 1f));
                    t.localScale = new Vector3(72f / S, 96f / S, 72f / S);
                    t.position = CP(o.angle, NyxFlight3D.ClimbRT + 36f, o.y);
                    t.rotation = Quaternion.LookRotation(Tangent(o.angle), Vector3.up);
                    fx.Glow(t, new Color(0.78f, 0.86f, 1f) * 0.25f, 1.2f);
                    o.view = t; return true;
                }
                case Obj3DKind.Acorn:
                {
                    var t = Model(mossySet, "Acorn", transform) ?? Prim(PrimitiveType.Sphere, transform, new Color(0.7f, 0.45f, 0.2f));
                    t.localScale = Vector3.one * (18f / S);
                    t.position = CP(o.angle, NyxFlight3D.ClimbRF, o.y);
                    o.view = t; return true;
                }
                case Obj3DKind.Ring:
                {
                    var holder = new GameObject("Ring").transform; holder.SetParent(transform, false);
                    var t = Model(hollow, "GoldRing", holder);
                    if (t != null) t.localScale = Vector3.one * (18f / S);
                    holder.position = CP(o.angle, NyxFlight3D.ClimbRF, o.y);
                    holder.rotation = Quaternion.LookRotation(Tangent(o.angle), Vector3.up);
                    o.view = holder; return true;
                }
                case Obj3DKind.Moth:
                {
                    var t = Model(forest, o.golden ? "MothGold" : "Moth", transform) ?? Prim(PrimitiveType.Sphere, transform, Color.white);
                    t.localScale = Vector3.one * 0.55f;
                    t.position = CP(o.angle, NyxFlight3D.ClimbRF, o.y);
                    o.view = t; return true;
                }
            }
            return false;
        }

        void AutoClimb()
        {
            Obj3D best = null;
            float pa = sim.ClimbPA;
            foreach (var o in sim.Objects)
                if (!o.done && o.kind == Obj3DKind.Ring && o.angle > pa - 0.02f && (best == null || o.angle < best.angle)) best = o;
            if (best != null) sim.SetOffset(0f, Mathf.Clamp(-(best.y - sim.ClimbY) / 125f * 42f, -42f, 42f));
        }

        void StepClimbViews()
        {
            foreach (var o in sim.Objects)
                if (o.kind == Obj3DKind.Acorn && o.view != null) { o.view.position = CP(o.angle, NyxFlight3D.ClimbRF, o.y); o.view.Rotate(0f, 0f, 200f * Time.deltaTime); }
            if (Throat) { StepThroatViews(); return; }
            // Sky warms from deep forest green to sunset as you climb (HTML: sk = y / 4500).
            float sk = Mathf.Clamp01(sim.ClimbY / 4500f);
            var bg = Color.Lerp(new Color(0.11f, 0.29f, 0.23f), new Color(0.82f, 0.48f, 0.31f), sk);
            cam.backgroundColor = bg; RenderSettings.fogColor = Color.Lerp(bg, Color.white, 0.15f);
            if (sim.ClimbEndY != null && nest == null)
            {
                float top = sim.ClimbEndY.Value;
                SetTrunkTop(top);
                nest = Model(climbSet, "OwlNest", transform);
                if (nest != null)
                {
                    nest.localScale = Vector3.one * (NyxFlight3D.ClimbRT * 1.6f / S);
                    nest.position = new Vector3(0f, (top - 6f) / S, 0f);
                    var glow = new GameObject("Nest light").AddComponent<Light>();
                    glow.type = LightType.Point; glow.range = 25f; glow.intensity = 4f; glow.color = new Color(1f, 0.8f, 0.45f);
                    glow.transform.SetParent(nest, false); glow.transform.localPosition = new Vector3(0f, 0.6f, 0f);
                }
            }
            if (sim.ClimbEndY == null && nest != null) { Destroy(nest.gameObject); nest = null; SetTrunkTop(ClimbTopGuess + 60f); }
        }

        /// <summary>Camera orbits the trunk at distance ClimbD, at Nyx's climb height, looking at the trunk's axis (HTML clP).</summary>
        void SyncClimbViews()
        {
            float H = Screen.height, W = Screen.width, f = W * (H > W ? 1.15f : 0.8f), n = 0.1f;   // closer on an upright phone, where Nyx was tiny
            float half = W * 0.5f / f * n, vh = H * 0.5f / f * n;
            cam.projectionMatrix = Matrix4x4.Frustum(-half, half, -vh, vh, n, 200f);
            // Pulled back a little and framed between the climb line and Nyx so she stays on screen when she dives or climbs.
            camFrameY = Mathf.Lerp(camFrameY == 0f ? sim.ClimbY : camFrameY, Mathf.Lerp(sim.ClimbY, sim.ClimbPY, 0.6f), 1f - Mathf.Exp(-6f * Time.deltaTime));
            var cp = CP(sim.ClimbAng, NyxFlight3D.ClimbD * 1.3f, camFrameY + 30f);
            var aim = CP(sim.ClimbAng, 30f, camFrameY);
            cam.transform.SetPositionAndRotation(cp, Quaternion.LookRotation(aim - cp, Vector3.up));

            float pa = sim.ClimbPA, py = sim.ClimbPY;
            nyxView.position = CP(pa, NyxFlight3D.ClimbRF, py);
            float climb = Mathf.Atan2(sim.ClimbVY, sim.ClimbW * NyxFlight3D.ClimbRF) * Mathf.Rad2Deg;
            nyxView.rotation = Quaternion.LookRotation(Tangent(pa), Vector3.up) * Quaternion.Euler(-climb * 0.6f, 0f, -OxBank());
            float tt = Time.time;
            foreach (var o in sim.Objects)
            {
                if (o.view == null) continue;
                if (o.kind == Obj3DKind.Ring && o.view.childCount > 0) { o.view.rotation = Quaternion.LookRotation(Tangent(o.angle), Vector3.up); o.view.GetChild(0).localRotation = Quaternion.Euler(0f, 0f, tt * 40f); }
                else if (o.kind == Obj3DKind.Moth) o.view.rotation = Quaternion.LookRotation(Tangent(o.angle), Vector3.up) * Quaternion.Euler(0f, Mathf.Sin(tt * 3f + o.angle * 10f) * 25f, 0f);
            }
            if (nyxShadow != null) nyxShadow.gameObject.SetActive(false);
        }

        float lastOX, camFrameY;
        float OxBank() { float b = Mathf.Clamp((sim.OX - lastOX) * 6f, -30f, 30f); lastOX = Mathf.Lerp(lastOX, sim.OX, 0.2f); return b; }
    }
}
