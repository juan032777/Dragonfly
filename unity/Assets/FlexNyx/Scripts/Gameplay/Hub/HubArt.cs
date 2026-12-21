using System.Collections.Generic;
using FlexNyx.Data;
using UnityEngine;

namespace FlexNyx.Gameplay.Hub
{
    /// <summary>
    /// Draws a hub's scattered nature (trees, rocks, bushes, flowers, grass) with GPU instancing: one draw per
    /// prop material instead of one object per tree. Props come from Resources/HubProps_&lt;hub&gt;.asset.
    /// </summary>
    public class HubArt
    {
        class Batch
        {
            public Mesh mesh;
            public Material[] materials;
            public Matrix4x4 local;      // the mesh's offset inside its imported model
            public float range;          // drawn only within this distance of the camera
            public readonly Dictionary<Vector2Int, List<Matrix4x4>> cells = new Dictionary<Vector2Int, List<Matrix4x4>>();
            public readonly List<(Vector3 centre, Matrix4x4[] array)> built = new List<(Vector3, Matrix4x4[])>();
        }

        const float CellSize = 90f;
        /// <summary>Small props fade out sooner; set before Add.</summary>
        public static float RangeFor(string name) =>
            name == "Grass" ? 110f : name == "Flowers" || name == "Mushrooms" ? 160f : name == "Bush" || name == "Rock" ? 260f : 470f;

        public readonly PropSet set;
        readonly Dictionary<string, Batch> batches = new Dictionary<string, Batch>();
        readonly Matrix4x4[] chunk = new Matrix4x4[1023];
        public int Instances { get; private set; }

        public HubArt(PropSet props) { set = props; }
        public bool Ready => set != null && set.props.Count > 0;

        Batch For(string name)
        {
            if (batches.TryGetValue(name, out var b)) return b;
            var prefab = set != null ? set.Get(name) : null;
            var mf = prefab != null ? prefab.GetComponentInChildren<MeshFilter>() : null;
            var mr = mf != null ? mf.GetComponent<MeshRenderer>() : null;
            if (mf == null || mr == null) { batches[name] = null; return null; }
            b = new Batch
            {
                mesh = mf.sharedMesh,
                materials = mr.sharedMaterials,
                range = RangeFor(name),
                // The import's own rotation and scale (Blender's axis change) sit on the model's root and/or
                // the mesh object; keep both, minus the root's position.
                local = Matrix4x4.TRS(Vector3.zero, prefab.transform.localRotation, prefab.transform.localScale)
                        * (prefab.transform.worldToLocalMatrix * mf.transform.localToWorldMatrix),
            };
            foreach (var m in b.materials) if (m != null) m.enableInstancing = true;
            batches[name] = b;
            return b;
        }

        public bool Has(string name) => For(name) != null;

        /// <summary>
        /// Folds a group of simple pieces (ring segments) into one mesh on <paramref name="group"/>, so a ring is one
        /// draw instead of 12-18. Uses the first piece's material.
        /// </summary>
        public static void Merge(Transform group)
        {
            var filters = group.GetComponentsInChildren<MeshFilter>();
            if (filters.Length < 2) return;
            var parts = new CombineInstance[filters.Length];
            var toLocal = group.worldToLocalMatrix;
            for (int i = 0; i < filters.Length; i++)
                parts[i] = new CombineInstance { mesh = filters[i].sharedMesh, transform = toLocal * filters[i].transform.localToWorldMatrix };
            var mat = filters[0].GetComponent<Renderer>().sharedMaterial;
            var mesh = new Mesh { name = group.name + " (merged)" };
            mesh.CombineMeshes(parts, true, true);
            foreach (var f in filters) Object.Destroy(f.gameObject);
            group.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = group.gameObject.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        /// <summary>A 48-triangle ball for glowing pickups (Unity's built-in sphere is 768).</summary>
        public static Mesh LowSphere(int lon = 8, int lat = 4)
        {
            var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<int>();
            v.Add(Vector3.up * 0.5f); n.Add(Vector3.up);
            for (int i = 1; i < lat; i++)
            {
                float a = Mathf.PI * i / lat;
                for (int j = 0; j < lon; j++)
                {
                    float b = Mathf.PI * 2f * j / lon;
                    var d = new Vector3(Mathf.Sin(a) * Mathf.Cos(b), Mathf.Cos(a), Mathf.Sin(a) * Mathf.Sin(b));
                    v.Add(d * 0.5f); n.Add(d);
                }
            }
            v.Add(Vector3.down * 0.5f); n.Add(Vector3.down);
            int bottom = v.Count - 1;
            for (int j = 0; j < lon; j++) { int k = (j + 1) % lon; t.Add(0); t.Add(1 + k); t.Add(1 + j); }
            for (int i = 0; i < lat - 2; i++)
                for (int j = 0; j < lon; j++)
                {
                    int k = (j + 1) % lon, r0 = 1 + i * lon, r1 = r0 + lon;
                    t.Add(r0 + j); t.Add(r0 + k); t.Add(r1 + j);
                    t.Add(r0 + k); t.Add(r1 + k); t.Add(r1 + j);
                }
            int last = 1 + (lat - 2) * lon;
            for (int j = 0; j < lon; j++) { int k = (j + 1) % lon; t.Add(bottom); t.Add(last + j); t.Add(last + k); }
            var m = new Mesh { name = "LowSphere" };
            m.SetVertices(v); m.SetNormals(n); m.SetTriangles(t, 0); m.RecalculateBounds();
            return m;
        }

        public void Add(string name, Vector3 pos, float yaw, float scale)
        {
            var b = For(name);
            if (b == null) return;
            var key = new Vector2Int(Mathf.FloorToInt(pos.x / CellSize), Mathf.FloorToInt(pos.z / CellSize));
            if (!b.cells.TryGetValue(key, out var cell)) b.cells[key] = cell = new List<Matrix4x4>();
            cell.Add(Matrix4x4.TRS(pos, Quaternion.Euler(0f, yaw, 0f), Vector3.one * scale) * b.local);
            Instances++;
        }

        /// <summary>Places a whole model (landmarks, buildings) as a normal object.</summary>
        public GameObject Spawn(string name, Transform parent, Vector3 pos, Quaternion rot)
        {
            var prefab = set != null ? set.Get(name) : null;
            if (prefab == null) return null;
            var go = Object.Instantiate(prefab, pos, rot * prefab.transform.localRotation, parent);
            foreach (var r in go.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go;
        }

        public void Finish()
        {
            foreach (var b in batches.Values)
            {
                if (b == null) continue;
                b.built.Clear();
                foreach (var kv in b.cells)
                {
                    float y = 0f;
                    foreach (var m in kv.Value) y += m.m13;
                    var c = new Vector3((kv.Key.x + 0.5f) * CellSize, y / kv.Value.Count, (kv.Key.y + 0.5f) * CellSize);
                    b.built.Add((c, kv.Value.ToArray()));
                }
            }
        }

        public int DrawnLastFrame { get; private set; }
        Matrix4x4[] gather = new Matrix4x4[4096];

        /// <summary>
        /// Call once per frame. Gathers the cells near the camera and in front of it into one list per prop, then
        /// draws each prop material once, so the draw count stays flat however big the island is.
        /// </summary>
        public void Draw(Camera cam)
        {
            if (cam == null) return;
            Vector3 cp = cam.transform.position, fwd = cam.transform.forward;
            fwd.y = 0f;
            if (fwd.sqrMagnitude < 1e-4f) fwd = Vector3.forward; else fwd.Normalize();
            float halfCell = CellSize * 0.75f;
            int drawn = 0;
            foreach (var b in batches.Values)
            {
                if (b == null || b.built.Count == 0) continue;
                int count = 0;
                Vector3 lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue), hi = -lo;
                foreach (var (centre, array) in b.built)
                {
                    var d = centre - cp; d.y = 0f;
                    float dist = d.magnitude;
                    if (dist > b.range + halfCell) continue;
                    if (dist > halfCell * 1.5f && Vector3.Dot(d, fwd) < -halfCell) continue;   // behind the camera
                    if (count + array.Length > gather.Length) System.Array.Resize(ref gather, Mathf.NextPowerOfTwo(count + array.Length));
                    System.Array.Copy(array, 0, gather, count, array.Length);
                    count += array.Length;
                    lo = Vector3.Min(lo, centre); hi = Vector3.Max(hi, centre);
                }
                if (count == 0) continue;
                var bounds = new Bounds((lo + hi) * 0.5f, hi - lo + new Vector3(CellSize + 40f, 260f, CellSize + 40f));
                for (int sub = 0; sub < b.mesh.subMeshCount && sub < b.materials.Length; sub++)
                {
                    var mat = b.materials[sub];
                    if (mat == null) continue;
                    var rp = new RenderParams(mat)
                    {
                        worldBounds = bounds,
                        shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off,
                        receiveShadows = false,
                    };
                    for (int start = 0; start < count; start += chunk.Length)
                    {
                        int n = Mathf.Min(chunk.Length, count - start);
                        System.Array.Copy(gather, start, chunk, 0, n);
                        Graphics.RenderMeshInstanced(rp, b.mesh, sub, chunk, n);
                    }
                }
                drawn += count;
            }
            DrawnLastFrame = drawn;
        }
    }
}
