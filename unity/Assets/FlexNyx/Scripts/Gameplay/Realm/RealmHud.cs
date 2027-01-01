using FlexNyx.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>The realm's screen, laid out like the concept picture phone_screen.jpg: compass at the top, hearts under it, pause top right, joystick left, FIRE with LAND and BOOST beside it.</summary>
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
        Vector2 FireAt => new Vector2(W - 80f, H - 118f); Vector2 MainAt => new Vector2(W - 172f, H - 84f); Vector2 ActionAt => new Vector2(W - 162f, H - 164f); Vector2 StickHome => new Vector2(92f, H - 122f); Vector2 PauseAt => new Vector2(W - 42f, Top + 26f);
        Vector2 GunAt => new Vector2(W - 62f, H - 212f); Vector2 NyxAt => new Vector2(W - 142f, H - 240f); Vector2 SwapAt => new Vector2(W - 62f, H - 284f); Vector2 BeamAt => mode == Mode.Fly ? new Vector2(W - 142f, H - 240f) : new Vector2(W - 222f, H - 206f);
        const float FireR = 46f, SmallR = 32f, GunR = 31f;
        bool Seated => gunner != null || ride != null; bool ActionShown => ride == null && (mode == Mode.Walk && place == Place.Out || mode == Mode.Fly && waveS != Wave_.Fly && !riverOn && !ceFly && CanLand && !BirdHas && bird != Bird.Bow);

        string toast, areaName, areaLine; float toastT, nameT, heartShake, mothFlash; int mothCount; bool nameBig;
        Texture2D heart, disc; GUIStyle big, mid, small, button; Rect card;

        static readonly string[,] Lines = { { "Mossy Trail", "the frog village" }, { "Frog Bog", "ponds and diving" }, { "Glowshroom Caves", "dark and glowing" }, { "Enchanted Forest", "moonlight ruins" }, { "Jungle Canopy", "castle in the vines" }, { "Giant Tree Climb", "the Great Owl" }, { "Ancient Forest", "wind and old trees" }, { "Tropical Beach", "waves and palms" }, { "Crab Cove", "tides and crabs" }, { "Old Mossback", "the hill in the lake" }, { "Treetop Sky Race", "up in the clouds" } };
        void ShowName(string n, bool first) { areaName = n; nameBig = first; nameT = first ? 4.2f : 2.4f; areaLine = ""; for (int i = 0; i < Lines.GetLength(0); i++) if (Lines[i, 0] == n) areaLine = Lines[i, 1]; if (first) fx.Play("Chime", 0.6f, 0f); }
        void Toast(string s) { toast = s; toastT = 2.8f; }
        void StepHud(float dt) { if (toastT > 0f) toastT -= dt; if (nameT > 0f) nameT -= dt; if (tipT > 0f) tipT -= dt; if (fightT > 0f) fightT -= dt; if (heartShake > 0f) heartShake -= dt; if (mothFlash > 0f) mothFlash -= dt; }

        RealmInput.Role RoleAt(Vector2 screen)
        {
            var g = new Vector2(screen.x / UiScale, (Screen.height - screen.y) / UiScale); if (glance > 0f || scene > 0f) return RealmInput.Role.Talk; if (paused || results || PageOpen || scene > 0f) return RealmInput.Role.Ui; if (sayT > 0f && TalkBox.Contains(g)) return RealmInput.Role.Talk; if (GoalLine.Contains(g) && !Racing) return RealmInput.Role.Pause; if (RestShown && RestBox.Contains(g)) return RealmInput.Role.Rest; if (HouseTouch(g)) return RealmInput.Role.Ui; if (ThingShown && ThingBox.Contains(g)) return RealmInput.Role.Thing;
            if (Vector2.Distance(g, PauseAt) < 33f) return RealmInput.Role.Pause; if (ride == null && Vector2.Distance(g, BagAt) < 30f) return RealmInput.Role.Bag; if (ItemShown && Vector2.Distance(g, ItemAt) < 34f) return RealmInput.Role.Item; if (Vector2.Distance(g, FireAt) < FireR + 9f) return RealmInput.Role.Fire; if (ReedsOn && inBlack == null && film == null) return RealmInput.Role.Main; if (!Seated && arms.HasGun && Vector2.Distance(g, GunAt) < GunR + 6f) return RealmInput.Role.Gun; if (ScopeShown && Vector2.Distance(g, ScopeAt) < 36f) return RealmInput.Role.Scope; if (swapFor != null && Vector2.Distance(g, SwapAt) < 38f) return RealmInput.Role.Swap; if (BeamShown && Vector2.Distance(g, BeamAt) < 40f) return RealmInput.Role.Beam; if (NyxShown && Vector2.Distance(g, NyxAt) < 38f) return RealmInput.Role.Nyx; if (Vector2.Distance(g, MainAt) < SmallR + 10f) return RealmInput.Role.Main; if (CanStop && Vector2.Distance(g, StopAt) < SmallR + 7f) return RealmInput.Role.Stop; if ((CanTurbo || CanRoll || CanDash) && Vector2.Distance(g, TurboAt) < TurboR + 6f) return RealmInput.Role.Turbo;
            if (FrogShown && Vector2.Distance(g, FrogAt) < 32f) return RealmInput.Role.Frog; if (Vector2.Distance(g, ActionAt) < SmallR + 9f) return ActionShown ? RealmInput.Role.Action : RealmInput.Role.Ui;
            return g.x < W * 0.48f && g.y > H * 0.32f ? RealmInput.Role.Stick : RealmInput.Role.Look;
        }

        bool NyxShown => mode == Mode.Walk && slingNext == null && !Seated && nyxNext != Job.None; string tip; float tipT; Texture2D icons, ringTex;
        /// <summary>One of the 8 little pictures (Tools/art/icons_guns.py).</summary>
        Texture2D icons2, icons3; static int GI(Gun g) => (int)g > 4 ? 95 + (int)g : (int)g;
        void Icon(int i, Vector2 at, float size, float a = 1f) { if (i >= 104) { if (icons3 == null) icons3 = Resources.Load<Texture2D>("Realm/GunIcons3"); GUI.color = new Color(1f, 1f, 1f, a); GUI.DrawTexture(new Rect(at.x - size / 2f, at.y - size / 2f, size, size), icons3); GUI.color = Color.white; return; } if (i >= 100) { if (icons2 == null) icons2 = Resources.Load<Texture2D>("Realm/GunIcons2"); GUI.color = new Color(1f, 1f, 1f, a); GUI.DrawTextureWithTexCoords(new Rect(at.x - size / 2f, at.y - size / 2f, size, size), icons2, new Rect((i - 100) * 0.25f, 0f, 0.25f, 1f)); GUI.color = Color.white; return; } if (icons == null) return; GUI.color = new Color(1f, 1f, 1f, a); GUI.DrawTextureWithTexCoords(new Rect(at.x - size / 2f, at.y - size / 2f, size, size), icons, new Rect(i % 4 * 0.25f, i < 4 ? 0.5f : 0f, 0.25f, 0.5f)); GUI.color = Color.white; }

        /// <summary>The gun button, the ring of guns, SWAP, Nyx, and arrows to aliens you can't see who are about to shoot.</summary>
        void FightHud(float w, float h)
        {
            if (arms.HasGun && !Seated)
            {
                bool glow = arms.Refilled && !ringOpen; float pulse = glow ? 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 5f) : 0f; if (glow) TouchHud.Disc(GunAt.x, GunAt.y, GunR + 5f + 3f * pulse, new Color(0.3f, 0.9f, 1f, 0.35f + 0.3f * pulse), new Color(0.6f, 1f, 1f, 0.9f));
                TouchHud.Disc(GunAt.x, GunAt.y, GunR, new Color(0.16f, 0.22f, 0.38f, 0.88f), new Color(1f, 1f, 1f, 0.95f)); Icon(GI(arms.Current), GunAt + Vector2.down * 3f, 50f); if (arms.Ammo >= 0) { button.fontSize = 15; Label(new Rect(GunAt.x - 30f, GunAt.y + 13f, 60f, 20f), arms.Ammo.ToString(), button, arms.Ammo <= GunInfo.Of(arms.Current).load / 5 ? new Color(1f, 0.55f, 0.4f) : Color.white); }
            }
            if (ringOpen)
            {
                GUI.color = new Color(0f, 0.02f, 0.06f, 0.35f); GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture); GUI.color = Color.white;
                for (int i = 0; i < 3; i++) { if (i > 0 && arms.slot[i - 1] == Gun.None) continue; bool on = i == ringPick; var at = RingAt(i); var g = i == 0 ? Gun.Cannon : arms.slot[i - 1]; TouchHud.Disc(at.x, at.y, on ? 42f : 35f, on ? new Color(0.93f, 0.5f, 0.17f, 0.97f) : new Color(0.14f, 0.2f, 0.36f, 0.95f), Color.white); Icon(GI(g), at + Vector2.down * 4f, on ? 66f : 54f, i > 0 && arms.ammo[i - 1] == 0 ? 0.45f : 1f); button.fontSize = 13; Label(new Rect(at.x - 40f, at.y + 15f, 80f, 18f), i == 0 ? "no limit" : arms.ammo[i - 1].ToString(), button, Color.white); }
                button.fontSize = 17; var pick = ringPick <= 0 ? Gun.Cannon : arms.slot[ringPick - 1]; Label(new Rect(w - 330f, GunAt.y - 170f, 320f, 26f), GunInfo.Of(pick).name, new GUIStyle(button) { alignment = TextAnchor.MiddleRight }, Color.white); return;
            }
            if (swapFor != null) { TouchHud.Disc(SwapAt.x, SwapAt.y, 33f, new Color(0.2f, 0.62f, 0.62f, 0.93f), new Color(1f, 1f, 1f, 0.95f)); Icon(GI(swapFor.gun), SwapAt + Vector2.down * 5f, 44f); button.fontSize = 13; Label(new Rect(SwapAt.x - 33f, SwapAt.y + 11f, 66f, 18f), "SWAP", button, Color.white); }
            if (NyxShown)
            {
                float k = Mathf.Clamp01(1f - nyxWait / NyxEvery); bool ready = nyxWait <= 0f && nyxDizzy <= 0f && job == Job.None; TouchHud.Disc(NyxAt.x, NyxAt.y, 34f, ready ? new Color(0.55f, 0.32f, 0.88f, 0.93f) : new Color(0.28f, 0.22f, 0.4f, 0.8f), new Color(1f, 1f, 1f, ready ? 0.95f : 0.5f)); Icon(6, NyxAt + new Vector2(-5f, -4f), 52f, ready ? 1f : 0.45f);
                int does = nyxNext == Job.PullShield ? 7 : nyxNext == Job.Snatch ? jobIcon(nyxNext) : nyxNext == Job.Fetch ? 5 : -1; if (does >= 0) Icon(does, NyxAt + new Vector2(17f, 15f), 32f, ready ? 1f : 0.5f); if (!ready && nyxWait > 0f) { button.fontSize = 16; Label(new Rect(NyxAt.x - 30f, NyxAt.y - 11f, 60f, 22f), Mathf.CeilToInt(nyxWait).ToString(), button, Color.white); }
            }
            if (BeamShown) { bool held = Loaded || tractorPull; float beat = PullReady && !tractorPull ? 3f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 4f)) : 0f; TouchHud.Disc(BeamAt.x, BeamAt.y, 34f + beat, held ? new Color(0.1f, 0.62f, 0.8f, 0.97f) : new Color(0.12f, 0.42f, 0.6f, 0.93f), new Color(0.75f, 1f, 1f, 0.95f)); GoalIcon(6, BeamAt + Vector2.down * 5f, 44f); button.fontSize = 12; Label(new Rect(BeamAt.x - 36f, BeamAt.y + 12f, 72f, 18f), Loaded ? "THROW" : "BEAM", button, Color.white); if (PullReady && pull > 0f || tractorPull) { var r = new Rect(w * 0.5f - 110f, HeartsY + 88f, 220f, 14f); Box(r, new Color(0.05f, 0.1f, 0.18f, 0.7f), 7f); Box(new Rect(r.x + 2f, r.y + 2f, Mathf.Max(10f, (r.width - 4f) * pull), 10f), BeamBlue, 5f); } }
            foreach (var g in greys.all)
            {
                if (g.state != Grey.State.Aim && g.state != Grey.State.Fire) continue; Vector3 p = cam.WorldToViewportPoint(g.Chest); if (p.z > 0f && p.x > 0.03f && p.x < 0.97f && p.y > 0.05f && p.y < 0.97f) continue; float a = Mathf.DeltaAngle(cam.transform.eulerAngles.y, Bearing(cam.transform.position, g.pos)); bool rightSide = a > 0f; float y = h * Mathf.Lerp(0.36f, 0.52f, Mathf.InverseLerp(20f, 180f, Mathf.Abs(a))), x = rightSide ? w - 20f : 20f, b = 0.65f + 0.35f * Mathf.Sin(Time.time * 7f);
                var m = GUI.matrix; GUIUtility.RotateAroundPivot(rightSide ? 0f : 180f, new Vector2(x, y) * UiScale); GUI.color = new Color(1f, 0.3f, 0.25f, b); if (ringTex != null) GUI.DrawTexture(new Rect(x - 15f, y - 21f, 30f, 42f), ringTex); GUI.matrix = m; GUI.color = Color.white;
            }
            if (bigT > 0f && sayT <= 0f) { big.fontSize = bigText.Length > 17 ? 26 : 32; Label(new Rect(0f, h * 0.235f, w, 44f), bigText, big, new Color(0.75f, 1f, 0.85f), Mathf.Clamp01(bigT * 2f) * Mathf.Clamp01((2.6f - bigT) * 5f)); }
            if (tipT > 0f) Label(new Rect(20f, h * (sideOn ? w > h ? 0.80f : gloomOn ? 0.395f : 0.68f : 0.60f) - 12f, w - 40f, 74f), tip, mid, new Color(1f, 1f, 0.85f), Mathf.Clamp01(tipT * 2f));
        }
        /// <summary>Small round signs for the nearest things worth going to: over the thing itself when it is in the picture, else at the edge, with how far it is.</summary>
        void Markers(float w, float h)
        {
            if (mode == Mode.Rescue) return; Vector3 me = Me; Pick gun = null; float best = 420f; if (!arms.Full) foreach (var p in picks) { if (p.kind != PickKind.Gun || p.gone || p.carried || arms.Holds(p.gun)) continue; float d = Vector3.Distance(p.pos, me); if (d < best) { best = d; gun = p; } }
            FindSigns(me, w, h); if (Racing || place != Place.Out) return; LifeSigns(me, w, h); DoorSign(me, w, h); GoalSign(me, w, h); SurSigns(me, w, h); TalkSigns(me, w, h);
            if (gun != null && !arms.HasGun) Sign(gun.pos, me, new Color(0.16f, 0.36f, 0.62f, 0.92f), GI(gun.gun), null, w, h);
            if (drop == DropState.Warn || drop == DropState.Fight || drop == DropState.Win && crate != null && Vector3.Distance(me, dropAt) < 220f || calling || cameToYou && save.dropsWon == 0) ShipSign(dropAt + Vector3.up * 4f, me, w, h, 16f); GuideSign(me, w, h);
        }
        /// <summary>Landings and supply ships have their own picture, never the red "!".</summary>
        void ShipSign(Vector3 at, Vector3 me, float w, float h, float close) { signIcon = TheShip; Sign(at, me, Color.white, -1, "", w, h, close); signIcon = -1; }
        void Sign(Vector3 at, Vector3 me, Color c, int icon, string word, float w, float h, float close = 16f)
        {
            float far = Vector3.Distance(at, me); if (far < close) return; Vector3 v = cam.WorldToViewportPoint(at); float x, y, top = HeartsY + 100f, low = h - 345f; if (v.z < 0f) { v.x = 1f - v.x; v.y = 0f; } x = v.x * w; y = (1f - v.y) * h; if (v.z < 0f) x = x > w * 0.5f ? w : 0f;
            x = Mathf.Clamp(x, 27f, w - 27f); y = Mathf.Clamp(y, top, Mathf.Max(top + 40f, low)); if (signIcon < -1) { if (signIcon == -2) StoryMark(new Vector2(x, y), 17f); else if (signIcon == -3) LevelIcon(new Vector2(x, y), 15f, StoryLevel); else GuideMark(new Vector2(x, y), 15f); button.fontSize = 11; Label(new Rect(x - 30f, y + 17f, 60f, 16f), $"{far:0} m", button, Color.white, 0.9f); return; }
            // Everything that is not the story is small, white and quiet (only the rings of a race stay big).
            if (!Racing) { TouchHud.Disc(x, y, 12f, new Color(1f, 1f, 1f, 0.78f), new Color(1f, 1f, 1f, 0.3f)); if (signIcon >= 0) GoalIcon(signIcon, new Vector2(x, y), 20f, 0.9f); else if (icon >= 0) Icon(icon, new Vector2(x, y), 21f); else { button.fontSize = 14; Plain(new Rect(x - 20f, y - 14f, 40f, 27f), word == "!" ? "?" : word, button, new Color(0.1f, 0.18f, 0.28f)); } button.fontSize = 10; Label(new Rect(x - 30f, y + 11f, 60f, 15f), $"{far:0} m", button, Color.white, 0.7f); return; }
            TouchHud.Disc(x, y, 17f, c, new Color(1f, 1f, 1f, 0.95f)); if (signIcon >= 0) { GoalIcon(signIcon, new Vector2(x, y), 27f); button.fontSize = 11; Label(new Rect(x - 30f, y + 16f, 60f, 16f), $"{far:0} m", button, Color.white, 0.9f); return; } if (icon >= 0) Icon(icon, new Vector2(x, y), 29f); else { button.fontSize = 20; Label(new Rect(x - 17f, y - 14f, 34f, 28f), word, button, Color.white); } button.fontSize = 11; Label(new Rect(x - 30f, y + 16f, 60f, 16f), $"{far:0} m", button, Color.white, 0.9f);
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
            heart.Apply(); soft = new Texture2D(64, 64, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave }; for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) soft.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(32.5f - Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), Vector2.one * 32f)))); soft.Apply();
            for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) disc.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(31f - Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), Vector2.one * 32f)))); disc.Apply(true);
        }

        /// <summary>Words with a dark edge. The colour goes in through contentColor: changing the style's own colour now and then left white smudges.</summary>
        void Label(Rect r, string s, GUIStyle st, Color c, float a = 1f) { a *= TouchHud.Fade; st.normal.textColor = Color.white; GUI.contentColor = new Color(0f, 0.04f, 0.1f, 0.75f * a); for (int i = 0; i < 4; i++) GUI.Label(new Rect(r.x + (i < 2 ? -1.3f : 1.3f), r.y + (i % 2 == 0 ? -1.3f : 1.6f), r.width, r.height), s, st); c.a = a; GUI.contentColor = c; GUI.Label(r, s, st); GUI.contentColor = Color.white; }

        void OnGUI()
        {
            if (heart == null || goldFilm || Movies.MovieNight.On && film == null) return; float s = UiScale; GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f)); float w = W, h = H;
            if (big == null) { big = new GUIStyle(GUI.skin.label) { fontSize = 34, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }; mid = new GUIStyle(big) { fontSize = 17, wordWrap = true }; small = new GUIStyle(big) { fontSize = 13, alignment = TextAnchor.MiddleLeft }; button = new GUIStyle(big) { fontSize = 14 }; words = new GUIStyle(big) { fontSize = 14, alignment = TextAnchor.UpperLeft, wordWrap = true, padding = new RectOffset(0, 0, 0, 0) }; note = new GUIStyle(words) { fontStyle = FontStyle.Normal }; }
            if (scene > 0f || glance > 0f) { if (!paused) { SceneHud(w, h); SongHud(w, h); SkipHud(w, h); } SqueezeHud(w, h); Black(w, h); return; }
            if (noteOpen) { NotePage(w, h); return; } if (featherOpen) { FeatherPage(w, h); return; } if (diffOpen) { DifficultyPage(w, h); return; } if (drawOpen >= 0) { DrawingPage(w, h); return; } if (results) { ResultsPage(w, h); return; } if (trailPage > 0 && inBlack == null) { TrailPage(w, h); Black(w, h); return; } if (paused) { PauseScreen(w, h); return; }
            if (scopeOn && !paused) ScopeHud(w, h);
            for (int i = 0; i < maxHearts; i++) { bool full = i < hearts; float k = heartShake > 0f ? Mathf.Sin(heartShake * 60f) * 2.5f : 0f; GUI.color = full ? new Color(1f, 0.27f, 0.38f) : new Color(0.18f, 0.27f, 0.42f, 0.85f); GUI.DrawTexture(new Rect(14f + i * 33f + k, HeartsY, 34f, 34f), heart); if (halfGone && i == hearts - 1) { GUI.color = new Color(0.18f, 0.27f, 0.42f, 1f); GUI.DrawTextureWithTexCoords(new Rect(31f + i * 33f + k, HeartsY, 17f, 34f), heart, new Rect(0.5f, 0f, 0.5f, 1f)); } }
            ZHud(w, h); SoulHud(); if (ride == null && !sideOn && !shaftOn && place != Place.House && !riverOn && place != Place.Ceibah) Compass(); if (gunner == null && ride == null && !WalkerFights) GoalText();
            GUI.color = Color.white; MothHud();
            // Pause.
            TouchHud.Disc(PauseAt.x, PauseAt.y, 29f, new Color(1f, 0.80f, 0.28f, 0.97f), new Color(1f, 1f, 1f, 1f)); GUI.color = new Color(0.13f, 0.12f, 0.08f); GUI.DrawTexture(new Rect(PauseAt.x - 9f, PauseAt.y - 11f, 6.5f, 22f), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(PauseAt.x + 2.5f, PauseAt.y - 11f, 6.5f, 22f), Texture2D.whiteTexture); GUI.color = Color.white; button.fontSize = 11; Label(new Rect(PauseAt.x - 36f, PauseAt.y + 28f, 72f, 18f), "PAUSE", button, Color.white);
            if (WebPilot.Active || Application.isEditor) Label(new Rect(10f, h - 18f, 300f, 16f), testKeys ? $"{fps:0} fps  {beasts.Count}c {AliveGreys}g {drop} {(int)save.runTime}s {(bot ? botGoal : "")}" : $"{fps:0} fps", new GUIStyle(small) { fontSize = 11, alignment = TextAnchor.MiddleLeft }, Color.white, 0.75f);
            if (!paused)
            {
                if (calmT > 0f) TouchHud.Fade = Mathf.Clamp01((CalmLong - 0.3f - calmT) / 0.9f); if (input.StickOn) TouchHud.Stick(new Vector2(input.StickFrom.x / s, h - input.StickFrom.y / s), new Vector2(input.StickNow.x / s, h - input.StickNow.y / s), input.stickRadius, true); else TouchHud.Stick(StickHome, StickHome, input.stickRadius, false);
                if (calmT <= 0f) Round(FireAt, FireR, course == Course.Catch ? "BEAM" : "FIRE", course == Course.Catch ? new Color(0.16f, 0.62f, 0.85f) : new Color(0.93f, 0.38f, 0.17f), input.Fire, 20); bool foot = mode == Mode.Walk || mode == Mode.Rescue; if (gunner == null) Round(MainAt, SmallR, foot && (ride == null || ride.kind == RideKind.Slide) ? "JUMP" : ReedsOn ? "FLAP" : waveS == Wave_.Fly || shaftOn || riverOn || ceFly ? "SPIN" : "BOOST", foot && (ride == null || ride.kind == RideKind.Slide) ? new Color(0.25f, 0.55f, 0.92f) : new Color(0.88f, 0.65f, 0.2f), input.Main, 14); if (CanStop && calmT <= 0f) Round(StopAt, SmallR, Hovering ? "GO" : "STOP", Hovering ? new Color(0.27f, 0.7f, 0.4f) : new Color(0.16f, 0.58f, 0.68f), false, 14); if (ScopeShown && calmT <= 0f) Round(ScopeAt, 29f, scopeOn ? "BACK" : "SCOPE", new Color(0.93f, 0.55f, 0.18f), false, 12); if (CanDash) Round(TurboAt, TurboR, "DASH", new Color(0.95f, 0.72f, 0.16f), Dashing, 12); if (CanRoll) Round(TurboAt, TurboR, "ROLL", new Color(0.88f, 0.65f, 0.2f), Rolling, 12); if (CanTurbo && !scopeOn) Round(TurboAt, TurboR, "TURBO", new Color(0.88f, 0.65f, 0.2f), Turbo, 11); TouchHud.Fade = 1f; if (ActionShown && calmT <= 0f) Round(ActionAt, SmallR, gunner != null ? "OFF" : foot ? "FLY" : "LAND", foot ? new Color(0.62f, 0.4f, 0.92f) : new Color(0.27f, 0.7f, 0.4f), false, 14);
            }
            if (!paused) { if (ride == null) { if (gunner == null) Markers(w, h); if (calmT <= 0f) FightHud(w, h); } else RideHud(w, h); BirdHud(w, h); CampHud(w, h); if (ride == null) { ThingHud(); FrogHud(); if (calmT <= 0f) ItemHud(); } RaceHud(w); BeatHud(w, h); HordeHud(w); SideHud(w, h); WoodsHud(w, h); NestHud(w, h); CatchHud(w, h);  }
            if (nameT > 0f && !BirdFights && bigT <= 0f && !paused && sayT <= 0f) { float a = Mathf.Clamp01(nameT * 1.5f) * Mathf.Clamp01(((nameBig ? 4.2f : 2.4f) - nameT) * 3f); big.fontSize = nameBig ? 34 : 23; Label(new Rect(0f, h * 0.19f, w, 44f), areaName, big, new Color(1f, 0.95f, 0.8f), a); Label(new Rect(0f, h * 0.19f + (nameBig ? 40f : 31f), w, 26f), areaLine, mid, new Color(0.85f, 0.95f, 1f), a); }
            if (toastT > 0f && !paused) Label(new Rect(20f, sayT > 0f ? TalkBox.yMax + 8f : h * 0.31f, w - 40f, 44f), toast, mid, Color.white, Mathf.Clamp01(toastT * 2f));
            if (false && playT > 1.4f && playT < 10f && !paused && tipT <= 0f && sayT <= 0f) Label(new Rect(20f, h * 0.60f, w - 40f, 60f), "Left thumb moves · drag on the right to look\nFLY calls Nyx, any time, even in mid-air", mid, new Color(1f, 1f, 0.9f), Mathf.Clamp01(10f - playT));
            if (sim.Wind > 0.05f && mode == Mode.Fly) Label(new Rect(0f, h * 0.36f, w, 26f), "The wind turns you back", mid, Color.white);
            GoldFlash(w, h); LookFlash(w, h); RestHud(); HouseHud(); TalkHud(); if (!paused) TeachHud(w, h); Black(w, h);
        }

        void Round(Vector2 at, float r, string words, Color c, bool held, int size) { c.a = held ? 1f : 0.86f; TouchHud.Disc(at.x, at.y, r * (held ? 0.94f : 1f), c, new Color(1f, 1f, 1f, 0.95f)); button.fontSize = size; Label(new Rect(at.x - r, at.y - 14f, r * 2f, 28f), words, button, Color.white); }

        void Black(float w, float h) { if (black <= 0f) return; GUI.color = new Color(0f, 0f, 0f, Mathf.Clamp01(black)); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; }
        bool Btn(float x, float y, string words, Color c) { var r = new Rect(x - 130f, y, 260f, 48f); GUI.color = c; GUI.DrawTexture(new Rect(r.x + 24f, r.y, r.width - 48f, r.height), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(r.x, r.y, 48f, 48f), disc); GUI.DrawTexture(new Rect(r.xMax - 48f, r.y, 48f, 48f), disc); GUI.color = Color.white; button.fontSize = 17; Label(r, words, button, Color.white); return GUI.Button(r, GUIContent.none, GUIStyle.none); }
    }
}
