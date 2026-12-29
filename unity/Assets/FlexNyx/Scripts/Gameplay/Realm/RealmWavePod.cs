using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The new middle of the flight inside the wave (fix list of December 28, number 6): dolphins come through the wall of water and swim beside her, their way is a trail of moths; a save point;
    /// then the wave throws Nyx over its top: a few seconds in the sun, the beach and the castle far below, and she dives back in. The dolphins stay behind at the hole in the cliff.
    /// The dolphins are never in the way: no collision, nothing hurts them.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Along the way (metres): where the dolphins come in, the save point, where the wave throws her up and how long she is over it.</summary>
        const float PodAt = 306f, WaveMid = 440f, CrestAt = 566f, CrestLong = 130f;
        /// <summary>The way over the top, from the throw to the dive back in: height above the sea and side (minus = the beach's side). How far she can steer from it.</summary>
        static readonly Vector2[] CrestWay = { new Vector2(5.4f, -5f), new Vector2(8.5f, -11.5f), new Vector2(17f, -11f), new Vector2(22.5f, -5f), new Vector2(24f, 0f), new Vector2(23.5f, 0.5f), new Vector2(22f, -3f), new Vector2(17f, -9f), new Vector2(9f, -12f), new Vector2(5f, -5.5f) }; const float CrestRoom = 3.6f;

        // ----------------------------------------------------------------

        class Pod_ { public Transform view; public CharacterRig rig; public Vector3 at; public float ahead, y, z, late, leap; public bool baby, came, left; } readonly List<Pod_> pod = new List<Pod_>(); Material podMat; Transform crestRoot; bool waveHalf; int waveTold; Vector2 crestOff; float crestIn;
        bool WaveOnce(int bit) { if ((waveTold & 1 << bit) != 0) return false; waveTold |= 1 << bit; return true; }
        /// <summary>The line the dolphins swim, with the moths on it.</summary>
        static Vector2 PodLine(float x) => new Vector2(5.4f + 2.3f * Mathf.Sin(x * 0.043f), -1.6f + 3.4f * Mathf.Sin(x * 0.029f + 0.6f));
        static Vector2 Crest(float x)
        {
            float f = Mathf.Clamp01((x - CrestAt) / CrestLong) * (CrestWay.Length - 1); int i = Mathf.Min((int)f, CrestWay.Length - 2); f -= i; Vector2 P(int n) => CrestWay[Mathf.Clamp(n, 0, CrestWay.Length - 1)]; Vector2 a = P(i - 1), b = P(i), c = P(i + 1), d = P(i + 2); return 0.5f * (2f * b + (c - a) * f + (2f * a - 5f * b + 4f * c - d) * f * f + (3f * b - a - 3f * c + d) * f * f * f);
        }
        bool OverCrest => waveX > CrestAt && waveX < CrestAt + CrestLong;

        void BuildPod(System.Action<float, float, System.Func<float, Vector2>, int> trail)
        {
            podMat = new Material(Resources.Load<Shader>("Realm/RealmSuit")); podMat.SetTexture("_BaseMap", Raw("PodPalette", 64, 2, TextureFormat.RGBA32)); podMat.SetFloat("_Lift", 0.16f); podMat.SetFloat("_Shine", 0.6f);
            float[] set = { 17f, -1.9f, 0f, 0f, 8f, 1.9f, -7.6f, 0.25f, 10.5f, 4.6f, 4.3f, 0.5f, 5.5f, 2.4f, -4f, 0.9f }; for (int i = 0; i < 4; i++) { var t = new GameObject(i == 3 ? "Baby dolphin" : "Dolphin").transform; t.SetParent(waveRoot, false); t.localScale = Vector3.one * (i == 3 ? 1.15f : 1.25f); var q = new Pod_ { view = t, ahead = set[i * 4], y = set[i * 4 + 1], z = set[i * 4 + 2], late = set[i * 4 + 3], baby = i == 3, rig = CharacterRig.SpawnBig(t, i == 3 ? 8 : 7) }; Dress(q.rig, podMat); foreach (var c in new[] { "Swim", "Glide", "Happy" }) Loop_(q.rig, c); t.gameObject.SetActive(false); pod.Add(q); }
            trail(PodAt + 18f, CrestAt - 14f, PodLine, 34); trail(CrestAt + 22f, CrestAt + CrestLong - 20f, Crest, 12);
            // The wave's back, the sea behind it and the castle: only there while she is over the top.
            crestRoot = new GameObject("Over the wave").transform; crestRoot.SetParent(waveRoot, false); var s = new Stone_(21); float[] ys = { 13.4f, 14.1f, 13.7f, 11.8f, 8.9f, 5.9f, 3.2f, 1.1f, -0.5f }, zs = { -3.6f, -0.6f, 3f, 7.5f, 11.8f, 18f, 30f, 50f, 78f };
            Vector3 P(int i, int j) => new Vector3(CrestAt - 150f + i * 7f, ys[j] + 0.5f * Mathf.Sin(i * 1.3f + j) + 0.35f * Mathf.Sin(i * 2.9f + j * 2f), zs[j] + 0.7f * Mathf.Sin(i * 0.9f + j)); for (int j = 0; j + 1 < zs.Length; j++) for (int i = 0; i < 74; i++) s.Quad(P(i, j), P(i + 1, j), P(i + 1, j + 1), P(i, j + 1), Vector3.up, () => { float r = s.R(); return j == 0 ? r < 0.35f ? 7 : r < 0.7f ? 8 : 5 : j == 1 ? r < 0.15f ? 8 : r < 0.45f ? 5 : r < 0.8f ? 4 : 3 : j == 2 ? r < 0.12f ? 6 : r < 0.5f ? 4 : 3 : j < 5 ? r < 0.5f ? 3 : 2 : r < 0.6f ? 2 : 1; });
            var back = Piece("The wave's back", s.Bake("The wave's back"), frontMat); back.SetParent(crestRoot, false); back.position = WP(0f, 0f, 0f);
            { var m = new Mesh { name = "Sea behind the wave" }; var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); for (int j = 0; j <= 6; j++) for (int i = 0; i <= 10; i++) { v.Add(new Vector3(-300f + i * 180f, 0f, 60f + j * 160f)); uv.Add(new Vector2(-7f, 0f)); } for (int j = 0; j < 6; j++) for (int i = 0; i < 10; i++) { int a = j * 11 + i; t.Add(a); t.Add(a + 11); t.Add(a + 12); t.Add(a); t.Add(a + 12); t.Add(a + 1); } m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); var p = Piece("Sea behind the wave", m, seaMat); p.SetParent(crestRoot, false); p.position = WP(0f, -0.4f, 0f); }
            Spawn("CastleKeep", WP(CrestAt + 250f, 1.6f, -150f), Quaternion.Euler(0f, 30f, 0f), 1.6f, beachMat).transform.SetParent(crestRoot, true); crestRoot.gameObject.SetActive(false);
        }
        static void Dress(CharacterRig r, Material m) { if (r != null) foreach (var q in r.Renderers) { var many = new Material[q.sharedMaterials.Length]; for (int i = 0; i < many.Length; i++) many[i] = m; q.sharedMaterials = many; q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; } }
        static void Loop_(CharacterRig r, string clip) { var a = r == null ? null : r.GetComponentInChildren<Animation>(); if (a != null && a[clip] != null) a[clip].wrapMode = WrapMode.Loop; }
        void ResetPod() { waveTold = 0; crestOff = Vector2.zero; crestIn = 0f; foreach (var q in pod) { q.came = q.left = false; q.leap = 0f; q.view.gameObject.SetActive(false); } if (crestRoot != null) crestRoot.gameObject.SetActive(false); }

        /// <summary>Where she really is: inside the tunnel as steered, or on the way over the top.</summary>
        Vector2 WaveSpot(float dt)
        {
            if (!OverCrest) { crestIn = 0f; if (waveX < CrestAt) crestOff = Vector2.zero; return waveP; } float k = (waveX - CrestAt) / CrestLong; if (WaveOnce(0)) { Hush(); Say("Nyx", "Up we go!"); fx.Play("Surf", 1f); fx.Play("Whoosh", 1f); fx.Play("Boom", 0.5f); shake = 0.7f; nyxRig?.Face("Happy", 3f); for (int i = 0; i < 4; i++) fx.Burst(WP(waveX + 3f, 2f + 2f * i, waveP.y - 1f), Color.white, 30, 9f, 0.6f, 1f); safeT = Mathf.Max(safeT, CrestLong / WaveSpeed + 1.5f); }
            crestOff = Vector2.ClampMagnitude(crestOff + waveV * dt - new Vector2(0f, SpinPush * dt), CrestRoom); if (k > 0.85f) crestOff = Vector2.MoveTowards(crestOff, Vector2.zero, 14f * dt); crestIn = S(0f, 0.12f, k); Vector2 way = Crest(waveX) + crestOff, at = Vector2.Lerp(waveP, way, crestIn); if (k > 0.5f) waveP = new Vector2(Mathf.Clamp(way.x, 1.7f, 8f), Mathf.Clamp(way.y, -8f, 2f));
            if (k > 0.40f && WaveOnce(1)) Say("Flex", "I can see the castle!"); if (k > 0.86f && WaveOnce(2)) { fx.Play("Whoosh", 1f); fx.Play("Surf", 1f); shake = 0.4f; for (int i = 0; i < 4; i++) fx.Burst(WP(waveX + 10f, 4f + 2f * i, -8f), Color.white, 26, 8f, 0.6f, 0.9f); } return at;
        }
        void StepPod(float dt, Vector3 me)
        {
            bool top = waveX > CrestAt - 6f && waveX < CrestAt + CrestLong + 3f; if (crestRoot.gameObject.activeSelf != top) crestRoot.gameObject.SetActive(top); if (waveX < PodAt) return; if (WaveOnce(3) && waveX < PodAt + 60f) Say("Flex", "Nyx, look! Dolphins!"); float mx = waveX, T = Time.time; Vector3 l = me - WP(0f, 0f, 0f); bool bye = waveX > MouthAt - 74f;
            if (!waveHalf && waveX > WaveMid) { waveHalf = true; Toast("Halfway! You start from here now"); fx.Play("Chime", 0.9f); if (hearts < maxHearts) Heal("A heart!"); }
            for (int i = 0; i < pod.Count; i++)
            {
                var q = pod[i]; float x = mx + q.ahead + 1.6f * Mathf.Sin(T * 0.8f + i * 2f); if (mx < PodAt + q.late * WaveSpeed) continue; Vector2 on = i == 0 ? PodLine(x) + new Vector2(q.y, 0f) : new Vector2(q.y + 0.7f * Mathf.Sin(T * 1.7f + i), q.z + 0.5f * Mathf.Sin(T * 1.1f + i * 2f)); bool leaping = false; Vector3 to; float yaw = 90f;
                if (i == 1) on.y = Mathf.Min(on.y, l.z - 3.4f); if (i == 2 && l.z > 1.5f && l.y > 2f) x += 5f; if (q.baby) { on = new Vector2(Mathf.Clamp(l.y - 2.2f, 1f, 5f) + 0.8f * Mathf.Abs(Mathf.Sin(T * 2.6f)), l.z < -5.2f ? l.z + 3f : l.z - 2.9f); }
                if (top) { float u = (T * 0.55f + i * 0.31f) % 1f; Vector2 c = Crest(x); float side = i == 0 ? 3.4f : i == 1 ? -5.6f : i == 2 ? -9.5f : -3.6f; on = new Vector2(Mathf.Max(3f, c.x - 7.5f + 10.5f * 4f * u * (1f - u)), c.y + side); if (i == 0) on.y = Mathf.Max(on.y, 2f); leaping = true; if (u < q.leap) { q.rig?.Hold("Leap"); fx.Burst(q.view.position, Color.white, 18, 6f, 0.5f, 0.8f); if (i != 1) fx.Play("Surf", 0.3f, 0.2f); } q.leap = u; }
                if (bye) { x = MouthAt - 8f - (q.baby ? 7f : i * 3.5f); on = new Vector2(1.1f + 0.2f * Mathf.Sin(T * 2f + i), new[] { 3.6f, -5.4f, -8.4f, -3.4f }[i]); yaw = 270f; }
                to = WP(x, on.x, on.y); if (!q.came) { q.came = true; q.view.gameObject.SetActive(true); q.at = waveHalf && mx < WaveMid + 30f ? to : WP(x + 6f, on.x + 2f, i == 1 ? -13f : 9f); q.leap = 1f; fx.Play("Surf", 0.6f, 0.15f); for (int n = 0; n < 2; n++) fx.Burst(WP(x + 6f, on.x + n, i == 1 ? -8f : 6.4f), Color.white, 24, 7f, 0.6f, 0.9f); }
                Vector3 was = q.at; q.at.x = bye ? Mathf.MoveTowards(q.at.x, to.x, WaveSpeed * 1.9f * dt) : Mathf.Lerp(q.at.x + WaveSpeed * dt, to.x, 1f - Mathf.Exp(-3f * dt)); float e = 1f - Mathf.Exp(-(leaping ? 7f : 4f) * dt); q.at.y = Mathf.Lerp(q.at.y, to.y, e); q.at.z = Mathf.Lerp(q.at.z, to.z, e); bool there = bye && Mathf.Abs(q.at.x - to.x) < 0.5f; Vector3 go = dt > 0f ? (q.at - was) / dt : Vector3.right;
                Quaternion turn = there ? Quaternion.Euler(0f, yaw, 0f) : Quaternion.Euler(leaping ? 0f : Mathf.Clamp(-go.y * 2.2f, -30f, 30f), 90f - Mathf.Clamp(go.z * 2.6f, -40f, 40f), Mathf.Clamp(go.z * 2f, -25f, 25f)); q.view.SetPositionAndRotation(q.at, Quaternion.Slerp(q.view.rotation, turn, 1f - Mathf.Exp(-9f * dt))); if (there && !q.left) { q.left = true; fx.Burst(q.at, Color.white, 16, 5f, 0.4f, 0.7f); } if (!leaping) q.rig?.Play(there ? "Happy" : "Swim", 0.2f, there ? 1.2f : 1.5f + 0.2f * i);
                if (!there && Mathf.Repeat(T + i * 0.03f, 0.08f) < dt) fx.Mote(q.at + Vector3.left * 1.4f + Random.insideUnitSphere * 0.5f, Vector3.left * 3f, new Color(0.9f, 1f, 1f), 0.34f, 0.5f);
            }
            if (bye && WaveOnce(4)) { Say("Flex", "Bye, dolphins!"); fx.Play("Chime", 0.5f); }
        }
    }
}
