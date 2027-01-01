using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>How level 2's beach looks: the sand and the sea are made here from BeachRoute, the castle, crabs and rocks come from Tools/art/beach_lite.py with their own small picture of colours.</summary>
    public partial class RealmLevel
    {
        const int cWhite = 53, cSand2 = 81, cSandWet = 249, cGold = 188; Material beachMat, seaMat; Transform castleFlag;
        static readonly float[] ShoreAcross = { -96f, -76f, -58f, -45f, -36f, -29f, -23f, -18.5f, -14.5f, -11f, -7.6f, -5.4f, -3.4f, 0f, 3.4f, 7f, 10.5f, 13.5f, 16.5f, 19f, 21.5f, 24.5f, 29f, 37f, 50f, 72f, 100f };
        Mesh BeachGround()
        {
            var rows = new List<float>(); for (float z = -26f; z < 476f; z += z < 275f ? 3.2f : 4.6f) if (z < 110.4f || z > 114.4f) rows.Add(z); foreach (var e in new[] { 110.6f, 111.7f, 112.4f, 113.1f, 114.2f }) rows.Add(e); rows.Sort(); var s = new Soup();
            Vector3 P(int i, int j) { float z = rows[j]; BeachRoute.Way(z, out float cx, out _, out _); float x = cx + ShoreAcross[i] + (i > 0 && i < ShoreAcross.Length - 1 ? 0.5f * Mathf.Sin(i * 3.1f + z) : 0f); return new Vector3(x, BeachRoute.Ground(x, z), z); }
            void One(Vector3 a, Vector3 b, Vector3 c)
            {
                Vector3 m = (a + b + c) / 3f, up = Vector3.Cross(b - a, c - a).normalized; BeachRoute.Way(m.z, out float cx, out _, out float w); float d = m.x - cx - w; bool cliff = up.y < 0.60f; int col = cliff ? cRock : m.y > 11f && (d > 8f || m.z < -8f) ? cGrass : m.y < 0.28f ? cSandWet : m.y < 0.60f ? cSand2 : cSand;
                s.Tri(a, b, c, col, cliff ? 1.7f : 2f);      // no chance in colour or shade: clean sand (planning chat, Dec 31)
            }
            for (int j = 0; j + 1 < rows.Count; j++) for (int i = 0; i + 1 < ShoreAcross.Length; i++) { Vector3 a = P(i, j), b = P(i, j + 1), c = P(i + 1, j + 1), d = P(i + 1, j); if ((i + j) % 2 == 0) { One(a, b, c); One(a, c, d); } else { One(a, b, d); One(b, c, d); } }
            return s.Bake("Beach");
        }
        /// <summary>One sheet of water from under the sand out to the horizon; every corner knows how high the sand is below it.</summary>
        Mesh SeaMesh()
        {
            var xs = new List<float> { -1500f, -700f, -330f, -190f, -130f, -96f, -76f, -60f }; for (float x = -50f; x < 16f; x += 2.2f) xs.Add(x); foreach (var e in new[] { 20f, 26f, 34f, 46f, 64f, 100f, 180f, 420f, 1500f }) xs.Add(e); var zs = new List<float> { -900f, -300f, -90f }; for (float z = -40f; z < 480f; z += z < 280f ? 3.5f : 7f) zs.Add(z); foreach (var e in new[] { 520f, 640f, 900f, 1500f }) zs.Add(e);
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); int n = xs.Count; foreach (var z in zs) foreach (var x0 in xs) { BeachRoute.Way(z, out float cx, out _, out _); float x = x0 + (Mathf.Abs(x0) < 90f ? cx : 0f), g = x0 < -130f || z > 520f || z < -100f || x0 > 200f && z > 420f ? -12f : BeachRoute.Ground(x, z); v.Add(new Vector3(x, 0f, z)); uv.Add(new Vector2(g, 0f)); }
            for (int j = 0; j + 1 < zs.Count; j++) for (int i = 0; i + 1 < n; i++) { int a = j * n + i; bool dry = uv[a].x > 1.2f && uv[a + 1].x > 1.2f && uv[a + n].x > 1.2f && uv[a + n + 1].x > 1.2f; if (dry) continue; t.Add(a); t.Add(a + n); t.Add(a + n + 1); t.Add(a); t.Add(a + n + 1); t.Add(a + 1); }
            var m = new Mesh { name = "Sea", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
        }
        Material BeachMaterial() { var t = Raw("BeachPalette", 64, 2, TextureFormat.RGBA32); var m = new Material(Resources.Load<Shader>("Realm/RealmSuit")); m.SetTexture("_BaseMap", t); m.SetFloat("_Lift", 0.12f); m.SetFloat("_Shine", 0.25f); return m; }
        Transform PutB(string model, Vector3 local, float yaw = 0f, float size = 1f, Material m = null) => In(beachRoot, model, BP(local), Quaternion.Euler(0f, yaw, 0f), size, m).transform;

        void BuildBeach()
        {
            beachRoot = new GameObject("Level 2: Tropical Beach"); beachRoot.transform.SetParent(transform, false); beachMat = BeachMaterial(); seaMat = new Material(Resources.Load<Shader>("Realm/RealmShore")); seaMat.SetTexture("_Noise", noise); seaMat.SetFloat("_Speed", SurfOften);
            Transform Sheet(string n, Mesh mesh, Material m) { var p = Piece(n, mesh, m); p.SetParent(beachRoot.transform, false); p.position = BeachRoute.O; return p; } Sheet("Sand", BeachGround(), still); seaView = Sheet("Sea", SeaMesh(), seaMat); beachBack = MakeDoors(BP(BeachRoute.On(-5.6f)), 180f, beachRoot.transform, false, "Beach"); Light(beachBack, true);
            // The castle on its hill: in the picture from the first second. Going in comes with build part 4.
            Vector3 c = new Vector3(BeachRoute.CastleX, BeachRoute.CastleY, BeachRoute.CastleZ); castleFar = PutB("CastleKeep", c, 0f, 1f, beachMat).gameObject; castleMat = new Material(beachMat); castleMat.SetFloat("_Lift", 0f); castleMat.SetFloat("_Shine", 0.10f); castleNear = PutB("CastleNear", c, 0f, 1f, castleMat).gameObject; castleGate = PutB("CastleGate", c + new Vector3(0f, 0f, -17.6f), 0f, 1f, beachMat); PutB("CastleRun", c + new Vector3(17.5f, 18f, 0f), 0f, 1f, castleMat); castleFlag = PutB("CastleFlag", c + new Vector3(0f, 17.5f, 17.6f), 0f, 2.1f, beachMat);
            // Ledges, umbrellas, and moths over them: the line of moths shows where the jump goes.
            foreach (var q in Ledges) { Vector3 p = BeachRoute.On(q[0], q[1]); p.y = BeachRoute.On(q[0], 0f).y + q[2]; PutB("ShelfRock", p, q[4], q[3], beachMat); if (q[2] > 6f) PutB("ShelfRock", p + Vector3.down * 5.8f, q[4] + 65f, q[3] * 1.1f, beachMat); solids.Add(new RealmLayout.Deck { kind = "disc", x = BP(p).x, z = BP(p).z, y = BP(p).y, y2 = BP(p).y, a = 4.1f * q[3], b = 4.1f * q[3], thick = q[2] + 2f }); }
            string[] look = { "UmbrellaBlue", "UmbrellaYellow", "UmbrellaRed" }; foreach (var q in Brollies)
            {
                Vector3 p = BeachRoute.On(q[0], q[1]); if (q[4] > 0f) p.y = BeachRoute.On(Ledges[0][0], 0f).y + Ledges[0][2]; var v = PutB(look[(int)q[2]], p + Vector3.up * (BrollyTop - 3.5f), q[0] * 7f); var pivot = new GameObject("Umbrella").transform; pivot.SetParent(beachRoot.transform, false); pivot.position = BP(p); v.SetParent(pivot, true); Vector3 top = BP(p) + Vector3.up * BrollyTop; brollies.Add(new Brolly { at = top, view = pivot, up = q[3] }); cloths.Add((v.GetComponentInChildren<Renderer>(), top - Vector3.up * 0.3f, 2.2f));
                solids.Add(new RealmLayout.Deck { kind = "disc", x = top.x, z = top.z, y = top.y, y2 = top.y, a = BrollyWide, b = BrollyWide, thick = 0.4f, bounce = q[3], soft = true });
            }
            void Line(int n, System.Func<float, Vector3> f, bool gold = false) { for (int i = 0; i < n; i++) AddGlint(BP(f(n == 1 ? 0.5f : i / (n - 1f))), gold && i == n - 1); } Vector3 Ledge(int i) { Vector3 p = BeachRoute.On(Ledges[i][0], Ledges[i][1]); p.y = BeachRoute.On(Ledges[i][0], 0f).y + Ledges[i][2]; return p; } Vector3 Arc(Vector3 a, Vector3 b, float high, float u) => Vector3.Lerp(a, b, u) + Vector3.up * high * 4f * u * (1f - u);
            Vector3 l0 = Ledge(0), l1 = Ledge(1), b0 = BeachRoute.On(57f, 4.5f) + Vector3.up * BrollyTop, b1 = BeachRoute.On(70.5f, 9.6f), b2 = BeachRoute.On(106.2f, 1.5f) + Vector3.up * BrollyTop, b3 = BeachRoute.On(143f, -1f) + Vector3.up * BrollyTop; b1.y = l0.y + BrollyTop;
            // Hardly any at first: over the umbrellas (that's where the jump goes), up to the chest, and on the way round.
            Line(2, u => Arc(b0 + Vector3.up * 1.6f, l0 + Vector3.up * 1.4f, 1.8f, 0.3f + 0.5f * u)); Line(2, u => Arc(b1 + Vector3.up * 1.6f, l1 + Vector3.up * 1.4f, 1.8f, 0.3f + 0.5f * u)); Line(2, u => BeachRoute.On(Mathf.Lerp(100f, 114f, u), -9f, 1.2f));
            Line(2, u => Arc(b2 + Vector3.up * 1.6f, BeachRoute.On(117f, 1.5f, 1.4f), 1.8f, 0.3f + 0.5f * u)); Line(3, u => Arc(b3 + Vector3.up * 1.8f, BeachRoute.On(158f, -2f, 1.4f), 3.4f, 0.15f + 0.7f * u), true);
            { var v = PutB("SeaTreasure", l1, 200f); var g = fx.Glow(v, new Color(1f, 0.78f, 0.3f) * 0.5f, 2.6f); g.transform.position = BP(l1) + Vector3.up * 0.9f; hiddens.Add(new Hidden_ { at = BP(l1) + Vector3.up * 0.7f, view = v, moths = 20 }); }
            PutB("Lantern", LampAt, 90f); LampPost(BP(LampAt)); beachLight = In(beachRoot, "LanternLight", BP(LampAt), Quaternion.Euler(0f, 90f, 0f), 1f, glowMat).transform; { var g = fx.Glow(beachLight, new Color(1f, 0.72f, 0.3f) * 0.8f, 4f); g.transform.position = BP(LampAt) + new Vector3(0f, 1.95f, 0.6f); }
            // Only to look at: what the sea has washed up.
            PutB("Boat", BeachRoute.On(36f, 15.5f, 0.1f), 60f, 1.1f); Cloth(PutB("UmbrellaBlue", BeachRoute.On(24f, 15f, 0.35f), 30f)); Cloth(PutB("UmbrellaRed", BeachRoute.On(155f, 16f, 0.35f), 130f));      // so high that his head stays under the cloth, uphill too
            var r = new System.Random(8); float R(float a, float b) => a + (b - a) * (float)r.NextDouble(); for (int i = 0; i < 26; i++) { float z = R(6f, 178f), side = i % 2 == 0 ? R(6.5f, 14f) : R(-15f, -8f), turn = R(0f, 360f), size = R(0.6f, 1.05f); if (i % 5 != 0) PlantB("Shells", BeachRoute.On(z, side, -0.04f), turn, size, 90f); }
            for (float z = -14f; z < 460f; z += 4.6f) { BeachRoute.Way(z, out _, out _, out float w); bool near = z < 190f || z > 290f && z < 340f; if (near) { PlantB("Palm", BeachRoute.On(z, w + R(5.6f, 8f), -0.5f), R(0f, 360f), R(0.75f, 1.1f), 170f); if (r.Next(2) == 0) PlantB(r.Next(2) == 0 ? "Bush" : "JungleLeaf", BeachRoute.On(z + 2f, w + R(5.4f, 7f), -0.3f), R(0f, 360f), R(0.8f, 1.4f), 100f); } PlantB(near ? "Jungle" : "Jungle_Far", BeachRoute.On(z + 1f, w + R(14f, 20f), -0.8f), R(0f, 360f), R(0.8f, 1.2f), near ? 190f : 520f); PlantB(r.Next(2) == 0 ? "Palm_Far" : "Jungle_Far", BeachRoute.On(z + 2f, w + R(22f, 46f), -0.8f), R(0f, 360f), R(1f, 1.6f), 520f); }
            for (int i = -4; i <= 4; i++) { if (Mathf.Abs(i) < 3) continue; PlantB("Palm", new Vector3(i * 3.6f, BeachRoute.Ground(i * 3.6f, -7f) - 0.4f, -7f), i * 77f, 1f, 170f); } for (int i = 0; i < 16; i++) { float a = R(0f, 6.28f), d = R(30f, 44f); float x = BeachRoute.CastleX + Mathf.Cos(a) * d, z = BeachRoute.CastleZ + Mathf.Sin(a) * d; if (Mathf.Sin(a) < 0.2f || Mathf.Cos(a) > 0.1f || Mathf.Abs(Mathf.Cos(a)) < 0.25f) continue; PlantB("Palm_Far", new Vector3(x, BeachRoute.Ground(x, z) - 0.5f, z), a * 100f, R(0.9f, 1.3f), 520f); }
            BuildBeachLife(); BuildSand(); BuildRocks(); BuildShell(); BuildCastle(); BuildBack(); BuildWave(); BuildCellar();
        }

        readonly Dictionary<string, Clump> beachClumps = new Dictionary<string, Clump>();
        void PlantB(string model, Vector3 local, float yaw, float size, float far) { if (local.z > 340f && (BeachRoute.Ground(local.x, local.z) < 0.8f || local.x > BeachRoute.CastleX + 8f && local.z > 346f && local.z < 410f)) return; if (!beachClumps.TryGetValue(model, out var c)) { c = new Clump { far = far, m = still }; if (!RealmPlants.Get(props, model, out c.mesh, out c.local)) return; beachClumps[model] = c; } c.at.Add(Matrix4x4.TRS(BP(local), Quaternion.Euler(0f, yaw, 0f), Vector3.one * size) * c.local); c.z.Add(local.z); Solid_(model, BP(local), size); }
        /// <summary>toonOff: the cartoon look everywhere off, for comparing.</summary>
        bool toonTry, toonOff;
        /// <summary>Lines for something that has just been made.</summary>
        void InkNew(Transform t) { if (Toon.On && t != null) Toon.InkAll(t, Toon.Bare); }
        /// <summary>The cartoon look, for now only on the beach of level 2 (P, Dec 31).</summary>
        void StepToon()
        {
            bool on = !toonOff && (toonTry || place == Place.Out || place == Place.House || place == Place.River || place == Place.Woods || place == Place.Ceibah || place == Place.Beach && !gloomOn && !shaftOn); if (on == Toon.On) return; Toon.Set(on); if (on) Toon.InkAll(transform, Toon.Bare);
        }
        void DrawBeach()
        {
            if (tunnelOn || gloomOn || shaftOn || eveningRoot != null && eveningRoot.gameObject.activeSelf) return;
            float z = cam.transform.position.z - BeachRoute.O.z, look = cam.transform.forward.z; foreach (var c in beachClumps.Values) { int n = 0; float a = look > 0.3f ? z - 30f : z - c.far, b = look < -0.3f ? z + 30f : z + c.far; for (int i = 0; i < c.at.Count && n < clumpNow.Length; i++) if (c.z[i] > a && c.z[i] < b && !ClumpHides(c.at[i], c)) clumpNow[n++] = c.at[i]; if (n > 0) Graphics.RenderMeshInstanced(new RenderParams(c.m) { worldBounds = new Bounds(BeachRoute.O + new Vector3(0f, 0f, z), Vector3.one * 1400f), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off }, c.mesh, 0, clumpNow, n); }
            float t = Time.time; if (castleFlag != null) castleFlag.rotation = Quaternion.Euler(0f, -20f + 7f * Mathf.Sin(t * 1.3f) + 3f * Mathf.Sin(t * 3.7f), 0f);
        }

        /// <summary>A clear morning by the sea, and the sunset at the end, whatever time it is outside.</summary>
        void BeachSky()
        {
            RealmLight.Clock(dusk ? 1128f : 420f); RealmLight.Mood(cam, 0f); RealmLight.Fog(170f, 1050f); Shader.SetGlobalVector("_RealmOut", Vector4.zero); Shader.SetGlobalVector("_RealmFade", Vector4.zero); sky.gameObject.SetActive(true); cam.farClipPlane = 1500f; still.SetFloat("_Glow", 1f); glowMat.SetFloat("_Glow", 1.1f);
        }
    }
}
