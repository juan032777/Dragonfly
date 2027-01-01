using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The pause menu (claude/pause-menu.md, P's yes of Jan 1). First page: six ribbons, Flex and Nyx standing there in what they wear, the next step of the story and how they are doing.
    /// Every other page: back, play, and six icons at the bottom. The evening sky behind it and the two of them are seen by a camera of their own, far above the world; the game's own camera sees nothing meanwhile.
    /// Pictures: Tools/art/pause_parts.py. Music: LevelFx.PauseSong.
    /// </summary>
    public partial class RealmLevel
    {
        // tab: 0 goals, 1 map, 3 bag (bagPage 2 outfits, 3 guns). Setting it opens that page; the pause button opens the first page.
        int tab_, cluePage, goalSeg; bool home = true, settings, testOpen; int tab { get => tab_; set { tab_ = value; home = testOpen = false; } }
        static readonly string[] PageNames = { "PAUSED", "MAP", "BAG", "GUNS", "OUTFITS", "GOALS", "SETTINGS" };
        int PauseAtPage => home ? 0 : settings ? 6 : tab_ == 1 ? 1 : tab_ == 3 ? bagPage == GunsPage ? 3 : bagPage == 2 ? 4 : 2 : 5;
        void OpenHome() { home = true; settings = howOpen = testOpen = areaPage = false; mapLevel = null; }
        void OpenPage(int p)
        {
            fx.Play("Pop", 0.35f); settings = howOpen = areaPage = false; mapLevel = null; cluePage = 0; if (p == 0) { OpenHome(); return; } if (p == 6) { home = testOpen = false; settings = true; return; }
            tab = p == 1 ? 1 : p == 5 ? 0 : 3; if (p == 2) bagPage = 0; else if (p == 3) { bagPage = GunsPage; gunSel = arms.Current; } else if (p == 4) { bagPage = 2; outfitPage = 0; }
        }
        void PauseBack() { if (howOpen) howOpen = false; else if (mapLevel != null) mapLevel = null; else if (areaPage) areaPage = false; else OpenHome(); fx.Play("Pop", 0.35f); }
        void KeepPlaying() { paused = settings = howOpen = false; fx.Play("Pop", 0.4f); }
        bool InLevel => place == Place.Trail || place == Place.Beach || place == Place.River || place == Place.Woods || place == Place.Ceibah;

        // ---------------------------------------------------------------- drawing

        static Color Hx(int c, float a = 1f) => new Color((c >> 16 & 255) / 255f, (c >> 8 & 255) / 255f, (c & 255) / 255f, a);
        static readonly Color PInk = Hx(0x2a141a), PGold = Hx(0xffd983), PEdge = Hx(0xedad52), PCard = Hx(0x24183d), PLine = Hx(0x64508a), PSoft = Hx(0xd9cff0), PSel = Hx(0x3b2763), PPlate = Hx(0x1f1538), POff = Hx(0x1b1130);
        Texture2D pIcons, pRibs, pGold; GUIStyle cz; Font poppins;
        bool Tap(Rect r) => GUI.Button(r, GUIContent.none, GUIStyle.none);
        void Framed(Rect r, Color edge, Color fill, float round, float line = 2f) { Box(r, edge, round); Box(new Rect(r.x + line, r.y + line, r.width - 2f * line, r.height - 2f * line), fill, round - line); }
        /// <summary>0 map, 1 shirt, 2 flag, 3 gear, 4 back, 5 play, 6 go on.</summary>
        void PauseIcon(int i, Vector2 at, float size) { GUI.DrawTextureWithTexCoords(new Rect(at.x - size / 2f, at.y - size / 2f, size, size), pIcons, new Rect(i % 4 * 0.25f, i < 4 ? 0.5f : 0f, 0.25f, 0.5f)); }
        void PageIcon(int page, Vector2 at, float size) { switch (page) { case 1: PauseIcon(0, at, size); break; case 2: GoalIcon(7, at, size * 1.06f); break; case 3: Icon(GI(Gun.Hornet), at, size * 1.15f); break; case 4: PauseIcon(1, at, size); break; case 5: PauseIcon(2, at, size); break; default: PauseIcon(3, at, size); break; } }
        void Cz(Rect r, string s, int size, Color c, TextAnchor a = TextAnchor.MiddleCenter, bool shade = true) { cz.fontSize = size; cz.alignment = a; if (shade) Plain(new Rect(r.x, r.y + size * 0.07f, r.width, r.height), s, cz, Hx(0x2a1020, 0.85f)); Plain(r, s, cz, c); }
        void Say_(Rect r, string s, float size, Color c, TextAnchor a = TextAnchor.MiddleLeft, bool bold = true, bool wrap = false) { var st = bold ? words : note; st.fontSize = Mathf.RoundToInt(size); st.alignment = a; st.wordWrap = wrap; Plain(r, s, st, c); st.wordWrap = true; st.alignment = TextAnchor.UpperLeft; }
        bool GoldButton(Rect r, string s, int size) { float q = r.height * 0.5f; Box(new Rect(r.x, r.y + 4f, r.width, r.height), Hx(0x1a0a1a), q); GUI.DrawTexture(r, pGold, ScaleMode.StretchToFill, true, 0f, Color.white, 0f, q); Cz(r, s, size, PInk, TextAnchor.MiddleCenter, false); return Tap(r); }
        bool DarkButton(Rect r, string s, int size) { Framed(r, PEdge, Hx(0x2b1c47), r.height * 0.5f); Cz(r, s, size, Hx(0xfff2cc), TextAnchor.MiddleCenter, false); return Tap(r); }
        /// <summary>Two or more choices next to each other. Returns the one that is on now.</summary>
        int Seg(Rect r, int on, params string[] names) { Box(r, POff, r.height * 0.5f); float bw = (r.width - 8f) / names.Length; for (int i = 0; i < names.Length; i++) { var b = new Rect(r.x + 4f + i * bw, r.y + 4f, bw, r.height - 8f); if (i == on) Box(b, Hx(0xffcd6c), b.height * 0.5f); Say_(b, names[i], 16f, i == on ? PInk : PSoft, TextAnchor.MiddleCenter); if (Tap(b) && i != on) { on = i; fx.Play("Pop", 0.3f); } } return on; }

        void PauseScreen(float w, float h)
        {
            if (pIcons == null)
            {
                pIcons = Resources.Load<Texture2D>("Realm/PauseIcons"); pRibs = Resources.Load<Texture2D>("Realm/PauseRibbons"); poppins = Resources.Load<Font>("Movies/Poppins-Medium"); cz = new GUIStyle(words) { font = Resources.Load<Font>("Realm/Cinzel"), fontStyle = FontStyle.Normal, wordWrap = false };
                pGold = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; for (int i = 0; i < 64; i++) { float v = 1f - i / 63f; pGold.SetPixel(0, i, v < 0.46f ? Color.Lerp(Hx(0xfff2bd), Hx(0xffce6b), v / 0.46f) : v < 0.5f ? Color.Lerp(Hx(0xffce6b), Hx(0xffbd52), (v - 0.46f) / 0.04f) : Color.Lerp(Hx(0xffbd52), Hx(0xcc7829), (v - 0.5f) / 0.5f)); } pGold.Apply();
            }
            // The pages' words in the font of the pictures; the game's own signs keep theirs.
            words.font = note.font = button.font = mid.font = poppins; var was = words.fontStyle; words.fontStyle = button.fontStyle = FontStyle.Normal; if (Reports) ReportGone(); if (home) PauseHome(w, h); else PausePage(w, h); words.font = note.font = button.font = mid.font = null; words.fontStyle = button.fontStyle = was;
        }

        // ---------------------------------------------------------------- the first page

        struct PauseSpot_ { public float top, ribY, ribStep, ribH, flexX, feet, flexH, nyxX, nyxY, nyxL, cardX, cardY, cardW; }
        PauseSpot_ PauseSpots(float w, float h)
        {
            var s = new PauseSpot_(); s.top = Top; if (Wide) { s.ribY = 84f; s.ribStep = (h - 96f) / 6f; s.ribH = Mathf.Min(64f, s.ribStep * 0.86f); s.cardW = Mathf.Min(360f, w * 0.36f); s.cardX = w - 26f - s.cardW; s.cardY = 92f; s.feet = h - 46f; s.flexH = 452f; s.flexX = s.cardX - 124f; s.nyxX = Mathf.Min(s.ribH * 3.9f + 170f, s.flexX - 150f); s.nyxY = 158f; s.nyxL = Mathf.Min(250f, 205f + (w - 996f) * 0.25f); return s; }
            s.cardX = 16f; s.cardW = w - 32f; s.cardY = h - 262f; s.ribY = s.top + 122f; s.ribStep = Mathf.Min(74f, (s.cardY - 12f - s.ribY) / 6f); s.ribH = s.ribStep * 0.81f; s.feet = s.cardY - 22f; s.flexH = Mathf.Min(440f, s.feet - s.top - 150f); s.flexX = w * 0.74f; s.nyxX = w * 0.72f; s.nyxY = s.top + 106f; s.nyxL = 200f; return s;
        }
        float homeT;
        /// <summary>The next step of the story in a few words.</summary>
        string NextStep()
        {
            if (InLevel) return "Finish this level"; if (place == Place.Out && StoryGoal == 100) return "Something moved by the path"; int f = Following; if (f < 0) return StoryIsDoors ? TrailBeaten ? "Go to the driftwood doors" : "Go to the carved doors" : "The forest is safe"; if (f == TheShip && save.shipDown) return "Board the ship"; return GoalNames[f] + (GoalOf(f) > 1 ? $" {GoalNow(f)}/{GoalOf(f)}" : "");
        }
        string PlaceNow { get { string s = place != Place.Out ? PlaceLine() : ""; return s != "" ? s : here != null ? here.name : "The island"; } }
        static string Played_(double s) { int m = (int)(s / 60.0); return m < 60 ? m + " min" : $"{m / 60} h {m % 60} min"; }
        bool NewLooks => GameState.Data.cosmetics.nyxSkins.Count + GameState.Data.cosmetics.flexSkins.Count > GameState.Data.cosmetics.looksSeen;

        void PauseHome(float w, float h)
        {
            var s = PauseSpots(w, h); if (Event.current.type == EventType.Repaint) homeT += Time.unscaledDeltaTime; float left = Wide ? 46f : 23f;
            Cz(new Rect(left, s.top - 6f, 300f, 46f), "PAUSED", 38, PGold, TextAnchor.MiddleLeft); if (Wide) Say_(new Rect(left + 190f, s.top + 1f, 330f, 40f), PlaceNow, 17f, Color.white); else Say_(new Rect(left, s.top + 38f, 250f, 26f), PlaceNow, 17f, Color.white);
            if (DoorsOpenForTesting || Reports) { var t = new Rect(w - (Wide ? 92f : 84f), s.top + 2f, 66f, 34f); Framed(t, Hx(0xb9a9d8), Hx(0x120c24), 17f, 1.5f); Say_(t, "Test", 14f, PSoft, TextAnchor.MiddleCenter); if (Tap(t)) { fx.Play("Pop", 0.35f); home = settings = howOpen = false; testOpen = true; return; } }
            for (int i = 0; i < 6; i++)
            {
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((homeT - i * 0.035f) / 0.2f)), rw = s.ribH * (i == 0 ? 226f : 200f) / 52f, y = s.ribY + i * s.ribStep, x = -(1f - k) * rw; GUI.color = Color.white; GUI.DrawTextureWithTexCoords(new Rect(x, y, rw, s.ribH * 56f / 52f), pRibs, i == 0 ? new Rect(0f, 0.5172f, 1f, 0.4828f) : new Rect(0f, 1f - 115f / 116f, 200f / 226f, 0.4828f));
                float pad = Wide ? 26f : 0f, q = s.ribH / 52f; PageIcon(i + 1, new Vector2(x + 33f * q + pad, y + s.ribH * 0.5f), 38f * q); Cz(new Rect(x + 63f * q + pad, y, rw, s.ribH), PageNames[i + 1], Mathf.RoundToInt((Wide ? 16f : 17f) * q), i == 0 ? PInk : Hx(0xfff2cc), TextAnchor.MiddleLeft, false); if (i == 3 && NewLooks) TouchHud.Disc(x + rw - 15f * q, y + s.ribH * 0.5f, 7f, Hx(0xe02a22), Color.white); if (Tap(new Rect(0f, y - 3f, rw, s.ribStep - 1f))) { OpenPage(i + 1); return; }
            }
            float cx = s.cardX, cw = s.cardW, cy = s.cardY; var r = new Rect(cx, cy, cw, 52f); Framed(r, PEdge, Hx(0x2b1c47), 18f); RedMark(new Vector2(cx + 30f, r.center.y), 15f); string next = NextStep(); Say_(new Rect(cx + 58f, r.y, cw - 68f, r.height), next, next.Length > 28 && cw < 380f ? 14f : 16f, Color.white); if (Tap(r)) { OpenPage(1); return; } cy += 60f;
            float pw = (cw - 8f) * 0.5f; var f = new Rect(cx, cy, pw, 64f); Framed(f, PEdge, PPlate, 18f); Cz(new Rect(f.x + 15f, f.y + 8f, pw, 22f), "FLEX", 18, PGold, TextAnchor.MiddleLeft, false); float hs = Mathf.Min(23f, (pw - 28f) / maxHearts); for (int i = 0; i < maxHearts; i++) { var a = new Rect(f.x + 14f + i * hs, f.y + 33f, hs, hs); bool half = halfGone && i == hearts - 1; GUI.color = i < hearts && !half ? Hx(0xff4d5e) : Hx(0x4a3a6b); GUI.DrawTexture(a, heart); if (half) { GUI.color = Hx(0xff4d5e); GUI.DrawTextureWithTexCoords(new Rect(a.x, a.y, hs * 0.5f, hs), heart, new Rect(0f, 0f, 0.5f, 1f)); } } GUI.color = Color.white;
            var n = new Rect(cx + pw + 8f, cy, pw, 64f); Framed(n, PEdge, PPlate, 18f); Cz(new Rect(n.x + 15f, n.y + 8f, pw, 22f), "NYX", 18, PGold, TextAnchor.MiddleLeft, false); var g = new Rect(n.x + 15f, n.y + 38f, pw - 30f, 13f); Box(g, Hx(0x0d0820), 6.5f); if (Soul_.Bar > 0) Box(new Rect(g.x, g.y, Mathf.Max(13f, g.width * Soul_.Bar / 100f), 13f), Color.Lerp(Hx(0xff9d2e), Hx(0xffd25e), Soul_.Bar / 100f), 6.5f); cy += 72f;
            if (Time.frameCount % 60 == 0 || allCount == 0) CountAll(); var q_ = new Rect(cx, cy, cw, 38f); Box(q_, PPlate, 15f); MothIcon(new Vector2(cx + 25f, q_.center.y), 11f); Say_(new Rect(cx + 41f, cy, 70f, 38f), GameState.Data.wallet.moths.ToString(), 15f, Color.white); GUI.color = Hx(0xffc829); GUI.DrawTexture(new Rect(cx + cw * 0.27f - 10f, q_.center.y - 10f, 20f, 20f), heart); GUI.color = Color.white; Say_(new Rect(cx + cw * 0.27f + 14f, cy, 50f, 38f), save.golden.ToString(), 15f, Color.white); Say_(new Rect(cx + cw * 0.39f, cy, cw * 0.32f, 38f), $"World 1: {Percent}%", 15f, Color.white, TextAnchor.MiddleCenter); Say_(new Rect(cx, cy, cw - 15f, 38f), Played_(save.runTime), 15f, Color.white, TextAnchor.MiddleRight); cy += 46f;
            bool leave = InLevel && ride == null && film == null && inBlack == null; if (Wide) { if (GoldButton(new Rect(cx, cy, cw, 64f), "KEEP PLAYING", 27)) { KeepPlaying(); return; } if (leave && DarkButton(new Rect(cx, cy + 76f, cw, 48f), "LEAVE THE LEVEL", 18)) { KeepPlaying(); StepOut(); } return; }
            float lw = leave ? cw * 0.36f : -8f; if (leave && DarkButton(new Rect(cx, cy, lw, 60f), "LEAVE\nTHE LEVEL", 15)) { KeepPlaying(); StepOut(); return; } if (GoldButton(new Rect(cx + lw + 8f, cy, cw - lw - 8f, 60f), "KEEP PLAYING", leave ? 22 : 27)) KeepPlaying();
        }

        // ---------------------------------------------------------------- all the other pages

        void PausePage(float w, float h)
        {
            homeT = 0f; GUI.color = Hx(0x170f2e, 0.88f); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; float pw = Mathf.Min(w - (Wide ? 100f : 32f), 900f), x = (w - pw) * 0.5f, y = Top - 8f; int at = testOpen ? -1 : PauseAtPage;
            var back = new Rect(x, y, 52f, 52f); TouchHud.Disc(back.center.x, back.center.y, 26f, PEdge, PEdge); TouchHud.Disc(back.center.x, back.center.y, 23.5f, Hx(0x2b1c47), Hx(0x2b1c47)); PauseIcon(4, back.center, 40f); if (Tap(back)) { PauseBack(); return; }
            var play = new Rect(x + pw - 52f, y, 52f, 52f); GUI.DrawTexture(play, pGold, ScaleMode.StretchToFill, true, 0f, Color.white, 0f, 26f); PauseIcon(5, play.center, 38f); if (Tap(play)) { KeepPlaying(); return; }
            string title = testOpen ? "TEST" : howOpen ? "HOW TO PLAY" : PageNames[at]; Cz(new Rect(x + 56f, y, pw - 112f, 52f), title, title.Length > 9 ? 27 : 32, PGold);
            float navW = Mathf.Min(pw, 480f), navH = Wide ? 56f : 70f; var nav = new Rect(w * 0.5f - navW * 0.5f, h - navH - (Wide ? 10f : 24f), navW, navH); Framed(nav, Hx(0x6a4f86), POff, 25f, 1.5f); float cell = (navW - 20f) / 6f, q = navH - 14f;
            for (int i = 0; i < 6; i++) { var c = new Vector2(nav.x + 10f + (i + 0.5f) * cell, nav.center.y); if (i + 1 == at) Framed(new Rect(c.x - q * 0.5f, c.y - q * 0.5f, q, q), PEdge, Hx(0x4a3179), 17f); PageIcon(i + 1, c, q * 0.72f); if (i == 3 && NewLooks) TouchHud.Disc(c.x + q * 0.36f, c.y - q * 0.3f, 5.5f, Hx(0xe02a22), Color.white); if (Tap(new Rect(c.x - cell * 0.5f, nav.y, cell, navH))) { OpenPage(i + 1); return; } }
            y += Wide ? 58f : 68f; float ph = nav.y - 12f - y;
            if (testOpen) TestPage(x, y, pw, ph); else if (howOpen) HowPage(x, y, pw, ph); else switch (at) { case 1: MapTab(x, y + 4f, pw, ph - 4f); break; case 2: BagPage(x, y, pw, ph); break; case 3: GunPage(x, y + 2f, pw, ph); break; case 4: LooksSeen(); OutfitPage(x, y, pw, ph); break; case 5: GoalsPage(x, y, pw, ph); break; default: SettingsPage(x, y, pw, ph); break; }
        }
        void LooksSeen() { var c = GameState.Data.cosmetics; int n = c.nyxSkins.Count + c.flexSkins.Count; if (c.looksSeen != n) { c.looksSeen = n; GameState.MarkDirty(); } }

        // ---------------------------------------------------------------- goals and clues

        static readonly string[] DoneText = { "The ship's shield is gone.", "It's part of Flex's glove now: the Tractor Beam.", "The choir is complete. The frogs gave you their whistle.", "The wind gave Nyx a sky feather.", "The moths are home." };
        void GoalsPage(float x, float y, float w, float h)
        {
            int was = goalSeg; goalSeg = Seg(new Rect(x, y, Wide ? Mathf.Min(w, 480f) : w, 44f), goalSeg, "Goals", "Clues"); if (was != goalSeg) cluePage = 0; y += 54f; h -= 54f; if (goalSeg == 1) { CluesTab(x, y, w, h); return; }
            int f = Following; bool first = place == Place.Out && StoryGoal == 100, goal = f >= 0 && !first; float cw = Wide ? (w - 14f) * 0.5f : w; string line = goal ? f == TheShip && save.shipDown ? "" : BestClue(f) : ""; note.fontSize = 14; note.wordWrap = true; float th = line == "" ? 0f : note.CalcHeight(new GUIContent(line), cw - 32f) + 8f; var c = new Rect(x, y, cw, 68f + th + 62f); Framed(c, PEdge, Hx(0x2b1c47), 20f); RedMark(new Vector2(c.x + 37f, c.y + 36f), 19f); Say_(new Rect(c.x + 68f, c.y + 12f, cw, 18f), "Next in the story", 13f, Hx(0xffd27a)); string n = goal && !(f == TheShip && save.shipDown) ? GoalNames[f] : InLevel && f < 0 ? "Finish this level" : first ? "Something moved by the path" : NextStep();
            Say_(new Rect(c.x + 68f, c.y + 30f, cw - 80f, 26f), n, n.Length > 25 ? 15f : 17f, Color.white); if (goal && GoalOf(f) > 1) Say_(new Rect(c.x, c.y + 10f, cw - 16f, 22f), $"{GoalNow(f)}/{GoalOf(f)}", 16f, Hx(0xffd27a), TextAnchor.MiddleRight); if (line != "") Say_(new Rect(c.x + 16f, c.y + 66f, cw - 32f, th), line, 14f, PSoft, TextAnchor.UpperLeft, false, true); if (GoldButton(new Rect(c.x + 14f, c.yMax - 60f, cw - 28f, 46f), "SHOW ON MAP", 18)) { OpenPage(1); return; }
            float ry = Wide ? y : c.yMax + 11f, rx = Wide ? x + cw + 14f : x, rh = Mathf.Min(64f, (y + h - ry) / 5f - 8f); for (int i = 0; i < Goals; i++)
            {
                if (goal && i == f) continue; bool done = GoalDone(i), last = i == TheShip && !ReadyForShip && !done; var r = new Rect(rx, ry, cw, rh); Framed(r, PLine, PCard, 18f, 1.5f); TouchHud.Disc(r.x + 34f, r.center.y, rh * 0.38f, Hx(0x3d2b62), Hx(0x3d2b62)); GoalIcon(i, new Vector2(r.x + 34f, r.center.y), rh * 0.58f, last ? 0.6f : 1f); string nm = GoalNames[i]; Say_(new Rect(r.x + 66f, r.y, cw - 126f, rh), nm, nm.Length > 24 ? 15f : 16f, Color.white, TextAnchor.MiddleLeft, true, true); Say_(new Rect(r.x, r.y, cw - 16f, rh), done ? "Done" : last ? "Last" : $"{GoalNow(i)}/{GoalOf(i)}", 16f, Hx(0xffd27a), TextAnchor.MiddleRight); ry += rh + 8f;
                if (!done && !last && Tap(r)) { save.follow = i; fx.Play("Chime", 0.4f); GameState.MarkDirty(); }
            }
        }

        // ---------------------------------------------------------------- the bag

        struct BagThing_ { public string name, line, act; public System.Action<Vector2, float> icon; public System.Action tap; } readonly List<BagThing_> things_ = new List<BagThing_>(); string bagSel = ""; int bagPage;
        void BagPage(float x, float y, float w, float h)
        {
            FillBag(); bagPage = Seg(new Rect(x, y, Wide ? Mathf.Min(w, 480f) : w, 44f), Mathf.Min(bagPage, 1), "Items", "Treasures"); y += 54f; h -= 54f; things_.Clear(); int unknown = 0;
            void Add(System.Action<Vector2, float> icon, string name, string line, bool have = true, System.Action tap = null, string act = "LOOK") { if (have) things_.Add(new BagThing_ { name = name, line = line, icon = icon, tap = tap, act = act }); else unknown++; }
            System.Action<Vector2, float> G(int i) => (p, s) => GoalIcon(i, p, s); System.Action<Vector2, float> N(int i) => (p, s) => NightIcon(i, p, s * 1.1f); System.Action<Vector2, float> Ht(Color c) => (p, s) => { s *= 0.8f; GUI.color = c; GUI.DrawTexture(new Rect(p.x - s / 2f, p.y - s / 2f, s, s), heart); GUI.color = Color.white; };
            if (bagPage == 0)
            {
                Add(G(6), "Tractor Beam", "Hold BEAM to grab heavy things. Press it again to throw them.", save.beam); Add(G(2), "Frog whistle", "Calls the choir.", GoalDone(Frogs)); Add(G(3), "Sky feather", "Nyx can hold on in any wind.", GoalDone(Race)); if (HasSpin) Add((p, s) => SpinPic(p), "The Spin", input.OnPad ? "On Nyx: D-pad left or right." : "On Nyx: flick the joystick twice to one side.");
                if (save.thunder) Add((p, s) => { TouchHud.Disc(p.x, p.y, s * 0.48f, new Color(0.16f, 0.24f, 0.5f), new Color(1f, 0.82f, 0.36f)); GoalIcon(3, p, s * 0.85f); }, "Storm feather", save.feathers > 0 ? "Charged and ready." : "Spent. The next storm charges it.", true, () => featherOpen = true, "USE IT"); Add((p, s) => { TouchHud.Disc(p.x, p.y, s * 0.46f, GoldC, Color.white); GUI.DrawTexture(new Rect(p.x - s * 0.3f, p.y - s * 0.3f, s * 0.6f, s * 0.6f), TouchHud.BoltPic()); }, "Infinite Nyx", Soul_.Full ? "Ready! Tap the gold button." : "Souls and good deeds fill her bar.");
                Add(G(0), "Shield codes", "One from each camp.", GoalDone(Camps)); if (save.note) Add(N(0), "Scratched note", "Somebody scratched something on it.", true, () => noteOpen = true); if ((save.drawings & 31) != 0) Add(N(0), "Treasure drawings", $"{Count(save.drawings & 31)} of 5 found, {Count(save.drawings >> 5)} dug up.", true, NextDrawing); if (save.heartPieces > 0) Add(Ht(new Color(1f, 0.45f, 0.55f)), "Heart pieces", $"{save.heartPieces} of 9. Three make a heart."); if (save.shell) Add(N(1), "Shell", "It hums when you hold it."); if (save.pearl) Add(N(2), "Moon Pearl", "A piece of moonlight, still warm.");
            }
            else
            {
                Add(G(7), "Chests", $"{Count(save.chests)} of {chests.Count} opened."); Add(Ht(new Color(1f, 0.78f, 0.16f)), "Golden hearts", $"You have {save.golden}."); Add((p, s) => Icon(GI(Gun.Acorn), p, s * 1.1f), "Gun secrets", $"{Count(save.gunFinds)} of {Secrets}. Things only one gun can open.", save.gunSeen != 0 || save.gunFinds != 0); Add(N(3), "Night flowers", $"{Count(save.blooms)} of {buds.Count} awake.", save.blooms != 0); Add(G(4), "Sketchbook page", "A ship, drawn by someone scared.", save.page); Add(G(0), "Alien lunch", "It moved. Keep the lid on.", save.lunch);
            }
            int cols = Wide ? 6 : 3, all = things_.Count + unknown, rows = Mathf.Max(Wide ? 2 : 3, (all + cols - 1) / cols), sel = Mathf.Max(0, things_.FindIndex(t => t.name == bagSel)); float gap = 10f, cw = (w - gap * (cols - 1)) / cols, ch = Mathf.Min(122f, (h - 104f) / rows - gap);
            for (int i = 0; i < all; i++)
            {
                var r = new Rect(x + i % cols * (cw + gap), y + i / cols * (ch + gap), cw, ch); if (i >= things_.Count) { Framed(r, Hx(0x3c2f58), Hx(0x1f1538), 18f, 1.5f); Say_(r, "?", 28f, Hx(0x8a7ba8), TextAnchor.MiddleCenter); continue; }
                var t = things_[i]; Framed(r, i == sel ? Hx(0xffcd6c) : PLine, i == sel ? PSel : PCard, 18f, i == sel ? 2.5f : 1.5f); float q = Mathf.Min(50f, ch - 50f); t.icon(new Vector2(r.center.x, r.y + 12f + q * 0.5f), q); Say_(new Rect(r.x + 5f, r.y + q + 14f, cw - 10f, ch - q - 20f), t.name, 13f, Color.white, TextAnchor.MiddleCenter, true, true); if (Tap(r) && i != sel) { bagSel = t.name; fx.Play("Pop", 0.3f); }
            }
            if (things_.Count == 0) return; { var t = things_[sel]; var c = new Rect(x, y + rows * (ch + gap) + 4f, w, 86f); Framed(c, PEdge, Hx(0x2b1c47), 20f); TouchHud.Disc(c.x + 43f, c.center.y, 27f, Hx(0x3d2b62), Hx(0x3d2b62)); t.icon(new Vector2(c.x + 43f, c.center.y), 38f); float bw = t.tap != null ? 104f : 0f; Say_(new Rect(c.x + 84f, c.y + 10f, w - 96f - bw, 24f), t.name, 17f, Color.white); Say_(new Rect(c.x + 84f, c.y + 34f, w - 98f - bw, 44f), t.line, 14f, PSoft, TextAnchor.UpperLeft, false, true); if (t.tap != null && GoldButton(new Rect(c.xMax - 102f, c.center.y - 21f, 90f, 42f), t.act, 15)) { fx.Play("Pop", 0.4f); t.tap(); } }
        }

        // ---------------------------------------------------------------- settings

        void SettingsPage(float x, float y, float w, float h)
        {
            var set = GameState.Data.settings; bool change = Soul_.sawInfinite; int top = change ? 4 : 3, end = WebPilot.Active ? 4 : 3; float cw = Wide ? (w - 16f) * 0.5f : w, row = Wide ? Mathf.Min(48f, (h - 62f) / (3 + top)) : Mathf.Min(54f, (h - 80f) / (3 + top + end)); float ry = y, rx = x; int left = 0;
            void Head(string s) { Say_(new Rect(rx + 7f, ry, cw, 22f), s, 14f, Hx(0xffd27a)); ry += 23f; } void Group(int n) { Framed(new Rect(rx, ry, cw, n * row), PLine, PCard, 20f, 1.5f); left = n; }
            Rect Row(string s, Color c) { var r = new Rect(rx, ry, cw, row); ry += row; if (--left > 0) Box(new Rect(r.x + 14f, r.yMax - 0.5f, cw - 28f, 1f), Hx(0x4a3a6b), 0f); Say_(new Rect(r.x + 18f, r.y, cw, row), s, 17f, c); return r; }
            bool Pips(string s, ref int v) { var r = Row(s, Color.white); for (int i = 0; i < 4; i++) Box(new Rect(r.xMax - 18f - (4 - i) * 30f + 5f, r.center.y - 6.5f, 25f, 13f), i <= v ? Hx(0xffcd6c) : Hx(0x5b4c7c), 6.5f); if (!Tap(r)) return false; v = (v + 1) % 4; fx.Play("Pop", 0.35f); return true; }
            bool Switch(string s, bool on) { var r = Row(s, Color.white); var b = new Rect(r.xMax - 76f, r.center.y - 16f, 58f, 32f); Box(b, on ? Hx(0xffcd6c) : Hx(0x5b4c7c), 16f); float kx = on ? b.xMax - 16f : b.x + 16f; TouchHud.Disc(kx, b.center.y, 13f, Color.white, Color.white); if (!Tap(r)) return false; fx.Play("Pop", 0.35f); return true; }
            bool Go(string s, Color c) { var r = Row(s, c); PauseIcon(6, new Vector2(r.xMax - 26f, r.center.y), 26f); if (!Tap(r)) return false; fx.Play("Pop", 0.35f); return true; }
            Head("Game"); Group(3); { var r = Row("Difficulty", Color.white); Say_(new Rect(r.x, r.y, cw - 42f, row), Difficulty.Names[Difficulty.Level], 17f, Hx(0xffd27a), TextAnchor.MiddleRight); PauseIcon(6, new Vector2(r.xMax - 26f, r.center.y), 26f); if (Tap(r)) { Difficulty.Level = (Difficulty.Level + 1) % 3; SetHearts(); fx.Play("Pop", 0.5f); } } if (Pips("Nyx's speed", ref save.flySpeed) | Pips("Flex's speed", ref save.runSpeed)) { ApplySpeed(); GameState.MarkDirty(); } ry += Wide ? 8f : 9f;
            Head("Picture"); Group(top); if (Switch(shine.TooSlow ? "Glow (too slow here)" : "Glow", shine.Glow)) { shine.Glow = !shine.Glow; save.glow = shine.Glow; GameState.MarkDirty(); } if (Switch("Soft lightning", save.softFlash)) { save.softFlash = !save.softFlash; GameState.MarkDirty(); } if (change && Switch("Transformation scene", !set.skipChange)) { set.skipChange = !set.skipChange; GameState.Save(); } if (Switch("Level looks", !set.ownLooks)) { EndJar(); set.ownLooks = !set.ownLooks; Outfits.DressAll(); GameState.Save(); }
            if (Wide) { rx = x + cw + 16f; ry = y + 23f; } else ry += 14f; Group(end); if (Go("How to play", Color.white)) { howOpen = true; howPage = 0; }
            if (Go("Back to the village", Color.white)) { PauseLook(false); paused = settings = false; EndDrop(20f); LeaveInside(); StandAt(new Vector3(map.start.x, land.Height(map.start.x, map.start.z), map.start.z), map.start.yaw); land.Update(walk.Position, true); return; }
            if (WebPilot.Active && Go("Title screen", Color.white)) { GameState.Save(); SceneManager.LoadScene(WebPilot.MenuScene); return; }
            bool sure = sureT > Time.unscaledTime; if (Go(sure ? "Tap again to start over" : "Start over", Hx(0xff9a90))) { if (sure) { NewRun(); GameState.Save(); SceneManager.LoadScene(SceneManager.GetActiveScene().name); } else sureT = Time.unscaledTime + 4f; }
        }
        float sureT;
        static readonly float[] FlySpeeds = { 13.25f, 15.5f, 18f, 21f }, RunSpeeds = { 7f, 8.5f, 10f, 12f };
        void ApplySpeed() { save.flySpeed = Mathf.Clamp(save.flySpeed, 0, 3); save.runSpeed = Mathf.Clamp(save.runSpeed, 0, 3); tuning.cruiseSpeed = FlySpeeds[save.flySpeed]; tuning.boostMultiplier = 1.7f; tuning.speedChange = 11f; walk.runSpeed = RunSpeeds[save.runSpeed]; }

        // ---------------------------------------------------------------- test buttons, sorted by level. Gone before release

        static readonly (string, int)[] Tests2 = { ("Start", 0), ("Tube", 9), ("Wave", 8), ("Cave", 13), ("Hall", 18), ("Song", 20), ("Echo", 16), ("Shaft", 17) }, Tests3 = { ("Bog", 31), ("River", 30), ("Reeds", 32), ("Fall", 33), ("Heron", 34) };
        void TestPage(float x, float y, float w, float h)
        {
            int cols = Wide ? 8 : 4, lines = 1; int L(int n) => (n + cols - 1) / cols; lines = L(1) + L(Tests2.Length) + L(Tests3.Length) + L(WoodsTests.Length) + L(CeTests.Length); bool can = !InLevel && ride == null && film == null && inBlack == null; float gap = 6f, rh = Mathf.Min(42f, (h - 56f - 5f * 23f) / lines - gap), cw = (w - gap * (cols - 1)) / cols;
            float hw = (w - 10f) * 0.5f; if (Reports && DarkButton(new Rect(x, y, hw, 44f), "PLAY REPORT", 15)) { fx.Play("Pop", 0.4f); ShowReport(); } if (ride == null && inBlack == null && !Soul_.Full && !JarOn && DarkButton(new Rect(x + hw + 10f, y, hw, 44f), "FILL NYX'S BAR", 15)) { KeepPlaying(); FillJar(); return; } y += 54f;
            if (!can) { Say_(new Rect(x, y + 20f, w, 50f), "Leave the level first, then the parts of every level are here.", 16f, PSoft, TextAnchor.UpperCenter, false, true); return; }
            bool hit = false; void Level(string name, (string, int)[] parts, Color c, System.Action<int> go) { Say_(new Rect(x + 4f, y, w, 22f), name, 14f, Hx(0xffd27a)); y += 23f; for (int i = 0; i < parts.Length; i++) { var r = new Rect(x + i % cols * (cw + gap), y + i / cols * (rh + gap), cw, rh); Framed(r, PLine, c, 12f, 1.5f); string s = parts[i].Item1; int cut = s.IndexOf(": "); if (cut > 0) s = char.ToUpper(s[cut + 2]) + s.Substring(cut + 3); Say_(r, s, s.Length > 11 ? 11f : 13f, Color.white, TextAnchor.MiddleCenter, true, true); if (!hit && Tap(r)) { hit = true; KeepPlaying(); int part = parts[i].Item2; go(part); } } y += L(parts.Length) * (rh + gap); }
            Level("Level 1", new[] { ("Start", 0) }, Hx(0x4a3179), _ => Through(() => EnterTrail(false)));
            Level("Level 2", Tests2, Hx(0x1f4a66), part => Through(() => EnterBeach(true, part)));
            Level("Level 3", Tests3, Hx(0x2b2b63), part => Through(() => { rvCut = part != 31; if (part == 31) EnterBog(true); else if (part == 32) EnterRiverAt(RvArch + 8f, false); else if (part == 33) EnterRiverAt(RdFall, false); else if (part == 34) EnterRiverAt(RdCove + 10f, false); else EnterRiver(false); }));
            Level("Level 4", WoodsTests, Hx(0x3f2770), part => { woodsCut = true; Through(() => { if (part == -2) CampTest(); else if (part < 0) EnterWoodsOpening(); else if (part == 100) { EnterWoods(6); FilmTale(); } else EnterWoods(part); }); });
            Level("Level 5", CeTests, Hx(0x1f4a3c), part => { ceCut = true; Through(() => { ceSkip = part >= 100; EnterCeibah(part % 100); ceSkip = false; }); });
        }

        // ---------------------------------------------------------------- the evening behind it, and the two of them

        Camera pCam; Transform pRoot, pFlex, pNyx; CharacterRig pFlexRig, pNyxRig; readonly Transform[] pSheet = new Transform[7]; bool pauseSeen, pHomeSeen; int pMask; bool pFog; Vector4 pSunDir, pNight, pSun, pSky, pGround; float pFace = 3f; const float PFov = 16f, PFar = 12f, FlexTall = 1.85f; static readonly Vector3 PauseSky = new Vector3(0f, 3200f, 0f);
        /// <summary>After everything else in a frame: opens and closes the picture behind the menu.</summary>
        void StepPause()
        {
            bool on = paused && scene <= 0f && glance <= 0f && !results && trailPage == 0 && !Movies.MovieNight.On; if (on != pauseSeen) PauseLook(on); if (!on) return;
            bool first = home && !noteOpen && !featherOpen && !diffOpen && drawOpen < 0; if (first != pHomeSeen) { pHomeSeen = first; pFlex.gameObject.SetActive(first); pNyx.gameObject.SetActive(first); if (first) DressPause(); }
            float w = W, h = H, s = 2f * PFar * Mathf.Tan(PFov * 0.5f * Mathf.Deg2Rad) / h, T = Time.unscaledTime; var p = PauseSpots(w, h); Vector3 At(float x, float y, float d) => PauseSky + new Vector3((x - w * 0.5f) * s * d / PFar, (h * 0.5f - y) * s * d / PFar, d); void Put_(int i, float x, float y, float sx, float sy, float d) { pSheet[i].position = At(x + sx * 0.5f, y + sy * 0.5f, d); pSheet[i].localScale = new Vector3(sx * s * d / PFar, sy * s * d / PFar, 1f); }
            float hill = Wide ? 260f : w * 0.40f, hy = p.feet - hill * 0.72f, r = Wide ? 290f : w * 0.72f, mx = Wide ? p.flexX : w * 0.73f, my = p.feet - p.flexH * (Wide ? 0.62f : 0.55f); Put_(0, -4f, -4f, w + 8f, p.feet * 1.2f + 4f, 40f); float st = Wide ? w * 0.5f : h * 0.5f; Put_(1, 0f, 0f, st, st, 39f); Put_(6, st - 1f, 0f, st, st, 39f); pSheet[6].gameObject.SetActive(Wide); Put_(2, mx - r * 0.5f, my - r * 0.5f, r, r, 38f); Put_(3, -4f, hy, w + 8f, hill, 37f); Put_(4, -4f, hy + hill - 1f, w + 8f, h - hy - hill + 8f, 36.5f); Put_(5, p.flexX - p.flexH * 0.27f, p.feet - 11f, p.flexH * 0.54f, 22f, 16f); pSheet[5].gameObject.SetActive(first);
            if (first)
            {
                pFlex.position = At(p.flexX, p.feet, PFar); pFlex.localScale = Vector3.one * (p.flexH * s / FlexTall); pFlex.rotation = Quaternion.Euler(0f, 192f, 0f); pNyx.position = At(p.nyxX, p.nyxY + 5f * Mathf.Sin(T * 1.7f), PFar - 0.2f); pNyx.localScale = Vector3.one * (p.nyxL * s); pNyx.rotation = Quaternion.Euler(-4f, 180f + 47f + 3f * Mathf.Sin(T * 0.6f), 2.5f * Mathf.Sin(T * 1.1f)); pFlexRig?.Play("Idle", 0.2f); pNyxRig?.Play("Hover", 0.2f); if ((pFace -= Time.unscaledDeltaTime) < 0f) { pFace = Random.Range(4f, 8f); pNyxRig?.Face("Happy", 1.2f); }
            }
            RenderSettings.fog = false; Shader.SetGlobalVector("_RealmSunDir", new Vector3(-0.42f, 0.55f, -0.72f).normalized); Shader.SetGlobalColor("_RealmSun", new Color(0.66f, 0.58f, 0.48f)); Shader.SetGlobalColor("_RealmSkyLight", new Color(0.52f, 0.52f, 0.62f)); Shader.SetGlobalColor("_RealmGroundLight", new Color(0.36f, 0.32f, 0.40f)); Shader.SetGlobalVector("_RealmNight", Vector4.zero); if (first) Shader.SetGlobalFloat("_RealmLamps", 0f);
        }
        void PauseLook(bool on)
        {
            if (on == pauseSeen) return; pauseSeen = on; fx.PauseSong(on ? "PauseMenu" : null);
            if (!on)
            {
                pCam.enabled = false; pRoot.gameObject.SetActive(false); cam.cullingMask = pMask; RenderSettings.fog = pFog; Shader.SetGlobalVector("_RealmSunDir", pSunDir); if (place != Place.Out) { Shader.SetGlobalVector("_RealmSun", pSun); Shader.SetGlobalVector("_RealmSkyLight", pSky); Shader.SetGlobalVector("_RealmGroundLight", pGround); Shader.SetGlobalVector("_RealmNight", pNight); } return;
            }
            pMask = cam.cullingMask & ~(1 << TurnLayer); pFog = RenderSettings.fog; pSunDir = Shader.GetGlobalVector("_RealmSunDir"); pSun = Shader.GetGlobalVector("_RealmSun"); pSky = Shader.GetGlobalVector("_RealmSkyLight"); pGround = Shader.GetGlobalVector("_RealmGroundLight"); pNight = Shader.GetGlobalVector("_RealmNight"); if (pCam == null) BuildPause(); pCam.depth = cam.depth + 1f; pCam.enabled = true; cam.cullingMask = 0; pRoot.gameObject.SetActive(true); pHomeSeen = false; homeT = 0f; allCount = 0;
        }
        void BuildPause()
        {
            pRoot = new GameObject("Pause menu").transform; pRoot.position = Vector3.zero; pCam = new GameObject("Pause camera").AddComponent<Camera>(); pCam.transform.SetParent(pRoot, false); pCam.transform.position = PauseSky; pCam.clearFlags = CameraClearFlags.SolidColor; pCam.backgroundColor = Hx(0x3c2858); pCam.cullingMask = 1 << TurnLayer; pCam.fieldOfView = PFov; pCam.nearClipPlane = 1f; pCam.farClipPlane = 60f; var d = pCam.GetUniversalAdditionalCameraData(); d.renderPostProcessing = false; d.renderShadows = false;
            var sky_ = new Texture2D(1, 256, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; (float, int)[] st = { (0f, 0x1a1440), (0.24f, 0x3a2a78), (0.46f, 0x7d4f9e), (0.66f, 0xe58f74), (0.78f, 0xffcf83), (0.84f, 0xffe3a6) }; for (int i = 0; i < 256; i++) { float v = (1f - i / 255f) * 0.84f; int k = 0; while (k < st.Length - 2 && v > st[k + 1].Item1) k++; sky_.SetPixel(0, i, Color.Lerp(Hx(st[k].Item2), Hx(st[k + 1].Item2), (v - st[k].Item1) / (st[k + 1].Item1 - st[k].Item1))); } sky_.Apply();
            const int SW = 512; var stars = new Texture2D(SW, SW, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var px = new Color[SW * SW]; for (int i = 0; i < px.Length; i++) px[i] = new Color(1f, 0.96f, 0.85f, 0f); var rnd = new System.Random(4); for (int n = 0; n < 70; n++) { float x = 6f + (float)rnd.NextDouble() * (SW - 12f), y = 6f + Mathf.Pow((float)rnd.NextDouble(), 0.7f) * (SW - 12f), r = 0.8f + 1.5f * (float)rnd.NextDouble(), a = 0.4f + 0.6f * (float)rnd.NextDouble(); for (int j = -4; j <= 4; j++) for (int i = -4; i <= 4; i++) { int cx = (int)x + i, cy = (int)y + j; float q = Mathf.Clamp01(r - Vector2.Distance(new Vector2(cx, cy), new Vector2(x, y)) + 0.5f) * a; int at = cy * SW + cx; if (q > px[at].a) px[at].a = q; } } stars.SetPixels(px); stars.Apply();
            Texture[] tex = { sky_, stars, Resources.Load<Texture2D>("Realm/PauseMoon"), Resources.Load<Texture2D>("Realm/PauseHills"), Texture2D.whiteTexture, disc, stars }; Color[] col = { Color.white, Color.white, Color.white, Color.white, Hx(0x3c2858), Hx(0x1a0f2e, 0.42f), Color.white };
            var quad = new Mesh { name = "Pause sheet", vertices = new[] { new Vector3(-0.5f, -0.5f, 0f), new Vector3(0.5f, -0.5f, 0f), new Vector3(0.5f, 0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f) }, uv = new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up }, colors = new[] { Color.white, Color.white, Color.white, Color.white }, triangles = new[] { 0, 2, 1, 0, 3, 2 } }; quad.RecalculateBounds(); for (int i = 0; i < 7; i++) { var g = new GameObject("Sheet " + i); g.transform.SetParent(pRoot, false); g.AddComponent<MeshFilter>().sharedMesh = quad; var m = new Material(Shader.Find("Sprites/Default")) { mainTexture = tex[i], color = col[i], renderQueue = i == 6 ? 2901 : 2900 + i }; g.AddComponent<MeshRenderer>().sharedMaterial = m; pSheet[i] = g.transform; }
            pFlex = new GameObject("Flex in the menu").transform; pFlex.SetParent(pRoot, false); pFlexRig = CharacterRig.SpawnFlex(pFlex, FlexTall, Vector3.forward, true); pNyx = new GameObject("Nyx in the menu").transform; pNyx.SetParent(pRoot, false); pNyxRig = CharacterRig.SpawnNyx(pNyx, 1f, Vector3.forward, true); foreach (var r in pRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true)) r.updateWhenOffscreen = true; foreach (var t in pRoot.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = TurnLayer;
        }
        /// <summary>What they wear now, always in the cartoon look, also in the places that are drawn the soft way.</summary>
        void DressPause()
        {
            foreach (var rig in new[] { pFlexRig, pNyxRig }) { if (rig == null) continue; Outfits.Dress(rig, rig == pFlexRig); if (!Toon.On) foreach (var r in rig.Renderers) { var ms = r.sharedMaterials; if (ms.Length > 0 && ms[ms.Length - 1] != null && !ms[ms.Length - 1].name.StartsWith("Line ")) r.sharedMaterials = Toon.Dress(r, ms); } }
            foreach (var t in pRoot.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = TurnLayer;
        }
    }
}
