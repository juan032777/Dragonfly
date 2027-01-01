using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>The scenes of level 5 (claude/level-5-plan.md): the warm bark, the branch that moves, the little empty bed, the moon goes out.</summary>
    public partial class RealmLevel
    {
        static readonly Vector3 BarkO = CeO + new Vector3(0f, 420f, 0f); static Vector3 BK(float x, float y, float z) => BarkO + new Vector3(x, y, z);
        Transform barkStage, bedGold; Transform[] goldVein; float[] goldSize; Material veinMat; Texture2D veinPic; Renderer goldSoft; const float BarkYaw = 323f; static readonly Vector3 BarkAway = new Vector3(0.6f, 0f, -0.8f);

        void CeFilm(float long_, System.Action<float, float> step, System.Action end, [System.Runtime.CompilerServices.CallerMemberName] string who = "") { EndJar(); Hush(); course = Course.None; barkOn = sideOn = false; Set(Mode.Walk); woodsBlack = 0f; callT = 0f; callFor = null; tipT = 0f; rider?.SetVisible(false); flexView.gameObject.SetActive(true); flexRig?.SetVisible(true); nyxView.gameObject.SetActive(true); foreach (var s in strokes) s.t.gameObject.SetActive(false); ceMoon.enabled = ceMoonSoft.enabled = false; glance = glanceLong = long_ + 1f; glanceWords = ""; glanceThen = null; film = new Film(who) { time = long_, step = step, end = () => { glance = 0f; film = null; woodsBlack = 0f; end(); } }; film.step(0f, 0f); }
        /// <summary>The night of a scene: k how light, dark the colour of the distance.</summary>
        void CeNight(float k, Color dark, float from = 40f, float to = 120f) { sky.gameObject.SetActive(false); cam.farClipPlane = 400f; RealmLight.Clock(330f); RealmLight.Mood(cam, 0f); RealmLight.Inside(cam, new Color(0.62f, 0.64f, 0.80f) * k, new Color(0.38f, 0.38f, 0.52f) * k, dark, from, to, 0.9f * k); Shader.SetGlobalColor("_RealmSun", new Color(0.25f, 0.27f, 0.34f) * k); still.SetFloat("_Glow", 1f); glowMat.SetFloat("_Glow", 1.1f); }
        static readonly Color NightBlue = new Color(0.125f, 0.175f, 0.345f);
        void MoonIn(Vector3 from, Vector3 way, float size) { ceMoon.enabled = ceMoonSoft.enabled = true; Vector3 at = from + way.normalized * 110f; foreach (var m in new[] { ceMoon, ceMoonSoft }) m.transform.SetPositionAndRotation(at, cam.transform.rotation); ceMoon.transform.localScale = Vector3.one * size; ceMoonSoft.transform.localScale = Vector3.one * size * 2.5f; }

        void MakeGold() { if (veinMat != null) return; veinPic = new Texture2D(1, 2, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "Gold" }; veinMat = Suit("CeibahPalette", 0.1f, 0f); veinMat.SetTexture("_BaseMap", veinPic); GoldBeat(0f); }
        /// <summary>The gold in her wood: k = how bright this moment of the heartbeat is.</summary>
        void GoldBeat(float k) { veinPic.SetPixel(0, 0, new Color(0.96f, 0.62f, 0.14f)); veinPic.SetPixel(0, 1, new Color(0.10f + 0.50f * k, 0.05f + 0.30f * k, 0.01f + 0.06f * k)); veinPic.Apply(false); }

        void BuildBark()
        {
            if (barkStage != null) return; barkStage = new GameObject("The warm bark").transform; barkStage.SetParent(ceRoot, false); Vector3 along = new Vector3(0.8f, 0f, 0.6f); float front = Mid("CeibahWall").z > 0f ? 0f : 180f; void W(string m, Vector3 at, float yaw, float s) => InCe(m, at, yaw, s, ceMat).SetParent(barkStage, true);
            for (int i = -1; i < 2; i++) for (int j = 0; j < 4; j++) W("CeibahWall", BarkO + along * (12.6f * i) + Vector3.up * (10f * j - 0.3f) - BarkAway * (0.05f * (i * i) * 30f), BarkYaw + front + 12f * i, 1f);
            var w = new Stone_(77); for (int i = 0; i < 30; i++) for (int j = 0; j < 20; j++) { float x = -20f + i * 1.6f, z = -28f + j * 1.9f; float E(float a, float b) => 0.06f * Mathf.Sin(a * 1.3f + b); int c = Mathf.Abs(x - 1.2f - 0.5f * Mathf.Sin(z * 0.4f)) < 2f ? cPath : cSoil; w.Quad(new Vector3(x, E(x, z), z), new Vector3(x, E(x, z + 1.9f), z + 1.9f), new Vector3(x + 1.6f, E(x + 1.6f, z + 1.9f), z + 1.9f), new Vector3(x + 1.6f, E(x + 1.6f, z), z), Vector3.up, () => c); } for (int i = 0; i < 26; i++) Blob(w, new Vector3(-9f + 18f * w.R(), 0f, -22f + 20f * w.R()), Vector3.one * (0.15f + 0.3f * w.R()), new[] { 16, 15, 17, 20 }); CePiece("Land at the bark", w, BarkO, barkStage); foreach (var p in new[] { new Vector3(-7f, 0f, -11f), new Vector3(-9f, 0f, -20f), new Vector3(-5f, 0f, -26f) }) InCe("AncientTree", BarkO + p, p.z * 40f, 1f, ceMat).SetParent(barkStage, true);
            MakeGold(); (float u, float h, float s, float turn)[] gs = { (0f, 1.25f, 0.62f, 0f), (0.7f, 2.9f, 0.9f, 25f), (-0.8f, 4.4f, 1.05f, -20f), (0.6f, 6.4f, 1.2f, 14f), (-1.4f, 8.4f, 1.3f, -30f), (1.8f, 10.2f, 1.4f, 30f), (0.2f, 12.6f, 1.5f, 0f) }; goldVein = new Transform[gs.Length]; goldSize = new float[gs.Length]; for (int i = 0; i < gs.Length; i++) { var (u, h, s, turn) = gs[i]; var g = InCe("CeibahGold", BarkO + along * u + Vector3.up * h + BarkAway * 0.12f, BarkYaw + front, 1f, veinMat); g.SetParent(barkStage, true); g.rotation = Quaternion.AngleAxis(turn, BarkAway) * g.rotation; g.name = "Gold vein"; goldVein[i] = g; goldSize[i] = s; } goldSoft = fx.Glow(barkStage, Color.black, 7f); InkNew(barkStage);
        }
        /// <summary>He leans on the tree. Warm gold runs up the wood in time with his own heart, and the wind stops.</summary>
        void FilmWarmBark()
        {
            BuildBark(); foreach (Transform t in ceRoot) if (t == barkStage) t.gameObject.SetActive(true); if (flexRig != null) climbPose = ClimbPose.On(flexRig); int say = 0, beat = 0; heartT = 99f; heartGlow = 0f; const float Hand = 5.2f, Long = 24.5f; fx.StopMusic(0.6f); Vector3 stand = BarkO + BarkAway * 1.02f, from = stand + BarkAway * 7f + new Vector3(0.6f, 0f, 0f);
            CeFilm(Long, (t, dt) =>
            {
                void Line(int n, float at, string who, string text) { if (dt > 0f && say == n && t > at) { say++; Say(who, text); } } bool Beat(int n, float at) { if (dt > 0f && beat == n && t >= at) { beat++; return true; } return false; } float wind = 1f - S(Hand, Hand + 0.9f, t), gold = S(Hand + 0.3f, Hand + 6f, t);
                CeNight(1f, NightBlue); Vector3 me = Vector3.Lerp(from, stand, Mathf.Clamp01((t - 0.3f) / 3.6f)); float hand = S(4.3f, 5.1f, t); FlexAt(me, BarkYaw, t < 3.9f ? "Walk" : "Idle", t < 3.9f ? 1.0f : 0.5f, 16f * wind * (t < 3.9f ? 1f : 0.3f)); climbPose?.Hand(hand); NyxAbove(BK(3.2f, 2.9f + 0.18f * Mathf.Sin(t * 1.9f), -3.6f) + new Vector3(Mathf.Sin(t * 13f), Mathf.Sin(t * 17f), 0f) * 0.12f * wind, 322f, "Hover", 10f * wind * Mathf.Sin(t * 7f), 1f + wind * 0.8f);
                if (dt > 0f && wind > 0.2f) for (int i = 0; i < 2; i++) fx.Mote(me + new Vector3(Random.Range(-4f, 4f), Random.Range(0.2f, 7f), 7f), new Vector3(Random.Range(-1f, 1f), Random.Range(-2f, 1f), -16f - 10f * Random.value), new Color(0.75f, 0.78f, 0.95f), 0.2f + 0.25f * Random.value, 1f); if (Beat(0, 0.1f)) fx.Play("Wind", 1f); if (Beat(1, 2.6f)) fx.Play("Wind", 0.9f);
                if (Beat(2, Hand + 0.4f)) { fx.PlayMusic("CeibahClimb", 0.3f); heartT = 0f; } if (t > Hand + 0.4f && dt > 0f) StepHeart(dt, 0.85f); float pulse = heartGlow * heartGlow; GoldBeat(pulse); for (int i = 0; i < goldVein.Length; i++) { float k = S(Hand + 0.3f + 1.5f * i, Hand + 4f + 1.6f * i, t); bool on = k > 0.01f; if (goldVein[i].gameObject.activeSelf != on) goldVein[i].gameObject.SetActive(on); if (on) goldVein[i].localScale = Vector3.one * goldSize[i] * k; } goldSoft.transform.SetPositionAndRotation(BK(0f, 1.6f + 1.5f * gold, 0f) + BarkAway * 0.5f, cam.transform.rotation); goldSoft.transform.localScale = Vector3.one * (5f + 6f * gold); LevelFx.SetGlow(goldSoft, new Color(1f, 0.66f, 0.22f) * (gold * (0.20f + 0.42f * pulse)));
                if (dt > 0f && gold > 0.1f && Mathf.Repeat(t, 0.14f) < dt) fx.Mote(BK(0f, 1f + 4f * Random.value * gold, 0f) + BarkAway * 0.4f + new Vector3(0.8f, 0f, 0.6f) * Random.Range(-1.5f, 1.5f), Vector3.up * 0.7f, Gold, 0.22f, 1.5f); Line(0, 11.6f, "Nyx", "It likes you."); Line(1, 14.6f, "Flex", "It's a tree."); if (Beat(3, 11.4f)) nyxRig?.Face("Happy", 4f);
                float a = S(3.4f, 7f, t), b = S(17.2f, 23.5f, t); Vector3 eye = Vector3.Lerp(Vector3.Lerp(BK(11.5f, 3.4f, -7.5f), BK(5.3f, 1.7f, -0.9f), a), BK(10.5f, 2.2f, -7.5f), b), look = Vector3.Lerp(Vector3.Lerp(BK(0f, 3.2f, -2.4f), BK(0.3f, 1.55f, -0.4f), a), BK(0f, 6.0f, -0.4f), b); Shot(eye, look, cam.aspect < 1f ? 46f : 34f);
            }, () => { climbPose?.Hand(0f); barkStage.gameObject.SetActive(false); NextPart(Ce.Fly); });
        }
    }
}
