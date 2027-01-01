using FlexNyx.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The main menu over the live title scene: Continue, Story with three save spots, Outfits, Settings, and in the test version the old list of levels.
    /// Play Together, Nyx's Dream and Infinite Flight will go under Outfits when they are built; nothing here says so.
    /// </summary>
    public partial class TitleScreen
    {
        enum Page { Main, Story, Spot, Sure, Hard, Outfits, Settings, Movies } Page page; float pageT; int spotNow; bool sureDelete, outfitFlex; int outfitPage; float spin; string buying = ""; float buyT;
        const string Forest = "Test_Realm"; Font gold; GUIStyle big, mid, note, tag; Texture2D bar, disc, wing; float W, H, S, Top;

        void Go(Page p) { page = p; pageT = 0f; fx.Play("Pop", 0.4f); }
        /// <summary>One step back; the first page goes back to the title.</summary>
        void Back()
        {
            if (page == Page.Main) { step = Step.Title; t = 9f; fx.Play("Pop", 0.4f); return; } Go(page == Page.Spot || page == Page.Hard && GameState.Look(spotNow) == null ? Page.Story : page == Page.Sure || page == Page.Hard ? Page.Spot : Page.Main);
        }

        // ---------------------------------------------------------------- the look: gold with a dark edge, like the letters

        void Styles()
        {
            if (big != null) return; gold = Resources.Load<Font>("Realm/Cinzel"); GUIStyle St(Font f, int size, TextAnchor a, bool wrap = false) => new GUIStyle(GUI.skin.label) { font = f, fontSize = size, fontStyle = f == null ? FontStyle.Bold : FontStyle.Normal, alignment = a, wordWrap = wrap, padding = new RectOffset(0, 0, 0, 0) }; big = St(gold, 26, TextAnchor.MiddleCenter); mid = St(null, 16, TextAnchor.MiddleLeft); note = St(null, 13, TextAnchor.MiddleLeft, true); tag = St(gold, 22, TextAnchor.MiddleCenter);
            bar = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int i = 0; i < 64; i++) { float v = i / 63f; bar.SetPixel(0, i, v > 0.52f ? Color.Lerp(new Color(1f, 0.80f, 0.42f), new Color(1f, 0.95f, 0.74f), (v - 0.52f) / 0.48f) : Color.Lerp(new Color(0.80f, 0.47f, 0.16f), new Color(1f, 0.74f, 0.32f), v / 0.52f)); } bar.Apply();
        }
        static readonly Color Ink = new Color(0.16f, 0.08f, 0.10f), Cream = new Color(1f, 0.95f, 0.80f), Dark = new Color(0.10f, 0.07f, 0.18f, 0.84f);
        void Box(Rect r, Color c, float round) => GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, c, 0f, Mathf.Min(round, r.height * 0.5f));
        void Words(Rect r, string s, GUIStyle st, Color c) { st.normal.textColor = Color.white; GUI.contentColor = new Color(0.08f, 0.03f, 0.10f, 0.8f * c.a); GUI.Label(new Rect(r.x + 1f, r.y + 1.6f, r.width, r.height), s, st); GUI.contentColor = c; GUI.Label(r, s, st); GUI.contentColor = Color.white; }
        void Flat(Rect r, string s, GUIStyle st, Color c) { st.normal.textColor = Color.white; GUI.contentColor = c; GUI.Label(r, s, st); GUI.contentColor = Color.white; }
        bool Tap(Rect r) => GUI.Button(r, GUIContent.none, GUIStyle.none) && pageT > 0.25f && step == Step.Menu;
        /// <summary>A gold button; plain = a dark one with a gold edge. Each slides in a little after the one above it.</summary>
        bool Gold(Rect r, string s, int size = 24, bool plain = false, int order = 0)
        {
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((pageT - 0.05f * order) / 0.28f)); r.x += (1f - k) * (Wide ? -W * 0.5f : W); Box(new Rect(r.x - 3f, r.y - 2f, r.width + 6f, r.height + 6f), new Color(0.10f, 0.04f, 0.10f, 0.75f), 40f); if (plain) { Box(r, new Color(0.93f, 0.68f, 0.32f), 40f); Box(new Rect(r.x + 2f, r.y + 2f, r.width - 4f, r.height - 4f), new Color(0.17f, 0.11f, 0.28f), 40f); }
            else { GUI.DrawTexture(r, bar, ScaleMode.StretchToFill, true, 0f, Color.white, 0f, r.height * 0.5f); Box(new Rect(r.x + r.height * 0.3f, r.y + 4f, r.width - r.height * 0.6f, 5f), new Color(1f, 1f, 0.95f, 0.55f), 4f); }
            tag.fontSize = size; if (plain) Words(r, s, tag, Cream); else Flat(r, s, tag, Ink); return Tap(r);
        }

        // ---------------------------------------------------------------- the screen

        void OnGUI()
        {
            Styles(); if (step == Step.Film) {
#if !UNITY_WEBGL || UNITY_EDITOR
                film?.Draw();
#endif
                return; } if (WebPilot.ShowLevels) return; S = Wide ? Mathf.Min(Screen.height / 400f, Screen.width / 760f) : Mathf.Min(Screen.width / 400f, Screen.height / 720f); GUI.matrix = Matrix4x4.Scale(new Vector3(S, S, 1f)); W = Screen.width / S; H = Screen.height / S; Top = safeTop / S; if (Event.current.type == EventType.Repaint) pageT += Mathf.Min(Time.unscaledDeltaTime, 0.05f); if (buyT > 0f) buyT -= Time.unscaledDeltaTime * 0.5f;
            if (step == Step.Title && t > 2.4f) { float a = Mathf.Clamp01((t - 2.4f) / 0.8f) * (0.72f + 0.28f * Mathf.Sin(Time.unscaledTime * 2.1f)); tag.fontSize = 22; float u = Wide ? W * 0.275f : W * 0.5f; Words(new Rect(u - 180f, Wide ? H * 0.86f : H * 0.925f - 20f, 360f, 40f), "TAP TO START", tag, new Color(1f, 0.96f, 0.86f, a)); }
            if (step == Step.Menu && menuK > 0.35f) switch (page) { case Page.Main: MainPage(); break; case Page.Story: StoryPage(); break; case Page.Spot: SpotPage(); break; case Page.Sure: SurePage(); break; case Page.Hard: HardPage(); break; case Page.Outfits: LooksPage(); break; case Page.Settings: SettingsPage(); break; case Page.Movies: MoviesPage(); break; }
            if (black > 0f) { GUI.color = new Color(0f, 0f, 0f, black); GUI.DrawTexture(new Rect(0f, 0f, W, H), Texture2D.whiteTexture); GUI.color = Color.white; }
        }

        float Mid_ => Wide ? W * 0.27f : W * 0.5f; float Wid => Wide ? Mathf.Min(W * 0.46f, 380f) : Mathf.Min(W - 48f, 380f);
        void MainPage()
        {
            bool any = GameState.AnySave; int n = any ? 5 : 3; float bh = Wide ? n > 4 ? 42f : 50f : n > 4 ? 54f : 60f, gap = Wide ? n > 4 ? 8f : 11f : n > 4 ? 12f : 15f, x = Mid_ - Wid * 0.5f, y = Wide ? H * 0.34f : H - 74f - n * (bh + gap) - (H - 720f) * 0.18f; int k = 0;
            if (any) { if (Gold(new Rect(x, y, Wid, bh), "CONTINUE", 27, false, k++)) Continue(); y += bh + gap; } if (Gold(new Rect(x, y, Wid, bh), "STORY", any ? 23 : 27, any, k++)) Go(Page.Story); y += bh + gap; if (any) { if (Gold(new Rect(x, y, Wid, bh), "OUTFITS", 23, true, k++)) { outfitPage = 0; spin = 0f; Go(Page.Outfits); } y += bh + gap; } if (Gold(new Rect(x, y, Wid, bh), "MOVIES", 23, true, k++)) Go(Page.Movies); y += bh + gap; if (Gold(new Rect(x, y, Wid, bh), "SETTINGS", 23, true, k++)) Go(Page.Settings);
            if (RealmLevel.DoorsOpenForTesting) { var r = new Rect(W - 116f, H - 38f, 104f, 28f); Box(r, new Color(0.1f, 0.08f, 0.16f, 0.7f), 14f); note.alignment = TextAnchor.MiddleCenter; Flat(r, "Test levels", note, new Color(0.8f, 0.8f, 0.9f)); note.alignment = TextAnchor.MiddleLeft; if (Tap(r)) { fx.Play("Pop", 0.4f); WebPilot.ShowLevels = true; } r.x -= 112f; Box(r, new Color(0.1f, 0.08f, 0.16f, 0.7f), 14f); note.alignment = TextAnchor.MiddleCenter; Flat(r, "Owl movies", note, new Color(0.8f, 0.8f, 0.9f)); note.alignment = TextAnchor.MiddleLeft; if (Tap(r)) { fx.Play("Pop", 0.4f); StoryFlow.Watch("owls", SceneManager.GetActiveScene().name); } }
            BackButton();
        }
        void BackButton() { var r = new Rect(14f, Mathf.Max(14f, Top + 8f), 50f, 50f); TouchHud.Disc(r.center.x, r.center.y, 23f, new Color(0.17f, 0.11f, 0.28f, 0.92f), new Color(0.93f, 0.68f, 0.32f)); tag.fontSize = 26; Flat(new Rect(r.x - 1f, r.y - 2f, r.width, r.height), "<", tag, Cream); if (Tap(r)) Back(); }
        /// <summary>A dark sheet behind a page, with its name. Returns the room inside.</summary>
        Rect Sheet(string name, float high = 0f)
        {
            float top = Mathf.Max(14f, Top + 8f), y0 = Wide ? 14f : high > 0f ? H - high : top + 62f; var r = Wide ? new Rect(12f, 10f, W * 0.56f, H - 20f) : new Rect(12f, y0, W - 24f, H - y0 - 16f); float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(pageT / 0.25f)); r.y += (1f - k) * 60f; Box(new Rect(r.x - 2f, r.y - 2f, r.width + 4f, r.height + 4f), new Color(0.93f, 0.68f, 0.32f, 0.9f * k), 22f); Box(r, new Color(0.10f, 0.07f, 0.18f, 0.93f * k), 20f); big.fontSize = 25; Words(new Rect(r.x + (Wide ? 56f : 0f), r.y + 10f, r.width - (Wide ? 56f : 0f), 36f), name, big, new Color(1f, 0.86f, 0.5f, k)); BackButton(); return new Rect(r.x + 16f, r.y + 58f, r.width - 32f, r.height - 72f);
        }

        // ---------------------------------------------------------------- Story: three save spots

        static string Clock_(double s) { int m = (int)(s / 60.0); return m < 1 ? "just started" : m < 60 ? m + " min" : $"{m / 60} h {m % 60:00} min"; }
        static double Played(SaveData d) { double a = 0; foreach (var r in d.realms) a += r.runTime; return System.Math.Max(a, d.playSeconds); }
        void SpotRow(Rect r, int i, bool alone = false)
        {
            var d = GameState.Look(i); bool last = d != null && i == GameState.Slot; Box(new Rect(r.x - 2f, r.y - 2f, r.width + 4f, r.height + 4f), last ? new Color(1f, 0.82f, 0.42f) : new Color(0.55f, 0.42f, 0.62f, 0.8f), 18f); Box(r, d != null ? new Color(0.20f, 0.14f, 0.32f) : new Color(0.13f, 0.10f, 0.21f), 16f); float q = Mathf.Min(r.height - 20f, 74f); var p = new Vector2(r.x + 14f + q * 0.5f, r.center.y); Emblem(p, q, d != null);
            float x = r.x + q + 28f, w = r.xMax - x - 10f; if (d == null) { big.fontSize = 23; big.alignment = TextAnchor.MiddleLeft; Words(new Rect(x, r.y, w, r.height), "NEW GAME", big, Cream); big.alignment = TextAnchor.MiddleCenter; return; }
            int done = -1; foreach (var m in d.realms) if (m.id == "earth") done = m.percent; string how = d.settings.difficulty == "easy" ? "Easy" : d.settings.difficulty == "hard" ? "Hard" : "Normal"; big.fontSize = 22; big.alignment = TextAnchor.MiddleLeft; Words(new Rect(x, r.center.y - 34f, w, 30f), "EARTH", big, Cream); big.alignment = TextAnchor.MiddleCenter; if (done >= 0) { mid.fontSize = 19; mid.alignment = TextAnchor.MiddleRight; Flat(new Rect(x, r.center.y - 34f, w - 4f, 30f), done + "%", mid, new Color(1f, 0.86f, 0.5f)); mid.alignment = TextAnchor.MiddleLeft; }
            note.fontSize = 13; note.wordWrap = false; Flat(new Rect(x, r.center.y - 2f, w, 18f), Clock_(Played(d)) + "   ·   " + how, note, new Color(0.86f, 0.82f, 0.95f)); if (done >= 0) { var l = new Rect(x, r.center.y + 23f, w - 4f, 7f); Box(l, new Color(0.07f, 0.05f, 0.12f), 4f); if (done > 0) Box(new Rect(l.x, l.y, Mathf.Max(7f, l.width * done / 100f), l.height), new Color(1f, 0.76f, 0.34f), 4f); } note.wordWrap = true;
        }
        /// <summary>A small picture of the world: the moon over the forest hills.</summary>
        void Emblem(Vector2 p, float size, bool used)
        {
            if (disc == null)
            {
                const int N = 96; disc = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
                { float u = (x + 0.5f) / N * 2f - 1f, v = (y + 0.5f) / N * 2f - 1f, r = Mathf.Sqrt(u * u + v * v); Color c = Color.Lerp(new Color(0.95f, 0.55f, 0.42f), new Color(0.24f, 0.18f, 0.48f), Mathf.InverseLerp(-0.3f, 0.8f, v)); float m = Vector2.Distance(new Vector2(u, v), new Vector2(0.22f, 0.36f)); c = Color.Lerp(c, new Color(1f, 0.92f, 0.72f), Mathf.Clamp01((0.30f - m) * 24f)); float far = -0.12f + 0.10f * Mathf.Abs(Mathf.Sin(u * 7f + 1f)) + 0.05f * Mathf.Sin(u * 3f), near = -0.38f + 0.12f * Mathf.Sin(u * 2.4f + 0.7f); if (v < far) c = new Color(0.18f, 0.32f, 0.34f); if (v < near) c = new Color(0.25f, 0.55f, 0.30f); if (v < near && Mathf.Abs(u - 0.18f * Mathf.Sin(v * 6f)) < 0.05f - v * 0.10f) c = new Color(0.80f, 0.62f, 0.42f); c.a = Mathf.Clamp01((0.97f - r) * 40f); disc.SetPixel(x, y, c); }
                disc.Apply();
            }
            TouchHud.Disc(p.x, p.y, size * 0.5f + 2f, new Color(0.93f, 0.68f, 0.32f, used ? 1f : 0.5f), new Color(0f, 0f, 0f, 0f)); GUI.color = used ? Color.white : new Color(0.5f, 0.45f, 0.6f, 0.55f); GUI.DrawTexture(new Rect(p.x - size * 0.5f, p.y - size * 0.5f, size, size), disc); GUI.color = Color.white;
        }
        void StoryPage()
        {
            var r = Sheet("STORY", Mathf.Min(H * 0.62f, 460f)); float gap = 14f, rh = Mathf.Min(112f, (r.height - 2f * gap) / 3f); for (int i = 0; i < GameState.Slots; i++) { var q = new Rect(r.x, r.y + i * (rh + gap), r.width, rh); SpotRow(q, i); if (Tap(q)) { spotNow = i; Go(GameState.Look(i) != null ? Page.Spot : Page.Hard); } }
        }
        void SpotPage()
        {
            if (GameState.Look(spotNow) == null) { page = Page.Story; return; } var r = Sheet("SAVE " + (spotNow + 1), Mathf.Min(H * 0.62f, 440f)); SpotRow(new Rect(r.x, r.y, r.width, 96f), spotNow); float y = r.y + 114f, bh = Wide ? 50f : 60f; if (Gold(new Rect(r.x, y, r.width, bh), "CONTINUE", 27)) { GameState.Use(spotNow); Outfits.DressAll(); Continue(); } y += bh + 16f; float half = (r.width - 14f) * 0.5f; if (Gold(new Rect(r.x, y, half, 50f), "START OVER", 17, true, 1)) { sureDelete = false; Go(Page.Sure); } if (Gold(new Rect(r.x + half + 14f, y, half, 50f), "DELETE", 17, true, 2)) { sureDelete = true; Go(Page.Sure); }
        }
        void SurePage()
        {
            var r = Sheet(sureDelete ? "DELETE?" : "START OVER?", Mathf.Min(H * 0.56f, 400f)); SpotRow(new Rect(r.x, r.y, r.width, 96f), spotNow); note.fontSize = 15; note.alignment = TextAnchor.MiddleCenter; Flat(new Rect(r.x, r.y + 104f, r.width, 48f), sureDelete ? "This save and everything in it will be gone for good." : "A new game takes this spot. Everything in this save will be gone.", note, new Color(1f, 0.90f, 0.86f)); note.alignment = TextAnchor.MiddleLeft; note.fontSize = 13; float y = r.y + 162f; if (Gold(new Rect(r.x, y, r.width, 52f), "NO, KEEP IT", 21)) Back(); y += 66f; if (Gold(new Rect(r.x, y, r.width, 46f), sureDelete ? "YES, DELETE IT" : "YES, START OVER", 17, true, 1)) { if (!sureDelete) Go(Page.Hard); else { GameState.Delete(spotNow); Outfits.DressAll(); fx.Play("Shatter", 0.4f); Go(Page.Story); } }
        }
        void HardPage()
        {
            var r = Sheet("HOW DO YOU LIKE IT?", Mathf.Min(H * 0.58f, 420f)); big.fontSize = 25; string[] id = { "easy", "normal", "hard" }; float rh = Mathf.Min(94f, (r.height - 26f) / 3f); for (int i = 0; i < 3; i++) { var q = new Rect(r.x, r.y + i * rh, r.width, 52f); if (Gold(q, Difficulty.Names[i].ToUpperInvariant(), 23, i != 1, i)) NewGame(id[i]); note.alignment = TextAnchor.MiddleCenter; Flat(new Rect(r.x, q.yMax + 4f, r.width, 20f), Difficulty.Lines[i], note, new Color(0.86f, 0.82f, 0.95f)); note.alignment = TextAnchor.MiddleLeft; } note.alignment = TextAnchor.MiddleCenter; Flat(new Rect(r.x, r.y + 3f * rh - 2f, r.width, 20f), "You can change this any time.", note, new Color(0.70f, 0.66f, 0.80f)); note.alignment = TextAnchor.MiddleLeft;
        }
        void NewGame(string difficulty) { GameState.StartNew(spotNow, difficulty); Outfits.DressAll(); fx.Play("LevelStart", 0.7f); Movies.Lullaby.Ask(() => Begin_()); }
        /// <summary>After the hum screen: the story.</summary>
        void Begin_() { Leave(() => { if (StoryFlow.Exists("intro")) StoryFlow.Play("intro", Forest); else SceneManager.LoadScene(Forest); }); }
        void Continue() { fx.Play("LevelStart", 0.7f); Leave(() => SceneManager.LoadScene(Forest)); }

        // ---------------------------------------------------------------- Outfits: the same skins as in the bag and at the mirror

        void LooksPage()
        {
            var r = Sheet("OUTFITS", H * 0.55f); note.fontSize = 13; for (int i = 0; i < 2; i++) { bool on = outfitFlex == (i == 1); var q = new Rect(r.x + i * 98f, r.y - 4f, 90f, 34f); Box(q, on ? new Color(0.93f, 0.68f, 0.32f) : new Color(0.22f, 0.16f, 0.34f), 17f); tag.fontSize = 17; Flat(q, i == 0 ? "NYX" : "FLEX", tag, on ? Ink : Cream); if (Tap(q)) { outfitFlex = i == 1; outfitPage = 0; spin = 0f; fx.Play("Pop", 0.3f); } }
            mid.alignment = TextAnchor.MiddleRight; mid.fontSize = 14; Flat(new Rect(r.xMax - 140f, r.y - 4f, 140f, 34f), GameState.Data.wallet.moths + " moths", mid, new Color(0.9f, 0.84f, 1f)); mid.alignment = TextAnchor.MiddleLeft; var c = GameState.Data.cosmetics; float y = r.y + 42f, h = r.height - 42f; int rows = Mathf.Max(2, Mathf.FloorToInt((h - 40f) / 54f)), per = rows * 2, total = 0, first = outfitPage * per; float cw = (r.width - 10f) * 0.5f;
            // Owned first, then what moths can buy.
            for (int pass = 0; pass < 2; pass++) for (int i = 0; i < (outfitFlex ? Outfits.Flex.Length : Outfits.Nyx.Length); i++)
            {
                bool have = outfitFlex ? Outfits.Has(Outfits.Flex[i]) : Outfits.Has(Outfits.Nyx[i]); int cost = outfitFlex ? 0 : Outfits.Nyx[i].moths; if (pass == 0 ? !have : have || cost <= 0) continue; int k = total++ - first; if (k < 0 || k >= per) continue; var q = new Rect(r.x + k % 2 * (cw + 10f), y + k / 2 * 54f, cw, 48f); string id = outfitFlex ? Outfits.Flex[i].id : Outfits.Nyx[i].id; bool on = id == (outfitFlex ? c.flexSkin : c.nyxSkin);
                Box(new Rect(q.x - 1.5f, q.y - 1.5f, q.width + 3f, q.height + 3f), on ? new Color(1f, 0.82f, 0.42f) : new Color(0.36f, 0.28f, 0.48f), 13f); Box(q, new Color(0.17f, 0.12f, 0.27f), 12f); TouchHud.Disc(q.x + 24f, q.center.y, 15f, outfitFlex ? Outfits.Main(Outfits.Flex[i]) : Outfits.Main(Outfits.Nyx[i]), outfitFlex ? Outfits.Flex[i].t != null && Outfits.Flex[i].t.Length > 1 ? Outfits.Hex(Outfits.Flex[i].t[1]) : new Color(0.89f, 0.66f, 0.2f) : Outfits.Hex(Outfits.Nyx[i].wing[0]));
                mid.fontSize = 14; note.fontSize = 12; note.wordWrap = false; Flat(new Rect(q.x + 46f, q.y + 5f, cw - 50f, 20f), outfitFlex ? Outfits.Flex[i].name : Outfits.Nyx[i].name, mid, Cream); Flat(new Rect(q.x + 46f, q.y + 25f, cw - 50f, 17f), on ? "Wearing it" : have ? "Tap to wear" : buying == id && buyT > 0f ? "Tap again to buy" : cost + " moths", note, on ? new Color(1f, 0.86f, 0.5f) : have || GameState.Data.wallet.moths >= cost ? new Color(0.84f, 0.80f, 0.95f) : new Color(0.55f, 0.52f, 0.62f)); note.wordWrap = true; if (!Tap(q) || on) continue;
                if (!have) { if (GameState.Data.wallet.moths < cost) { fx.Play("Ting", 0.4f); continue; } if (buying != id || buyT <= 0f) { buying = id; buyT = 4f; fx.Play("Pop", 0.4f); continue; } GameState.Data.wallet.moths -= cost; c.nyxSkins.Add(id); } if (outfitFlex) c.flexSkin = id; else c.nyxSkin = id; Outfits.DressAll(); fx.Play("Star", 0.6f); GameState.Save();
            }
            if (outfitFlex && total < 2) { note.fontSize = 14; Flat(new Rect(r.x + 4f, y + 58f, r.width - 8f, 40f), "More armor for Flex waits in the secret places.", note, new Color(0.84f, 0.80f, 0.95f)); note.fontSize = 13; } if (total > per) { bool end = first + per >= total; var q = new Rect(r.center.x - 90f, y + rows * 54f + 2f, 180f, 34f); if (Gold(q, end ? "FIRST ONES" : "MORE", 15, true)) { outfitPage = end ? 0 : outfitPage + 1; fx.Play("Pop", 0.3f); } }
        }

        // ---------------------------------------------------------------- Movies: every scene of the story, all in a row or one by one

        static float mvAt; float mvSpeed, mvFrom, mvPress; bool mvHeld;
        void Watch_(int from, bool row) { fx.Play("LevelStart", 0.5f); Leave(() => Movies.MovieNight.Begin(from, row)); }
        void MoviesPage()
        {
            var r = Sheet("MOVIES"); if (Gold(new Rect(r.x, r.y, r.width, Wide ? 42f : 52f), "PLAY ALL", 22)) Watch_(0, true); float off = Wide ? 52f : 66f; var v = new Rect(r.x, r.y + off, r.width, r.height - off); const float RowH = 46f, Head = 40f; var all = Movies.MovieNight.All; float long_ = 0f; string was = ""; foreach (var q in all) { if (q.part != was) { was = q.part; long_ += Head; } long_ += RowH; } float most = Mathf.Max(0f, long_ - v.height); var e = Event.current;
            if (e.type == EventType.MouseDown && v.Contains(e.mousePosition)) { mvHeld = true; mvPress = mvFrom = e.mousePosition.y; mvSpeed = 0f; } bool tap = e.type == EventType.MouseUp && mvHeld && Mathf.Abs(e.mousePosition.y - mvPress) < 9f && pageT > 0.3f && step == Step.Menu; if (e.type == EventType.MouseDrag && mvHeld) { float d = mvFrom - e.mousePosition.y; mvFrom = e.mousePosition.y; mvAt += d; mvSpeed = Mathf.Lerp(mvSpeed, d / Mathf.Max(0.008f, Time.unscaledDeltaTime), 0.5f); } if (e.type == EventType.MouseUp) mvHeld = false; if (e.type == EventType.ScrollWheel) mvAt += e.delta.y * 14f;
            if (e.type == EventType.Repaint && !mvHeld) { float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f); mvSpeed = Mathf.Clamp(mvSpeed, -1500f, 1500f); mvAt += mvSpeed * dt; mvSpeed *= Mathf.Exp(-4f * dt); } mvAt = Mathf.Clamp(mvAt, 0f, most); int pick = -1; GUI.BeginClip(v); float y = -mvAt; was = ""; Vector2 p = e.mousePosition;
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].part != was) { was = all[i].part; if (y > -Head && y < v.height) { tag.fontSize = 15; tag.alignment = TextAnchor.LowerLeft; Words(new Rect(6f, y, v.width - 12f, Head - 7f), was, tag, new Color(1f, 0.82f, 0.46f)); tag.alignment = TextAnchor.MiddleCenter; } y += Head; }
                if (y > -RowH && y < v.height) { var q = new Rect(0f, y, v.width - 12f, RowH - 6f); Box(q, new Color(0.20f, 0.14f, 0.32f), 13f); mid.fontSize = 16; mid.alignment = TextAnchor.MiddleLeft; Flat(new Rect(48f, q.y, q.width - 54f, q.height), all[i].name, mid, Cream); note.fontSize = 13; note.alignment = TextAnchor.MiddleCenter; Flat(new Rect(8f, q.y, 34f, q.height), (i + 1).ToString(), note, new Color(0.72f, 0.66f, 0.86f)); note.alignment = TextAnchor.MiddleLeft; if (tap && q.Contains(p) && p.y >= 0f && p.y <= v.height) pick = i; } y += RowH;
            }
            if (most > 0f) { float bh = Mathf.Max(36f, v.height * v.height / long_); Box(new Rect(v.width - 5f, (v.height - bh) * mvAt / most, 4f, bh), new Color(0.93f, 0.68f, 0.32f, 0.8f), 2f); } GUI.EndClip(); if (pick >= 0) Watch_(pick, false);
        }

        // ---------------------------------------------------------------- Settings: sound, controls and glow are for every save; difficulty belongs to the last one played

        void SettingsPage()
        {
            bool any = GameState.AnySave; var r = Sheet("SETTINGS", Mathf.Min(H * 0.70f, any ? 556f : 400f)); var s = GameState.Data.settings; var e = GameState.Data.Realm("earth"); float y = r.y, rh = Wide ? 45f : 56f; note.alignment = TextAnchor.MiddleLeft; if (any) { DifficultyCard.Row(new Rect(r.x, y, r.width, 42f)); DifficultyCard.Line(new Rect(r.x, y + 44f, r.width, 18f)); y += Wide ? 66f : 76f; }
            if (Wide) rh = Mathf.Min(rh, (r.yMax - y) / (any ? 7f : 6f));
            bool Row(string name, string now, int k) { var q = new Rect(r.x, y, r.width, rh - 9f); Box(q, new Color(0.20f, 0.14f, 0.32f), 14f); mid.fontSize = 16; Flat(new Rect(q.x + 16f, q.y, q.width, q.height), name, mid, Cream); mid.alignment = TextAnchor.MiddleRight; Flat(new Rect(q.x, q.y, q.width - 16f, q.height), now, mid, new Color(1f, 0.86f, 0.5f)); mid.alignment = TextAnchor.MiddleLeft; y += rh; if (!Tap(q)) return false; fx.Play("Pop", 0.4f); GameState.MarkDirty(); return true; }
            if (Row("Music", s.music ? "On" : "Off", 0)) s.music = !s.music; if (Row("Sounds", s.sfx ? "On" : "Off", 1)) s.sfx = !s.sfx; if (Row("Nyx's speed", e.flySpeed + 1 + " of 4", 2)) e.flySpeed = (e.flySpeed + 1) % 4; if (Row("Flex's speed", e.runSpeed + 1 + " of 4", 3)) e.runSpeed = (e.runSpeed + 1) % 4; if (Row("Glow", e.glow ? "On" : "Off", 4)) { e.glow = !e.glow; shine.Glow = e.glow; } if (Row("Lightning", e.softFlash ? "Soft glow" : "Normal", 5)) e.softFlash = !e.softFlash; if (any && Row("Your lullaby", string.IsNullOrEmpty(GameState.Data.lullaby) ? "The old song" : "Your own", 6)) Movies.Lullaby.Ask(null); if (GameState.Dirty && pageT > 0.4f) GameState.Save();
        }
    }
}
