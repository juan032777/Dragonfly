using System.Collections.Generic;
using FlexNyx.Data;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Everything that stands about in large numbers (trees, flowers, crates, moths), from Resources/Realm/EarthPlants.bytes. Kept in
    /// 65 m squares; each frame the squares in view are gathered and every kind is drawn many at a time: the full model up close,
    /// the simple "_Far" copy further out, nothing beyond its range.
    /// </summary>
    public class RealmPlants
    {
        const float Cell = 65f;

        public class Item { public string kind; public Vector3 pos; public float yaw, scale; public bool gone; internal List<Matrix4x4> list; internal int index; internal Matrix4x4 shown; public float back; }
        class Kind { public string name; public Mesh near, far; public Material mat; public float nearTo, farTo, crown; public Matrix4x4 nearLocal, farLocal; public Matrix4x4[] a = new Matrix4x4[64], b = new Matrix4x4[64]; public int na, nb; }
        class Square { public Bounds box; public readonly List<(Kind kind, List<Matrix4x4> near, List<Matrix4x4> far)> sets = new List<(Kind, List<Matrix4x4>, List<Matrix4x4>)>(); }

        readonly List<Kind> kinds = new List<Kind>();
        readonly List<Square> squares = new List<Square>();
        readonly Plane[] planes = new Plane[6];
        readonly Matrix4x4[] chunk = new Matrix4x4[511];
        /// <summary>Kinds whose every item is remembered one by one, so it can be found and taken away (crates, moths).</summary>
        public readonly Dictionary<string, List<Item>> items = new Dictionary<string, List<Item>>();
        /// <summary>Bushes, big leaves, rocks: the ones that may still need something solid (RealmBodies.cs).</summary>
        public readonly List<Item> loose = new List<Item>(); static bool Loose(string n) => n.StartsWith("Bush") || n == "JungleLeaf" || n == "GlowCluster" || n == "Rock" || n == "Reeds"; static bool Fir(string n, float s) => s < 0.98f && (n == "Pine" || n == "MoonBlue");
        public int Drawn { get; private set; }
        /// <summary>One kind that isn't drawn at all just now (the moths, at night).</summary>
        public string hidden;
        /// <summary>1 = normal. Lower draws small things less far.</summary>
        public float reach = 1f;

        static float NearTo(string n) => n.StartsWith("Elder") ? 130f : n.StartsWith("Shroom") ? 160f : 75f;
        static float FarTo(string n)
        {
            switch (n)
            {
                case "Grass": return 70f;
                case "Flowers": case "Fern": case "Shells": return 115f;
                case "Reeds": case "JungleLeaf": case "Crate": case "Pot": case "RottenLog": case "Puffball": case "Rock": return 190f;
                case "Bush": case "BushViolet": case "BushGold": case "GlowCluster": case "Jelly": return 230f;
                case "Moth": return 330f;
                case "LilyPad": case "LilyFlower": return 480f;
                case "Boulder": return 650f;
                default: return 1500f;
            }
        }

        public void Load(PropSet set, Material still, Material sway, Material bob, ICollection<string> oneByOne)
        {
            var b = Resources.Load<TextAsset>("Realm/EarthPlants").bytes; int at = 4, count = System.BitConverter.ToInt32(b, 0);
            var grid = new Dictionary<Vector2Int, Square>();
            for (int k = 0; k < count; k++)
            {
                int len = b[at++]; string name = System.Text.Encoding.ASCII.GetString(b, at, len); at += len; int n = System.BitConverter.ToInt32(b, at); at += 4;
                var kind = MakeKind(set, name, still, sway, bob);
                List<Item> keep = null; if (oneByOne.Contains(name)) items[name] = keep = new List<Item>(n);
                for (int q = 0; q < n; q++, at += 20)
                {
                    if (kind == null) continue;
                    var pos = new Vector3(F(b, at), F(b, at + 4), F(b, at + 8)); float yaw = F(b, at + 12), s = F(b, at + 16);
                    var key = new Vector2Int(Mathf.FloorToInt(pos.x / Cell), Mathf.FloorToInt(pos.z / Cell));
                    if (!grid.TryGetValue(key, out var sq)) { grid[key] = sq = new Square { box = new Bounds(pos, Vector3.zero) }; squares.Add(sq); }
                    sq.box.Encapsulate(pos); sq.box.Encapsulate(pos + Vector3.up * kind.crown * 3f * s);
                    int set_ = -1; for (int m = sq.sets.Count - 1; m >= 0 && set_ < 0; m--) if (sq.sets[m].kind == kind) set_ = m;
                    if (set_ < 0) { sq.sets.Add((kind, new List<Matrix4x4>(), kind.far != null ? new List<Matrix4x4>() : null)); set_ = sq.sets.Count - 1; }
                    var trs = Matrix4x4.TRS(pos, Quaternion.Euler(0f, yaw, 0f), Vector3.one * s); var lists = sq.sets[set_];
                    lists.near.Add(trs * kind.nearLocal); lists.far?.Add(trs * kind.farLocal);
                    if (keep == null && (Loose(name) || Fir(name, s))) loose.Add(new Item { kind = name, pos = pos, yaw = yaw, scale = s, list = lists.near, index = lists.near.Count - 1, shown = trs * kind.nearLocal });
                    keep?.Add(new Item { kind = name, pos = pos, yaw = yaw, scale = s, list = lists.near, index = lists.near.Count - 1, shown = trs * kind.nearLocal });
                }
            }
            foreach (var sq in squares) sq.box.Expand(9f);
        }

        static float F(byte[] b, int i) => System.BitConverter.ToSingle(b, i);

        Kind MakeKind(PropSet set, string name, Material still, Material sway, Material bob)
        {
            if (!Get(set, name, out var near, out var nl)) { Debug.LogWarning("[Realm] model missing: " + name); return null; }
            bool leafy = !(name == "Rock" || name == "Boulder" || name == "Shells" || name == "Crate" || name == "Pot" || name == "RottenLog" || name == "Puffball" || name.StartsWith("Shroom"));
            var k = new Kind { name = name, near = near, nearLocal = nl, mat = name == "Moth" || name == "Jelly" ? bob : name.StartsWith("Lily") ? still : leafy ? sway : still, farTo = FarTo(name), nearTo = float.MaxValue, crown = Mathf.Max(1f, near.bounds.extents.magnitude * nl.lossyScale.x * 0.5f) };
            if (Get(set, name + "_Far", out var far, out var fl)) { k.far = far; k.farLocal = fl; k.nearTo = NearTo(name); }
            kinds.Add(k); return k;
        }

        public static bool Get(PropSet set, string name, out Mesh mesh, out Matrix4x4 local)
        {
            mesh = null; local = Matrix4x4.identity; var p = set != null ? set.Get(name) : null; var mf = p != null ? p.GetComponentInChildren<MeshFilter>() : null; if (mf == null) return false;
            mesh = mf.sharedMesh; local = Matrix4x4.TRS(Vector3.zero, p.transform.localRotation, p.transform.localScale) * (p.transform.worldToLocalMatrix * mf.transform.localToWorldMatrix); return true;
        }

        public void Show(Item it, bool on) { it.gone = !on; it.list[it.index] = on ? it.shown : Matrix4x4.zero; }

        /// <summary>For the test scan: every plant, tree and rock that is drawn.</summary>
        public void Each(System.Action<string, Mesh, Matrix4x4> who) { var seen = new Dictionary<string, int>(); foreach (var sq in squares) foreach (var (k, near, far) in sq.sets) foreach (var m in near) { if (m.m33 == 0f) continue; seen.TryGetValue(k.name, out int n); seen[k.name] = n + 1; if (n < 500) who(k.name, k.near, m); } }

        /// <summary>Takes everything that grows inside this circle away for good (the floor of a house, the path to its door).</summary>
        public void Clear(Vector2 at, float r)
        {
            foreach (var sq in squares) { if (sq.box.SqrDistance(new Vector3(at.x, sq.box.center.y, at.y)) > r * r) continue; foreach (var (k, near, far) in sq.sets) for (int i = 0; i < near.Count; i++) { var m = near[i]; if ((new Vector2(m.m03, m.m23) - at).sqrMagnitude > r * r) continue; near[i] = Matrix4x4.zero; if (far != null) far[i] = Matrix4x4.zero; } }
        }

        readonly List<(List<Matrix4x4> list, int i, Matrix4x4 was)> hiddenNow = new List<(List<Matrix4x4>, int, Matrix4x4)>();
        /// <summary>For a scene: what grows here goes away and comes back afterwards.</summary>
        public void Hide(Vector2 at, float r, bool on)
        {
            foreach (var h in hiddenNow) h.list[h.i] = h.was; hiddenNow.Clear(); if (!on) return;
            foreach (var sq in squares) { if (sq.box.SqrDistance(new Vector3(at.x, sq.box.center.y, at.y)) > r * r) continue; foreach (var (k, near, far) in sq.sets) for (int i = 0; i < near.Count; i++) { var m = near[i]; if ((new Vector2(m.m03, m.m23) - at).sqrMagnitude > r * r) continue; hiddenNow.Add((near, i, m)); near[i] = Matrix4x4.zero; if (far != null) { hiddenNow.Add((far, i, far[i])); far[i] = Matrix4x4.zero; } } }
        }

        /// <summary>who = the player: trees standing between them and the camera are left out.</summary>
        public void Draw(Camera cam, Vector3 who)
        {
            Vector3 cp = cam.transform.position; GeometryUtility.CalculateFrustumPlanes(cam, planes);
            foreach (var k in kinds) k.na = k.nb = 0;
            foreach (var sq in squares)
            {
                float d = Mathf.Sqrt(sq.box.SqrDistance(cp));
                if (d > 40f && !GeometryUtility.TestPlanesAABB(planes, sq.box)) continue;
                foreach (var (k, near, far) in sq.sets)
                {
                    if (d > k.farTo * (k.farTo < 300f ? reach : 1f)) continue;
                    if (far != null && d > k.nearTo) Append(ref k.b, ref k.nb, far); else Append(ref k.a, ref k.na, near);
                }
            }
            Drawn = 0; var box = new Bounds(cp, Vector3.one * 3200f);
            foreach (var k in kinds)
            {
                if (k.name == hidden) continue;
                if (k.na > 0) { HideCamera(k, cp, who); Send(k.near, k.mat, k.a, k.na, box); }
                if (k.nb > 0) Send(k.far, k.mat, k.b, k.nb, box);
                Drawn += k.na + k.nb;
            }
        }

        static void Append(ref Matrix4x4[] to, ref int n, List<Matrix4x4> from) { if (n + from.Count > to.Length) System.Array.Resize(ref to, Mathf.NextPowerOfTwo(n + from.Count)); from.CopyTo(to, n); n += from.Count; }

        /// <summary>A tree the camera is standing in isn't drawn, so leaves never fill the screen.</summary>
        void HideCamera(Kind k, Vector3 cp, Vector3 who)
        {
            if (k.far == null)
            {
                // Bushes and big leaves have no simple copy: near him and in the way they aren't drawn either.
                if (!Loose(k.name) || k.name == "Rock") return; Vector3 v = who - cp; float l = Mathf.Max(0.01f, v.sqrMagnitude);
                for (int i = 0; i < k.na; i++) { Vector3 o = new Vector3(k.a[i].m03, k.a[i].m13 + 0.6f, k.a[i].m23) - cp; if (o.sqrMagnitude > 120f) continue; if ((o - v * Mathf.Clamp(Vector3.Dot(o, v) / l, 0f, 0.8f)).sqrMagnitude < 1.7f) k.a[i] = Matrix4x4.zero; }
                return;
            }
            float vx = who.x - cp.x, vz = who.z - cp.z, l2 = Mathf.Max(0.01f, vx * vx + vz * vz);
            for (int i = 0; i < k.na; i++)
            {
                float dx = k.a[i].m03 - cp.x, dz = k.a[i].m23 - cp.z; if (dx * dx + dz * dz > 900f) continue;
                float t = Mathf.Clamp((dx * vx + dz * vz) / l2, 0f, 0.85f); dx -= vx * t; dz -= vz * t; float up = Mathf.Lerp(cp.y, who.y, t) - k.a[i].m13, size = k.crown;
                float r = size * Mathf.Lerp(0.85f, 0.6f, t); if (dx * dx + dz * dz < r * r && up > size * (t < 0.1f ? 0f : 0.5f) && up < size * 3.2f) k.a[i] = Matrix4x4.zero;
            }
        }

        void Send(Mesh mesh, Material mat, Matrix4x4[] list, int n, Bounds box)
        {
            var rp = new RenderParams(mat) { worldBounds = box, shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false };
            for (int i = 0; i < n; i += chunk.Length) { int c = Mathf.Min(chunk.Length, n - i); System.Array.Copy(list, i, chunk, 0, c); Graphics.RenderMeshInstanced(rp, mesh, 0, chunk, c); }
        }
    }
}
