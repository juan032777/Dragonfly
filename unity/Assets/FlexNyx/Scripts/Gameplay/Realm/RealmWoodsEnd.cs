using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>Level 4 around the edges: from its doors to its doors, the clock and the save on the way, the three goals, the results page (pages 11 to 13) and the doors in the open world.</summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- change these

        /// <summary>The goals: seconds for the whole level, how often Heru may lose him.</summary>
        const float WoodsTarget_ = 840f; const int WoodsThrown = 3; static readonly string[] WoodsPrize = { "150 moths", "A golden heart", "100 moths" };

        // ----------------------------------------------------------------

        const int WoodsSeen = 1, WoodsWon = 2, WoodsSaved = 4, WoodsGoal = 8, AtStory = 100; bool woodsCut = true; float woodsClock; int woodsChests; readonly bool[] woodsNow = new bool[3], woodsNew = new bool[3];
        bool WoodsBeaten => (save.woods & WoodsWon) != 0; bool WoodsOpen => RiverBeaten && (save.doorsSeen & 16) != 0;

        /// <summary>The real thing, through the doors: from the beginning, or from where he was.</summary>
        void EnterLevelFour(bool fresh)
        {
            bool later = !fresh && (save.woods & WoodsSaved) != 0; woodsClock = later ? save.woodsClock : 0f; woodsLost = later ? save.woodsMiss & 255 : 0; woodsChests = later ? save.woodsMiss >> 8 : 0; woodsCut = false; if (!later) { save.woods &= ~WoodsSaved; EnterWoodsOpening(); woodsCut = false; return; }
            int at = save.woodsAt; if (at == AtStory) { EnterWoods(6); FilmTale(); } else EnterWoods(at); woodsCut = false;
        }
        void SaveWoods(int at) { if (woodsCut) return; save.woods |= WoodsSaved; save.woodsAt = at; save.woodsClock = woodsClock; save.woodsMiss = Mathf.Min(255, woodsLost) | woodsChests << 8; GameState.Save(); }
        /// <summary>The picture comes back from black.</summary>
        void FromBlack() { black = 1f; blackDir = -2.2f; }
        void StepWoodsClock(float dt) { woodsClock += dt; }

        void FinishWoods()
        {
            if (woodsCut) { StepOutOfWoods(); FromBlack(); return; } bool first = !WoodsBeaten; Fill(Charge.Level, "Level finished!", Me); save.woods |= WoodsWon; save.woods &= ~WoodsSaved; if (save.woodsBest <= 0f || woodsClock < save.woodsBest) save.woodsBest = woodsClock; int time = (int)woodsClock, got = bitsGot, moths = 0; if (first) save.golden++;
            woodsNow[0] = woodsChests == 7; woodsNow[1] = woodsLost <= WoodsThrown; woodsNow[2] = woodsClock <= WoodsTarget_; for (int i = 0; i < 3; i++) { woodsNew[i] = woodsNow[i] && (save.woods & WoodsGoal << i) == 0; if (woodsNew[i]) save.woods |= WoodsGoal << i; } if (woodsNew[0]) moths = 150; if (woodsNew[1]) save.golden++; if (woodsNew[2]) moths += 100; Earn(moths); GameState.Save(); woodsCut = true;
            LeaveInside(); Light(woodsOut, true); woodsOut.open = 1f; woodsIn.ajar = woodsOut.ajar = 0.25f; Vector3 at = woodsOut.Spot(0f, 0f, -6.5f); at.y = land.Height(at.x, at.z); StandAt(at, woodsOut.yaw + 180f); land.Update(at, true); woodsAsk = 4f; FromBlack(); fx.PlayMusic(RealmMusic, 1f); fx.Play("LevelClear", 1f); trailPage = 11; pageT = 0f; pageTime = time; pageMoths = got; pageFirst = first;
        }

        void WoodsPage(float w, float h)
        {
            GUI.color = new Color(0.03f, 0.03f, 0.10f, 0.86f); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; bool done = trailPage == 11, wide = Wide; float cw = Mathf.Min(w - 28f, 360f), gap = 7f, lx = wide ? w * 0.5f - cw - 8f : (w - cw) * 0.5f, rx = wide ? w * 0.5f + 8f : lx; Color dark = new Color(0.13f, 0.15f, 0.32f), green = new Color(0.14f, 0.38f, 0.24f), gold = new Color(1f, 0.85f, 0.4f), soft = new Color(0.78f, 0.84f, 1f); pageT += Time.unscaledDeltaTime * 0.5f; bool saved = !done && (save.woods & WoodsSaved) != 0;
            float rowH = wide ? 50f : done ? 58f : 50f, all_ = wide ? 0f : 82f + 3f * (rowH + gap) + (done ? 2f * (42f + gap) + 12f + 2f * 56f : 30f + 67f + (saved ? 55f : 0f) + 110f), y = wide ? Mathf.Max(6f, Top - 6f) : Mathf.Max(Top, (h - all_) * 0.5f); big.fontSize = wide ? 28 : done ? 32 : 27; Label(new Rect(0f, y, w, 42f), done ? "Level 4 complete!" : "Level 4: Enchanted Forest", big, new Color(0.84f, 0.80f, 1f)); y += wide ? 34f : 42f; Label(new Rect(20f, y, w - 40f, 24f), done ? "Heru, the Mythical Starlight" : "Enchanted Forest to Jungle Canopy", mid, new Color(1f, 0.93f, 0.75f)); y += wide ? 28f : 40f; float top = y;
            for (int i = 0; i < 3; i++) { bool had = (save.woods & WoodsGoal << i) != 0, show = !done || pageT > 0.7f + i * 0.45f; string name = i == 0 ? "All 3 hidden chests" : i == 1 ? $"Hit {WoodsThrown} times or less on Heru" : done ? $"Under {Clock_(WoodsTarget_)}:  {Clock_(pageTime)}" : $"Finish under {Clock_(WoodsTarget_)}"; PageRow(new Rect(lx, y, cw, rowH), (done ? woodsNow[i] : had) && show ? green : dark, p => GoalMark(p, had && show), name, done && woodsNew[i] ? "You won: " + WoodsPrize[i] : had ? "Prize already won" : "Prize: " + WoodsPrize[i], done && woodsNew[i] ? gold : soft); y += rowH + gap; } if (wide) y = top;
            if (done)
            {
                PageRow(new Rect(rx, y, cw, 42f), dark, p => MothIcon(p, 14f), $"You got {pageMoths} moths", null, soft); y += 42f + gap; PageRow(new Rect(rx, y, cw, 42f), dark, p => { if (pageFirst) { GUI.color = new Color(1f, 0.78f, 0.16f); GUI.DrawTexture(new Rect(p.x - 14f, p.y - 14f, 28f, 28f), heart); GUI.color = Color.white; } else GoalMark(p, true, 14f); }, pageFirst ? "First win: a golden heart!" : $"Best time: {Clock_(save.woodsBest)}", null, soft); y += 42f + gap + 12f;
                if (PageButton(new Rect(rx, y, cw, 48f), "Back to the island", new Color(0.27f, 0.7f, 0.4f))) { trailPage = 0; AfterLevel(4); } y += 55f; if (PageButton(new Rect(rx, y, cw, 48f), "Play again", new Color(0.85f, 0.6f, 0.18f))) { trailPage = 0; Through(() => EnterLevelFour(true)); } return;
            }
            Label(new Rect(rx, y, cw, 24f), $"Best time: {Clock_(save.woodsBest)}", mid, new Color(1f, 0.93f, 0.75f)); y += 30f; var go = trailPage == 12 ? woodsOut : woodsIn; if (PageButton(new Rect(rx, y, cw, 60f), "Play again", new Color(0.27f, 0.7f, 0.4f), 23)) { trailPage = 0; Through(() => EnterLevelFour(true)); return; } y += 67f; if (saved) { if (PageButton(new Rect(rx, y, cw, 48f), "Go on where you were", new Color(0.85f, 0.6f, 0.18f))) { trailPage = 0; Through(() => EnterLevelFour(false)); return; } y += 55f; }
            if (PageButton(new Rect(rx, y, cw, 48f), trailPage == 12 ? "Shortcut: Jungle Canopy" : "Shortcut: Enchanted Forest", new Color(0.55f, 0.38f, 0.88f))) { trailPage = 0; Through(() => { Vector3 at = go.Spot(0f, 0f, -6.5f); at.y = land.Height(at.x, at.z); go.open = 1f; StandAt(at, go.yaw + 180f); land.Update(at, true); woodsAsk = 4f; }); return; } y += 55f; if (PageButton(new Rect(rx, y, cw, 48f), "Stay here", new Color(0.3f, 0.38f, 0.5f))) { trailPage = 0; woodsAsk = 5f; }
        }

        // ---------------------------------------------------------------- the doors: Enchanted Forest in, Jungle Canopy out. They borrow level 1's carved doors, like level 3's

        Doors woodsIn, woodsOut; float woodsAsk; bool toldDoor4;
        void SetUpWoodsDoors()
        {
            Doors By(string area, float ahead) { int k = System.Array.FindIndex(map.areas, a => a.name.StartsWith(area)); var l = map.areas[Mathf.Max(0, k)]; Vector3 lamp = new Vector3(l.lx, l.ly, l.lz), at = DoorPlace(lamp, lamp, 26f, 56f, ahead); var d = MakeDoors(at, Bearing(lamp, at), null, true); foreach (var b in breaks.ToArray()) { Vector3 q = Quaternion.Euler(0f, -d.yaw, 0f) * (b.mid - at); if (Mathf.Abs(q.x) < 10f && q.z > -14f && q.z < 5f) { plants.Show(b.item, false); breaks.Remove(b); } } return d; }
            woodsIn = By("Enchanted Forest", 45f); woodsOut = By("Jungle Canopy", 200f); Light(woodsIn, WoodsOpen); Light(woodsOut, WoodsBeaten); if (WoodsBeaten) woodsIn.ajar = woodsOut.ajar = 0.25f;
        }
        void StepWoodsDoors(float dt, Vector3 me)
        {
            if (woodsIn == null) return; if (RiverBeaten && !woodsIn.lit && (save.doorsSeen & 16) == 0 && doorsSoon <= 0f && trailPage == 0 && !changeBack && !Talking && fightT <= 0f && film == null && !Racing && ride == null && mount == null && bogAsk < 3.4f) { doorsNext = 3; doorsSoon = 1.4f; }
            float n0 = Vector3.Distance(me, woodsIn.at), n1 = Vector3.Distance(me, woodsOut.at), n = Mathf.Min(n0, n1); StepDoors(woodsIn, dt, n0); StepDoors(woodsOut, dt, n1); var d = n0 < n1 ? woodsIn : woodsOut; if (n > 26f) { woodsAsk = 0f; return; } if (woodsAsk > 0f) woodsAsk -= dt; if (!d.lit) { if (n < 9f && toastT <= 0f && mode == Mode.Walk) Toast(d == woodsOut ? "Something opens these doors from the inside" : "The vines still hold these doors shut"); return; }
            if (n < 22f && !toldDoor4 && d == woodsIn && !Talking) { toldDoor4 = true; Toast("Level 4: Enchanted Forest. The doors are open"); } if (mode == Mode.Fly && n < 10f && toastT <= 0f) Toast("Land to go in"); if (mode != Mode.Walk || mount != null || woodsAsk > 0f) return;
            Vector3 l = Quaternion.Euler(0f, -d.yaw, 0f) * (me - d.at); if (l.z < 0.2f || l.z > 4f || Mathf.Abs(l.x) > 3.2f || l.y < -2f || l.y > 4f) return; if (WoodsBeaten) { trailPage = d == woodsIn ? 12 : 13; return; } Through(() => EnterLevelFour(false));
        }
        void SeeWoodsDoors(float which) { var d = which < 1f ? woodsIn : woodsOut; if (place != Place.Out) LeaveInside(); Light(d, true); Vector3 p = d.Spot(0f, 0f, -17f); p.y = land.Height(p.x, p.z); woodsAsk = 9f; StandAt(p, d.yaw); land.Update(p, true); Debug.Log($"[Tour] doors 4 at {d.at} yaw {d.yaw:0}"); }
        void TourWin() { woodsCut = false; woodsClock = 700f; woodsLost = 2; woodsChests = 7; FinishWoods(); }
        void TourLevelFour() { EnterLevelFour(true); }
        void TourPage(int p) { trailPage = p; pageT = 9f; }
    }
}
