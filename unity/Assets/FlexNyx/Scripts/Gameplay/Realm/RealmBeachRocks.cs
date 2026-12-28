using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 2, build part 3: the rocks in the bay. Three Nyx Slings: over to the first rock (only one place, can't miss), then a choice of two (one has 12 moths), then one with a gull that crosses the line.
    /// Deep down between them a chest glints, for much later. The last rock is a hop away from the far shore.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>The rocks: x, top over the water, z, size. First, second, the one with the moths, last.</summary>
        static readonly Vector4[] Rocks = { new Vector4(-6f, 3.4f, 204f, 1.05f), new Vector4(-12f, 4.2f, 230f, 1.10f), new Vector4(4.5f, 5.2f, 228f, 0.90f), new Vector4(-4f, 3.4f, 254f, 1.15f) };
        /// <summary>Where Nyx waits: this far past the edge of the rock he stands on, this far over its top.</summary>
        const float WaitOut = 3.6f, WaitUp = 3.4f;
        /// <summary>The gull on the line: metres to each side, how quick it goes to and fro, seconds it stays away when shot.</summary>
        const float CrossWide = 6.5f, CrossSpeed = 1.15f, CrossGone = 9f;

        // ----------------------------------------------------------------

        const float RocksFrom = 172f; Gull crosser; float crossGone; Transform sunkChest; Renderer sunkGlow, sunkSpark; Mark crossMark; Vector3 RockTop(int i) => BP(new Vector3(Rocks[i].x, Rocks[i].y, Rocks[i].z)); Vector3 crossMid; readonly System.Collections.Generic.List<Transform> rockFoam = new System.Collections.Generic.List<Transform>();
        void BuildRocks()
        {
            foreach (var q in Rocks) { PutB("ShelfRock", new Vector3(q.x, q.y, q.z), q.z * 7f, q.w, beachMat); if (q.y > 4f) PutB("ShelfRock", new Vector3(q.x, q.y - 4.5f, q.z), q.z * 7f + 60f, q.w * 1.12f, beachMat); solids.Add(new RealmLayout.Deck { kind = "disc", x = BP(q).x, z = BP(q).z, y = BeachRoute.O.y + q.y, y2 = BeachRoute.O.y + q.y, a = 4.1f * q.w, b = 4.1f * q.w, thick = q.y + 5f }); }
            SlingSpot On_(int i) => new SlingSpot { at = RockTop(i), r = 3.1f * Rocks[i].w }; Vector3 Past(int i, Vector3 to) { Vector3 d = to - RockTop(i); d.y = 0f; return RockTop(i) + d.normalized * (4.1f * Rocks[i].w + WaitOut) + Vector3.up * WaitUp; }
            var one = On_(0); var two = On_(1); var side = On_(2); var last = On_(3); void Landed(SlingSpot s) { beachDry = s.at; beachDryYaw = camYaw; save.beachClock = beachT; } bool Out_(float a, float b) => place == Place.Beach && BeachMe.z > a && BeachMe.z < b;
            slings.Add(new Sling { at = BP(new Vector3(-4.6f, 5.0f, 190.5f)), home = BP(BeachRoute.On(182f)), spots = new[] { one }, ready = () => beachLamp && Out_(173f, 197f), landed = s => { Landed(s); if (TellOnce(42)) Say("Flex", "Again!"); } });
            slings.Add(new Sling { at = Past(0, (RockTop(1) + RockTop(2)) * 0.5f), home = RockTop(0), spots = new[] { two, side }, ready = () => Out_(198f, 215f), landed = s => { Landed(s); if (TellOnce(43)) { Say("Flex", "There's a chest down there!"); Say("Nyx", "Nope. You sink. I've seen it."); } } });
            for (int i = 1; i <= 2; i++) { int k = i; slings.Add(new Sling { at = Past(k, RockTop(3)), home = RockTop(k), spots = new[] { last }, ready = () => Out_(219f, 243f) && (BeachMe.x < -4f) == (k == 1), crosses = CrossAt, hit = () => ScareCrosser(), landed = Landed }); }
            foreach (var s in slings) { var q = s; q.miss = () => { fx.Burst(new Vector3(walk.Position.x, BeachRoute.O.y + 0.1f, walk.Position.z), new Color(0.7f, 0.95f, 1f), 26, 4.5f, 0.4f, 0.7f); fx.Play("Whoosh", 0.8f); beachDry = q.home; if (BeachFall()) { Toast("Splash! Nyx fetches you back"); StartRescue(q.home); } }; }
            // Moths along the lines, and twelve on the rock at the side.
            void Along(Vector3 a, Vector3 b, int n) { a -= Vector3.up * 1.9f; float high = SlingArc(a, b); for (int i = 0; i < n; i++) bits.Add(new Glint { at = SlingPath(a, b, high, 0.18f + 0.66f * i / (n - 1f)) + Vector3.up * 0.9f }); } Along(slings[0].at, one.at, 6); Along(slings[1].at, two.at, 4); Along(slings[2].at, last.at, 5); Along(slings[3].at, last.at, 5); for (int i = 0; i < 12; i++) { float a = i * 0.5236f, d = i % 2 == 0 ? 2.6f : 1.5f; bits.Add(new Glint { at = side.at + new Vector3(Mathf.Cos(a) * d, 1.2f, Mathf.Sin(a) * d) }); }
            crossMid = SlingPath(slings[2].at - Vector3.up * 1.9f, last.at, SlingArc(slings[2].at, last.at), 0.52f) + Vector3.up * 0.8f; { Vector3 b = SlingPath(slings[3].at - Vector3.up * 1.9f, last.at, SlingArc(slings[3].at, last.at), 0.52f) + Vector3.up * 0.8f; crossMid = (crossMid + b) * 0.5f; } crosser = MakeGull(1.7f);
            // The chest: far down, seen through the water. (World 3 is the place for it.)
            var deep = new Material(still) { renderQueue = 2960 }; { var t = Raw("Palette", 32, TextureFormat.RGBA32, false, FilterMode.Point, TextureWrapMode.Clamp, false); var px = t.GetPixels(); for (int i = 0; i < px.Length; i++) px[i] = new Color(px[i].r * 0.20f + 0.03f, px[i].g * 0.42f + 0.22f, px[i].b * 0.45f + 0.30f, 1f); t.SetPixels(px); t.Apply(false); deep.SetTexture("_BaseMap", t); }
            sunkChest = PutB("SeaTreasure", new Vector3(-5.5f, -3.4f, 243f), 215f, 1.5f, deep); sunkGlow = fx.Glow(beachRoot.transform, Color.black, 5.5f); sunkSpark = fx.Glow(beachRoot.transform, Color.black, 1.4f);
            // Foam where the rocks stand in the sea.
            { const int N = 128; var t = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float dx = x - 63.5f, dy = y - 63.5f, d = Mathf.Sqrt(dx * dx + dy * dy) / 64f, a = Mathf.Atan2(dy, dx), e = 0.80f + 0.05f * Mathf.Sin(a * 7f) + 0.03f * Mathf.Sin(a * 13f + 1f); t.SetPixel(x, y, new Color(1f, 1f, 1f, d > e ? Mathf.Clamp01(1f - (d - e) * 9f) * (0.55f + 0.45f * Mathf.Sin(a * 19f + d * 30f)) : d > 0.6f ? 1f : 0f)); } t.Apply(); var m = new Material(Shader.Find("Sprites/Default")) { mainTexture = t, renderQueue = 2955 }; foreach (var q in Rocks) { var f = Quad("Foam", 1f, m); f.SetParent(beachRoot.transform, false); f.position = BP(new Vector3(q.x, 0.2f, q.z)); rockFoam.Add(f); } }
            // The far shore.
            for (int i = 0; i < 7; i++) PlantB("Shells", BeachRoute.On(262f + i * 2.4f, i % 2 == 0 ? 5f : -6f, -0.04f), i * 60f, 0.8f, 90f);
        }
        Vector3 CrossAt(float later) { if (crossGone > 0f) return Vector3.down * 999f; float a = (Time.time + later) * CrossSpeed; return crossMid + new Vector3(CrossWide * Mathf.Sin(a), 0.5f * Mathf.Sin(a * 2f), 0f); }
        void ScareCrosser() { if (crossGone > 0f) return; crossGone = CrossGone; crosser.from = crosser.at; crosser.t = 0f; fx.Play("Gull", 0.9f, 0.1f); fx.Burst(crosser.at, Color.white, 26, 4f, 0.32f, 0.9f); }
        void ResetRocks()
        {
            ResetCastle(); ClearSling(); crossGone = 0f; if (crosser == null) return; marks.RemoveAll(m => m == crossMark); marks.Add(crossMark = new Mark { r = 1.5f, inside = true, foe = true, view = crosser.root, live = () => crossGone <= 0f && place == Place.Beach && (crosser.at - Me).sqrMagnitude < 1600f, hit = (p, d) => { ScareCrosser(); Moths(3, crosser.at); CountWin(crosser.at); } });
        }
        void StepRocks(float dt, Vector3 l, bool foot)
        {
            float T = Time.time; if (l.z > 176f && l.z < 240f && beachLamp && foot && !Talking && TellOnce(44)) { Say("Nyx", "Jump! I'll catch you."); Say("Flex", "And if you don't?"); Say("Nyx", "Then you'll be wet."); tip = "Jump toward Nyx!"; tipT = 5f; }
            // The gull on the line, to and fro; shot, it leaves for a while.
            if (crossGone > 0f) { crossGone -= dt; crosser.t += dt; float k = Mathf.Clamp01(crosser.t / 1.6f); crosser.at = crosser.from + new Vector3(18f, 16f, 22f) * k * k; crosser.root.gameObject.SetActive(k < 1f); Flap(crosser, 38f * Mathf.Sin(T * 20f)); crosser.root.SetPositionAndRotation(crosser.at, Quaternion.LookRotation(new Vector3(18f, 16f, 22f)) * Quaternion.Euler(0f, 0f, 540f * crosser.t * (1f - k))); }
            else { crosser.at = CrossAt(0f); float a = T * CrossSpeed, c = Mathf.Cos(a); crosser.root.gameObject.SetActive(true); crosser.root.SetPositionAndRotation(crosser.at, Quaternion.Euler(0f, 90f * Mathf.Clamp(c * 5f, -1f, 1f), -16f * Mathf.Sin(a))); Flap(crosser, 28f * Mathf.Sin(T * 11f)); } if (crossMark != null) crossMark.pos = crosser.at;
            for (int i = 0; i < rockFoam.Count; i++) { var f = rockFoam[i]; float s = Rocks[i].w * (Rocks[i].y > 4f ? 1.12f : 1f) * (10.9f + 0.35f * Mathf.Sin(T * 1.2f + i)); f.localScale = new Vector3(s, 1f, s); f.position = BP(new Vector3(Rocks[i].x, 0.10f + 0.17f * Mathf.Sin(Time.timeSinceLevelLoad * SurfOften * 6.2832f + 0.6f), Rocks[i].z)); }
            float glint = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(T * 1.3f)), 12f); Vector3 chest = BP(new Vector3(-5.5f, -3.4f, 243f)), eye = cam.transform.position; sunkChest.position = chest + new Vector3(0.10f * Mathf.Sin(T * 1.9f), 0f, 0.08f * Mathf.Sin(T * 2.6f)); bool see = l.z > 212f && l.z < 262f; sunkChest.gameObject.SetActive(see); sunkGlow.enabled = sunkSpark.enabled = see; sunkGlow.transform.SetPositionAndRotation(chest + Vector3.up * 1f, cam.transform.rotation); LevelFx.SetGlow(sunkGlow, new Color(0.35f, 0.42f, 0.20f) * (0.55f + 0.3f * glint)); sunkSpark.transform.SetPositionAndRotation(chest + new Vector3(0.3f, 1.4f, -0.4f), cam.transform.rotation * Quaternion.Euler(0f, 0f, T * 40f)); sunkSpark.transform.localScale = Vector3.one * (0.6f + 2.2f * glint); LevelFx.SetGlow(sunkSpark, new Color(1f, 0.92f, 0.6f) * glint * 1.4f);
            // On a rock he looks towards her by himself, and after a splash he comes back to the middle of it.
            if (foot && slingS == 0 && slingNext != null && l.z > 197f && lookWait <= 0f && walk.OnGround && !Aiming) camYaw = Mathf.MoveTowardsAngle(camYaw, Bearing(walk.Position, slingNext.at), 75f * dt);
            if (foot && walk.OnGround) for (int i = 0; i < Rocks.Length; i++) { Vector3 r = RockTop(i); if (new Vector2(r.x - walk.Position.x, r.z - walk.Position.z).magnitude < 5.2f && Mathf.Abs(r.y - walk.Position.y) < 0.5f) beachDry = r; }
        }
    }
}
