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
        void QuietMark(Vector2 p, float size, int icon) { TouchHud.Disc(p.x, p.y, size, new Color(1f, 1f, 1f, 0.72f), new Color(1f, 1f, 1f, 0.25f)); if (icon >= 0) GoalIcon(icon, p, size * 1.7f, 0.85f); else { int was = button.fontSize; button.fontSize = Mathf.RoundToInt(size * 1.35f); Plain(new Rect(p.x - 15f, p.y - 15f, 30f, 29f), "1", button, PCard); button.fontSize = was; } }
        string PlaceLine() => place == Place.Trail ? sideOn || Me.z > TrailRoute.O.z + 300f ? "Hollow Tree Run" : "Mossy Trail" : place == Place.Beach ? tunnelOn ? "Under the Sea" : gloomOn || shaftOn ? "Glowshroom Caves" : "Tropical Beach" : place == Place.Ceibah ? CeibahLine : place == Place.Woods ? "Enchanted Forest" : place == Place.River ? coveOn ? CoveLine : "Frog Bog" : place == Place.Crab ? "The crabs' secret cave" : place == Place.Frog ? "The frog party" : place == Place.Grove ? "The Secret Grove" : place == Place.Cave ? "Inside Glowshroom Caves" : place == Place.Ship ? ShipLine : "";
        void GoalText()
        {
            if (QueenThere) return;             var r = GoalLine; int f = Following; string s = place != Place.Out && PlaceLine() != "" ? PlaceLine() : place == Place.Out && StoryGoal == 100 ? "Something moved by the path" : f < 0 ? StoryIsDoors ? TrailBeaten ? "Go to the driftwood doors" : "Go to the carved doors" : "The forest is safe" : f == TheShip ? save.shipDown ? "Board the ship" : "Fly close to the ship" : GoalShort[f] + (GoalOf(f) > 1 ? $"  {GoalNow(f)}/{GoalOf(f)}" : ""); words.fontSize = 13; float w = words.CalcSize(new GUIContent(s)).x + 38f; Box(new Rect(r.x, r.y, w, r.height), new Color(0.05f, 0.1f, 0.18f, 0.5f)); int icon = place == Place.Trail || place == Place.Beach || place == Place.River || place == Place.Crab || place == Place.Grove || place == Place.Frog ? -1 : place == Place.Cave ? ThePart : place == Place.Ship ? TheShip : f; if (icon >= 0) GoalIcon(icon, new Vector2(r.x + 16f, r.center.y), 21f); words.alignment = TextAnchor.MiddleLeft; Plain(new Rect(r.x + 30f, r.y, w, r.height), s, words, Color.white);
        }
        /// <summary>The exact spot shows only when you are nearly there.</summary>
        void GoalSign(Vector3 me, float w, float h) { if (StoryGoal == 100) { if (introDone && Vector3.Distance(FirstFight, me) < 75f) StorySign(FirstFight + Vector3.up * 3f, me, w, h); return; } int f = Following; if (f < 0 || f == TheShip && !save.shipDown || !GoalPlace(f, out var at)) return; float d = Vector3.Distance(at, me); if (d > 62f) return; StorySign(at + Vector3.up * (f == Race ? 0f : 3f), me, w, h); }
        void StorySign(Vector3 at, Vector3 me, float w, float h) { signIcon = -2; Sign(at, me, Color.white, -1, "!", w, h, 7f); signIcon = -1; }
        void TouchSign(Vector3 at, Vector3 me, Color c, int goalIcon, float w, float h) { signIcon = goalIcon; Sign(at, me, c, -1, "", w, h, 7f); signIcon = -1; }
        int signIcon = -1;

        // ---------------------------------------------------------------- the pause screen

        GUIStyle note;

        void CluesTab(float x, float y, float w, float h)
        {
            var known = new List<int>(); for (int i = Clues.Length - 1; i >= 0; i--) if (Knows(i)) known.Add(i); words.wordWrap = true;
            if (known.Count == 0) { words.fontSize = 16; words.alignment = TextAnchor.UpperCenter; Plain(new Rect(x + 20f, y + 40f, w - 40f, 120f), "No clues yet.\nLook for trees, bushes and mushrooms that glow. Nyx can hear them talk.", words, new Color(0.84f, 0.93f, 1f)); return; }
            float at = y; int k = cluePage, shown = 0; note.fontSize = 14; for (; k < known.Count; k++)
            {
                var c = Clues[known[k]]; float th = note.CalcHeight(new GUIContent(c.text), w - 72f), rh = Mathf.Max(56f, th + 32f); if (at + rh > y + h - (known.Count > 4 ? 40f : 0f)) break; var r = new Rect(x, at, w, rh); Box(r, PCard); GoalIcon(c.nyx ? 5 : 5, new Vector2(r.x + 28f, r.y + 28f), 38f);
                words.fontSize = 14; words.alignment = TextAnchor.UpperLeft; Plain(new Rect(r.x + 56f, r.y + 6f, w - 120f, 20f), c.who + (c.where != "" ? ", " + c.where : ""), words, new Color(1f, 0.86f, 0.5f)); if (c.goal >= 0) GoalIcon(c.goal, new Vector2(r.xMax - 20f, r.y + 18f), 24f, GoalDone(c.goal) ? 0.4f : 1f); Plain(new Rect(r.x + 56f, r.y + 25f, w - 72f, th + 4f), c.text, note, Color.white); at += rh + 6f; shown++;
            }
            if (cluePage > 0 || k < known.Count) { var r = new Rect(x + w * 0.5f - 80f, y + h - 34f, 160f, 34f); Box(r, PSel, 17f); words.fontSize = 14; words.alignment = TextAnchor.MiddleCenter; Plain(r, k < known.Count ? "More" : "Back to the top", words, Color.white); if (Tap(r)) cluePage = k < known.Count ? cluePage + Mathf.Max(1, shown) : 0; }
        }

        Texture2D spinTex;
        /// <summary>Two arrows going round.</summary>
        void SpinPic(Vector2 p)
        {
            if (spinTex == null) { const int N = 64; spinTex = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float dx = x - 31.5f, dy = y - 31.5f, r = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Repeat(Mathf.Atan2(dy, dx) * Mathf.Rad2Deg, 180f), wide = a < 112f ? 3.6f : a < 150f ? 9.5f * (150f - a) / 38f : -1f; spinTex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(wide - Mathf.Abs(r - 19f) + 0.5f))); } spinTex.Apply(); }
            TouchHud.Disc(p.x, p.y, 18f, new Color(0.46f, 0.3f, 0.8f), Color.white); GUI.DrawTexture(new Rect(p.x - 17f, p.y - 17f, 34f, 34f), spinTex);
        }
    }
}
