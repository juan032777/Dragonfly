using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The levels as places in the open world (claude/fix-list-dec-27.md, E3 to E5): their round door pictures on the map and the compass, the scene in which a level's doors open
    /// for the first time, the first small fight that opens level 1, and the one place the player has picked on the map to be guided to.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- the list of levels

        enum LevelIs { Closed, Open, Beaten }
        /// <summary>One line for each level. Levels 2 to 5 are added here when they can be played: number, name, doors, and how far the player is.</summary>
        class LevelSpot { public Vector3 spot; public System.Func<bool> shown; public Vector3 at => doors != null ? doors.at : spot; public int n; public string name, shut = "The vines still hold these doors shut"; public Doors doors; public System.Func<LevelIs> state; public System.Func<string> best; public (string words, System.Func<bool> won)[] goals; }
        readonly List<LevelSpot> levels = new List<LevelSpot>();
        void SetUpLevels()
        {
            levels.Add(new LevelSpot { n = 1, name = "Mossy Trail", doors = doorIn, state = () => TrailBeaten ? LevelIs.Beaten : doorIn.lit ? LevelIs.Open : LevelIs.Closed, best = () => save.trailBest > 0f ? Clock_(save.trailBest) : "", goals = new (string, System.Func<bool>)[] { ("All 3 carvings", () => (save.trail & GoalBit) != 0), ($"Under {Clock_(TrailTarget)}", () => (save.trail & GoalBit * 2) != 0), ("No falls", () => (save.trail & GoalBit * 4) != 0) } });
            levels.Add(new LevelSpot { n = 2, name = "Tropical Beach", shut = "Still shut. Beat level 1 first", doors = beachIn, state = () => (save.beach & BeachWon) != 0 ? LevelIs.Beaten : beachIn.lit ? LevelIs.Open : LevelIs.Closed, best = () => save.beachBest > 0f ? Clock_(save.beachBest) : "", goals = new (string, System.Func<bool>)[] { ("All 3 shells", () => (save.beach & BeachGoal) != 0), ($"Under {Clock_(BeachTarget)}", () => (save.beach & BeachGoal * 2) != 0), ("No falls", () => (save.beach & BeachGoal * 4) != 0) } });
            levels.Add(new LevelSpot { n = 3, name = "Frog Bog", shut = "Still shut. Beat level 2 first", doors = bogIn, state = () => RiverBeaten ? LevelIs.Beaten : bogIn.lit ? LevelIs.Open : LevelIs.Closed, best = () => save.riverBest > 0f ? Clock_(save.riverBest) : "", goals = new (string, System.Func<bool>)[] { ("All babies at the first try", () => (save.river & RiverGoal) != 0), ("The heron, no heart lost", () => (save.river & RiverGoal * 2) != 0), ($"Under {Clock_(RiverTarget)}", () => (save.river & RiverGoal * 4) != 0) } });
            levels.Add(new LevelSpot { n = 4, name = "Enchanted Forest", shut = "Still shut. Beat level 3 first", doors = woodsIn, state = () => WoodsBeaten ? LevelIs.Beaten : woodsIn.lit ? LevelIs.Open : LevelIs.Closed, best = () => save.woodsBest > 0f ? Clock_(save.woodsBest) : "", goals = new (string, System.Func<bool>)[] { ("All 3 hidden chests", () => (save.woods & WoodsGoal) != 0), ($"Hit {WoodsThrown} times or less on Heru", () => (save.woods & WoodsGoal * 2) != 0), ($"Under {Clock_(WoodsTarget_)}", () => (save.woods & WoodsGoal * 4) != 0) } });
            levels.Add(new LevelSpot { n = 5, name = "Ancient Forest", shut = "Still shut. Beat level 4 first", doors = ceIn, state = () => CeibahBeaten ? LevelIs.Beaten : ceIn.lit ? LevelIs.Open : LevelIs.Closed, best = () => save.ceibahBest > 0f ? Clock_(save.ceibahBest) : "", goals = new (string, System.Func<bool>)[] { ($"Hit or fell {CeibahHits} times or less", () => (save.ceibah & CeGoal) != 0), ($"Under {Clock_(CeibahTarget)}", () => (save.ceibah & CeGoal * 2) != 0), ("Catch La Misteriosa", () => (save.ceibah & CeGoal * 4) != 0) } });
            bossSpot = new LevelSpot { n = 6, name = "La Misteriosa", spot = Tree, shown = () => BossKnown, state = () => BossDone ? LevelIs.Beaten : LevelIs.Open, best = () => save.bossBest > 0f ? Clock_(save.bossBest) : "", goals = new (string, System.Func<bool>)[] { ("Catch her", () => BossDone) } }; levels.Add(bossSpot);
            if (doorIn.lit) save.doorsSeen |= 2;      // an older save: these doors are open already, no scene
        }

        // ---------------------------------------------------------------- the first small fight

        /// <summary>Two Scouts wait at this place beside the path until he comes. Nothing else of the Greys shows up before they are beaten.</summary>
        Vector3 FirstFight { get { if (firstFight.y < -900f) firstFight = OpenNear(-62f, -418f, 60f); return firstFight; } } Vector3 firstFight = Vector3.down * 999f; bool welcomeMore; float doorsSoon = -1f; int doorsNext;
        void Welcome(float dt, Vector3 me, bool there)
        {
            if (doorsSoon > 0f && place == Place.Out && !Talking && fightT <= 0f && there && (mode == Mode.Fly || walk.OnGround)) { doorsSoon -= dt; if (doorsSoon <= 0f) OpenDoorsScene(levels[doorsNext]); } if (save.welcomed) return; float d = Vector3.Distance(me, FirstFight);
            if (!welcomeHere) { if (there && introDone && playT > 2.2f && !Talking && d < 105f) { welcomeHere = true; Vector3 to = (me - FirstFight).normalized, side = Vector3.Cross(Vector3.up, to); foreach (float s in new[] { -2.6f, 2.6f }) { var p = FirstFight + side * s; p.y = land.Height(p.x, p.z) + 0.3f; AddGrey(GreyKind.Scout, p, WelcomeGroup, 22f, false).yaw = Bearing(FirstFight, me); } if (!Knows_(Gun.Hornet) && picks.Find(q => q.keep) == null) { var h = FirstFight + to * Mathf.Min(16f, Vector3.Distance(me, FirstFight) * 0.5f); h.y = land.Height(h.x, h.z) + 1f; Drop(PickKind.Gun, Gun.Hornet, GunInfo.Of(Gun.Hornet).load * 2, h).keep = true; } } return; }      // the first automatic lies on the way to the first fight
            // With the Hornets in his hands two are over in a moment, so three more drop in, once.
            if (greys.Alive(WelcomeGroup) == 0 && !welcomeMore && arms.Holds(Gun.Hornet)) { welcomeMore = true; Big("More of them!"); fx.Play("Alarm", 0.5f); Vector3 c = Vector3.MoveTowards(FirstFight, me, 2f); for (int i = 0; i < 3; i++) { float a = i * 2.1f + 0.4f; AddGrey(GreyKind.Scout, new Vector3(c.x + Mathf.Sin(a) * 6f, land.Height(c.x, c.z) + 13f + i * 2f, c.z + Mathf.Cos(a) * 6f), WelcomeGroup, 24f, true); } return; }
            if (greys.Alive(WelcomeGroup) == 0) { welcomeMore = false; save.welcomed = true; save.welcomedAt = save.runTime; GameState.Save(); fx.Play("LevelClear", 0.6f); Big("You beat them!"); Drop(PickKind.Heart, Gun.None, 0, FirstFight + Vector3.up * 1.5f); if (!doorIn.lit) { doorsNext = 0; doorsSoon = 1.2f; } }
            else if (d > 170f) { welcomeHere = welcomeMore = false; SendAway(WelcomeGroup); }
        }

        // ---------------------------------------------------------------- the doors open

        /// <summary>About five seconds, only the first time: the view flies to the doors, moths land on them, the plants slide off, the carvings light up line by line, the stone glows, they open a crack, and back.</summary>
        void OpenDoorsScene(LevelSpot l)
        {
            var d = l.doors; int bit = 1 << l.n; if (d == null || d.lit || (save.doorsSeen & bit) != 0) { Light(d, true); return; } save.doorsSeen |= bit; GameState.Save(); Hush(); foreach (var s in greys.shots) s.on = false; Vector3 e0 = cam.transform.position; Quaternion q0 = cam.transform.rotation; float f0 = cam.fieldOfView; Vector3 vines = d.vines.transform.position, eye = d.Spot(1.6f, 4.4f, -15.5f), look = d.Spot(0f, 5.4f, 0f); sceneLook = look; float dist = Vector3.Distance(e0, eye), more = Mathf.Clamp(dist / 170f, 0f, 1.6f); Color loose = d.beach ? new Color(0.92f, 0.82f, 0.55f) : new Color(0.3f, 0.6f, 0.25f); int line = 0; bool stone = false, crack_ = false; fx.Play("Whoosh", 0.4f);
            var show = new Film("Doors" + l.n) { time = 5.4f + 2f * more }; show.step = (t0, dt) =>
            {
                // Far away: a longer flight there and back, high over the trees. t is the time as it runs at the doors.
                float t = Mathf.Clamp(t0 - more, 0f, 4.55f + 0.85f), go = S(0f, 1.05f + more, t0), home = S(4.55f + more, 5.4f + 2f * more, t0), k = go * (1f - home); Vector3 at = Vector3.Lerp(e0, eye + d.Spot(-1.2f * S(1f, 4.5f, t), 0f, 0f) - d.at, k) + Vector3.up * Mathf.Max(4.5f, dist * 0.24f) * Mathf.Sin(k * Mathf.PI); cam.transform.SetPositionAndRotation(at, Quaternion.LookRotation(Vector3.Slerp(q0 * Vector3.forward, (look - at).normalized, k))); cam.fieldOfView = Mathf.Lerp(f0, cam.aspect < 1f ? 58f : 42f, k); camPos = at;
                if (dt > 0f && t > 0.6f && t < 2.3f) for (int i = 0; i < 2; i++) { Vector3 to = d.Spot(Random.Range(-3.2f, 3.2f), Random.Range(1f, 9f), -0.8f), from_ = to + new Vector3(Random.Range(-4f, 4f), Random.Range(2f, 5f), Random.Range(-4f, 4f)); fx.Mote(from_, (to - from_) / 0.8f, new Color(0.95f, 0.9f, 1f), 0.5f, 0.9f); }
                float off = S(1.5f, 2.5f, t); d.vines.transform.position = vines + Vector3.down * 10f * off * off; if (dt > 0f && off > 0f && off < 1f && Mathf.Repeat(t, 0.12f) < dt) fx.Burst(d.Spot(Random.Range(-3f, 3f), Random.Range(0.5f, 5f), -1f), loose, 10, 3f, 0.35f, 0.8f); if (off >= 1f) d.vines.SetActive(false);
                int lines = Mathf.Clamp(Mathf.FloorToInt((t - 2.2f) / 0.22f), 0, 5); if (lines > line) { line = lines; fx.Play("Ting", 0.6f, 0.03f, 0f); fx.Burst(d.Spot(line % 2 == 0 ? 2f : -2f, 1.4f + line * 1.5f, -0.9f), new Color(0.4f, 1f, 0.55f), 16, 2.5f, 0.3f, 0.7f); } DoorGlow(d, line * 0.17f + (stone ? 0.15f : 0f)); if (t > 3.35f) { if (!stone) { stone = true; fx.Play("Chime", 1f); fx.Play("LevelStart", 0.6f); fx.Burst(d.Spot(0f, 9.5f, -1.2f), new Color(0.4f, 1f, 0.55f), 70, 6f, 0.4f, 1.2f); } } else d.heart?.Set(0f, 0f);
                if (t > 3.6f) { if (!crack_) { crack_ = true; fx.Play("Boom", 0.5f); shake = 0.3f; d.lit = true; d.ajar = 0.2f; } if (dt > 0f) StepDoors(d, dt, 99f); }
            };
            show.end = () => { d.vines.transform.position = vines; Light(d, true); d.ajar = 0.12f; iconPop = 2.2f; popLevel = l.n; fx.Play("Pop", 0.7f); Toast($"Level {l.n} is open: {l.name}. It's on your map"); if (l.n == 1) StoryAfterDoors(); else if (l.n == 2) StoryAfterBeachDoors(); }; film = show; glance = glanceLong = show.time + 1f; glanceWords = ""; glanceThen = null; show.step(0f, 0f);
        }
        float iconPop; int popLevel;
        /// <summary>What the two of them say when level 1 is open: go where you like.</summary>
        void StoryAfterDoors() { Say("Nyx", "Look at that. The old doors are awake again."); Say("Flex", "Doors, camps, races... Where do we start?"); Say("Nyx", "Wherever you like."); }

        // ---------------------------------------------------------------- the pictures

        Texture2D doorPic, vinePic; readonly Dictionary<int, Texture2D> signPics = new Dictionary<int, Texture2D>();
        /// <summary>A small round carved door with the level's number. Closed: gray with vines. Open: glowing green. Beaten: gold, with a mark for each goal.</summary>
        void LevelIcon(Vector2 p, float r, LevelSpot l)
        {
            if (l == bossSpot && l != null) { OwlIcon(p, r); return; } if (doorPic == null) DoorPictures(); var is_ = l.state(); float beat = is_ == LevelIs.Open ? 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3f) : 0f; if (iconPop > 0f && popLevel == l.n) { float u = Mathf.Clamp01((2.2f - iconPop) / 0.7f); r *= 1f + 0.9f * Mathf.Sin(u * Mathf.PI); beat = 1f; }
            if (is_ == LevelIs.Open) TouchHud.Disc(p.x, p.y, r * (1.22f + 0.12f * beat), new Color(0.35f, 1f, 0.5f, 0.22f + 0.2f * beat), Color.clear); Color c = is_ == LevelIs.Closed ? new Color(0.60f, 0.63f, 0.66f) : is_ == LevelIs.Open ? new Color(0.30f, 0.86f, 0.44f) : new Color(1f, 0.79f, 0.27f); c.a = TouchHud.Fade; var box = new Rect(p.x - r, p.y - r, r * 2f, r * 2f); GUI.color = c; GUI.DrawTexture(box, doorPic); if (is_ == LevelIs.Closed) { GUI.color = new Color(0.24f, 0.48f, 0.22f); GUI.DrawTexture(box, vinePic); } if (SignPic(l.n) is Texture2D sign) { Color s = l.n == 1 ? new Color(0.90f, 1f, 0.72f) : new Color(1f, 0.92f, 0.86f); if (is_ == LevelIs.Closed) s = Color.Lerp(s, new Color(0.72f, 0.74f, 0.76f), 0.75f); s.a = TouchHud.Fade; GUI.color = s; GUI.DrawTexture(box, sign); } GUI.color = Color.white;
            int was = button.fontSize; button.fontSize = Mathf.Max(8, Mathf.RoundToInt(r * 0.95f)); Plain(new Rect(p.x - 20f, p.y - 20f + r * 0.08f, 40f, 40f), l.n.ToString(), button, is_ == LevelIs.Closed ? new Color(0.22f, 0.24f, 0.26f) : new Color(0.05f, 0.17f, 0.08f)); button.fontSize = was;
            if (is_ == LevelIs.Beaten && r > 11f) for (int i = 0; i < l.goals.Length; i++) { bool won = l.goals[i].won(); TouchHud.Disc(p.x + (i - 1) * r * 0.66f, p.y + r * 1.12f, r * 0.24f, won ? new Color(1f, 0.93f, 0.45f) : new Color(0.25f, 0.28f, 0.34f), Color.white); }
        }
        /// <summary>What the level is about, on its door behind the number: a leaf for Mossy Trail, a shell for Tropical Beach. New levels: one more shape here.</summary>
        Texture2D SignPic(int n)
        {
            if (signPics.TryGetValue(n, out var had)) return had; if (n > 2) return signPics[n] = null; const int N = 128; var tex = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float u = (x - 63.5f) / 63.5f, v = (y - 63.5f) / 63.5f, inside, g = 1f; float Edge(float q) => Mathf.Clamp01(q * 26f); if (n == 1)
                {
                    float p = (u + v) * 0.7071f, q = (u - v) * 0.7071f, half = 0.47f * (1f - Mathf.Pow(Mathf.Abs(p + 0.04f) / 0.74f, 1.7f)); inside = p > -0.78f && p < 0.70f ? Edge(half - Mathf.Abs(q)) : 0f; float stem = p < -0.55f && p > -0.84f ? Edge(0.05f - Mathf.Abs(q)) : 0f; inside = Mathf.Max(inside, stem); g = Mathf.Lerp(1f, 0.66f, Edge(0.022f - Mathf.Abs(q))); float vein = Mathf.Abs(Mathf.Repeat(p - Mathf.Abs(q) * 0.8f + 2f, 0.26f) - 0.13f); g = Mathf.Min(g, Mathf.Lerp(1f, 0.78f, Edge(0.016f - vein)));
                }
                else
                {
                    float w = v + 0.56f, r = Mathf.Sqrt(u * u + w * w), a = Mathf.Atan2(u, w) * Mathf.Rad2Deg; inside = w > 0f ? Edge(1.12f + 0.06f * Mathf.Cos(a * 12f * Mathf.Deg2Rad) - 0.0052f * Mathf.Abs(a) * Mathf.Abs(a) / 60f - r) * Edge((60f - Mathf.Abs(a)) / 57.3f * r) : 0f; float rib = Mathf.Abs(Mathf.Repeat(a + 15f, 30f) - 15f); rib = Mathf.Abs(rib - 15f) / 57.3f * r; g = Mathf.Lerp(1f, 0.70f, Edge(0.020f - rib) * Mathf.Clamp01(r * 3f - 0.6f)); float foot = v < -0.44f && v > -0.68f ? Edge(0.17f + (v + 0.68f) * 0.35f - Mathf.Abs(u)) : 0f; inside = Mathf.Max(inside, foot); if (r > 1.02f) g *= 0.93f;
                }
                tex.SetPixel(x, y, new Color(g, g, g, inside * 0.96f));
            }
            tex.Apply(); return signPics[n] = tex;
        }
        void DoorPictures()
        {
            const int N = 96; doorPic = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; vinePic = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float u = (x - 47.5f) / 47.5f, v = (y - 47.5f) / 47.5f, d = Mathf.Sqrt(u * u + v * v), edge = Mathf.Clamp01((0.98f - d) * 40f), g = 1f; float Line(float q, float w) => Mathf.Clamp01((w - Mathf.Abs(q)) * 40f);
                g = Mathf.Lerp(0.86f, 1f, v * 0.5f + 0.5f); g = Mathf.Lerp(g, 0.34f, Mathf.Clamp01((d - 0.90f) * 40f)); g = Mathf.Lerp(g, 0.45f, Line(d - 0.76f, 0.035f)); if (d < 0.76f) { g = Mathf.Lerp(g, 0.45f, Line(u, 0.028f) * Mathf.Clamp01((Mathf.Abs(v) - 0.44f) * 30f)); float s = Mathf.Abs(u) - 0.42f, spiral = Mathf.Sqrt(s * s + (v - 0.38f) * (v - 0.38f)); g = Mathf.Lerp(g, 0.6f, Line(spiral - 0.13f, 0.022f)); spiral = Mathf.Sqrt(s * s + (v + 0.38f) * (v + 0.38f)); g = Mathf.Lerp(g, 0.6f, Line(spiral - 0.13f, 0.022f)); g = Mathf.Lerp(g, 1.08f, Mathf.Clamp01((0.40f - d) * 30f)); }
                doorPic.SetPixel(x, y, new Color(g, g, g, edge)); float vine = 0f; if (d < 1f) { vine = Mathf.Max(Line(u + 0.42f + 0.16f * Mathf.Sin(v * 7f), 0.07f), Mathf.Max(Line(u - 0.50f + 0.13f * Mathf.Sin(v * 8f + 2f), 0.065f), Line(v - 0.62f + 0.14f * Mathf.Sin(u * 7f + 1f), 0.06f))); for (int i = 0; i < 7; i++) { float cx = i % 2 == 0 ? -0.44f + 0.2f * Mathf.Sin(i * 1.7f) : 0.52f + 0.14f * Mathf.Sin(i * 2.1f), cy = -0.75f + i * 0.25f, q = (u - cx) * (u - cx) + (v - cy) * (v - cy) * 2.2f; if (q < 0.017f) vine = 1f; } } vinePic.SetPixel(x, y, new Color(1f, 1f, 1f, vine * edge));
            }
            doorPic.Apply(); vinePic.Apply();
        }
        /// <summary>The next step of the story, only ever one: the picture of what it leads to, with a red "!" on it. goal: 0 to 4 an objective, 100 the first aliens, 101 level 1's doors.</summary>
        void StoryMark(Vector2 p, float r)
        {
            int g = StoryGoal; float beat = 1.2f * Mathf.Sin(Time.unscaledTime * 3.2f); if (g == 101) LevelIcon(p, r + beat * 0.5f, StoryLevel); else { int i = g == 100 ? Camps : Mathf.Clamp(g, 0, Goals - 1); TouchHud.Disc(p.x, p.y, r + beat * 0.5f, GoalColors[i], Color.white); GoalIcon(i, p, r * 1.62f); } RedMark(p + new Vector2(r * 0.80f, -r * 0.62f), Mathf.Max(6.5f, r * 0.52f));
        }
        int StoryGoal { get { if (!save.welcomed && !save.awake) return 100; int f = Following; return f >= 0 ? f : 101; } }

        // ---------------------------------------------------------------- the place he has picked

        bool guideOn; Vector3 guideAt; string guideName = ""; int guideIcon = -1; LevelSpot guideLevel;
        /// <summary>icon: 0 to 7 a goal picture, -1 a plain pin.</summary>
        void Guide(Vector3 at, string name, int icon, LevelSpot l = null) { guideOn = true; guideAt = at; guideName = name; guideIcon = icon; guideLevel = l; fx.Play("Pop", 0.4f); }
        void GuideMark(Vector2 p, float r) { if (guideLevel != null) { TouchHud.Disc(p.x, p.y, r + 3f, new Color(0.62f, 0.42f, 0.95f, 0.9f), Color.white); LevelIcon(p, r, guideLevel); return; } TouchHud.Disc(p.x, p.y, r, new Color(0.62f, 0.42f, 0.95f, 0.95f), Color.white); if (guideIcon >= RackIcon) Icon(GI(Gun.Hornet), p, r * 1.7f); else if (guideIcon >= 0) GoalIcon(guideIcon, p, r * 1.6f); else TouchHud.Disc(p.x, p.y, r * 0.36f, Color.white, Color.clear); }
        void StepGuide(float dt) { if (iconPop > 0f) iconPop -= dt; if (!guideOn || place != Place.Out) return; Vector3 d = guideAt - Me; d.y = 0f; if (d.magnitude < 13f) { guideOn = false; Toast("Here it is: " + guideName); fx.Play("Chime", 0.5f); } }
        void GuideSign(Vector3 me, float w, float h) { if (!guideOn || place != Place.Out) return; signIcon = -4; Sign(guideAt + Vector3.up * 3f, me, Color.white, -1, "", w, h, 13f); signIcon = -1; }
    }
}
