using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// La Misteriosa in her nest, on foot (claude/level-5-plan.md, part F). Three rounds, a clamp each: dodge what she throws, grab one of her feathers with the Tractor Beam, throw it at the Heartglow beside her; the nest lights up, she is stunned,
    /// and the clamp can be shot. The machine, never her. EVERY time, speed and size of the fight is in OwlTable, right here at the top. The sky, the dive and the catch: RealmOwlSky.cs.
    /// </summary>
    public static class OwlTable
    {
        // One number for each round: 1, 2, 3. Difficulty.Of(easy, normal, hard).

        /// <summary>Seconds of rest between two attacks, and between the two (or three) attacks that come in a row.</summary>
        public static float Rest(int r) => new[] { 1.9f, 1.5f, 1.1f }[r] * Difficulty.Of(1.35f, 1f, 0.8f); public static float Between(int r) => new[] { 1.9f, 0.45f, 0.30f }[r] * Difficulty.Of(1.4f, 1f, 0.8f); public static int InARow(int r) => new[] { 1, 2, 3 }[r];
        /// <summary>Feather storm: how many, seconds the red rings show before they land, how near they hit, seconds they stay in the floor.</summary>
        public static int Feathers(int r) => new[] { 5, 7, 9 }[r]; public static float FeatherWarn(int r) => new[] { 1.15f, 0.98f, 0.84f }[r] * Difficulty.Of(1.25f, 1f, 0.88f); public const float FeatherHits = 1.35f; public static float FeatherStays(int r) => new[] { 9f, 7.5f, 6.5f }[r] * Difficulty.Of(1.3f, 1f, 0.85f);
        /// <summary>Gust: seconds of warning, how long it blows, metres a second it pushes, seconds in the open until it hurts.</summary>
        public static float GustWarn(int r) => new[] { 1.5f, 1.25f, 1.05f }[r] * Difficulty.Of(1.25f, 1f, 0.9f); public static float GustBlows(int r) => new[] { 1.6f, 1.8f, 2.1f }[r]; public const float GustPush = 8.5f; public static float GustHurts => Difficulty.Of(1.1f, 0.65f, 0.45f);
        /// <summary>Stomp: seconds the shadow follows him, seconds it stands still before she lands, how wide she lands. How many stomps one after the other.</summary>
        public static float StompFollows(int r) => new[] { 1.5f, 1.25f, 1.05f }[r]; public static float StompStill(int r) => new[] { 0.80f, 0.68f, 0.58f }[r] * Difficulty.Of(1.2f, 1f, 0.9f); public static float StompWide(int r) => new[] { 4.2f, 4.5f, 4.8f }[r]; public static int Stomps(int r) => new[] { 1, 1, 2 }[r];
        /// <summary>The dark (rounds 2 and 3): how many false pairs of eyes, seconds they stare (the real ones blink twice), seconds of warning before she strikes, how wide.</summary>
        public static int FakeEyes(int r) => new[] { 0, 3, 4 }[r]; public static float EyesStare(int r) => new[] { 0f, 3.0f, 2.5f }[r] * Difficulty.Of(1.25f, 1f, 0.9f); public static float StrikeWarn(int r) => new[] { 0f, 0.95f, 0.78f }[r] * Difficulty.Of(1.2f, 1f, 0.9f); public const float StrikeWide = 2.7f;
        /// <summary>Hits with a feather until she is stunned, seconds she stays stunned, hits until a clamp breaks.</summary>
        public static int Throws(int r) => new[] { 1, 2, 2 }[r]; public static float Stunned(int r) => new[] { 7.5f, 6.5f, 5.5f }[r] * Difficulty.Of(1.3f, 1f, 0.9f); public static float ClampHits => Difficulty.Of(6f, 9f, 12f);
        /// <summary>The attacks of each round in their order, over and over: F feathers, G gust, S stomp, D the dark.</summary>
        public static readonly string[] Order = { "FGFS", "FSDFGS", "FGSDFSFG" };
    }

    public partial class RealmLevel
    {
        static readonly Vector3 NestO = CeO + new Vector3(3000f, 1000f, 0f); const float NestRoom = 12.0f, NestNear = 4.6f, RootAt = 9.0f; static Vector3 NP(float angle, float r, float y = 0f) { float q = angle * Mathf.Deg2Rad; return NestO + new Vector3(Mathf.Sin(q) * r, y, Mathf.Cos(q) * r); }
        enum Owl { Rest, Feathers, Gust, StompUp, StompDown, StompBack, Dark, Strike, Stunned, Broken } Owl owlS; float owlT_, owlYaw, clampHp, misT, nestDark, nestGreen, nestYaw; int owlR, owlStep, owlRow, owlHit, owlStomps, realEyes, owlTold; bool nestOn, nestAuto, owlStruck, nestBuilt; Vector3 owlP, owlFrom, owlTo, stompAt, strikeWay;
        Transform nestRoot, misView, heartView; CharacterRig misRig, heartRig; Material misMat, petalMat; Texture2D owlTex; Color[] owlWrong, owlFree; Renderer heartHalo, stompMark, laneMark, owlShade; Mark heartMark, clampMark; readonly Transform[] clampBone = new Transform[3]; readonly Vector3[] clampFull = new Vector3[3]; float owlSize = 1f;
        class Feather_ { public Vector3 from, to; public float t, soon; public Transform view; public Renderer mark; public bool down; public Loose loose; } readonly List<Feather_> feathers = new List<Feather_>(); class Eyes_ { public Transform view; public CharacterRig rig; public float angle, high; public int clip; public Mark mark; public bool real; } readonly List<Eyes_> eyes_ = new List<Eyes_>(); int Clamps => owlR; float bossT;

        /// <summary>0 = the poisoned red, 1 = free and gold.</summary>
        void OwlTo(float k) { var c = new Color[owlWrong.Length]; for (int i = 0; i < c.Length; i++) { c[i] = Color.Lerp(owlWrong[i], owlFree[i], k); if (i >= c.Length / 2) c[i] *= 0.6f; } owlTex.SetPixels(c); owlTex.Apply(false); }
        static Texture2D ringPic; static void RingPicture(Renderer r) { if (ringPic == null) { const int N = 128; ringPic = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { float d = new Vector2(i - 63.5f, j - 63.5f).magnitude / 63f; float a = d > 1f ? 0f : d > 0.86f ? 1f : 0.34f; ringPic.SetPixel(i, j, new Color(1f, 1f, 1f, a * Mathf.Clamp01((1f - d) * 30f))); } ringPic.Apply(); } r.sharedMaterial.mainTexture = ringPic; if (r.sharedMaterial.HasProperty("_BaseMap")) r.sharedMaterial.SetTexture("_BaseMap", ringPic); }
        Renderer FloorMark(Color c, float size) { var r = fx.Glow(nestRoot, c, size); RingPicture(r); r.transform.rotation = Quaternion.Euler(90f, 0f, 0f); r.enabled = false; return r; }

        void BuildNest()
        {
            if (nestBuilt) { nestRoot.gameObject.SetActive(true); return; } nestBuilt = true; nestRoot = new GameObject("The nest").transform; nestRoot.SetParent(ceRoot, false); Transform N(string m, Vector3 at, float yaw, float s, Material k) { var t = InCe(m, at, yaw, s, k); t.SetParent(nestRoot, true); return t; }
            N("NestFloor", NestO, 0f, 1f, ceMat); N("NestRim", NestO, 0f, 1f, ceMat); for (int i = 0; i < 4; i++) { float a = 45f + 90f * i; Vector3 p = NP(a, RootAt); N("NestRoot", p, a, 1f, ceMat); solids.Add(new RealmLayout.Deck { kind = "box", x = p.x, z = p.z, y = p.y + 2.9f, y2 = p.y + 2.9f, a = 3.3f, b = 0.55f, yaw = a, thick = 3.4f }); }
            solids.Add(new RealmLayout.Deck { kind = "disc", x = NestO.x, z = NestO.z, y = NestO.y, y2 = NestO.y, a = 17f, b = 17f, thick = 3f }); for (int i = 0; i < 22; i++) { float a = i * 16.4f; N(i % 2 == 0 ? "CeibahCrown" : "CeibahCrownB", NP(a, 31f + 4f * (i % 3), -4f + 2.4f * (i % 4)), a * 3f, 2.2f, ceMat); }
            misMat = Suit("OwlPalette", 0.06f, 0.05f); var wrong = (Texture2D)misMat.GetTexture("_BaseMap"); owlWrong = wrong.GetPixels(); owlFree = Raw("OwlPaletteFree", 64, 2, TextureFormat.RGBA32).GetPixels(); owlTex = new Texture2D(wrong.width, wrong.height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; misMat.SetTexture("_BaseMap", owlTex); OwlTo(0f);
            misView = new GameObject("La Misteriosa").transform; misView.SetParent(ceRoot, false); misRig = WoodBody(misView, 26, misMat); heartView = new GameObject("The Heartglow in the machine").transform; heartView.SetParent(ceRoot, false); heartRig = WoodBody(heartView, 27, HeartMat()); heartHalo = fx.Glow(nestRoot, Color.black, 9f); stompMark = FloorMark(Color.black, 1f); laneMark = fx.Glow(nestRoot, Color.black, 1f); laneMark.enabled = false; laneMark.transform.rotation = Quaternion.Euler(90f, 0f, 0f); owlShade = FloorMark(Color.black, 1f); for (int i = 0; i < 3; i++) { clampBone[i] = heartRig?.Bone("clamp" + (i + 1)); if (clampBone[i] != null) clampFull[i] = clampBone[i].localScale; }
            for (int i = 0; i < 6; i++) { var e = new Eyes_ { view = new GameObject("Eyes").transform }; e.view.SetParent(nestRoot, false); e.rig = WoodBody(e.view, 28, EyeMat()); e.view.gameObject.SetActive(false); eyes_.Add(e); } InkNew(nestRoot); InkNew(misView); InkNew(heartView);
        }
        /// <summary>The Heartglow's own colours with half the shine, so that its green stays green.</summary>
        Material HeartMat() { var m = Suit("OwlPalette", 0.12f, 0.10f); var from = (Texture2D)m.GetTexture("_BaseMap"); var c = from.GetPixels(); for (int i = c.Length / 2; i < c.Length; i++) c[i] *= 0.35f; var t = new Texture2D(from.width, from.height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; t.SetPixels(c); t.Apply(false); m.SetTexture("_BaseMap", t); return m; }
        Material featherMat; Material FeatherMat => featherMat != null ? featherMat : featherMat = Suit("CeibahPalette", 0.08f, 0.05f);
        Material eyeMat; Material EyeMat() { if (eyeMat != null) return eyeMat; eyeMat = Suit("CeibahPalette", 1f, 0f); return eyeMat; }
        /// <summary>How many clamps still hold: the broken ones have size 0.</summary>
        void ShowClamps(int broken) { for (int i = 0; i < 3; i++) if (clampBone[i] != null) clampBone[i].localScale = i < broken ? Vector3.one * 0.0001f : clampFull[i]; }

        // ---------------------------------------------------------------- the fight

        void StartNest(int round)
        {
            BuildNest(); ShowLedgesOff(); nestOn = true; owlR = round; owlStep = owlRow = owlHit = 0; clampHp = OwlTable.ClampHits; misT = 0f; nestDark = nestGreen = 0f; woodsBlack = 0f; OwlTo(0f); owlP = NestO; owlYaw = 180f; misView.gameObject.SetActive(true); heartView.gameObject.SetActive(true); ShowClamps(round); HideEyes(); nestYaw = 0f; if (round == 0) bossT = 0f; Go_(Owl.Rest); owlT_ = -1.2f; StandAt(NP(180f, 9.5f), 0f); walk.Position = NP(180f, 9.5f); SyncFlex(); checkpoint = walk.Position; point = new Point_ { at = walk.Position }; safeT = 2.2f; heartMark = new Mark { r = 1.9f, inside = true, heavy = true, live = () => nestOn && owlS != Owl.Stunned && owlS != Owl.Broken && nestDark < 0.5f, hit = (p, d) => FeatherHit() }; clampMark = new Mark { r = 1.7f, inside = true, foe = true, live = () => nestOn && owlS == Owl.Stunned, hit = (p, d) => ClampShot(Mathf.Min(1f, p)) }; marks.Add(heartMark); marks.Add(clampMark); fx.PlayMusic("Misteriosa", 0.6f); Big("La Misteriosa"); camPos = NestEye(); NestCamera(0f, true); NestLight();
        }
        void ShowLedgesOff() { ceSide.gameObject.SetActive(false); if (trunkRoot != null) trunkRoot.gameObject.SetActive(false); }
        void EndNest() { if (!nestBuilt) return; nestOn = false; foreach (var m in new[] { heartMark, clampMark }) if (m != null) marks.Remove(m); ClearFeathers(); HideEyes(); stompMark.enabled = laneMark.enabled = owlShade.enabled = false; DropLoad(); nestRoot.gameObject.SetActive(false); misView.gameObject.SetActive(false); heartView.gameObject.SetActive(false); ceSide.gameObject.SetActive(true); if (trunkRoot != null) trunkRoot.gameObject.SetActive(true); }
        void ClearFeathers() { foreach (var f in feathers) { if (f.view != null) Destroy(f.view.gameObject); if (f.mark != null) Destroy(f.mark.gameObject); if (f.loose != null && looses.Contains(f.loose)) { Destroy(f.loose.view.gameObject); looses.Remove(f.loose); } } feathers.Clear(); }
        void Go_(Owl s) { owlS = s; owlT_ = 0f; owlStruck = false; } Vector3 HeartAt => owlHeld ? misView.position + misView.rotation * new Vector3(0f, 0.6f, 2.2f) : heartAt; Vector3 heartAt; bool owlHeld;
        float OwlBearing => Mathf.Atan2(Me.x - owlP.x, Me.z - owlP.z) * Mathf.Rad2Deg; float MyAngle => Mathf.Atan2(Me.x - NestO.x, Me.z - NestO.z) * Mathf.Rad2Deg;
        /// <summary>Behind a root: it stands between him and her.</summary>
        bool BehindRoot { get { float r = new Vector2(Me.x - NestO.x, Me.z - NestO.z).magnitude; if (r < RootAt + 0.3f || Me.y > NestO.y + 2f) return false; for (int i = 0; i < 4; i++) if (Mathf.Abs(Mathf.DeltaAngle(MyAngle, 45f + 90f * i)) < 19f) return true; return false; } }

        void StepNest(float dt)
        {
            if (!nestOn || film != null || inBlack != null) return; ceT += dt; ceClock += dt; misT += dt; bossT += dt; owlT_ += dt; int r = Mathf.Min(owlR, 2); if (nestAuto) NestPilot(dt); StepHeart(dt, 0.35f); if (owlS != Owl.Rest) heartScare = Mathf.Max(heartScare, 0.3f);
            // Her body keeps him out, the rim keeps him in.
            Vector3 p = walk.Position, o = new Vector3(p.x - NestO.x, 0f, p.z - NestO.z); float far = o.magnitude; if (far > NestRoom) { p.x = NestO.x + o.x / far * NestRoom; p.z = NestO.z + o.z / far * NestRoom; walk.Position = p; } Vector3 b = new Vector3(p.x - owlP.x, 0f, p.z - owlP.z); if (owlP.y < NestO.y + 3f && b.magnitude < NestNear) { if (b.sqrMagnitude < 0.01f) b = Vector3.back; walk.Position = new Vector3(owlP.x, p.y, owlP.z) + b.normalized * NestNear; }
            switch (owlS)
            {
                case Owl.Rest: misRig?.Play("Idle", 0.25f, 1f + 0.25f * r); MisFace(dt, 140f); if (owlT_ > (owlRow > 0 ? OwlTable.Between(r) : OwlTable.Rest(r))) Next(r); break;
                case Owl.Feathers: MisFace(dt, 60f); if (!owlStruck && owlT_ > 0.6f) { owlStruck = true; Storm_(r); } if (owlT_ > 1.5f) Done(r); break;
                case Owl.Gust: StepNestGust(r, dt); break;
                case Owl.StompUp: case Owl.StompDown: case Owl.StompBack: StepStomp(r, dt); break;
                case Owl.Dark: case Owl.Strike: StepDark(r, dt); break;
                case Owl.Stunned: misRig?.Play("Stunned", 0.2f); nestGreen = Mathf.MoveTowards(nestGreen, 1f, dt * 4f); if (owlT_ > OwlTable.Stunned(r)) { owlHit = 0; fx.Play("Screech", 0.9f); misRig?.Restart("Screech", 0.1f); Toast("She's awake! Another feather!"); Go_(Owl.Rest); owlRow = 0; owlT_ = -0.8f; } break;
                case Owl.Broken: misRig?.Play(owlT_ < 1.7f ? "Screech" : "Idle", 0.15f); if (owlT_ > 2.6f) { if (owlR >= 3) { ToTheSky(); return; } owlStep = owlRow = owlHit = 0; clampHp = OwlTable.ClampHits; Big(owlR == 1 ? "Two more" : "The last one"); Go_(Owl.Rest); owlT_ = -0.6f; } break;
            }
            if (owlS != Owl.Stunned) nestGreen = Mathf.MoveTowards(nestGreen, 0f, dt * 1.5f); StepFeathers(r, dt); if (!nestOn || inBlack != null) return; DrawNest(dt);
        }
        void MisFace(float dt, float speed) => owlYaw = Mathf.MoveTowardsAngle(owlYaw, OwlBearing, speed * dt);
        void Done(int r) { owlRow++; if (owlRow >= OwlTable.InARow(r)) owlRow = 0; Go_(Owl.Rest); }
        void Next(int r)
        {
            string plan = OwlTable.Order[r]; char c = plan[owlStep % plan.Length]; owlStep++;
            switch (c)
            {
                case 'F': Go_(Owl.Feathers); misRig?.Restart("Shoot", 0.1f); fx.Play("Flap", 1f, 0.05f); if (TellOnce(8)) { tip = "Out of the rings! Then grab a feather and throw it at the Heartglow"; tipT = 7f; } break;
                case 'G': Go_(Owl.Gust); fx.Play("BirdCry", 0.5f, 0.05f); if (TellOnce(9)) { tip = "Wind! Get behind a root!"; tipT = 4f; } break;
                case 'S': owlStomps = OwlTable.Stomps(r); StartStomp(); if (TellOnce(10)) { tip = "Watch the shadow. Get out of the ring!"; tipT = 4f; } break;
                case 'D': StartDark(r); if (TellOnce(11)) { tip = "Only the real eyes blink"; tipT = 5f; } else if (r == 2 && TellOnce(12)) { } if (r == 2 && owlTold == 0) { owlTold = 1; Say("???", "She isn't angry. She's afraid."); } break;
            }
        }

        // ---------------------------------------------------------------- feathers

        void Storm_(int r)
        {
            int n = OwlTable.Feathers(r); float soon = OwlTable.FeatherWarn(r); fx.Play("Whoosh", 1f, 0.05f); Vector3 go = new Vector3(walk.Velocity.x, 0f, walk.Velocity.y) * 0.55f; for (int i = 0; i < n; i++) { Vector3 to = i == 0 ? Me : i == 1 ? Me + go : NP(MyAngle + Random.Range(-75f, 75f), Random.Range(5.8f, 11f)); to.y = NestO.y; Vector3 o = to - NestO; if (new Vector2(o.x, o.z).magnitude > NestRoom) to = NestO + Vector3.ClampMagnitude(new Vector3(o.x, 0f, o.z), NestRoom - 0.3f); Vector3 from = misView.position + misView.rotation * new Vector3((i % 2 == 0 ? 1f : -1f) * (4f + i % 3 * 2f), 7f, 2f); feathers.Add(new Feather_ { from = from, to = to, soon = soon + 0.07f * i, view = NewFeather(from), mark = FloorMark(Color.red, 2f * OwlTable.FeatherHits) }); }
        }
        Transform NewFeather(Vector3 at) { var v = InCe("OwlFeather", at, 0f, 1.35f, FeatherMat); v.SetParent(nestRoot, true); InkNew(v); return v; }
        void StepFeathers(int r, float dt)
        {
            for (int i = feathers.Count - 1; i >= 0; i--)
            {
                var f = feathers[i]; f.t += dt; if (!f.down)
                {
                    float u = f.t / f.soon, fly = Mathf.Clamp01((f.t - f.soon + 0.42f) / 0.42f); f.mark.enabled = true; f.mark.transform.position = f.to + Vector3.up * (0.22f + 0.004f * i); f.mark.transform.localScale = Vector3.one * (2f * OwlTable.FeatherHits * (0.55f + 0.45f * Mathf.Clamp01(u * 2f))); LevelFx.SetGlow(f.mark, new Color(1f, 0.16f, 0.14f) * (0.55f + 0.35f * Mathf.Sin(f.t * 22f) * u)); Vector3 high = f.from + Vector3.up * (4f * Mathf.Min(1f, f.t * 2f)); Vector3 p = Vector3.Lerp(high, f.to, fly * fly); f.view.SetPositionAndRotation(p, Quaternion.FromToRotation(Vector3.down, (f.to - high).normalized)); if (u < 1f) continue;
                    f.down = true; f.t = 0f; Destroy(f.mark.gameObject); f.mark = null; fx.Play("Snap", 0.6f, 0.15f); fx.Burst(f.to + Vector3.up * 0.2f, new Color(0.7f, 0.6f, 0.5f), 12, 4f, 0.25f, 0.5f); shake = Mathf.Max(shake, 0.15f); var l = AddLoose("OwlFeather", f.to, 0.8f, 1.35f, true, true); foreach (var q in l.view.GetComponentsInChildren<Renderer>()) q.sharedMaterial = FeatherMat; InkNew(l.view); l.view.rotation = f.view.rotation; Destroy(f.view.gameObject); f.view = null; f.loose = l; Vector3 d = Me - f.to; d.y = 0f; if (d.magnitude < OwlTable.FeatherHits && Me.y < f.to.y + 2f) { NestHurt("A feather! Watch the red rings"); if (inBlack != null || !nestOn) return; } continue;
                }
                bool alive = looses.Contains(f.loose); if (alive && !f.loose.held && !f.loose.flying && f.t > OwlTable.FeatherStays(r)) { fx.Burst(f.loose.pos + Vector3.up, new Color(0.7f, 0.6f, 0.5f), 14, 2f, 0.25f, 0.6f); Destroy(f.loose.view.gameObject); looses.Remove(f.loose); alive = false; } if (alive && f.loose.held) f.t = 0f; if (!alive) feathers.RemoveAt(i);
            }
        }
        /// <summary>One of her own feathers hits the machine round the Heartglow.</summary>
        void FeatherHit()
        {
            if (owlS == Owl.StompUp || owlS == Owl.Dark || owlS == Owl.Strike) return; int r = Mathf.Min(owlR, 2); owlHit++; fx.Play("Chime", 1f); fx.Play("Boom", 0.6f); shake = 0.6f; fx.Burst(heartView.position, new Color(0.4f, 1f, 0.6f), 50, 8f, 0.5f, 1f); nestGreen = 1f; if (owlHit < OwlTable.Throws(r)) { Toast("Once more!"); misRig?.Restart("Screech", 0.08f); return; }
            Go_(Owl.Stunned); owlRow = 0; stompMark.enabled = false; fx.Play("BirdCry", 0.9f); Toast("She's dazzled! Shoot the clamp!"); foreach (var f in feathers) if (!f.down) f.t = -99f; for (int i = feathers.Count - 1; i >= 0; i--) if (!feathers[i].down) { Destroy(feathers[i].view.gameObject); Destroy(feathers[i].mark.gameObject); feathers.RemoveAt(i); }
        }
        void ClampShot(float p)
        {
            if (owlS != Owl.Stunned) return; clampHp -= p; fx.Play("Ting", 0.7f, 0.1f, 0.05f); fx.Burst(heartView.position, new Color(1f, 0.5f, 0.35f), 8, 5f, 0.25f, 0.4f); if (clampHp > 0f) return; var piece = InCe("ClampPiece", heartView.position, 0f, 1.2f, FeatherMat); piece.SetParent(nestRoot, true); flyPiece = piece; flyT = 0f; owlR++; ShowClamps(owlR); fx.Play("Shatter", 1f); fx.Play("Star", 1f); shake = 1f; fx.Burst(heartView.position, Gold, 60, 9f, 0.5f, 1f); fx.Burst(heartView.position, new Color(0.4f, 1f, 0.6f), 40, 6f, 0.5f, 1f); Go_(Owl.Broken); misRig?.Restart("Screech", 0.05f); fx.Play("BirdCry", 1f); DropLoad();
        }
        Transform flyPiece; float flyT;
        void NestHurt(string words) { if (safeT > 0f) return; if (nestAuto) Debug.Log($"[Tour] nest hit round {owlR + 1} {owlS}: {words}"); if (noHurt) { ceLost++; safeT = 1.6f; return; } ceLost++; heartScare = 4f; shake = 0.8f; if (Difficulty.Level == 0) SideNip(); else Hurt(words); }

        // ---------------------------------------------------------------- the gust

        void StepNestGust(int r, float dt)
        {
            float warn = OwlTable.GustWarn(r), blow = OwlTable.GustBlows(r); misRig?.Play("Gust", 0.2f, owlT_ < warn ? 0.45f : 1.25f); if (owlT_ < warn) { MisFace(dt, 50f); if (Random.value < 0.5f) fx.Mote(misView.position + misView.rotation * new Vector3(Random.Range(-9f, 9f), Random.Range(1f, 8f), 6f), misView.rotation * new Vector3(0f, 0f, -7f), new Color(0.8f, 0.85f, 1f), 0.35f, 0.7f); return; }
            if (!owlStruck) { owlStruck = true; fx.Play("Wind", 1f); fx.Play("Whoosh", 1f); owlOpen = 0f; } shake = Mathf.Max(shake, 0.25f); for (int i = 0; i < 4; i++) { float a = Random.value * 360f; fx.Mote(NP(a, 4f, Random.Range(0.3f, 4f)), new Vector3(Mathf.Sin(a * Mathf.Deg2Rad), 0f, Mathf.Cos(a * Mathf.Deg2Rad)) * 24f, new Color(0.85f, 0.88f, 1f), 0.4f, 0.5f); }
            if (!BehindRoot) { owlOpen += dt; Vector3 o = Me - NestO; o.y = 0f; walk.Position += o.normalized * OwlTable.GustPush * dt; if (owlOpen > OwlTable.GustHurts) { NestHurt("The wind! Hide behind a root"); if (inBlack != null || !nestOn) return; } } if (owlT_ > warn + blow) Done(r);
        }
        float owlOpen;

        // ---------------------------------------------------------------- the stomp

        void StartStomp() { Go_(Owl.StompUp); owlFrom = owlP; stompAt = Me; fx.Play("Flap", 1f); fx.Play("Whoosh", 0.7f); }
        void StepStomp(int r, float dt)
        {
            float follow = OwlTable.StompFollows(r), still = OwlTable.StompStill(r), wide = OwlTable.StompWide(r);
            if (owlS == Owl.StompUp)
            {
                float u = Mathf.Clamp01(owlT_ / 0.7f); misRig?.Play("Fly", 0.15f, 1.3f); if (owlT_ < follow) stompAt = Vector3.MoveTowards(stompAt, new Vector3(Me.x, NestO.y, Me.z), 12f * dt); owlP = Vector3.Lerp(owlFrom, stompAt, Mathf.Clamp01((owlT_ - 0.4f) / 0.8f)); owlP.y = NestO.y + 17f * Mathf.SmoothStep(0f, 1f, u); Ring_(stompAt, wide, owlT_ / (follow + still)); if (owlT_ > follow + still - 0.30f) { Go_(Owl.StompDown); misRig?.Pose("Stomp", 0.55f); owlFrom = owlP; } return;
            }
            if (owlS == Owl.StompDown)
            {
                float u = Mathf.Clamp01(owlT_ / 0.30f); if (!owlStruck) Ring_(stompAt, wide, 1f); misRig?.Pose("Stomp", 0.55f + 0.28f * u + Mathf.Min(0.6f, Mathf.Max(0f, owlT_ - 0.3f))); owlP = Vector3.Lerp(new Vector3(stompAt.x, owlFrom.y, stompAt.z), stompAt, u * u); if (!owlStruck && u >= 1f) { owlStruck = true; stompMark.enabled = false; fx.Play("Boom", 1f); shake = 1.2f; fx.Burst(stompAt + Vector3.up * 0.3f, new Color(0.7f, 0.62f, 0.55f), 70, 10f, 0.6f, 0.9f); Vector3 d = Me - stompAt; d.y = 0f; if (d.magnitude < wide && Me.y < NestO.y + 2.2f) { NestHurt("Her shadow shows where she lands"); if (inBlack != null || !nestOn) return; } } if (owlT_ > 1.0f) { owlStomps--; if (owlStomps > 0) StartStomp(); else { Go_(Owl.StompBack); owlFrom = owlP; fx.Play("Flap", 0.9f); } } return;
            }
            float k = Mathf.Clamp01(owlT_ / 0.9f); misRig?.Play("Fly", 0.15f, 1.4f); MisFace(dt, 160f); owlP = Vector3.Lerp(owlFrom, NestO, Mathf.SmoothStep(0f, 1f, k)) + Vector3.up * 5f * Mathf.Sin(k * Mathf.PI); if (k >= 1f) { owlP = NestO; Done(r); }
        }
        void Ring_(Vector3 at, float wide, float u) { stompMark.enabled = true; stompMark.transform.position = at + Vector3.up * 0.24f; stompMark.transform.localScale = Vector3.one * 2f * wide; LevelFx.SetGlow(stompMark, new Color(1f, 0.15f, 0.12f) * (0.35f + 0.5f * u + (u > 0.7f ? 0.25f * Mathf.Sin(misT * 40f) : 0f))); }

        // ---------------------------------------------------------------- the dark

        void HideEyes() { foreach (var e in eyes_) { e.view.gameObject.SetActive(false); if (e.mark != null) marks.Remove(e.mark); e.mark = null; } laneMark.enabled = false; }
        void StartDark(int r)
        {
            Go_(Owl.Dark); DropLoad(); fx.Play("Hum", 0.5f); fx.Play("Wind", 0.6f); int n = OwlTable.FakeEyes(r) + 1; realEyes = Random.Range(0, n); float wide_ = cam.aspect < 1f ? 33f : 56f, first = MyAngle + 180f - wide_; for (int i = 0; i < n; i++) { var e = eyes_[i]; e.real = i == realEyes; e.angle = first + 2f * wide_ * (n == 1 ? 0.5f : i / (n - 1f)) + Random.Range(-3f, 3f); e.high = 2.4f + 2.6f * ((i * 2 + owlStep) % 3) + Random.value; e.clip = 0; }
        }
        void StepDark(int r, float dt)
        {
            float stare = OwlTable.EyesStare(r), warn = OwlTable.StrikeWarn(r); int n = OwlTable.FakeEyes(r) + 1; if (owlS == Owl.Dark)
            {
                nestDark = Mathf.MoveTowards(nestDark, 1f, dt * 2.6f); misRig?.Play("Cloak", 0.2f); if (owlT_ < 0.9f) return; for (int i = 0; i < n; i++)
                {
                    var e = eyes_[i]; if (e.clip == 0) { e.clip = 1; e.view.gameObject.SetActive(true); e.rig?.Restart("Open", 0f); fx.Play("Pop", 0.3f, 0.3f); if (e.real) { var k = e; e.mark = new Mark { r = 1.7f, inside = true, foe = true, live = () => nestOn && owlS == Owl.Dark && k.view.gameObject.activeSelf, hit = (p, d) => FoundHer() }; marks.Add(e.mark); eyesHp = 4f; } }
                    Vector3 at = NP(e.angle, 11.5f, e.high + 0.25f * Mathf.Sin(misT * 1.3f + i)); Vector3 see = Me + Vector3.up - at; e.view.SetPositionAndRotation(at, Quaternion.LookRotation(see)); e.view.localScale = Vector3.one * 1.45f; if (e.mark != null) e.mark.pos = at; float q = owlT_ - 0.9f; if (e.clip == 1 && q > 0.85f) { e.clip = 2; if (e.real) e.rig?.Restart("Blink", 0.05f); else e.rig?.Play("Stare", 0.1f); } if (e.clip == 2 && e.real && q > 0.85f + (stare - 0.85f) * 0.55f) { e.clip = 3; e.rig?.Restart("Blink", 0.05f); }
                }
                if (owlT_ > 0.9f + stare) { Go_(Owl.Strike); var e = eyes_[realEyes]; Vector3 from = NP(e.angle, 12f); strikeWay = Me - from; strikeWay.y = 0f; strikeWay.Normalize(); owlFrom = from; e.rig?.Restart("Strike", 0.05f); fx.Play("BirdCry", 0.9f); for (int i = 0; i < n; i++) if (i != realEyes) eyes_[i].rig?.Restart("Shut", 0.05f); } return;
            }
            // The strike: a red lane from the real eyes through where he stands, then she comes along it.
            float u = owlT_ / warn; var eye = eyes_[realEyes]; if (owlT_ < warn) { laneMark.enabled = true; laneMark.transform.position = owlFrom + strikeWay * 12f + Vector3.up * 0.25f; laneMark.transform.rotation = Quaternion.LookRotation(Vector3.down, strikeWay); laneMark.transform.localScale = new Vector3(OwlTable.StrikeWide * 2.6f, 27f, 1f); LevelFx.SetGlow(laneMark, new Color(1f, 0.14f, 0.12f) * (0.45f + 0.5f * u)); if (owlT_ > 0.25f) for (int i = 0; i < n; i++) if (i != realEyes) eyes_[i].view.gameObject.SetActive(false); return; }
            if (!owlStruck) { owlStruck = true; fx.Play("Whoosh", 1f); shake = 0.8f; HideEyes(); Vector3 d = Me - owlFrom; d.y = 0f; float off = (d - strikeWay * Vector3.Dot(d, strikeWay)).magnitude; if (off < OwlTable.StrikeWide && Me.y < NestO.y + 4f) { NestHurt("Out of the red lane!"); if (inBlack != null || !nestOn) return; } } float go = Mathf.Clamp01((owlT_ - warn) / 0.55f); owlP = owlFrom + strikeWay * 30f * go + Vector3.up * (1.2f + 6f * go * go); owlYaw = Mathf.Atan2(strikeWay.x, strikeWay.z) * Mathf.Rad2Deg; misRig?.Play("Glide", 0f); nestDark = Mathf.MoveTowards(nestDark, 0.55f, dt * 1.2f); if (go >= 1f) { laneMark.enabled = false; Go_(Owl.StompBack); owlFrom = owlP; }
        }
        float eyesHp; void FoundHer() { eyesHp -= 1f; fx.Burst(eyes_[realEyes].view.position, Gold, 10, 5f, 0.3f, 0.4f); if (eyesHp > 0f || owlS != Owl.Dark) return; fx.Play("Star", 0.8f); fx.Play("BirdCry", 0.7f); Toast("You found her!"); HideEyes(); owlP = NestO; Done(Mathf.Min(owlR, 2)); }

        // ---------------------------------------------------------------- the picture

        void DrawNest(float dt)
        {
            if (owlS != Owl.Dark && owlS != Owl.Strike) nestDark = Mathf.MoveTowards(nestDark, 0f, dt * 1.6f); bool seen = nestDark < 0.97f || owlS == Owl.Strike && owlStruck; if (misView.gameObject.activeSelf != seen) misView.gameObject.SetActive(seen); if (owlS == Owl.Rest || owlS == Owl.Feathers || owlS == Owl.Gust || owlS == Owl.Stunned || owlS == Owl.Broken) owlP = Vector3.MoveTowards(owlP, NestO, 20f * dt); misView.SetPositionAndRotation(owlP, Quaternion.Euler(0f, owlYaw, 0f));
            // The Heartglow lies beside her, always on the side where he can see it.
            float side = MyAngle + 34f; Vector3 want = NP(side, 4.9f, 1.3f); heartAt = (heartAt - want).sqrMagnitude > 400f ? want : Vector3.Lerp(heartAt, want, 1f - Mathf.Exp(-(owlS == Owl.Stunned || Loaded ? 0.3f : 1.6f) * dt)); { Vector3 o = heartAt - NestO; o.y = 0f; heartAt = NestO + o.normalized * 4.9f + Vector3.up * (1.3f + 0.15f * Mathf.Sin(misT * 2f)); } heartView.SetPositionAndRotation(heartAt, Quaternion.Euler(0f, misT * 14f, 0f)); heartRig?.Play("Still"); heartMark.pos = clampMark.pos = heartAt; float pulse = 0.5f + 0.5f * Mathf.Sin(misT * (owlS == Owl.Stunned ? 14f : 3f)); heartHalo.transform.SetPositionAndRotation(heartAt, cam.transform.rotation); heartHalo.transform.localScale = Vector3.one * (7f + 9f * nestGreen); LevelFx.SetGlow(heartHalo, Color.Lerp(new Color(0.30f, 0.85f, 0.5f) * (0.30f + 0.10f * pulse), new Color(0.4f, 1f, 0.6f) * 0.85f, nestGreen) * (1f - 0.85f * nestDark));
            if (flyPiece != null) { flyT += dt; flyPiece.position += (Vector3.up * (9f - 16f * flyT) + Quaternion.Euler(0f, MyAngle + 100f, 0f) * Vector3.forward * 6f) * dt; flyPiece.Rotate(400f * dt, 250f * dt, 0f); if (flyT > 2f) { Destroy(flyPiece.gameObject); flyPiece = null; } } NestLight();
        }
        Vector3 NestEye() { float q = nestYaw * Mathf.Deg2Rad; Vector3 f = new Vector3(Mathf.Sin(q), 0f, Mathf.Cos(q)); return walk.Position - f * 7.6f + Vector3.up * 5.4f; }
        /// <summary>Always behind him, looking at her: the camera never has to be turned by hand in this fight.</summary>
        void NestCamera(float dt, bool now)
        {
            float want = MyAngle + 180f, far = new Vector2(Me.x - NestO.x, Me.z - NestO.z).magnitude; nestYaw = now ? want : Mathf.MoveTowardsAngle(nestYaw, Mathf.LerpAngle(nestYaw, want, 1f - Mathf.Exp(-6f * dt)), (far < 3f ? 40f : 220f) * dt); camYaw = nestYaw; camPitch = 0f; float q = nestYaw * Mathf.Deg2Rad; Vector3 f = new Vector3(Mathf.Sin(q), 0f, Mathf.Cos(q)), eye = NestEye(), look = walk.Position + f * 6.5f + Vector3.up * 2.9f; camPos = now ? eye : Vector3.Lerp(camPos, eye, 1f - Mathf.Exp(-12f * dt)); cam.fieldOfView = now ? Fov + 4f : Mathf.Lerp(cam.fieldOfView, Fov + 4f, 4f * dt); cam.transform.SetPositionAndRotation(camPos + (shake > 0f ? new Vector3(Mathf.Sin(Time.time * 61f), Mathf.Sin(Time.time * 53f + 1f), 0f) * 0.12f * shake : Vector3.zero), Quaternion.LookRotation(look - camPos)); if (shake > 0f) shake -= dt;
        }
        static readonly Color TheDark = new Color(0.047f, 0.063f, 0.141f);
        void NestLight()
        {
            float d = nestDark, g = nestGreen; sky.gameObject.SetActive(false); cam.farClipPlane = 400f; Color dark = Color.Lerp(Color.Lerp(NightBlue, new Color(0.10f, 0.36f, 0.34f), g), TheDark, d); RealmLight.Clock(330f); RealmLight.Mood(cam, 0f); RealmLight.Inside(cam, Color.Lerp(Color.Lerp(new Color(0.74f, 0.72f, 0.84f), new Color(0.62f, 1f, 0.84f), g), new Color(0.14f, 0.15f, 0.30f), d), Color.Lerp(new Color(0.42f, 0.38f, 0.52f), new Color(0.08f, 0.09f, 0.20f), d), dark, 42f, 150f, 0.95f * (1f - 0.9f * d)); Shader.SetGlobalColor("_RealmSun", new Color(0.27f, 0.27f, 0.33f) * (1f - d)); still.SetFloat("_Glow", 1f); glowMat.SetFloat("_Glow", 1.1f); foreach (var s in strokes) if (s.t.gameObject.activeSelf) s.t.gameObject.SetActive(false);
            bool moon = d < 0.95f; ceMoon.enabled = ceMoonSoft.enabled = moon; if (moon) { MoonIn(cam.transform.position, cam.transform.rotation * new Vector3(cam.aspect < 1f ? 0.05f : 0.16f, cam.aspect < 1f ? 0.27f : 0.17f, 1f), 42f); LevelFx.SetGlow(ceMoon, new Color(1f, 0.90f, 0.52f) * (1f - d)); LevelFx.SetGlow(ceMoonSoft, new Color(0.24f, 0.31f, 0.55f) * 0.75f * (1f - d)); }
        }
        void NestHud(float w, float h) { if (!nestOn || film != null) return; float s = 16f, x = Wide ? w * 0.5f - 1.5f * (s + 8f) : 14f, y = Wide ? Top + 14f : h * 0.2f; for (int i = 0; i < 3; i++) Box(new Rect(x + i * (s + 8f), y, s, s), i < 3 - owlR ? new Color(0.95f, 0.25f, 0.22f) : new Color(0.3f, 0.95f, 0.55f), 9f); if (owlS == Owl.Stunned) { float k = clampHp / OwlTable.ClampHits, bw = 130f; float bx = Wide ? w * 0.5f - bw * 0.5f : x; Box(new Rect(bx - 2f, y + s + 6f, bw + 4f, 12f), new Color(0f, 0f, 0f, 0.5f), 6f); Box(new Rect(bx, y + s + 8f, bw * Mathf.Clamp01(k), 8f), new Color(1f, 0.55f, 0.3f), 4f); } }

        void ToTheSky() { nestOn = false; Through(() => NextPart(Ce.Sky)); }

        // ---------------------------------------------------------------- looks for the picture tour

        float pilotT; void NestPilot(float dt)
        {
            pilotT += dt; Vector3 me = Me, go = Vector3.zero; if (owlS == Owl.Stunned) { if (pilotT > 0.28f) { pilotT = 0f; ClampShot(1f); } } else if (owlS == Owl.Gust) { float best = 1e9f, at = 45f; for (int i = 0; i < 4; i++) { float q = Mathf.Abs(Mathf.DeltaAngle(MyAngle, 45f + 90f * i)); if (q < best) { best = q; at = 45f + 90f * i; } } go = NP(at, RootAt + 2f) - me; } else if (owlS == Owl.StompUp && owlT_ > OwlTable.StompFollows(Mathf.Min(owlR, 2)) - 0.3f || owlS == Owl.StompDown) go = me - stompAt + Vector3.right * 0.1f; else if (owlS == Owl.Strike) go = Vector3.Cross(Vector3.up, strikeWay); else { foreach (var f in feathers) if (!f.down && (f.to - me).magnitude < 2.4f) go = me - f.to + Quaternion.Euler(0f, 90f, 0f) * (me - NestO) * 0.1f; if (go == Vector3.zero) { if (Loaded) { if (loadT > 0.8f && nestDark < 0.3f && heartMark.live()) Throw(); } else if (beamCan) { load = grabLoose; load.held = true; loadT = 0f; } else foreach (var f in feathers) if (f.down && f.loose != null) { go = f.loose.pos - me; break; } } }
            go.y = 0f; if (go.magnitude > 0.5f) walk.Position += go.normalized * 6.5f * dt;
        }
        void NestNote() { Debug.Log($"[Tour] nest round {owlR + 1} {owlS} step {owlStep} hearts {hearts} hits taken {ceLost} thrown {owlHit} feathers {feathers.Count} t {bossT:0}"); }
    }
}
