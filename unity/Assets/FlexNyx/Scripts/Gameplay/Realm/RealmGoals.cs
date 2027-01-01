using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// How the realm is won: five objectives, the first four in any order, then the cargo ship with the forest's moths. This is what they are and how
    /// far you are, the compass strip that points at the one you follow, and the pause screen with its three tabs: Objectives, Clues and Bag.
    /// </summary>
    public partial class RealmLevel
    {
        const int Camps = 0, ThePart = 1, Frogs = 2, Race = 3, TheShip = 4, Goals = 5;
        static readonly string[] GoalNames = { "Beat the alien camps", "Find the particle accelerator", "Bring home 3 lost frogs", "Win the sky race", "Pull down the moth ship" };
        static readonly string[] GoalShort = { "Alien camps", "The accelerator", "Lost frogs", "The sky race", "The moth ship" };
        static readonly Color[] GoalColors = { new Color(0.22f, 0.66f, 0.42f), new Color(0.52f, 0.36f, 0.86f), new Color(0.36f, 0.66f, 0.2f), new Color(0.88f, 0.6f, 0.14f), new Color(0.24f, 0.5f, 0.66f) };
        /// <summary>What you know before anyone has told you more.</summary>
        static readonly string[] FirstClue = { "Green lights shine over their camps. You can see them from the air. Each camp feeds the ship's shield.", "It blew off the Greys' ship when Flex broke out, and fell somewhere in the forest. The Greys want it back.", "Three singers are missing from the frog village's choir. Somebody must have heard them croak.", "Rings of light float between the islands in the sky.", "The Greys' ship, with all the moths inside. First its shield has to go." };

        int GoalNow(int g) => g == Camps ? Count(save.campsBeaten) : g == ThePart ? save.beam ? 1 : 0 : g == Frogs ? Count(save.frogs) : g == Race ? save.raceMedal > 0 ? 1 : 0 : save.awake ? 1 : 0;
        int GoalOf(int g) => g == Camps ? posts.Count : g == Frogs ? 3 : 1;
        bool GoalDone(int g) => GoalNow(g) >= GoalOf(g);
        bool ReadyForShip => GoalDone(Camps) && GoalDone(ThePart) && GoalDone(Frogs) && GoalDone(Race);
        /// <summary>The objective on the compass: the one picked on the pause screen, or else the first one still open.</summary>
        int Following { get { int f = Mathf.Clamp(save.follow, 0, Goals - 1); if (!GoalDone(f) && (f != TheShip || ReadyForShip)) return f; for (int g = 0; g < Goals; g++) if (!GoalDone(g)) return g; return -1; } }

        /// <summary>Where the compass points for an objective.</summary>
        bool GoalPlace(int g, out Vector3 at)
        {
            at = Vector3.zero; Vector3 me = Me; float best = 1e9f; bool any = false; void Try(Vector3 p) { float d = (p - me).sqrMagnitude; if (d < best) { best = d; any = true; bestAt = p; } }
            switch (g)
            {
                case Camps: for (int i = 0; i < posts.Count; i++) if ((save.campsBeaten & 1 << i) == 0) Try(posts[i].at); break;
                case ThePart: Try(CaveDoorAt); break;
                case Frogs: for (int i = 0; i < 3; i++) if ((save.frogs & 1 << i) == 0) Try(FrogPlace(i)); break;
                case Race: if (rings.Count > 0) Try(rings[0]); break;
                case TheShip: Try(ShipAt); break;
            }
            at = bestAt; return any;
        }
        Vector3 bestAt;

        // ---------------------------------------------------------------- progress, and Nyx's help when you are stuck

        int lastDone = -1, lastClues; float stuckT; static float StuckAfter => Difficulty.HintAfter;
        void StepGoals(float dt)
        {
            int done = 0; for (int g = 0; g < Goals; g++) done += GoalNow(g) * (g == Camps ? 1 : 1); if (done != lastDone || save.clues != lastClues) { if (lastDone >= 0 && done > lastDone && ReadyForShip && !toldReady && !save.shipDown) { toldReady = true; AllReady(); } lastDone = done; lastClues = save.clues; stuckT = 0f; }
            if (place != Place.Out || Talking || Racing || fightT > 0f) return; stuckT += dt; if (stuckT < StuckAfter) return; stuckT = 0f; int f = Following; if (f < 0) return; NyxHint(f);
        }
        bool toldReady;
        void AllReady() { save.follow = TheShip; fx.Play("LevelClear", 1f); Big("The ship is open to us!"); Say("Nyx", "The shield is down, and we have everything we need. Let's go and get our moths!"); Say("Flex", "Fly me close to it. The Tractor Beam will do the rest."); }
        /// <summary>One objective is finished.</summary>
        void GoalFinished(int g) { fx.Play("LevelClear", 0.9f); Toast("Objective done: " + GoalNames[g]); if (save.follow == g) for (int i = 0; i < Goals; i++) if (!GoalDone(i)) { save.follow = i; break; } GameState.Save(); }

        // ---------------------------------------------------------------- the compass and the line under it

        bool Wide => Screen.width > Screen.height;
        float HeartsY => Wide ? Top : Top + 37f; Rect CompassBox => Wide ? new Rect(W * 0.5f - 170f, Top, 340f, 25f) : new Rect(14f, Top, W - 96f, 25f); Rect GoalLine => new Rect(12f, HeartsY + 37f, 236f, 24f);
        Texture2D goalIcons, soft; GUIStyle words;
        void GoalIcon(int i, Vector2 at, float size, float a = 1f) { if (goalIcons == null) return; GUI.color = new Color(1f, 1f, 1f, a); GUI.DrawTextureWithTexCoords(new Rect(at.x - size / 2f, at.y - size / 2f, size, size), goalIcons, new Rect(i % 4 * 0.25f, i < 4 ? 0.5f : 0f, 0.25f, 0.5f)); GUI.color = Color.white; }
        /// <summary>A box with round ends or corners.</summary>
        void Box(Rect r, Color c, float round = 12f)
        {
            GUI.color = Color.white; GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, c, 0f, Mathf.Min(round, r.height * 0.5f) * 1f);
        }
        void Plain(Rect r, string s, GUIStyle st, Color c) { st.normal.textColor = Color.white; GUI.contentColor = c; GUI.Label(r, s, st); GUI.contentColor = Color.white; }

        void Compass()
        {
            var r = CompassBox; Box(r, new Color(0.05f, 0.1f, 0.18f, 0.62f)); float yaw = cam.transform.eulerAngles.y, half = 78f, mid_ = r.center.x, per = (r.width * 0.5f - 12f) / half; button.fontSize = 14;
            for (int a = 0; a < 360; a += 15)
            {
                float d = Mathf.DeltaAngle(yaw, a); if (Mathf.Abs(d) > half) continue; float x = mid_ + d * per, fade = Mathf.Clamp01((half - Mathf.Abs(d)) / 14f); string s = a == 0 ? "N" : a == 90 ? "E" : a == 180 ? "S" : a == 270 ? "W" : null;
                if (s != null) Plain(new Rect(x - 14f, r.y, 28f, r.height), s, button, new Color(1f, 0.95f, 0.8f, fade)); else { GUI.color = new Color(1f, 1f, 1f, (a % 45 == 0 ? 0.75f : 0.35f) * fade); float h = a % 45 == 0 ? 11f : 6f; GUI.DrawTexture(new Rect(x - 1f, r.center.y - h * 0.5f, 2f, h), Texture2D.whiteTexture); }
            }
            GUI.color = Color.white; SkyClock(r); 
            // Small and quiet: the other things to do. Big and red: the next step of the story, only ever one.
            void On(Vector3 at, System.Action<float> draw, bool always) { float to = Mathf.DeltaAngle(yaw, Bearing(cam.transform.position, at)); bool off = Mathf.Abs(to) > half; if (off && !always) return; draw(mid_ + Mathf.Clamp(to, -half, half) * per + (off ? 2.5f * Mathf.Sin(Time.unscaledTime * 5f) * Mathf.Sign(to) : 0f)); }
            if (place == Place.Trail) { if (!sideOn) On(TRP(TrailRoute.OnWay(Mathf.Min(Me.z - TrailRoute.O.z + 45f, TrailRoute.DoorZ))), px => RedMark(new Vector2(px, r.center.y), 14f), true); return; } if (place == Place.Beach) { if (!gloomOn && !shaftOn) On(BeachAim, px => RedMark(new Vector2(px, r.center.y), 14f), true); return; } if (place != Place.Out) return; int f = save.welcomed || save.awake ? Following : -2;
            for (int g = 0; g < TheShip; g++) if (g != f && !GoalDone(g) && GoalPlace(g, out var q)) { int k = g; On(q, px => QuietMark(new Vector2(px, r.center.y), 9f, k), false); } foreach (var l in levels) if (l.doors != null && l.state() == LevelIs.Open && !(StoryIsDoors && l == StoryLevel)) { var k = l; On(l.doors.at, px => LevelIcon(new Vector2(px, r.center.y), 11f, k), iconPop > 0f); }
            if (StoryPlace(out var story)) On(story, px => StoryMark(new Vector2(px, r.center.y), 13f), true); if (guideOn) On(guideAt, px => GuideMark(new Vector2(px, r.center.y + 1f), 12f), true);
        }
        bool DoorsOpen_ => doorIn != null && doorIn.lit; bool StoryIsDoors => Following < 0 && (DoorsOpen_ && !TrailBeaten || beachIn != null && beachIn.lit && (save.beach & (BeachPlayed | BeachWon)) == 0 || bogIn != null && bogIn.lit && !RiverBeaten || woodsIn != null && woodsIn.lit && !WoodsBeaten || ceIn != null && ceIn.lit && !CeibahBeaten);
        /// <summary>The level whose doors the story leads to now.</summary>
        LevelSpot StoryLevel => ceIn != null && ceIn.lit && levels.Count > 4 ? levels[4] : woodsIn != null && woodsIn.lit && levels.Count > 3 ? levels[3] : bogIn != null && bogIn.lit && levels.Count > 2 ? levels[2] : TrailBeaten && levels.Count > 1 ? levels[1] : levels[0];
        /// <summary>Where the main story goes on.</summary>
        bool StoryPlace(out Vector3 at) { if (StoryGoal == 100) { at = FirstFight; return introDone; } int f = Following; if (f >= 0) return GoalPlace(f, out at); at = StoryIsDoors ? StoryLevel.doors.at : Vector3.zero; return StoryIsDoors; }
        void RedMark(Vector2 p, float size) { TouchHud.Disc(p.x, p.y, size + 1.2f * Mathf.Sin(Time.unscaledTime * 3.2f), new Color(0.90f, 0.13f, 0.12f), Color.white); int was = button.fontSize; button.fontSize = Mathf.RoundToInt(size * 1.45f); Plain(new Rect(p.x - 20f, p.y - 20f, 40f, 39f), "!", button, Color.white); button.fontSize = was; }
        void QuietMark(Vector2 p, float size, int icon) { TouchHud.Disc(p.x, p.y, size, new Color(1f, 1f, 1f, 0.72f), new Color(1f, 1f, 1f, 0.25f)); if (icon >= 0) GoalIcon(icon, p, size * 1.7f, 0.85f); else { int was = button.fontSize; button.fontSize = Mathf.RoundToInt(size * 1.35f); Plain(new Rect(p.x - 15f, p.y - 15f, 30f, 29f), "1", button, new Color(0.12f, 0.2f, 0.3f)); button.fontSize = was; } }
        void GoalText()
        {
            if (QueenThere) return;             var r = GoalLine; int f = Following; string s = place == Place.Trail ? sideOn || Me.z > TrailRoute.O.z + 300f ? "Hollow Tree Run" : "Mossy Trail" : place == Place.Beach ? tunnelOn ? "Under the Sea" : gloomOn || shaftOn ? "Glowshroom Caves" : "Tropical Beach" : place == Place.Ceibah ? CeibahLine : place == Place.Woods ? "Enchanted Forest" : place == Place.River ? coveOn ? CoveLine : "Frog Bog" : place == Place.Crab ? "The crabs' secret cave" : place == Place.Frog ? "The frog party" : place == Place.Grove ? "The Secret Grove" : place == Place.Cave ? "Inside Glowshroom Caves" : place == Place.Ship ? ShipLine : place == Place.Out && StoryGoal == 100 ? "Something moved by the path" : f < 0 ? StoryIsDoors ? TrailBeaten ? "Go to the driftwood doors" : "Go to the carved doors" : "The forest is safe" : f == TheShip ? save.shipDown ? "Board the ship" : "Fly close to the ship" : GoalShort[f] + (GoalOf(f) > 1 ? $"  {GoalNow(f)}/{GoalOf(f)}" : ""); words.fontSize = 13; float w = words.CalcSize(new GUIContent(s)).x + 38f; Box(new Rect(r.x, r.y, w, r.height), new Color(0.05f, 0.1f, 0.18f, 0.5f)); int icon = place == Place.Trail || place == Place.Beach || place == Place.River || place == Place.Crab || place == Place.Grove || place == Place.Frog ? -1 : place == Place.Cave ? ThePart : place == Place.Ship ? TheShip : f; if (icon >= 0) GoalIcon(icon, new Vector2(r.x + 16f, r.center.y), 21f); words.alignment = TextAnchor.MiddleLeft; Plain(new Rect(r.x + 30f, r.y, w, r.height), s, words, Color.white);
        }
        /// <summary>The exact spot shows only when you are nearly there.</summary>
        void GoalSign(Vector3 me, float w, float h) { if (StoryGoal == 100) { if (introDone && Vector3.Distance(FirstFight, me) < 75f) StorySign(FirstFight + Vector3.up * 3f, me, w, h); return; } int f = Following; if (f < 0 || f == TheShip && !save.shipDown || !GoalPlace(f, out var at)) return; float d = Vector3.Distance(at, me); if (d > 62f) return; StorySign(at + Vector3.up * (f == Race ? 0f : 3f), me, w, h); }
        void StorySign(Vector3 at, Vector3 me, float w, float h) { signIcon = -2; Sign(at, me, Color.white, -1, "!", w, h, 7f); signIcon = -1; }
        void TouchSign(Vector3 at, Vector3 me, Color c, int goalIcon, float w, float h) { signIcon = goalIcon; Sign(at, me, c, -1, "", w, h, 7f); signIcon = -1; }
        int signIcon = -1;

        // ---------------------------------------------------------------- the pause screen

        int tab, cluePage; bool settings; static readonly string[] Tabs = { "Objectives", "Map", "Clues", "Bag" };
        bool Tap(Rect r) => GUI.Button(r, GUIContent.none, GUIStyle.none);

        void PauseScreen(float w, float h)
        {
            GUI.color = new Color(0.01f, 0.05f, 0.09f, 0.86f); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; float pw = Mathf.Min(w - 24f, 640f), x = (w - pw) * 0.5f, y = Top - 2f; big.fontSize = 26; Label(new Rect(0f, y, w, 34f), howOpen ? "How to play" : settings ? "Settings" : "Paused", big, new Color(1f, 0.95f, 0.8f)); if (Reports && !howOpen) { ReportGone(); var rr = new Rect(x, y + 3f, 98f, 30f); Box(rr, new Color(0.16f, 0.25f, 0.36f), 15f); button.fontSize = 12; Label(rr, "Play report", button, Color.white); if (Tap(rr)) { fx.Play("Pop", 0.4f); ShowReport(); } } y += 42f; float foot = h - (Wide ? 62f : 92f);
            // The test version: straight into level 1. And a way out of it.
            if (!settings && !howOpen && DoorsOpenForTesting && ride == null && inBlack == null && !Soul_.Full && !JarOn) { foot -= 54f; var jr = new Rect(x, foot, pw, 44f); Box(jr, new Color(0.9f, 0.62f, 0.12f), 22f); button.fontSize = 17; Label(jr, "Test: fill Nyx's bar", button, Color.white); if (Tap(jr)) { paused = false; FillJar(); } }
            if (!settings && !howOpen && (place == Place.Trail || place == Place.Beach || place == Place.River || place == Place.Woods || place == Place.Ceibah || DoorsOpenForTesting && !(Wide && tab == 3)) && ride == null && film == null && inBlack == null) { foot -= 54f; var go = new Rect(x, foot, pw, 44f); bool inn = place == Place.Trail || place == Place.Beach || place == Place.River || place == Place.Woods || place == Place.Ceibah; if (!inn && (CeibahTests(x, ref foot, pw) || WoodsTests(x, ref foot, pw))) return; go.y = foot; if (!inn) { go.width = (pw - 78f) / 14f; button.fontSize = Wide ? 13 : 9; (string, int)[] ins = { ("Level 2", 0), ("2: tube", 9), ("2: wave", 8), ("2: cave", 13), ("2: hall", 18), ("2: song", 20), ("2: Echo", 16), ("2: shaft", 17), ("3: bog", 31), ("3: river", 30), ("3: reeds", 32), ("3: fall", 33), ("3: heron", 34) }; for (int i = 0; i < ins.Length; i++) { var q = new Rect(x + (i + 1) * (go.width + 6f), foot, go.width, 44f); Box(q, Color.Lerp(new Color(0.12f, 0.58f, 0.72f), new Color(0.30f, 0.22f, 0.55f), i / 5f), 22f); Label(q, ins[i].Item1, button, Color.white); if (Tap(q)) { int part = ins[i].Item2; paused = false; Through(() => { rvCut = part != 31; if (part == 31) EnterBog(true); else if (part == 32) EnterRiverAt(RvArch + 8f, false); else if (part == 33) EnterRiverAt(RdFall, false); else if (part == 34) EnterRiverAt(RdCove + 10f, false); else if (part == 30) EnterRiver(false); else EnterBeach(true, part); }); return; } } } Box(go, inn ? new Color(0.62f, 0.32f, 0.26f) : new Color(0.55f, 0.38f, 0.88f), 22f); button.fontSize = inn ? 17 : Wide ? 13 : 11; Label(go, inn ? "Leave the level" : "Level 1", button, Color.white); if (Tap(go)) { paused = false; if (inn) StepOut(); else Through(() => EnterTrail(false)); return; } }
            if (howOpen) HowPage(x, y, pw, foot - y - 8f); else if (settings) SettingsPage(w, y); else
            {
                float tw = (pw - 18f) / 4f; for (int i = 0; i < 4; i++) { var r = new Rect(x + i * (tw + 6f), y, tw, 42f); bool on = i == tab; Box(r, on ? new Color(0.95f, 0.76f, 0.3f) : new Color(0.16f, 0.25f, 0.36f)); words.fontSize = 14; words.alignment = TextAnchor.MiddleCenter; Plain(r, Tabs[i], words, on ? new Color(0.12f, 0.1f, 0.05f) : Color.white); if (Tap(r)) { if (tab != i) fx.Play("Pop", 0.3f); tab = i; cluePage = 0; } } y += 52f;
                if (tab == 0) ObjectivesTab(x, y, pw, foot - y - 8f); else if (tab == 1) MapTab(x, y, pw, foot - y - 8f); else if (tab == 2) CluesTab(x, y, pw, foot - y - 8f); else BagTab(x, y, pw, foot - y - 8f);
            }
            float bw = (pw - 10f) * 0.62f; float under = h - (Wide ? 62f : 92f); var keep = new Rect(x, under, bw, 50f); Box(keep, new Color(0.27f, 0.7f, 0.4f), 25f); button.fontSize = 18; Label(keep, "Keep playing", button, Color.white); if (Tap(keep)) { paused = settings = howOpen = false; } var set = new Rect(x + bw + 10f, under, pw - bw - 10f, 50f); Box(set, new Color(0.3f, 0.38f, 0.5f), 25f); button.fontSize = 16; Label(set, settings || howOpen ? "Back" : "Settings", button, Color.white); if (Tap(set)) { if (howOpen) howOpen = false; else settings = !settings; }
        }

        void ObjectivesTab(float x, float y, float w, float h)
        {
            float gap = 7f, row = Mathf.Min((h - gap * (Goals - 1)) / Goals, 104f); int f = Following; bool two = w > 560f && h < 420f; if (two) { row = Mathf.Min((h - gap * 2f) / 3f, 104f); }
            for (int g = 0; g < Goals; g++)
            {
                float cw = two ? (w - 10f) * 0.5f : w; var r = two ? new Rect(x + g % 2 * (cw + 10f), y + g / 2 * (row + gap), cw, row) : new Rect(x, y + g * (row + gap), w, row); bool done = GoalDone(g), locked = g == TheShip && !ReadyForShip, on = g == f; if (on) Box(new Rect(r.x - 3f, r.y - 3f, r.width + 6f, r.height + 6f), new Color(1f, 0.82f, 0.35f), 15f); Box(r, done ? new Color(0.12f, 0.3f, 0.22f) : new Color(0.12f, 0.2f, 0.3f));
                TouchHud.Disc(r.x + 34f, r.y + 32f, 23f, done ? new Color(0.25f, 0.62f, 0.38f) : GoalColors[g], new Color(1f, 1f, 1f, 0.9f)); GoalIcon(g, new Vector2(r.x + 34f, r.y + 32f), 38f, locked ? 0.55f : 1f); if (on && !done) RedMark(new Vector2(r.x + 14f, r.y + 13f), 10f);
                words.fontSize = 16; words.alignment = TextAnchor.UpperLeft; words.wordWrap = true; Plain(new Rect(r.x + 66f, r.y + 7f, r.width - 120f, 24f), two ? GoalShort[g] : GoalNames[g], words, Color.white); words.alignment = TextAnchor.UpperRight; Plain(new Rect(r.xMax - 82f, r.y + 7f, 72f, 24f), done ? "Done" : $"{GoalNow(g)}/{GoalOf(g)}", words, done ? new Color(0.55f, 1f, 0.65f) : new Color(1f, 0.86f, 0.5f));
                note.fontSize = 13; string s = done ? DoneText[g] : BestClue(g); Plain(new Rect(r.x + 66f, r.y + 28f, r.width - 78f, row - 30f), s, note, new Color(0.84f, 0.93f, 1f)); if (row > 84f && !done) { words.fontSize = 11; words.alignment = TextAnchor.LowerRight; Plain(new Rect(r.x, r.yMax - 20f, r.width - 10f, 16f), on ? "Next in the story" : locked ? "After the other four" : "Tap to follow", words, on ? new Color(1f, 0.82f, 0.35f) : new Color(0.6f, 0.72f, 0.84f)); }
                if (!done && !locked && Tap(r)) { save.follow = g; fx.Play("Chime", 0.4f); GameState.MarkDirty(); }
            }
        }
        static readonly string[] DoneText = { "The ship's shield is gone.", "It's part of Flex's glove now: the Tractor Beam.", "The choir is complete. The frogs gave you their whistle.", "The wind gave Nyx a sky feather.", "The moths are home." };
        GUIStyle note;

        void CluesTab(float x, float y, float w, float h)
        {
            var known = new List<int>(); for (int i = Clues.Length - 1; i >= 0; i--) if (Knows(i)) known.Add(i); words.wordWrap = true;
            if (known.Count == 0) { words.fontSize = 16; words.alignment = TextAnchor.UpperCenter; Plain(new Rect(x + 20f, y + 40f, w - 40f, 120f), "No clues yet.\nLook for trees, bushes and mushrooms that glow. Nyx can hear them talk.", words, new Color(0.84f, 0.93f, 1f)); return; }
            float at = y; int k = cluePage, shown = 0; note.fontSize = 14; for (; k < known.Count; k++)
            {
                var c = Clues[known[k]]; float th = note.CalcHeight(new GUIContent(c.text), w - 72f), rh = Mathf.Max(56f, th + 32f); if (at + rh > y + h - (known.Count > 4 ? 40f : 0f)) break; var r = new Rect(x, at, w, rh); Box(r, new Color(0.12f, 0.2f, 0.3f)); GoalIcon(c.nyx ? 5 : 5, new Vector2(r.x + 28f, r.y + 28f), 38f);
                words.fontSize = 14; words.alignment = TextAnchor.UpperLeft; Plain(new Rect(r.x + 56f, r.y + 6f, w - 120f, 20f), c.who + (c.where != "" ? ", " + c.where : ""), words, new Color(1f, 0.86f, 0.5f)); if (c.goal >= 0) GoalIcon(c.goal, new Vector2(r.xMax - 20f, r.y + 18f), 24f, GoalDone(c.goal) ? 0.4f : 1f); Plain(new Rect(r.x + 56f, r.y + 25f, w - 72f, th + 4f), c.text, note, Color.white); at += rh + 6f; shown++;
            }
            if (cluePage > 0 || k < known.Count) { var r = new Rect(x + w * 0.5f - 80f, y + h - 34f, 160f, 34f); Box(r, new Color(0.3f, 0.38f, 0.5f), 17f); words.fontSize = 14; words.alignment = TextAnchor.MiddleCenter; Plain(r, k < known.Count ? "More" : "Back to the top", words, Color.white); if (Tap(r)) cluePage = k < known.Count ? cluePage + Mathf.Max(1, shown) : 0; }
        }

        int bagPage; Texture2D spinTex;
        /// <summary>Two arrows going round.</summary>
        void SpinPic(Vector2 p)
        {
            if (spinTex == null) { const int N = 64; spinTex = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float dx = x - 31.5f, dy = y - 31.5f, r = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Repeat(Mathf.Atan2(dy, dx) * Mathf.Rad2Deg, 180f), wide = a < 112f ? 3.6f : a < 150f ? 9.5f * (150f - a) / 38f : -1f; spinTex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(wide - Mathf.Abs(r - 19f) + 0.5f))); } spinTex.Apply(); }
            TouchHud.Disc(p.x, p.y, 18f, new Color(0.46f, 0.3f, 0.8f), Color.white); GUI.DrawTexture(new Rect(p.x - 17f, p.y - 17f, 34f, 34f), spinTex);
        }
        void BagTab(float x, float y, float w, float h)
        {
            FillBag(); { var r = new Rect(x + w - 128f, y - 2f, 128f, 32f); Box(r, new Color(0.85f, 0.6f, 0.18f), 16f); button.fontSize = 13; Label(r, bagPage == 0 ? "Treasures >" : bagPage == 1 ? "Outfits >" : bagPage == 2 ? "Guns >" : "< Items", button, Color.white); if (Tap(r)) { bagPage = (bagPage + 1) % 4; fx.Play("Pop", 0.3f); return; } if (bagPage < 2) { var g_ = new Rect(x + w - 222f, y - 2f, 86f, 32f); Box(g_, new Color(0.55f, 0.38f, 0.88f), 16f); Label(g_, "Guns", button, Color.white); if (Tap(g_)) { OpenGuns(arms.Current); return; } } } if (bagPage == GunsPage) { GunPage(x, y, w, h); return; } if (bagPage == 2) { OutfitPage(x, y, w, h); return; } y += 10f; h -= 10f; int section = 0;
            int cols = Wide ? 3 : 2, n = 0; float cw = (w - 10f * (cols - 1)) / cols; float top = y; float rowH = Mathf.Min(58f, (h - 66f) / (Wide ? 5.7f : 8.6f));
            void Head(string s) { section = s == "Power-ups" || s == "Treasures" ? 1 : 0; if (section != bagPage) return; n = (n + cols - 1) / cols; top += n * (rowH + 6f); n = 0; words.fontSize = 14; words.alignment = TextAnchor.UpperLeft; Plain(new Rect(x + 4f, top, w, 20f), s, words, new Color(1f, 0.86f, 0.5f)); top += 21f; }
            void Item(System.Action<Vector2> icon, string name, string line, bool have = true, System.Action tap = null) { if (section != bagPage) return; var r = new Rect(x + n % cols * (cw + 10f), top + n / cols * (rowH + 6f), cw, rowH); Box(r, have ? new Color(0.12f, 0.2f, 0.3f) : new Color(0.1f, 0.14f, 0.2f)); if (have) icon(new Vector2(r.x + 25f, r.center.y)); words.fontSize = 13; words.alignment = TextAnchor.UpperLeft; words.wordWrap = false; Plain(new Rect(r.x + 50f, r.center.y - 19f, cw - 54f, 18f), have ? name : "?", words, Color.white); note.fontSize = 11; note.wordWrap = true; Plain(new Rect(r.x + 50f, r.center.y - 2f, cw - 56f, 28f), have ? line : "Not found yet", note, new Color(0.78f, 0.88f, 0.97f)); words.wordWrap = true; n++; if (tap != null && Tap(r)) tap(); }
            Head("Key items"); Item(p => GoalIcon(6, p, 40f), "Tractor Beam", "Grab, carry, throw", save.beam); Item(p => GoalIcon(2, p, 38f), "Frog whistle", "Calls the choir", GoalDone(Frogs)); Item(p => GoalIcon(3, p, 38f), "Sky feather", "Nyx can hold on in any wind", GoalDone(Race)); if (HasSpin) Item(SpinPic, "The Spin", input.OnPad ? "On Nyx: D-pad left or right" : "On Nyx: flick the joystick twice to one side"); if (save.thunder) Item(p => { TouchHud.Disc(p.x, p.y, 19f, new Color(0.16f, 0.24f, 0.5f), new Color(1f, 0.82f, 0.36f)); GoalIcon(3, p, 34f); }, "Storm feather", save.feathers > 0 ? "Charged. Tap to use it" : "Spent. The next storm charges it", true, () => { featherOpen = true; fx.Play("Pop", 0.4f); }); Item(p => GoalIcon(0, p, 38f), "Shield codes", "One from each camp", GoalDone(Camps)); if (save.note) Item(p => NightIcon(0, p, 40f), "Scratched note", "Tap to look at it", true, () => { noteOpen = true; fx.Play("Pop", 0.4f); }); if ((save.drawings & 31) != 0) Item(p => NightIcon(0, p, 40f), "Treasure drawings", $"{Count(save.drawings & 31)} of 5 found, {Count(save.drawings >> 5)} dug up. Tap to look", true, NextDrawing); if (save.heartPieces > 0) Item(p => { GUI.color = new Color(1f, 0.45f, 0.55f); GUI.DrawTexture(new Rect(p.x - 14f, p.y - 14f, 28f, 28f), heart); GUI.color = Color.white; }, "Heart pieces", $"{save.heartPieces} of 9. Three make a heart"); if (save.shell) Item(p => NightIcon(1, p, 40f), "Shell", "It hums when you hold it"); if (save.pearl) Item(p => NightIcon(2, p, 40f), "Moon Pearl", "A piece of moonlight, still warm");
            Head("Ammo"); Item(p => Icon(0, p, 44f), GunInfo.Of(Gun.Cannon).name, "Never runs out", true, () => OpenGuns(Gun.Cannon)); for (int i = 0; i < 2; i++) { int k = i; var g = arms.slot[i]; if (g != Gun.None) Item(p => Icon(GI(g), p, 44f), GunInfo.Of(g).name, $"{arms.ammo[k]} of {GunInfo.Of(g).most}. {GunInfo.Of(g).job}", true, () => OpenGuns(g)); }
            { int kinds = Count(Owned.known); if (kinds > 0) Item(p => Icon(0, p, 40f, 0.6f), "Weapon rack", $"{kinds} of {RackOrder.Length} found. Tap to look at them", true, () => OpenGuns(arms.Current)); } { Head("Power-up"); Item(p => { TouchHud.Disc(p.x, p.y, 18f, GoldC, Color.white); GUI.DrawTexture(new Rect(p.x - 12f, p.y - 12f, 24f, 24f), TouchHud.BoltPic()); }, "Infinite Nyx", Soul_.Full ? "Ready! Tap the gold button" : "Souls and good deeds fill her bar"); } Head("Treasures"); if (save.gunSeen != 0 || save.gunFinds != 0) Item(p => Icon(GI(Gun.Acorn), p, 42f), "Gun secrets", $"{Count(save.gunFinds)} of {Secrets}. Things only one gun can open"); Item(p => GoalIcon(7, p, 38f), "Chests", $"{Count(save.chests)} of {chests.Count}"); Item(p => { GUI.color = new Color(1f, 0.78f, 0.16f); GUI.DrawTexture(new Rect(p.x - 16f, p.y - 16f, 32f, 32f), heart); GUI.color = Color.white; }, "Golden hearts", save.golden.ToString()); if (save.blooms != 0) Item(p => NightIcon(3, p, 40f), "Night flowers", $"{Count(save.blooms)} of {buds.Count} awake"); if (save.page) Item(p => GoalIcon(4, p, 38f), "Sketchbook page", "A ship, drawn by someone scared"); if (save.lunch) Item(p => GoalIcon(0, p, 38f), "Alien lunch", "It moved. Keep the lid on");
        }

        static readonly float[] FlySpeeds = { 13.25f, 15.5f, 18f, 21f }, RunSpeeds = { 7f, 8.5f, 10f, 12f };
        void ApplySpeed() { save.flySpeed = Mathf.Clamp(save.flySpeed, 0, 3); save.runSpeed = Mathf.Clamp(save.runSpeed, 0, 3); tuning.cruiseSpeed = FlySpeeds[save.flySpeed]; tuning.boostMultiplier = 1.7f; tuning.speedChange = 11f; walk.runSpeed = RunSpeeds[save.runSpeed]; }
        void SettingsPage(float w, float y)
        {
            float x = w * 0.5f, step = Wide ? 47f : 58f; { float rw = Mathf.Min(420f, w - 40f); if (DifficultyCard.Row(new Rect(x - rw * 0.5f, y, rw, 44f))) { SetHearts(); fx.Play("Pop", 0.5f); } DifficultyCard.Line(new Rect(x - rw * 0.5f, y + 46f, rw, 18f)); y += step + 14f; } if (Wide) x -= 136f; int k = 0; void Next() { k++; if (!Wide || k % 2 == 0) y += step; if (Wide) x = w * 0.5f + (k % 2 == 0 ? -136f : 136f); } if (Btn(x, y, $"Nyx's speed: {save.flySpeed + 1} of 4", new Color(0.55f, 0.38f, 0.88f))) { save.flySpeed = (save.flySpeed + 1) % 4; ApplySpeed(); GameState.MarkDirty(); } Next();
            if (Btn(x, y, $"Flex's speed: {save.runSpeed + 1} of 4", new Color(0.55f, 0.38f, 0.88f))) { save.runSpeed = (save.runSpeed + 1) % 4; ApplySpeed(); GameState.MarkDirty(); } Next();
            if (Btn(x, y, shine.TooSlow ? "Glow: off (too slow)" : shine.Glow ? "Glow: on" : "Glow: off", new Color(0.86f, 0.55f, 0.2f))) { shine.Glow = !shine.Glow; save.glow = shine.Glow; GameState.MarkDirty(); } Next();
            if (Btn(x, y, save.softFlash ? "Lightning: soft glow" : "Lightning: normal", new Color(0.3f, 0.5f, 0.72f))) { save.softFlash = !save.softFlash; GameState.MarkDirty(); } Next();
            if (Soul_.sawInfinite) { var set = GameState.Data.settings; if (Btn(x, y, set.skipChange ? "Transformation: Off" : "Transformation: On", new Color(0.86f, 0.62f, 0.12f))) { set.skipChange = !set.skipChange; GameState.Save(); } Next(); }
            { var set = GameState.Data.settings; if (Btn(x, y, set.ownLooks ? "Level looks: Off" : "Level looks: On", new Color(0.36f, 0.6f, 0.26f))) { EndJar(); set.ownLooks = !set.ownLooks; Outfits.DressAll(); GameState.Save(); } Next(); }
            if (Btn(x, y, "How to play", new Color(0.27f, 0.62f, 0.42f))) { howOpen = true; howPage = 0; } Next();
            if (Btn(x, y, "Back to the village", new Color(0.25f, 0.5f, 0.9f))) { paused = settings = false; EndDrop(20f); LeaveInside(); StandAt(new Vector3(map.start.x, land.Height(map.start.x, map.start.z), map.start.z), map.start.yaw); land.Update(walk.Position, true); } Next();
            if (Btn(x, y, "Start over", new Color(0.7f, 0.3f, 0.3f))) { if (sureT > Time.unscaledTime) { NewRun(); GameState.Save(); SceneManager.LoadScene(SceneManager.GetActiveScene().name); } else sureT = Time.unscaledTime + 4f; } if (sureT > Time.unscaledTime) Label(new Rect(0f, y + 48f, w, 20f), "Tap again to start over from the beginning", button, new Color(1f, 0.75f, 0.7f)); Next(); if (!Wide && sureT > Time.unscaledTime) y += 16f;
            if (WebPilot.Active && Btn(x, y, "Title screen", new Color(0.4f, 0.45f, 0.55f))) { GameState.Save(); SceneManager.LoadScene(WebPilot.MenuScene); }
        }
        float sureT;
    }
}
