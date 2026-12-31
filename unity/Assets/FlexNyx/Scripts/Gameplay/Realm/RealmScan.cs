#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Test help (tour command "call BodyScan name"): looks at every wall of every model that stands where Flex can be, and asks the same code that moves him whether it holds him up.
    /// Writes Builds/shots/scan_name.txt: what he can walk into, and what hangs in the air.
    /// </summary>
    public partial class RealmLevel
    {
        class Scan_ { public int n, open, air; public float worst, area; public Vector3 at, airAt; public float airBy; }
        static readonly string[] ScanSkip = { "Moth", "Jelly", "Grass", "Flower", "Fern", "Shells", "LilyPad", "Lily", "Glow", "Beam", "Cloud", "Island", "Water", "Pond", "Sea", "Foam", "Grass", "Ground", "Sky", "Line", "Light", "Shadow", "Dust", "Puff", "Quad", "Ink" };
        /// <summary>A look at one place from d metres away, from the side "turn".</summary>
        void Peek(float x, float y, float z, float d, float turn) { Vector3 at = new Vector3(x, y, z); if (place == Place.Out) { land.Update(at, true); } Vector3 eye = at + Quaternion.Euler(0f, turn, 0f) * new Vector3(0f, 0.22f * d, -d); Hush(); film = null; glance = 0f; Glance(eye, () => at, 2.5f, "", null); }
        /// <summary>The real top of Old Mossback, metre by metre, for RealmSolids.Hill: Builds/shots/moss.txt.</summary>
        void MossTop()
        {
            const int A = 150, Z0 = -240, Zn = 411; var top = new float[(A * 2 + 1) * Zn]; for (int i = 0; i < top.Length; i++) top[i] = -99f; int n = 0;
            foreach (var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) { var who = r.transform; while (who != null && who.name != "Mossback") who = who.parent; if (who == null) continue; var m = r.GetComponent<MeshFilter>().sharedMesh; n++; using (var all = UnityEditor.MeshUtility.AcquireReadOnlyMeshData(m)) { var d = all[0]; var v = new Unity.Collections.NativeArray<Vector3>(d.vertexCount, Unity.Collections.Allocator.Temp); d.GetVertices(v); for (int q = 0; q < d.subMeshCount; q++) { var u = d.GetSubMesh(q); var t = new Unity.Collections.NativeArray<int>(u.indexCount, Unity.Collections.Allocator.Temp); d.GetIndices(t, q); for (int i = 0; i + 2 < t.Length; i += 3) { Vector3 a = r.localToWorldMatrix.MultiplyPoint3x4(v[t[i]]), b = r.localToWorldMatrix.MultiplyPoint3x4(v[t[i + 1]]), c = r.localToWorldMatrix.MultiplyPoint3x4(v[t[i + 2]]); float den = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z); if (Mathf.Abs(den) < 1e-6f) continue; int x0 = Mathf.CeilToInt(Mathf.Min(a.x, b.x, c.x)), x1 = Mathf.FloorToInt(Mathf.Max(a.x, b.x, c.x)), z0 = Mathf.CeilToInt(Mathf.Min(a.z, b.z, c.z)), z1 = Mathf.FloorToInt(Mathf.Max(a.z, b.z, c.z)); for (int x = Mathf.Max(-A, x0); x <= Mathf.Min(A, x1); x++) for (int z = z0; z <= z1; z++) { int w = z - Z0; if (w < 0 || w >= Zn) continue; float e = ((b.z - c.z) * (x - c.x) + (c.x - b.x) * (z - c.z)) / den, f = ((c.z - a.z) * (x - c.x) + (a.x - c.x) * (z - c.z)) / den, g = 1f - e - f; if (e < -0.001f || f < -0.001f || g < -0.001f) continue; float y = e * a.y + f * b.y + g * c.y; int k = (x + A) * Zn + w; if (y > top[k]) top[k] = y; } } t.Dispose(); } v.Dispose(); } }
            var o = new System.Text.StringBuilder(); for (int i = 0; i < top.Length; i++) { o.Append(Mathf.RoundToInt(top[i] * 100f)); o.Append((i + 1) % Zn == 0 ? '\n' : ' '); } System.IO.File.WriteAllText("Builds/shots/moss.txt", o.ToString()); Debug.Log($"[Scan] Mossback: {n} pieces, a {map.moss.a} b {map.moss.b} top {map.moss.top} headZ {map.moss.headZ} headA {map.moss.headA} headB {map.moss.headB}");
        }
        void BodyScan(string name)
        {
            var fix = new SortedDictionary<string, Vector4>(); var found = new SortedDictionary<string, Scan_>(); var meshes = new Dictionary<Mesh, (Vector3[] v, int[] t)>(); int looked = 0;
            void One(string model, Mesh m, Matrix4x4 to)
            {
                foreach (var s in ScanSkip) if (model.Contains(s)) return; if (m == null || model.StartsWith("Land/")) return; if (!meshes.TryGetValue(m, out var g))
                {
                    // In the editor this works for models the game itself can't read.
                    using (var all = UnityEditor.MeshUtility.AcquireReadOnlyMeshData(m)) { var d = all[0]; var v = new Unity.Collections.NativeArray<Vector3>(d.vertexCount, Unity.Collections.Allocator.Temp); d.GetVertices(v); var ix = new List<int>(); for (int i = 0; i < d.subMeshCount; i++) { var u = d.GetSubMesh(i); if (u.topology != MeshTopology.Triangles) continue; var t = new Unity.Collections.NativeArray<int>(u.indexCount, Unity.Collections.Allocator.Temp); d.GetIndices(t, i); ix.AddRange(t.ToArray()); t.Dispose(); } g = (v.ToArray(), ix.ToArray()); v.Dispose(); } meshes[m] = g;
                }
                if (g.t.Length > 60000 || to.lossyScale.x < 1e-4f) return; looked++; var w = new Vector3[g.v.Length]; float low = 1e9f, high = -1e9f; for (int i = 0; i < w.Length; i++) { w[i] = to.MultiplyPoint3x4(g.v[i]); low = Mathf.Min(low, w[i].y); high = Mathf.Max(high, w[i].y); } if (high - low < 0.7f) return;
                float open = 0f, shut = 0f, best = 0f; Vector3 at = Vector3.zero;
                for (int i = 0; i + 2 < g.t.Length; i += 3)
                {
                    Vector3 a = w[g.t[i]], b = w[g.t[i + 1]], c = w[g.t[i + 2]], n = Vector3.Cross(b - a, c - a); float area = n.magnitude * 0.5f; if (area < 0.004f) continue; n /= area * 2f; if (to.determinant < 0f) n = -n; if (Mathf.Abs(n.y) > 0.65f) continue; Vector3 mid = (a + b + c) / 3f, side = new Vector3(n.x, 0f, n.z).normalized, out_ = mid + side * 0.6f, q; float floor = solids.Floor(out_.x, out_.z, mid.y - 0.2f), up = mid.y - floor; if (up < 0.45f || up > 1.5f) continue;
                    q = new Vector3(out_.x, floor + 0.02f, out_.z); Vector3 was = q; solids.Push(ref q, 0.35f, 1.6f); if ((q - was).magnitude > 0.35f) { shut += area; continue; } Vector3 in_ = mid - side * 0.35f; q = was = new Vector3(in_.x, floor + 0.02f, in_.z); bool held = solids.Push(ref q, 0.35f, 1.6f) || solids.Floor(in_.x, in_.z, floor + 0.05f) > floor + 0.2f; if (held) shut += area; else { { int cut = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max((b - a).magnitude, (c - a).magnitude, (c - b).magnitude) / 0.35f), 1, 40); for (int u = 0; u < cut; u++) for (int o_ = 0; o_ < cut - u; o_++) { Vector3 c0 = a + (b - a) * ((u + 0.33f) / cut) + (c - a) * ((o_ + 0.33f) / cut); float h = c0.y - floor; if (h < 0.3f || h > 1.7f) continue; c0 -= side * 0.25f; string key = $"{model} {Mathf.RoundToInt(c0.x / 0.35f)} {Mathf.RoundToInt(c0.z / 0.35f)} {Mathf.RoundToInt(floor / 3f)}"; float top = h > 1.15f ? floor + 3.2f : c0.y + 0.25f; if (!fix.TryGetValue(key, out var e)) e = new Vector4(c0.x, c0.z, floor, top); e.z = Mathf.Min(e.z, floor); e.w = Mathf.Max(e.w, top); fix[key] = e; } } open += area; if (area > best) { best = area; at = out_; at.y = floor; } }
                }
                if (!found.TryGetValue(model, out var f)) found[model] = f = new Scan_(); f.n++; if (open > 0.35f && open > 0.4f * (open + shut)) { f.open++; f.area += open; if (open > f.worst) { f.worst = open; f.at = at; } }
                // In the air? The lowest corner against the ground under it.
                float gap = 1e9f; Vector3 lowAt = Vector3.zero; for (int i = 0; i < w.Length; i += Mathf.Max(1, w.Length / 200)) { float d = w[i].y - solids.Floor(w[i].x, w[i].z, w[i].y); if (d < gap) { gap = d; lowAt = w[i]; } } if (gap > 0.35f && gap < 12f) { f.air++; if (gap > f.airBy) { f.airBy = gap; f.airAt = lowAt; } }
            }
            foreach (var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) { if (!r.enabled) continue; var mf = r.GetComponent<MeshFilter>(); if (mf == null || mf.sharedMesh == null) continue; string who = r.name; for (var t = r.transform.parent; t != null && t != transform; t = t.parent) { if (t == flexView || t == nyxView) { who = null; break; } if (t.parent == transform || t.parent == trailRoot?.transform || t.parent == beachRoot?.transform) who = t.name + "/" + r.name; } if (who != null) One(who, mf.sharedMesh, r.localToWorldMatrix); }
            if (place == Place.Out) plants.Each((kind, mesh, m) => One("plant " + kind, mesh, m));
            var o = new System.Text.StringBuilder(); o.AppendLine($"looked at {looked} things"); o.AppendLine("HE CAN WALK INTO (how many of how many, open wall m2, where)"); foreach (var p in found.OrderByDescending(p => p.Value.area)) if (p.Value.open > 0) o.AppendLine($"{p.Key}: {p.Value.open} of {p.Value.n}, worst {p.Value.worst:0.0}, at {p.Value.at.x:0.0} {p.Value.at.y:0.0} {p.Value.at.z:0.0}"); o.AppendLine("IN THE AIR (how many, by how much, where)"); foreach (var p in found.OrderByDescending(p => p.Value.air)) if (p.Value.air > 0) o.AppendLine($"{p.Key}: {p.Value.air} of {p.Value.n}, {p.Value.airBy:0.0} m, at {p.Value.airAt.x:0.0} {p.Value.airAt.y:0.0} {p.Value.airAt.z:0.0}"); var fx_ = new System.Text.StringBuilder(); foreach (var p in fix) fx_.AppendLine(FormattableString.Invariant($"{p.Key.Substring(0, p.Key.LastIndexOf(' ', p.Key.LastIndexOf(' ', p.Key.LastIndexOf(' ') - 1) - 1))}|{p.Value.x:0.00}|{p.Value.y:0.00}|{p.Value.z:0.00}|{p.Value.w:0.00}")); System.IO.File.WriteAllText($"Builds/shots/fix_{name}.txt", fx_.ToString()); System.IO.File.WriteAllText($"Builds/shots/scan_{name}.txt", o.ToString()); Debug.Log($"[Scan] {name}: {looked} things");
        }
    }
}
#endif
