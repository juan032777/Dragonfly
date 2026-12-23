using FlexNyx.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>The realm's screen, laid out like the concept picture phone_screen.jpg: hearts and five seed slots top left, pause top right, joystick left, FIRE with LAND and BOOST beside it.</summary>
    public partial class RealmLevel
    {
        const float RefH = 932f;
        float UiScale => Screen.width > Screen.height ? Screen.height / 560f : Mathf.Max(Screen.height / RefH, Screen.width / 470f);
        float W => Screen.width / UiScale; float H => Screen.height / UiScale;
        /// <summary>The top of the screen's usable part. On the web page the phone's clock or camera may cover the top, so ask the page (SafeArea.jslib).</summary>
        float Top => Mathf.Max(Screen.width > Screen.height ? 18f : 52f, SafeTop() / UiScale + 8f);
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern float FlexSafeTop();
        float safeTop, safeNext; float SafeTop() { if (Time.unscaledTime >= safeNext) { safeNext = Time.unscaledTime + 1f; safeTop = FlexSafeTop(); } return safeTop; }
#else
        static float SafeTop() => 0f;
#endif
        Vector2 FireAt => new Vector2(W - 80f, H - 118f); Vector2 MainAt => new Vector2(W - 172f, H - 84f); Vector2 ActionAt => new Vector2(W - 162f, H - 164f); Vector2 StickHome => new Vector2(92f, H - 122f); Vector2 PauseAt => new Vector2(W - 40f, Top + 22f);
        Vector2 GunAt => new Vector2(W - 62f, H - 212f); Vector2 NyxAt => new Vector2(W - 142f, H - 240f); Vector2 SwapAt => new Vector2(W - 62f, H - 284f);
        const float FireR = 46f, SmallR = 32f, GunR = 31f;
        bool ActionShown => mode == Mode.Walk || mode == Mode.Fly && CanLand;

        string toast, areaName, areaLine; float toastT, nameT, heartShake, mothFlash; int mothCount; bool nameBig;
        Texture2D heart, disc; GUIStyle big, mid, small, button; Rect card;

        static readonly string[,] Lines = { { "Mossy Trail", "the frog village" }, { "Frog Bog", "ponds and diving" }, { "Glowshroom Caves", "dark and glowing" }, { "Enchanted Forest", "moonlight ruins" }, { "Jungle Canopy", "castle in the vines" }, { "Giant Tree Climb", "the Great Owl" }, { "Ancient Forest", "wind and old trees" }, { "Tropical Beach", "waves and palms" }, { "Crab Cove", "tides and crabs" }, { "Old Mossback", "the hill in the lake" }, { "Treetop Sky Race", "up in the clouds" } };
        void ShowName(string n, bool first) { areaName = n; nameBig = first; nameT = first ? 4.2f : 2.4f; areaLine = ""; for (int i = 0; i < Lines.GetLength(0); i++) if (Lines[i, 0] == n) areaLine = Lines[i, 1]; if (first) fx.Play("Chime", 0.6f, 0f); }
        void Toast(string s) { toast = s; toastT = 2.8f; }
        void StepHud(float dt) { if (toastT > 0f) toastT -= dt; if (nameT > 0f) nameT -= dt; if (tipT > 0f) tipT -= dt; if (fightT > 0f) fightT -= dt; if (heartShake > 0f) heartShake -= dt; if (mothFlash > 0f) mothFlash -= dt; }

        RealmInput.Role RoleAt(Vector2 screen)
        {
            var g = new Vector2(screen.x / UiScale, (Screen.height - screen.y) / UiScale); if (paused || results || scene > 0f) return RealmInput.Role.Ui;
            if (Vector2.Distance(g, PauseAt) < 36f) return RealmInput.Role.Pause; if (Vector2.Distance(g, FireAt) < FireR + 9f) return RealmInput.Role.Fire; if (arms.HasGun && Vector2.Distance(g, GunAt) < GunR + 6f) return RealmInput.Role.Gun; if (swapFor != null && Vector2.Distance(g, SwapAt) < 38f) return RealmInput.Role.Swap; if (NyxShown && Vector2.Distance(g, NyxAt) < 38f) return RealmInput.Role.Nyx; if (Vector2.Distance(g, MainAt) < SmallR + 10f) return RealmInput.Role.Main;
            if (Vector2.Distance(g, ActionAt) < SmallR + 9f) return ActionShown ? RealmInput.Role.Action : RealmInput.Role.Ui;
            return g.x < W * 0.48f && g.y > H * 0.32f ? RealmInput.Role.Stick : RealmInput.Role.Look;
        }

        bool NyxShown => mode == Mode.Walk && nyxNext != Job.None; string tip; float tipT; Texture2D icons, ringTex;
        /// <summary>One of the 8 little pictures (Tools/art/icons_guns.py).</summary>
        void Icon(int i, Vector2 at, float size, float a = 1f) { if (icons == null) return; GUI.color = new Color(1f, 1f, 1f, a); GUI.DrawTextureWithTexCoords(new Rect(at.x - size / 2f, at.y - size / 2f, size, size), icons, new Rect(i % 4 * 0.25f, i < 4 ? 0.5f : 0f, 0.25f, 0.5f)); GUI.color = Color.white; }

        /// <summary>The gun button, the ring of guns, SWAP, Nyx, and arrows to aliens you can't see who are about to shoot.</summary>
        void FightHud(float w, float h)
        {
            if (arms.HasGun)
            {
                bool glow = arms.Refilled && !ringOpen; float pulse = glow ? 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 5f) : 0f; if (glow) TouchHud.Disc(GunAt.x, GunAt.y, GunR + 5f + 3f * pulse, new Color(0.3f, 0.9f, 1f, 0.35f + 0.3f * pulse), new Color(0.6f, 1f, 1f, 0.9f));
                TouchHud.Disc(GunAt.x, GunAt.y, GunR, new Color(0.16f, 0.22f, 0.38f, 0.88f), new Color(1f, 1f, 1f, 0.95f)); Icon((int)arms.Current, GunAt + Vector2.down * 3f, 50f); if (arms.Ammo >= 0) { button.fontSize = 15; Label(new Rect(GunAt.x - 30f, GunAt.y + 13f, 60f, 20f), arms.Ammo.ToString(), button, arms.Ammo <= 5 ? new Color(1f, 0.55f, 0.4f) : Color.white); }
            }
            if (ringOpen)
            {
                GUI.color = new Color(0f, 0.02f, 0.06f, 0.35f); GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture); GUI.color = Color.white;
                for (int i = 0; i < 3; i++) { if (i > 0 && arms.slot[i - 1] == Gun.None) continue; bool on = i == ringPick; var at = RingAt(i); var g = i == 0 ? Gun.Cannon : arms.slot[i - 1]; TouchHud.Disc(at.x, at.y, on ? 42f : 35f, on ? new Color(0.93f, 0.5f, 0.17f, 0.97f) : new Color(0.14f, 0.2f, 0.36f, 0.95f), Color.white); Icon((int)g, at + Vector2.down * 4f, on ? 66f : 54f, i > 0 && arms.ammo[i - 1] == 0 ? 0.45f : 1f); button.fontSize = 13; Label(new Rect(at.x - 40f, at.y + 15f, 80f, 18f), i == 0 ? "no limit" : arms.ammo[i - 1].ToString(), button, Color.white); }
                button.fontSize = 17; var pick = ringPick <= 0 ? Gun.Cannon : arms.slot[ringPick - 1]; Label(new Rect(w - 330f, GunAt.y - 170f, 320f, 26f), GunInfo.Of(pick).name, new GUIStyle(button) { alignment = TextAnchor.MiddleRight }, Color.white); return;
            }
            if (swapFor != null) { TouchHud.Disc(SwapAt.x, SwapAt.y, 33f, new Color(0.2f, 0.62f, 0.62f, 0.93f), new Color(1f, 1f, 1f, 0.95f)); Icon((int)swapFor.gun, SwapAt + Vector2.down * 5f, 44f); button.fontSize = 13; Label(new Rect(SwapAt.x - 33f, SwapAt.y + 11f, 66f, 18f), "SWAP", button, Color.white); }
            if (NyxShown)
            {
                float k = Mathf.Clamp01(1f - nyxWait / NyxEvery); bool ready = nyxWait <= 0f && nyxDizzy <= 0f && job == Job.None; TouchHud.Disc(NyxAt.x, NyxAt.y, 34f, ready ? new Color(0.55f, 0.32f, 0.88f, 0.93f) : new Color(0.28f, 0.22f, 0.4f, 0.8f), new Color(1f, 1f, 1f, ready ? 0.95f : 0.5f)); Icon(6, NyxAt + new Vector2(-5f, -4f), 52f, ready ? 1f : 0.45f);
                int does = nyxNext == Job.PullShield ? 7 : nyxNext == Job.Snatch ? jobIcon(nyxNext) : nyxNext == Job.Fetch ? 5 : -1; if (does >= 0) Icon(does, NyxAt + new Vector2(17f, 15f), 32f, ready ? 1f : 0.5f); if (!ready && nyxWait > 0f) { button.fontSize = 16; Label(new Rect(NyxAt.x - 30f, NyxAt.y - 11f, 60f, 22f), Mathf.CeilToInt(nyxWait).ToString(), button, Color.white); }
            }
            foreach (var g in greys.all)
            {
                if (g.state != Grey.State.Aim && g.state != Grey.State.Fire) continue; Vector3 p = cam.WorldToViewportPoint(g.Chest); if (p.z > 0f && p.x > 0.03f && p.x < 0.97f && p.y > 0.05f && p.y < 0.97f) continue; float a = Mathf.DeltaAngle(cam.transform.eulerAngles.y, Bearing(cam.transform.position, g.pos)); bool rightSide = a > 0f; float y = h * Mathf.Lerp(0.36f, 0.52f, Mathf.InverseLerp(20f, 180f, Mathf.Abs(a))), x = rightSide ? w - 20f : 20f, b = 0.65f + 0.35f * Mathf.Sin(Time.time * 7f);
                var m = GUI.matrix; GUIUtility.RotateAroundPivot(rightSide ? 0f : 180f, new Vector2(x, y) * UiScale); GUI.color = new Color(1f, 0.3f, 0.68f, b); if (ringTex != null) GUI.DrawTexture(new Rect(x - 15f, y - 21f, 30f, 42f), ringTex); GUI.matrix = m; GUI.color = Color.white;
            }
            if (bigT > 0f) { big.fontSize = bigText.Length > 17 ? 26 : 32; Label(new Rect(0f, h * 0.235f, w, 44f), bigText, big, new Color(0.75f, 1f, 0.85f), Mathf.Clamp01(bigT * 2f) * Mathf.Clamp01((2.6f - bigT) * 5f)); }
            if (tipT > 0f) Label(new Rect(20f, h * 0.60f, w - 40f, 50f), tip, mid, new Color(1f, 1f, 0.85f), Mathf.Clamp01(tipT * 2f));
        }
        /// <summary>Small round signs for the nearest things worth going to: over the thing itself when it is in the picture, else at the edge, with how far it is.</summary>
        void Markers(float w, float h)
        {
            if (mode == Mode.Rescue) return; Vector3 me = Me; Pick gun = null; float best = 420f; if (!arms.Full) foreach (var p in picks) { if (p.kind != PickKind.Gun || p.gone || p.carried || arms.Holds(p.gun)) continue; float d = Vector3.Distance(p.pos, me); if (d < best) { best = d; gun = p; } }
            FindSigns(me, w, h); if (Racing) return; SeedSigns(me, w, h); LifeSigns(me, w, h);
            Post camp = null; best = 2000f; for (int i = 0; i < posts.Count; i++) { var p = posts[i]; if (p.away > 0f || (save.campsBeaten & 1 << i) != 0) continue; float d = Vector3.Distance(p.at, me); if (d < best) { best = d; camp = p; } }
            if (camp != null) Sign(camp.at + Vector3.up * 5f, me, new Color(0.18f, 0.62f, 0.36f, 0.92f), 3, null, w, h); if (gun != null && !arms.HasGun) Sign(gun.pos, me, new Color(0.16f, 0.36f, 0.62f, 0.92f), (int)gun.gun, null, w, h);
            if (drop == DropState.Warn || drop == DropState.Fight || drop == DropState.Win && crate != null && Vector3.Distance(me, dropAt) < 220f || calling || cameToYou && save.dropsWon == 0) Sign(dropAt + Vector3.up * 4f, me, new Color(0.36f, 0.85f, 0.5f, 0.95f), -1, "!", w, h);
        }
        void Sign(Vector3 at, Vector3 me, Color c, int icon, string word, float w, float h, float close = 16f)
        {
            float far = Vector3.Distance(at, me); if (far < close) return; Vector3 v = cam.WorldToViewportPoint(at); float x, y, top = Top + 104f, low = h - 345f; if (v.z < 0f) { v.x = 1f - v.x; v.y = 0f; } x = v.x * w; y = (1f - v.y) * h; if (v.z < 0f) x = x > w * 0.5f ? w : 0f;
            x = Mathf.Clamp(x, 27f, w - 27f); y = Mathf.Clamp(y, top, Mathf.Max(top + 40f, low)); TouchHud.Disc(x, y, 17f, c, new Color(1f, 1f, 1f, 0.95f)); if (icon >= 0) Icon(icon, new Vector2(x, y), 29f); else { button.fontSize = 20; Label(new Rect(x - 17f, y - 14f, 34f, 28f), word, button, Color.white); } button.fontSize = 11; Label(new Rect(x - 30f, y + 16f, 60f, 16f), $"{far:0} m", button, Color.white, 0.9f);
        }
        int jobIcon(Job j) => nyxSees != null && nyxSees.kind == GreyKind.Trooper ? 4 : 3;

        void BuildHud()
        {
            icons = Resources.Load<Texture2D>("Realm/FightIcons"); ringTex = new Texture2D(32, 32, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave }; for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++) { float half = 15.5f * (1f - x / 31f), d = half - Mathf.Abs(y - 15.5f); ringTex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(d + 0.5f))); } ringTex.Apply();
            const int N = 48; heart = new Texture2D(N, N, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave }; disc = new Texture2D(64, 64, TextureFormat.RGBA32, true) { hideFlags = HideFlags.DontSave };
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float u = (x + 0.5f - N / 2f) / (N * 0.37f), v = (y + 0.5f - N * 0.46f) / (N * 0.37f), q = u * u + v * v - 1f, f = q * q * q - u * u * v * v * v; float inn = Mathf.Clamp01(-f * 14f + 0.5f), u2 = u * 0.84f, v2 = v * 0.84f; q = u2 * u2 + v2 * v2 - 1f; float outer = Mathf.Clamp01(-(q * q * q - u2 * u2 * v2 * v2 * v2) * 14f + 0.5f);
                heart.SetPixel(x, y, new Color(inn, inn, inn, outer));     // white inside, dark rim; tinted when drawn
            }
            heart.Apply();
            for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) disc.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(31f - Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), Vector2.one * 32f)))); disc.Apply(true);
        }

        void Label(Rect r, string s, GUIStyle st, Color c, float a = 1f) { st.normal.textColor = new Color(0f, 0.04f, 0.1f, 0.75f * a); for (int i = 0; i < 4; i++) GUI.Label(new Rect(r.x + (i < 2 ? -1.3f : 1.3f), r.y + (i % 2 == 0 ? -1.3f : 1.6f), r.width, r.height), s, st); c.a = a; st.normal.textColor = c; GUI.Label(r, s, st); }

        void OnGUI()
        {
            if (heart == null) return; float s = UiScale; GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f)); float w = W, h = H;
            if (big == null) { big = new GUIStyle(GUI.skin.label) { fontSize = 34, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }; mid = new GUIStyle(big) { fontSize = 17, wordWrap = true }; small = new GUIStyle(big) { fontSize = 13, alignment = TextAnchor.MiddleLeft }; button = new GUIStyle(big) { fontSize = 14 }; }
            // Hearts, moon seed slots, moths.
            if (scene > 0f) { SceneHud(w, h); return; }
            if (results) { ResultsPage(w, h); return; }
            for (int i = 0; i < maxHearts; i++) { bool full = i < hearts; float k = heartShake > 0f ? Mathf.Sin(heartShake * 60f) * 2.5f : 0f; GUI.color = full ? new Color(1f, 0.27f, 0.38f) : new Color(0.18f, 0.27f, 0.42f, 0.85f); GUI.DrawTexture(new Rect(14f + i * 33f + k, Top, 34f, 34f), heart); }
            SeedSlots(); SoulHud();
            GUI.color = Color.white; if (mothFlash > 0f) Label(new Rect(16f, Top + 97f, 200f, 24f), "+ moths   " + GameState.Data.wallet.moths, small, new Color(0.9f, 0.84f, 1f), Mathf.Clamp01(mothFlash * 2f));
            // Pause.
            TouchHud.Disc(PauseAt.x, PauseAt.y, 24f, new Color(0.10f, 0.16f, 0.30f, 0.85f), new Color(1f, 1f, 1f, 0.9f)); GUI.color = Color.white; GUI.DrawTexture(new Rect(PauseAt.x - 7f, PauseAt.y - 8f, 5f, 16f), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(PauseAt.x + 2f, PauseAt.y - 8f, 5f, 16f), Texture2D.whiteTexture);
            if (WebPilot.Active || Application.isEditor) Label(new Rect(w - 310f, Top + 46f, 294f, 18f), testKeys ? $"{fps:0} fps  {beasts.Count}c {AliveGreys}g {drop} {(int)save.runTime}s {(bot ? botGoal : "")}" : $"{fps:0} fps", new GUIStyle(small) { fontSize = 11, alignment = TextAnchor.MiddleRight }, Color.white, 0.75f);
            if (!paused)
            {
                if (input.StickOn) TouchHud.Stick(new Vector2(input.StickFrom.x / s, h - input.StickFrom.y / s), new Vector2(input.StickNow.x / s, h - input.StickNow.y / s), input.stickRadius, true); else TouchHud.Stick(StickHome, StickHome, input.stickRadius, false);
                Round(FireAt, FireR, "FIRE", new Color(0.93f, 0.38f, 0.17f), input.Fire, 20); bool foot = mode == Mode.Walk || mode == Mode.Rescue; Round(MainAt, SmallR, foot ? "JUMP" : "BOOST", foot ? new Color(0.25f, 0.55f, 0.92f) : new Color(0.88f, 0.65f, 0.2f), input.Main, 14); if (ActionShown) Round(ActionAt, SmallR, foot ? "FLY" : "LAND", foot ? new Color(0.62f, 0.4f, 0.92f) : new Color(0.27f, 0.7f, 0.4f), false, 14);
            }
            if (!paused) { Markers(w, h); FightHud(w, h); RaceHud(w); }
            if (nameT > 0f && bigT <= 0f && !paused) { float a = Mathf.Clamp01(nameT * 1.5f) * Mathf.Clamp01(((nameBig ? 4.2f : 2.4f) - nameT) * 3f); big.fontSize = nameBig ? 34 : 23; Label(new Rect(0f, h * 0.19f, w, 44f), areaName, big, new Color(1f, 0.95f, 0.8f), a); Label(new Rect(0f, h * 0.19f + (nameBig ? 40f : 31f), w, 26f), areaLine, mid, new Color(0.85f, 0.95f, 1f), a); }
            if (toastT > 0f && !paused) Label(new Rect(20f, h * 0.31f, w - 40f, 44f), toast, mid, Color.white, Mathf.Clamp01(toastT * 2f));
            if (Time.timeSinceLevelLoad < 9f && !paused && tipT <= 0f) Label(new Rect(20f, h * 0.60f, w - 40f, 60f), "Left thumb moves · drag on the right to look\nFLY calls Nyx, any time, even in mid-air", mid, new Color(1f, 1f, 0.9f), Mathf.Clamp01(9f - Time.timeSinceLevelLoad));
            if (sim.Wind > 0.05f && mode == Mode.Fly) Label(new Rect(0f, h * 0.36f, w, 26f), "The wind turns you back", mid, Color.white);
            if (paused) PauseCard(w, h);
        }

        void Round(Vector2 at, float r, string words, Color c, bool held, int size) { c.a = held ? 1f : 0.86f; TouchHud.Disc(at.x, at.y, r * (held ? 0.94f : 1f), c, new Color(1f, 1f, 1f, 0.95f)); button.fontSize = size; Label(new Rect(at.x - r, at.y - 14f, r * 2f, 28f), words, button, Color.white); }

        // ---------------------------------------------------------------- pause, with the two speeds to try out

        static readonly float[] FlySpeeds = { 13.25f, 15.5f, 18f, 21f }, RunSpeeds = { 7f, 8.5f, 10f, 12f };
        void ApplySpeed() { save.flySpeed = Mathf.Clamp(save.flySpeed, 0, 3); save.runSpeed = Mathf.Clamp(save.runSpeed, 0, 3); tuning.cruiseSpeed = FlySpeeds[save.flySpeed]; walk.runSpeed = RunSpeeds[save.runSpeed]; }

        void PauseCard(float w, float h)
        {
            GUI.color = new Color(0f, 0.03f, 0.08f, 0.6f); GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture); GUI.color = Color.white; float x = w / 2f, y = h / 2f - 215f; big.fontSize = 30; Label(new Rect(0, y, w, 40f), "Paused", big, new Color(1f, 0.95f, 0.8f)); y += 58f;
            if (Btn(x, y, "Keep playing", new Color(0.27f, 0.7f, 0.4f))) paused = false; y += 58f;
            if (Btn(x, y, "Back to the village", new Color(0.25f, 0.5f, 0.9f))) { paused = false; EndDrop(20f); StandAt(new Vector3(map.start.x, land.Height(map.start.x, map.start.z), map.start.z), map.start.yaw); land.Update(walk.Position, true); } y += 58f;
            if (Btn(x, y, $"Nyx's speed: {save.flySpeed + 1} of 4", new Color(0.55f, 0.38f, 0.88f))) { save.flySpeed = (save.flySpeed + 1) % 4; ApplySpeed(); GameState.MarkDirty(); } y += 58f;
            if (Btn(x, y, $"Flex's speed: {save.runSpeed + 1} of 4", new Color(0.55f, 0.38f, 0.88f))) { save.runSpeed = (save.runSpeed + 1) % 4; ApplySpeed(); GameState.MarkDirty(); } y += 58f;
            if (Btn(x, y, shine.TooSlow ? "Glow: off (too slow)" : shine.Glow ? "Glow: on" : "Glow: off", new Color(0.86f, 0.55f, 0.2f))) { shine.Glow = !shine.Glow; save.glow = shine.Glow; GameState.MarkDirty(); } y += 58f;
            if (WebPilot.Active && Btn(x, y, "Start page", new Color(0.4f, 0.45f, 0.55f))) { GameState.Save(); SceneManager.LoadScene(WebPilot.MenuScene); }
        }
        bool Btn(float x, float y, string words, Color c) { var r = new Rect(x - 130f, y, 260f, 48f); GUI.color = c; GUI.DrawTexture(new Rect(r.x + 24f, r.y, r.width - 48f, r.height), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(r.x, r.y, 48f, 48f), disc); GUI.DrawTexture(new Rect(r.xMax - 48f, r.y, 48f, 48f), disc); GUI.color = Color.white; button.fontSize = 17; Label(r, words, button, Color.white); return GUI.Button(r, GUIContent.none, GUIStyle.none); }
    }
}
