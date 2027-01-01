using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The opening of level 4, "The Mythical Starlight" (claude/level-4-plan.md, twelve pictures in Tools/art/concepts/level-4-idea): Nyx gets stuck, Heru steps aside twice, roots grab him, the player shoots the three red ones,
    /// then into Heru's eye: a heartbeat, a baby crying, the glowing room. Flex sees nothing of it. Then the ride.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- times in seconds, places in metres along the way: change these

        const float StuckLong = 10.5f, MeetLong = 27f, HandLong = 9f, EyeIn = 3.2f, DarkLong = 4.2f, RoomLong = 19.5f, EyeOut = 3.6f, BowLong = 17f;
        const float GapZ = -37.5f, HeruZ = -24.2f, MudZ = -26.2f; static readonly float[] RedRoots = { -27.2f, -24.6f, -21.8f }, GrayHooks = { -28.6f, -20.2f };

        // ----------------------------------------------------------------

        static Vector3 ST(float x, float y, float z) => WoodsO + new Vector3(x, y, z); static readonly Vector3 EyeO = WoodsO + new Vector3(0f, 220f, 0f), MemoO = WoodsO + new Vector3(0f, 480f, 0f);
        Transform stageRoot, eyeRoot, memoRoot, mudView, eyeShield, eyeRoom, eyeTear, eyeDrop, babyView; CharacterRig babyRig; Renderer chestGlow, darkGlow; readonly Transform[] arches = new Transform[3], archesCut = new Transform[3], hooks = new Transform[2]; readonly bool[] rootCut = new bool[3]; bool rootsOn; float woodsBlack, rootT;

        /// <summary>Straight to the opening. from 0 begins the ride without it.</summary>
        void EnterWoodsOpening() { EnterWoods(0); BuildStage(); FilmWoodsOne(); }

        void BuildStage()
        {
            if (stageRoot != null) return; Transform G(string n) { var t = new GameObject(n).transform; t.SetParent(woodsRoot, false); return t; } stageRoot = G("Opening"); eyeRoot = G("His eye"); memoRoot = G("The room in the tree");
            void Tree(string m, float x, float z, float yaw, float size) { var t = InW(m, ST(x, 0f, z), yaw, size, woodMat); t.SetParent(stageRoot, true); } Tree("WoodTree", -1.4f, GapZ - 2.5f, 20f, 1.15f); Tree("WoodTreeB", -1.5f, GapZ + 2.5f, 200f, 1.0f); Tree("WoodTree", -7.5f, -30.5f, 90f, 1.2f); Tree("WoodTreeB", -8f, -18.5f, 10f, 1.1f); Tree("WoodTree", -7f, -46f, 140f, 1.1f);
            { var w = new Stone_(81); int n = 14; for (int k = 0; k < 2; k++) for (int i = 0; i < n; i++) { float a = i * 2f * Mathf.PI / n, b = (i + 1) * 2f * Mathf.PI / n, r = k == 0 ? 1f : 0.72f, y = 0.03f + 0.02f * k; Vector3 P(float q) => new Vector3(Mathf.Cos(q) * 1.25f * r * (1f + 0.12f * Mathf.Sin(q * 3f)), y, Mathf.Sin(q) * 2.1f * r * (1f + 0.1f * Mathf.Sin(q * 5f))); Out_Tri(w, new Vector3(0f, y, 0f), P(a), P(b), Vector3.down * 5f, k == 0 ? 16 : 22); } mudView = WoodsPiece("Mud", w, ST(0.9f, 0f, MudZ)); mudView.SetParent(stageRoot, true); }
            for (int i = 0; i < 3; i++) { arches[i] = InW("RotArch", ST(-0.5f, 0f, RedRoots[i]), 90f + 9f * (i - 1), 1.15f + 0.22f * (i % 2), woodMat); archesCut[i] = InW("RotArchBroken", arches[i].position, 90f + 9f * (i - 1), 1.15f + 0.22f * (i % 2), woodMat); arches[i].SetParent(stageRoot, true); archesCut[i].SetParent(stageRoot, true); } for (int i = 0; i < 2; i++) { hooks[i] = InW("RotHook", ST(-1.9f, 0f, GrayHooks[i]), i == 0 ? 270f : 90f, 0.95f, woodMat); hooks[i].SetParent(stageRoot, true); }
            var roomMat = new Material(woodMat); roomMat.SetFloat("_Cull", 0f); roomMat.SetVector("_Dim", new Vector4(0.80f, 0.77f, 0.74f, 0f)); BuildEye(); InW("HeartRoom", MemoO, 180f, 1f, roomMat).SetParent(memoRoot, true); InW("HeartRoots", MemoO, 180f, 1f, woodMat).SetParent(memoRoot, true); babyView = new GameObject("Leaf baby").transform; babyView.SetParent(woodsRoot, false); babyRig = WoodBody(babyView, 19, woodMat); chestGlow = fx.Glow(woodsRoot, Color.black, 2f); darkGlow = fx.Glow(memoRoot, Color.black, 9f); for (int i = 0; i < 3; i++) for (int j = 0; j < 2; j++) { var q = fx.Glow(arches[i], new Color(1f, 0.16f, 0.22f) * 0.55f, 1.5f); q.transform.SetPositionAndRotation(ST(0.1f, 1.35f, RedRoots[i] - 0.8f + 1.6f * j), Quaternion.Euler(0f, 270f, 0f)); } ShowStage(0); InkNew(stageRoot); InkNew(babyView);
        }
        /// <summary>One of the models of level 4 with bones (numbers as in CharacterImport.cs).</summary>
        CharacterRig WoodBody(Transform parent, int who, Material m) { var r = CharacterRig.SpawnBig(parent, who); if (r == null) return null; foreach (var q in r.Renderers) { var ms = q.sharedMaterials; for (int i = 0; i < ms.Length; i++) ms[i] = m; q.sharedMaterials = ms; q.receiveShadows = false; if (q is SkinnedMeshRenderer s) s.updateWhenOffscreen = true; } return r; }
        /// <summary>0 the woods, 1 the eye, 2 the room.</summary>
        void ShowStage(int what) { stageRoot.gameObject.SetActive(true); eyeRoot.gameObject.SetActive(what == 1); memoRoot.gameObject.SetActive(what == 2); babyView.gameObject.SetActive(what == 2); chestGlow.gameObject.SetActive(what == 0); heruHalo.gameObject.SetActive(what == 0); heruHalo2.gameObject.SetActive(what == 0); }
        void RootsAt(float k, float kHooks) { for (int i = 0; i < 3; i++) { Grow(arches[i], rootCut[i] ? 0f : k); Grow(archesCut[i], rootCut[i] ? k : 0f); } foreach (var h in hooks) Grow(h, kHooks); }
        readonly Dictionary<Transform, Vector3> full = new Dictionary<Transform, Vector3>();
        void Grow(Transform t, float k) { if (!full.TryGetValue(t, out var s)) full[t] = s = t.localScale; bool on = k > 0.01f; if (t.gameObject.activeSelf != on) t.gameObject.SetActive(on); if (on) t.localScale = s * k; }

        // ---------------------------------------------------------------- his eye, painted flat

        void BuildEye()
        {
            void Poly(Stone_ w, float x, Vector2 mid, System.Func<int, Vector2> at, int n, int col) { for (int i = 0; i < n; i++) { Vector2 a = at(i), b = at(i + 1); Out_Tri(w, new Vector3(x, mid.y, mid.x), new Vector3(x, a.y, a.x), new Vector3(x, b.y, b.x), new Vector3(x - 50f, mid.y, mid.x), col); } }
            void Round_(Stone_ w, float x, Vector2 c, float rx, float ry, int col, int n = 28) => Poly(w, x, c, i => c + new Vector2(Mathf.Cos(i * 2f * Mathf.PI / n) * rx, Mathf.Sin(i * 2f * Mathf.PI / n) * ry), n, col);
            void Almond(Stone_ w, float x, float wide, float up, float down, int col) { const int N = 36; Vector2 P(int i) { float q = (i % N) / (float)N, s = q < 0.5f ? q * 4f - 1f : 3f - q * 4f, c = Mathf.Pow(Mathf.Max(0f, Mathf.Cos(s * Mathf.PI * 0.5f)), 0.85f); return new Vector2(s * wide, (q < 0.5f ? up : -down) * c + 0.22f * s * wide * 0.5f); } Poly(w, x, Vector2.zero, P, N, col); }
            var e = new Stone_(91); for (int j = -12; j <= 12; j++) for (int i = -9; i <= 9; i++) { float z = i * 0.95f + (j % 2) * 0.45f, y = j * 0.5f; int c = new[] { 47, 58, 56, 57 }[e.Pick(0, 4)]; var p = new[] { new Vector2(z - 0.6f, y - 0.32f), new Vector2(z + 0.35f, y - 0.36f), new Vector2(z + 0.72f, y - 0.1f), new Vector2(z + 0.4f, y + 0.32f), new Vector2(z - 0.6f, y + 0.34f) }; float x = -0.5f + 0.002f * ((i + j * 3 + 90) % 7) + 0.004f * ((j + 30) % 5); Poly(e, x, new Vector2(z, y), k => p[k % 5], 5, c); }
            Almond(e, 0f, 2.55f, 1.95f, 1.45f, 7); Poly(e, -0.02f, new Vector2(2.7f, 1.0f), k => new[] { new Vector2(2.0f, 0.5f), new Vector2(3.5f, 1.25f), new Vector2(3.3f, 1.6f), new Vector2(2.1f, 1.0f) }[k % 4], 4, 7); Almond(e, 0.05f, 2.15f, 1.5f, 1.12f, 12); Round_(e, 0.1f, Vector2.zero, 1.14f, 1.14f, 50, 40); Round_(e, 0.12f, Vector2.zero, 1.05f, 1.05f, 51, 40); for (int i = 0; i < 40; i++) { float a = i * Mathf.PI / 20f; Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a)), s = new Vector2(-d.y, d.x) * 0.025f; Poly(e, 0.14f, d * 0.8f, k => new[] { d * 0.68f - s, d * 1.0f - s * 0.4f, d * 1.0f + s * 0.4f, d * 0.68f + s }[k % 4], 4, i % 2 == 0 ? 42 : 19); } Round_(e, 0.16f, Vector2.zero, 0.70f, 0.70f, 7, 36); Eye_("Eye", e);
            var h = new Stone_(92); Vector2[] sh = { new Vector2(-0.42f, 0.42f), new Vector2(-0.2f, 0.52f), new Vector2(0.2f, 0.52f), new Vector2(0.42f, 0.42f), new Vector2(0.44f, 0.05f), new Vector2(0.28f, -0.3f), new Vector2(0f, -0.52f), new Vector2(-0.28f, -0.3f), new Vector2(-0.44f, 0.05f) }; Poly(h, 0.18f, Vector2.zero, k => sh[k % 9] * 1.07f, 9, 31); Poly(h, 0.2f, Vector2.zero, k => sh[k % 9], 9, 5); Vector2[] five = { new Vector2(0f, 0.33f), new Vector2(-0.2f, 0.16f), new Vector2(0.2f, 0.16f), new Vector2(-0.12f, -0.1f), new Vector2(0.12f, -0.1f) }; for (int i = 0; i < 5; i++) { Round_(h, 0.22f, five[i], 0.085f, 0.085f, 31, 16); Round_(h, 0.24f, five[i], 0.064f, 0.064f, i == 0 ? 54 : 7, 16); } Round_(h, 0.26f, five[0], 0.03f, 0.03f, 43, 10); eyeShield = Eye_("Armor in his eye", h);
            var r = new Stone_(93); int[] ring = { 16, 34, 33, 32, 43 }; for (int i = 0; i < 5; i++) Round_(r, 0.18f + 0.01f * i, new Vector2(0f, 0.08f * i), 0.64f - 0.12f * i, 0.64f - 0.12f * i, ring[i], 32); Poly(r, 0.24f, new Vector2(0f, -0.4f), k => { float a = Mathf.PI * (1.17f + 0.66f * (k % 13) / 12f); return new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 0.62f; }, 12, 24); eyeRoom = Eye_("Room in his eye", r);
            var g = new Stone_(94); Round_(g, 0.9f, new Vector2(-0.34f, 0.5f), 0.2f, 0.14f, 43, 18); Round_(g, 0.9f, new Vector2(0.4f, -0.42f), 0.08f, 0.06f, 43, 14); Eye_("Shine", g);
            var t = new Stone_(95); for (int i = 0; i < 16; i++) { float a = Mathf.Lerp(-1.7f, 1.6f, i / 16f), b = Mathf.Lerp(-1.7f, 1.6f, (i + 1) / 16f); Vector2 L(float s, float k) => new Vector2(s, -1.12f * Mathf.Pow(Mathf.Cos(s / 2.15f * Mathf.PI * 0.5f), 0.85f) + 0.11f * s + k * Mathf.Cos(s / 1.75f * Mathf.PI * 0.5f)); Vector2 p0 = L(a, 0f), p1 = L(b, 0f), p2 = L(b, 0.2f), p3 = L(a, 0.2f); Poly(t, 0.3f, (p0 + p2) * 0.5f, k => new[] { p0, p1, p2, p3 }[k % 4], 4, 53); } eyeTear = Eye_("Tears", t);
            var d_ = new Stone_(96); Round_(d_, 0.34f, Vector2.zero, 0.22f, 0.28f, 7, 20); Round_(d_, 0.36f, Vector2.zero, 0.19f, 0.25f, 53, 20); Round_(d_, 0.38f, new Vector2(-0.06f, 0.08f), 0.05f, 0.07f, 43, 10); eyeDrop = Eye_("Tear", d_);
            Transform Eye_(string n, Stone_ w) { var p = WoodsPiece(n, w, EyeO); p.SetParent(eyeRoot, true); return p; }
        }
        void EyeLight() { sky.gameObject.SetActive(false); RealmLight.Inside(cam, Color.white * 0.72f, Color.white * 0.72f, new Color(0.10f, 0.13f, 0.28f), 200f, 400f, 0f); Shader.SetGlobalColor("_RealmSun", Color.black); }
        void RoomLight(float k) { sky.gameObject.SetActive(false); RealmLight.Inside(cam, new Color(0.74f, 0.70f, 0.66f) * k, new Color(0.62f, 0.54f, 0.48f) * k, new Color(0.23f, 0.125f, 0.095f) * k, 40f, 120f, 0.42f * k); }
        void WoodsDark(float w, float h) { if (woodsBlack <= 0f || !woodsOn && place != Place.Ceibah) return; GUI.color = new Color(0f, 0f, 0f, woodsBlack); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; }

        // ---------------------------------------------------------------- posing

        void FlexAt(Vector3 at, float yaw, string clip, float speed = 1f, float pitch = 0f) { rider?.SetVisible(false); flexView.gameObject.SetActive(true); flexRig?.SetVisible(true); flexView.localScale = Vector3.one; flexView.SetPositionAndRotation(at, Quaternion.Euler(pitch, yaw, 0f)); walk.Position = at; bodyYaw = yaw; flexRig?.Play(clip, 0.15f, speed); }
        void HeruAt(Vector3 at, float yaw, string clip, float fade = 0.2f, float speed = 1f, float size = 2.65f)
        {
            heruView.localScale = Vector3.one * size; heruView.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f)); heruYaw = yaw; if (clip != null) heruRig?.Play(clip, fade, speed); heruHalo.transform.SetPositionAndRotation(at + new Vector3(-0.4f, 1.5f, 0f), cam.transform.rotation); heruHalo.transform.localScale = Vector3.one * 14f; LevelFx.SetGlow(heruHalo, new Color(0.34f, 0.30f, 0.16f)); heruHalo2.transform.SetPositionAndRotation(at + Vector3.up * 0.2f, cam.transform.rotation); heruHalo2.transform.localScale = new Vector3(13f, 3.4f, 1f); LevelFx.SetGlow(heruHalo2, new Color(0.30f, 0.27f, 0.20f)); heruLamp.pos = at + new Vector3(3.2f, 3.3f, 0f);
        }
        void NyxAbove(Vector3 at, float yaw, string clip = "Hover", float bank = 0f, float speed = 1f) { nyxView.gameObject.SetActive(true); nyxView.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, bank)); nyxRig?.Play(clip, 0.2f, speed); }
        void WoodsFilm(float long_, System.Action<float, float> step, System.Action end, [System.Runtime.CompilerServices.CallerMemberName] string who = "") { EndJar(); Hush(); heru_ = Heru_.Film; woodsBlack = 0f; callT = 0f; callFor = null; tipT = 0f; glance = glanceLong = long_ + 1f; glanceWords = ""; glanceThen = null; film = new Film(who) { time = long_, step = step, end = end }; film.step(0f, 0f); }

        // ---------------------------------------------------------------- 1. Nyx gets stuck; "It's you!"; mud, twice; the roots

        void FilmWoodsOne()
        {
            if (flexRig != null) climbPose = ClimbPose.On(flexRig); float Long = StuckLong + MeetLong; int say = 0, beat = 0; for (int i = 0; i < 3; i++) rootCut[i] = false; rootsOn = false; ShowStage(0); RootsAt(0f, 0f); fx.PlayMusic("HeruStarlight", 1.5f); SetGlow_(0f);
            WoodsFilm(Long, (t, dt) =>
            {
                WoodsLight(); void Line(int n, float at, string who, string text) { if (dt > 0f && say == n && t > at) { say++; Say(who, text); } } bool Beat(int n, float at) { if (dt > 0f && beat == n && t >= at) { beat++; return true; } return false; }
                woodsT += dt; Vector3 gap = ST(-0.6f, 3.9f, GapZ); float free = S(7.0f, 7.5f, t);
                if (t < StuckLong)
                {
                    float into = S(0f, 0.9f, t), shakeIt = t > 1f && t < 7.1f ? 1f : 0f; Vector3 n = Vector3.Lerp(ST(-9f, 5.2f, GapZ), gap, into) + new Vector3(0f, 0.10f * Mathf.Sin(t * 31f), 0.13f * Mathf.Sin(t * 24f)) * shakeIt * (0.4f + 0.6f * Mathf.Abs(Mathf.Sin(t * 1.9f))) + Vector3.up * (free * 1.2f + 8f * S(7.4f, 10.2f, t)) + Vector3.right * 1.2f * free; NyxAbove(n, 90f, "Hover", shakeIt * 9f * Mathf.Sin(t * 9f), 1f + shakeIt); HeruAt(ST(-60f, 0f, HeruZ), 180f, "Idle");
                    if (Beat(0, 0.85f)) { fx.Play("Crack", 1f); fx.Play("Boom", 0.4f); shake = 0.5f; fx.Burst(gap, new Color(0.62f, 0.45f, 0.72f), 26, 5f, 0.3f, 0.9f); nyxRig?.Face("Sad", 6f); } if (dt > 0f && shakeIt > 0f && Mathf.Repeat(t, 0.32f) < dt) fx.Burst(gap + new Vector3(0.5f, Random.Range(-0.6f, 1f), Random.value < 0.5f ? -1.4f : 1.4f), new Color(0.55f, 0.4f, 0.68f), 4, 2.5f, 0.2f, 0.8f); if (Beat(1, 7.1f)) { fx.Play("Pop", 1f); fx.Play("Flap", 0.9f); shake = 0.3f; fx.Burst(gap, new Color(0.35f, 0.4f, 0.85f), 30, 6f, 0.35f, 1f); nyxRig?.Face("Happy", 2f); }
                    FlexAt(ST(2.2f, 0f, GapZ - 2.6f), t < 7.2f ? 28f : 50f, "Idle"); Line(0, 1.9f, "Flex", "Suck in your wings."); Line(1, 4.4f, "Nyx", "I'm not big. The forest is SMALL."); Line(2, 7.5f, "Nyx", "I'll be your eyes. Don't do anything dumb."); float up = S(7.2f, 9.6f, t); Shot(ST(15.5f - 0.15f * t, 3.3f, GapZ - 0.3f), ST(0f, 3.3f + 3.2f * up, GapZ - 0.3f), 44f); return;
                }
                // Heru, in the moonlight.
                float q = t - StuckLong; NyxAbove(ST(-1f, 10.5f + 0.3f * Mathf.Sin(t * 1.7f), HeruZ - 3f), 20f, "Hover"); Vector3 mud = ST(0.9f, 0f, MudZ);
                float s1 = S(7.55f, 8.15f, q), s2 = S(15.05f, 15.65f, q); Vector3 her = ST(0.3f - 1.1f * s1 - 1.1f * s2, 0f, HeruZ); bool grab = q > 20.2f; if (Beat(2, StuckLong + 7.45f) || Beat(3, StuckLong + 14.95f)) { heruRig?.Restart("SideStep", 0.08f); fx.Play("Whoosh", 0.35f); } bool stepping = q > 7.45f && q < 8.3f || q > 14.95f && q < 15.8f; HeruAt(her, 180f, stepping ? null : grab ? "Trapped" : q < 3.2f ? "LookBack" : "Idle", 0.25f);
                if (dt > 0f && Mathf.Repeat(t, 0.16f) < dt) fx.Mote(her + new Vector3(Random.Range(-0.5f, 1f), Random.Range(0.3f, 3.6f), Random.Range(-1.5f, 3f)), Vector3.up * 0.4f, Gold, 0.28f, 1.6f);
                // Flex: walks in, jumps, mud; gets up, jumps again, mud again.
                float from = MudZ - 3.5f; Vector3 stand = ST(0.9f, 0f, from); void Leap(float at, float landAt) { float u = Mathf.Clamp01((q - at) / (landAt - at)); Vector3 p = Vector3.Lerp(stand, mud, u); p.y += 3.1f * 4f * u * (1f - u); FlexAt(p, 0f, u < 0.5f ? "Jump" : "Fall", 1f, 46f * Mathf.Max(0f, u - 0.45f)); } void Splat(float since, float stay) { float up = S(stay, stay + 0.45f, since); FlexAt(mud + new Vector3(0f, 0.22f * (1f - up), -0.3f), 0f, up > 0.5f ? "Idle" : "Fall", 0.3f, 76f * (1f - up)); }
                if (q < 3.4f) FlexAt(Vector3.Lerp(ST(0.9f, 0f, from - 5f), stand, Mathf.Clamp01((q - 0.6f) / 2.6f)), 0f, q < 3.2f && q > 0.6f ? "Walk" : "Idle", 1.3f); else if (q < 7.2f) FlexAt(stand, 0f, "Idle"); else if (q < 8.2f) Leap(7.2f, 8.2f); else if (q < 11.2f) Splat(q - 8.2f, 1.9f); else if (q < 13.2f) FlexAt(Vector3.Lerp(mud + Vector3.back * 0.3f, stand, Mathf.Clamp01((q - 11.2f) / 1.6f)), q < 12.7f ? 180f : 0f, q < 12.8f ? "Walk" : "Idle", 1.4f); else if (q < 14.7f) FlexAt(stand, 0f, "Idle"); else if (q < 15.7f) Leap(14.7f, 15.7f); else if (q < 19.3f) Splat(q - 15.7f, 2.3f); else FlexAt(Vector3.Lerp(mud + Vector3.back * 0.3f, stand, S(20.3f, 21.0f, q)), 0f, q > 20.3f && q < 21f ? "Walk" : "Idle", -1.2f);
                if (Beat(4, StuckLong + 15.72f) || beat < 4 && false) { } Line(3, StuckLong + 3.5f, "Flex", "It's you!"); if (dt > 0f) foreach (float land_ in new[] { 8.2f, 15.7f }) if (q >= land_ && q - dt < land_) { fx.Play("Surf", 0.9f); fx.Sing("Pop", 1f, 0.5f); shake = 0.4f; for (int i = 0; i < 2; i++) fx.Burst(mud + Vector3.up * (0.3f + 0.4f * i), new Color(0.42f, 0.27f, 0.2f), 34, 5.5f, 0.42f, 1f); } if (dt > 0f) foreach (float jump in new[] { 7.2f, 14.7f }) if (q >= jump && q - dt < jump) fx.Play("Flap", 0.8f);
                // The roots.
                rootT = S(20.1f, 21.6f, q); RootsAt(rootT, S(20.5f, 22.2f, q)); if (dt > 0f && q >= 20.1f && q - dt < 20.1f) { fx.Play("Crack", 1f); fx.Play("Boom", 1f); fx.Play("Roll", 0.8f); shake = 1f; fx.PlayMusic("HeruStarlight", 0.5f); foreach (float z in RedRoots) fx.Burst(ST(0f, 0.3f, z), new Color(0.45f, 0.42f, 0.55f), 24, 6f, 0.45f, 1f); } if (dt > 0f && q >= 21f && q - dt < 21f) fx.Play("BirdCry", 0.5f, 0.05f);
                if (q < 3.4f) Shot(ST(13f, 2.4f, HeruZ - 0.5f - 0.3f * q), ST(0f, 2.5f, HeruZ - 0.2f - 0.3f * q), 40f); else if (q < 20.1f) Shot(ST(19.5f - 0.06f * q, 3.4f, HeruZ - 2.5f), ST(0f, 2.9f, HeruZ - 2.5f), 42f); else Shot(ST(18f - 0.35f * (q - 20.1f), 2.9f, HeruZ - 1.6f), ST(0f, 2.8f, HeruZ - 1.6f), 42f);
            }, StartRoots);
        }

        // ---------------------------------------------------------------- the player shoots the three red roots

        void StartRoots()
        {
            glance = 0f; film = null; Hush(); BuildStage(); ShowStage(0); heru_ = Heru_.Film; rootsOn = true; st.leftWallX = -99999f; /* he stands left of the level here; EnterWoods and LeaveWoods put it back */ wm.Stage(true); for (int i = 0; i < 3; i++) rootCut[i] = false; RootsAt(1f, 1f); sf = flexBody; sf.Reset(wm.map); sf.X = (MudZ - 3.5f) * 30f; sf.Y = 0f; sf.SafeX = sf.X; sf.SafeY = 0f; sf.Face = 1; sf.Flutter = true; safeT = 1f; HeruAt(ST(-1.9f, 0f, HeruZ), 180f, "Trapped"); ClearWoodMarks(); for (int i = 0; i < 3; i++) { int k = i; AddWoodMark(new Mark { pos = ST(-0.3f, 1.5f, RedRoots[k]), r = 1.35f, inside = true, foe = true, live = () => woodsOn && rootsOn && !rootCut[k], hit = (p, d) => CutRoot(k) }); } WoodsCamera(0f, true); tip = "Shoot the three red roots!"; tipT = 7f; Big("Free Heru!"); heru_ = Heru_.Film;
        }
        void CutRoot(int k) { if (rootCut[k]) return; rootCut[k] = true; RootsAt(1f, 1f); fx.Play("Crack", 1f); fx.Play("Shatter", 0.7f); shake = 0.5f; fx.Burst(ST(0f, 1.5f, RedRoots[k]), new Color(1f, 0.3f, 0.35f), 36, 6f, 0.4f, 0.9f); fx.Burst(ST(0f, 1f, RedRoots[k]), new Color(0.65f, 0.65f, 0.72f), 26, 5f, 0.4f, 0.9f); int left = 0; foreach (bool c in rootCut) if (!c) left++; if (left > 0) Toast(left == 2 ? "Two more!" : "One more!"); else { fx.Play("Star", 1f); rootsOn = false; FilmWoodsTwo(); } }

        // ---------------------------------------------------------------- 2. the hand, the eye, the memory, the bow, the ride

        void SetGlow_(float k) { LevelFx.SetGlow(chestGlow, new Color(0.25f, 1f, 0.5f) * k); chestGlow.transform.SetPositionAndRotation(flexView.position + Vector3.up * 1.3f + flexView.forward * 0.16f + Vector3.right * 0.4f, cam.transform.rotation); chestGlow.transform.localScale = Vector3.one * (1.1f + 0.9f * k); }
        void FilmWoodsTwo()
        {
            float e0 = HandLong, m0 = e0 + EyeIn, r0 = m0 + DarkLong, e1 = r0 + RoomLong, b0 = e1 + EyeOut, Long = b0 + BowLong; int say = 0, beat = 0; float nextHeart = e0 - 2.2f, lastHeart = -9f, hand0 = sf.X / 30f, k0 = 0f; Vector3 flexAt = ST(0.2f, 0f, HeruZ - 4.1f); ClearWoodMarks();
            // Seconds from one heartbeat to the next: quick while the baby cries, slow when he sleeps.
            float Gap(float t) => t < r0 ? 0.95f : t < r0 + 7.5f ? 0.78f : Mathf.Lerp(0.95f, 1.35f, S(r0 + 8f, r0 + 14f, t));
            WoodsFilm(Long, (t, dt) =>
            {
                void Line(int n, float at, string who, string text) { if (dt > 0f && say == n && t > at) { say++; Say(who, text); } } bool Beat(int n, float at) { if (dt > 0f && beat == n && t >= at) { beat++; return true; } return false; }
                woodsT += dt; if (t > nextHeart && t < b0 + 9f) { lastHeart = nextHeart; nextHeart += Gap(t); if (dt > 0f) fx.Play("Heart", t < e0 ? 0.55f : t > b0 ? Mathf.Lerp(0.8f, 0.25f, S(b0 + 2f, b0 + 9f, t)) : 1f, 0f); } float pulse = Mathf.Exp(-Mathf.Max(0f, t - lastHeart) * 5f); if (dt > 0f) { if (t >= e0 && t - dt < e0) fx.StopMusic(1.2f); if (t >= b0 + 1f && t - dt < b0 + 1f) fx.PlayMusic("HeruStarlight", 2f); } woodsBlack = 0f;
                if (t < e0)
                {
                    // He only holds out his hand. Heru looks at the five empty places on his chest. One glows.
                    ShowStage(0); WoodsLight(); RootsAt(1f - S(0.4f, 1.8f, t), 1f - S(0.2f, 1.5f, t)); if (Beat(0, 0.3f)) { fx.Play("Roll", 0.7f); foreach (float z in RedRoots) fx.Burst(ST(-0.5f, 0.2f, z), new Color(0.45f, 0.42f, 0.55f), 14, 4f, 0.4f, 0.9f); }
                    float w = Mathf.Clamp01((t - 0.9f) / 1.9f), go = S(3.4f, 5.2f, t); FlexAt(Vector3.Lerp(ST(0f, 0f, hand0), flexAt, w), 0f, w > 0f && w < 1f && Mathf.Abs(hand0 - flexAt.z + WoodsO.z) > 0.3f ? "Walk" : "Idle", 1.2f); climbPose?.Hand(t > 2.9f ? 1f : 0f); HeruAt(Vector3.Lerp(ST(-1.9f, 0f, HeruZ), ST(0.1f, 0f, HeruZ - 0.9f), go), 180f, t < 1.2f ? "Trapped" : go > 0f && go < 1f ? "Walk" : go >= 1f ? null : "Idle", 0.3f); if (Beat(1, 5.25f)) heruRig?.Restart("Sniff", 0.3f); k0 = S(6.3f, 7.4f, t) * (0.55f + 0.6f * pulse); SetGlow_(k0); if (Beat(2, 6.3f)) fx.Play("Chime", 0.7f); NyxAbove(ST(-1f, 10.5f, HeruZ - 3f), 20f);
                    float n = S(3.2f, 6.2f, t), i2 = S(7.6f, e0, t); Vector3 face = heruRig?.Bone("head") != null ? heruRig.Bone("head").position : ST(0.1f, 2f, HeruZ - 2.6f); Vector3 eye = Vector3.Lerp(ST(17f, 3f, HeruZ - 2.3f), ST(8.6f, 2.1f, HeruZ - 2.9f), n), look = Vector3.Lerp(ST(0f, 2.7f, HeruZ - 2.3f), ST(0f, 1.75f, HeruZ - 2.9f), n); Shot(Vector3.Lerp(eye, face + new Vector3(1.6f, 0.1f, -0.1f), i2), Vector3.Lerp(look, face, i2), 42f); woodsBlack = S(e0 - 0.25f, e0, t); return;
                }
                climbPose?.Hand(0f);
                if (t < m0) { ShowStage(1); EyeLight(); eyeShield.gameObject.SetActive(true); eyeRoom.gameObject.SetActive(false); eyeTear.gameObject.SetActive(false); eyeDrop.gameObject.SetActive(false); float u = S(e0 + 0.9f, m0, t); eyeShield.localScale = Vector3.one * (1f + 0.05f * pulse); Shot(EyeO + new Vector3(Mathf.Lerp(8.5f, 1.15f, u * u), 0f, 0f), EyeO, 38f); woodsBlack = Mathf.Max(1f - S(e0, e0 + 0.35f, t), S(m0 - 0.5f, m0 - 0.05f, t)); return; }
                if (t < r0)
                {
                    // Dark. Only a heartbeat. Then a baby crying.
                    ShowStage(2); RoomLight(0f); babyView.gameObject.SetActive(false); darkGlow.transform.SetPositionAndRotation(MemoO + new Vector3(0f, 1.5f, -4f), Quaternion.identity); LevelFx.SetGlow(darkGlow, new Color(0.5f, 0.2f, 0.08f) * (0.15f + 0.75f * pulse)); darkGlow.transform.localScale = Vector3.one * (4f + 1.2f * pulse); if (Beat(3, r0 - 1.5f)) fx.Play("BabyCry", 0.55f, 0f); Shot(MemoO + new Vector3(0f, 1.5f, -12f), MemoO + Vector3.up * 1.5f, 40f); return;
                }
                if (t < e1)
                {
                    float q = t - r0; ShowStage(2); RoomLight(S(0f, 1.6f, q)); LevelFx.SetGlow(darkGlow, new Color(0.35f, 0.25f, 0.1f) * (0.3f + 0.5f * pulse)); darkGlow.transform.SetPositionAndRotation(MemoO + new Vector3(0f, 5.5f, 5f), Quaternion.identity); darkGlow.transform.localScale = Vector3.one * (16f + 2f * pulse); if (Beat(4, r0 + 2.1f)) fx.Play("BabyCry", 0.9f, 0f); if (dt > 0f && Mathf.Repeat(t, 0.13f) < dt) fx.Mote(MemoO + new Vector3(Random.Range(-5f, 5f), Random.Range(0.3f, 5f), Random.Range(-3f, 3f)), new Vector3(0.1f, 0.25f, 0f), new Color(1f, 0.93f, 0.65f), 0.16f, 3f);
                    if (q < 13f)
                    {
                        babyView.localScale = Vector3.one * 1.35f; babyView.SetPositionAndRotation(MemoO + new Vector3(-0.52f, 0.36f, -0.66f), Quaternion.Euler(0f, 180f, 0f)); float walk_ = S(4.4f, 7.4f, q); Vector3 her = MemoO + new Vector3(Mathf.Lerp(7.5f, 1.63f, walk_), 0f, -0.05f); if (Beat(5, r0 + 7.7f)) babyRig?.Restart("Notice", 0.15f); if (Beat(6, r0 + 8.4f)) { heruRig?.Restart("Bow", 0.3f); babyRig?.Restart("Reach", 0.2f); } if (q < 7.7f) babyRig?.Play("Cry", 0.1f); else if (q > 9.4f) babyRig?.Play(q > 10.6f ? "Laugh" : "Hold", 0.25f); HeruAt(her, 262f, q < 7.4f ? "Walk" : q < 8.4f ? "Idle" : q > 10.0f ? "BowStay" : null, 0.25f, 0.9f, 2.3f);
                        if (q < 4.2f) { float u = S(0f, 4.2f, q); Shot(MemoO + new Vector3(-0.7f, 1.5f, Mathf.Lerp(-6.2f, -5.2f, u)), MemoO + new Vector3(-0.7f, 0.95f, -0.6f), 30f); } else { float u = S(7.6f, 9.6f, q); Shot(MemoO + Vector3.Lerp(new Vector3(0.9f, 2.4f, -11f), new Vector3(0.0f, 1.5f, -6.6f), u), MemoO + Vector3.Lerp(new Vector3(0.9f, 1.7f, 0f), new Vector3(0.0f, 1.05f, -0.4f), u), 36f); }
                    }
                    else { babyView.localScale = Vector3.one * 1.35f; babyView.SetPositionAndRotation(MemoO + new Vector3(-0.20f, 0.50f, -1.15f), Quaternion.Euler(0f, 180f, 0f)); babyRig?.Play("Sleep", 0.1f); HeruAt(MemoO + new Vector3(-0.15f, 0f, 0f), 90f, "Curl", 0.05f, 1f, 2.4f); float u = S(13f, RoomLong, q); Shot(MemoO + new Vector3(0.35f, 2.6f - 0.3f * u, -10.6f + 1.8f * u), MemoO + new Vector3(0.35f, 1.5f, 0f), 34f); woodsBlack = Mathf.Max(1f - S(13f, 13.5f, q), 0f) * 0.9f; }
                    woodsBlack = Mathf.Max(woodsBlack, S(12.6f, 13f, q) * (q < 13f ? 1f : 0f)); woodsBlack = Mathf.Max(woodsBlack, S(RoomLong - 1f, RoomLong, q)); return;
                }
                if (t < b0)
                {
                    float q = t - e1; ShowStage(1); EyeLight(); babyView.gameObject.SetActive(true); babyView.localScale = Vector3.one * 0.40f; babyView.SetPositionAndRotation(EyeO + new Vector3(0.5f, -0.34f, 0.06f), Quaternion.Euler(0f, 90f, 0f)); babyRig?.Play("Hold", 0.05f); eyeShield.gameObject.SetActive(false); eyeRoom.gameObject.SetActive(q < 2.4f); babyView.gameObject.SetActive(q < 2.4f); if (q >= 2.4f) eyeShield.gameObject.SetActive(true); eyeTear.gameObject.SetActive(true); bool drop = q > 1.1f; eyeDrop.gameObject.SetActive(drop); eyeDrop.position = EyeO + new Vector3(0f, -0.95f - 3.2f * Mathf.Pow(Mathf.Max(0f, q - 1.9f), 2f), 0.75f); float a = 1f + 0.35f * S(1.1f, 1.9f, q); eyeDrop.localScale = Vector3.one * a; Shot(EyeO + new Vector3(Mathf.Lerp(5.4f, 8.5f, S(0f, 2f, q)), 0f, 0f), EyeO, 38f); woodsBlack = Mathf.Max(1f - S(0f, 0.5f, q), S(EyeOut - 0.4f, EyeOut, q)); return;
                }
                {
                    // Back in the woods: the same heartbeat, now in Flex. He bows.
                    float q = t - b0; ShowStage(0); WoodsLight(); RootsAt(0f, 0f); bool rides = q > 9.2f; float run = Mathf.Max(0f, q - 13.6f); Vector3 her = ST(0.1f, 0f, HeruZ - 0.4f); if (Beat(7, b0 + 0.9f)) heruRig?.Restart("Bow", 0.25f); float turn = S(8.6f, 9.1f, q); if (Beat(8, b0 + 9.15f)) { fx.Play("Star", 0.8f); } if (Beat(9, b0 + 13.5f)) { heruRig?.Restart("Dash", 0.05f); fx.Play("Whoosh", 1f); fx.Play("Comet", 0.6f); shake = 0.6f; } Vector3 at = her + Vector3.forward * (run < 0.01f ? 0f : 5f * run + 7f * run * run);
                    HeruAt(at, rides ? 0f : 180f, q < 0.9f ? "Idle" : q < 2.6f ? null : q < 8.6f ? "BowStay" : run > 0f ? run < 0.5f ? "Dash" : "Gallop" : "Idle", 0.25f, run > 0f ? 2f : 1f); SetGlow_(rides ? 0f : (0.35f + 0.8f * pulse) * (1f - S(6f, 8.5f, q)));
                    if (!rides) FlexAt(flexAt, 0f, "Idle"); else { heruSeat ??= heruRig?.Bone("seat"); seatLean = run > 0f && run < 0.8f ? -24f : 4f; flexView.gameObject.SetActive(true); safeT = 0f; SeatFlex(); walk.Position = flexView.position; if (run > 0f && dt > 0f) for (int i = 0; i < 4; i++) fx.Mote(at + new Vector3(Random.Range(-0.8f, 0.8f), Random.Range(0.2f, 2.8f), -Random.Range(0f, 2.5f)), Vector3.back * Random.Range(2f, 7f), Gold, 0.35f, 1f); }
                    NyxAbove(ST(-0.6f, Mathf.Lerp(10.5f, 6.3f, S(3.6f, 5f, q)) + 2.6f * S(12.4f, 14f, q) + 0.15f * Mathf.Sin(t * 2f), HeruZ - 1.6f + run * 4f), q < 12f ? 130f : 10f);
                    Line(0, b0 + 1.9f, "Flex", "...What? Do I have something on me?"); Line(1, b0 + 4.6f, "Nyx", "Flex... that's HERU. The Mythical Starlight. He's never let ANYBODY ride him."); Line(2, b0 + 10.4f, "Flex", "Good boy. Now, nice and slow."); Line(3, b0 + 13.5f, "Flex", "WHOOAAA!");
                    float up = S(3.8f, 5f, q) * (1f - S(8.8f, 9.6f, q)); woodsBlack = 1f - S(0f, 0.4f, q); Shot(ST(17f - 1.5f * up, 3.2f, HeruZ - 1.9f + 3f * Mathf.Min(run, 1.4f)), ST(0f, 2.8f + 0.9f * up, HeruZ - 1.9f + 4.5f * Mathf.Min(run, 1.4f)), 42f); woodsBlack = Mathf.Max(woodsBlack, S(BowLong - 0.6f, BowLong - 0.05f, q));
                }
            }, () => { woodsBlack = 0f; climbPose?.Hand(0f); SetGlow_(0f); ShowStage(0); save.woods |= 1; GameState.Save(); glance = 0f; film = null; wm.Stage(false); EnterWoods(0); SaveWoods(0); FromBlack(); });
        }
    }
}
