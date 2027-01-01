using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>Level 5 around the edges (claude/level-5-plan.md, part I): in through its doors, saved on the way, complete when the moon goes out; La Misteriosa's own spot on the map; Try Again or Map after losing; the results page, which waits until he wins or goes to the map.</summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- change these

        /// <summary>The goals: how often he may be hit or fall on the way up, seconds for the level up to the nest.</summary>
        const int CeibahHits = 6; const float CeibahTarget = 780f; static readonly string[] CeibahPrize = { "A golden heart", "100 moths", "150 moths" };

        // ----------------------------------------------------------------

        bool CeibahBeaten => (save.ceibah & CeWon) != 0; bool CeibahOpen => WoodsBeaten && (save.doorsSeen & 32) != 0; bool BossKnown => (save.ceibah & BossMet) != 0; bool BossDone => (save.ceibah & BossWon) != 0; readonly bool[] ceNow = new bool[3], ceNew = new bool[3]; bool ceFirst, cePage, bossOnly, mapAfter, wonNow; float cePageTime, bossTime; int ceMoths;
        Doors ceIn, ceOut; float ceAsk; bool toldDoor5; LevelSpot bossSpot;

        /// <summary>The real thing, through the doors: from the beginning, or from where he was.</summary>
        void EnterLevelFive(bool fresh)
        {
            bool later = !fresh && (save.ceibah & CeSaved) != 0; int at = later ? save.ceibahAt : 0; ceClock = later ? save.ceibahClock : 0f; ceLost = later ? save.bossTries >> 16 : 0; ceMoths = bitsGot; cePage = wonNow = false; bossOnly = false; ceCut = false; ceSkip = at == (int)Ce.Nest; EnterCeibah(at); ceSkip = false; ceCut = false;
        }
        /// <summary>The moon goes out: from here on level 5 is complete, whatever happens in the fight.</summary>
        void LevelFiveDone()
        {
            if (ceCut) return; save.ceibah |= BossMet; ceFirst = !CeibahBeaten; save.ceibah |= CeWon; cePageTime = ceClock; if (save.ceibahBest <= 0f || ceClock < save.ceibahBest) save.ceibahBest = ceClock; ceMoths = Mathf.Max(0, bitsGot - ceMoths); if (ceFirst) { save.golden++; Fill(Charge.Level, "Level finished!", Me); } Goal5(0, ceLost <= CeibahHits); Goal5(1, ceClock <= CeibahTarget); cePage = true; SaveCeibah((int)Ce.Nest); GameState.Save();
        }
        void Goal5(int i, bool won) { ceNow[i] = won; ceNew[i] = won && (save.ceibah & CeGoal << i) == 0; if (!ceNew[i]) return; save.ceibah |= CeGoal << i; if (i == 0) save.golden++; else Earn(i == 1 ? 100 : 150); }

        // ---------------------------------------------------------------- losing and winning

        /// <summary>No hearts left in the fight: Try Again, straight back into it, or the map.</summary>
        void BossLost() { save.bossTries++; GameState.Save(); trailPage = 17; pageT = 0f; Hush(); }
        void TryAgain() { trailPage = 0; int p = cePart >= (int)Ce.Sky ? (int)Ce.Sky : (int)Ce.Nest; Through(() => { ceSkip = true; EnterCeibah(p); ceSkip = false; }); }
        /// <summary>Out of the fight to level 5's far doors, with the results if he hasn't seen them yet, then the map.</summary>
        void ToTheMap(bool map) { trailPage = 0; ceCut = true; bossOnly = false; Through(() => { LeaveInside(); var d = ceOut; Light(d, true); Light(ceIn, true); d.open = 1f; ceIn.ajar = ceOut.ajar = 0.25f; Vector3 at = d.Spot(0f, 0f, -6.5f); at.y = land.Height(at.x, at.z); StandAt(at, d.yaw + 180f); land.Update(at, true); ceAsk = 4f; FromBlack(); fx.PlayMusic(RealmMusic, 1f); mapAfter = map; if (cePage || wonNow) { cePage = false; fx.Play("LevelClear", 1f); trailPage = 14; pageT = 0f; } else if (map) { mapAfter = false; tab = 1; paused = true; } }); }
        /// <summary>She is caught. Saved at once, before the ending: nobody has to fight her again to see it.</summary>
        void BossBeaten() { if (ceCut && !bossOnly) return; bool first = !BossDone; save.ceibah |= BossWon; bossTime = bossT; if (save.bossBest <= 0f || bossT < save.bossBest) save.bossBest = bossT; Goal5(2, true); wonNow = true; if (bossOnly && !first) { GameState.Save(); return; } save.ceibah |= CeSaved; save.ceibahAt = (int)Ce.Ending; GameState.Save(); }
        void EndingDone() { if (!ceCut || bossOnly) { save.ceibah |= EndSeen; save.ceibah &= ~CeSaved; GameState.Save(); ToTheMap(false); return; } StepOutOfCeibah(); FromBlack(); }
        void FightAgain() { mapLevel = null; paused = false; Through(() => { ceCut = true; bossOnly = true; cePage = wonNow = false; ceSkip = true; EnterCeibah((int)Ce.Nest); ceSkip = false; }); }
        void SeeEnding() { mapLevel = null; paused = false; Through(() => { ceCut = true; bossOnly = false; cePage = wonNow = false; EnterCeibah((int)Ce.Ending); }); }

        // ---------------------------------------------------------------- the pages: 14 results, 15 and 16 at the doors, 17 lost the fight, 18 beat her again

        void CeibahPage(float w, float h)
        {
            GUI.color = new Color(0.04f, 0.03f, 0.09f, trailPage == 17 ? 0.80f : 0.86f); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; bool wide = Wide; float cw = Mathf.Min(w - 28f, 360f), gap = 7f; Color dark = new Color(0.17f, 0.14f, 0.30f), green = new Color(0.14f, 0.38f, 0.24f), gold = new Color(1f, 0.85f, 0.4f), soft = new Color(0.82f, 0.80f, 1f); pageT += Time.unscaledDeltaTime * 0.5f;
            if (trailPage == 17 || trailPage == 18)
            {
                bool lost = trailPage == 17; float x = (w - cw) * 0.5f, yy = h * (wide ? 0.16f : 0.27f); big.fontSize = 30; Label(new Rect(0f, yy, w, 42f), lost ? "So close!" : "You caught her again!", big, new Color(0.92f, 0.86f, 1f)); yy += 42f; Label(new Rect(20f, yy, w - 40f, 24f), lost ? cePart >= (int)Ce.Sky ? "La Misteriosa: the sky" : $"La Misteriosa: {owlR} of 3 clamps" : $"Your time: {Clock_(bossTime)}   Best: {Clock_(save.bossBest)}", mid, new Color(1f, 0.93f, 0.75f)); yy += 44f;
                if (PageButton(new Rect(x, yy, cw, 62f), lost ? "Try again" : "Fight her again", new Color(0.27f, 0.7f, 0.4f), 23)) { if (lost) TryAgain(); else { trailPage = 0; FightAgain(); } return; } yy += 70f; if (PageButton(new Rect(x, yy, cw, 50f), "Map", new Color(0.55f, 0.38f, 0.88f))) ToTheMap(true); return;
            }
            bool done = trailPage == 14; float lx = wide ? w * 0.5f - cw - 8f : (w - cw) * 0.5f, rx = wide ? w * 0.5f + 8f : lx; bool saved = !done && (save.ceibah & CeSaved) != 0; float rowH = wide ? 50f : done ? 58f : 50f, all_ = wide ? 0f : 82f + 3f * (rowH + gap) + (done ? 2f * (42f + gap) + 12f + 2f * 56f : 30f + 67f + (saved ? 55f : 0f) + 110f), y = wide ? Mathf.Max(6f, Top - 6f) : Mathf.Max(Top, (h - all_) * 0.5f);
            big.fontSize = wide ? 28 : done ? 32 : 27; Label(new Rect(0f, y, w, 42f), done ? "Level 5 complete!" : "Level 5: Ancient Forest", big, new Color(0.84f, 0.80f, 1f)); y += wide ? 34f : 42f; Label(new Rect(20f, y, w - 40f, 24f), done && wonNow ? "You caught La Misteriosa" : "Ancient Forest to Giant Tree Climb", mid, new Color(1f, 0.93f, 0.75f)); y += wide ? 28f : 40f; float top = y;
            for (int i = 0; i < 3; i++) { bool had = (save.ceibah & CeGoal << i) != 0, show = !done || pageT > 0.7f + i * 0.45f; string name = i == 0 ? $"Hit or fell {CeibahHits} times or less" : i == 1 ? done ? $"Under {Clock_(CeibahTarget)}:  {Clock_(cePageTime)}" : $"Up to the nest under {Clock_(CeibahTarget)}" : "Catch La Misteriosa"; PageRow(new Rect(lx, y, cw, rowH), (done ? ceNow[i] || i == 2 && had : had) && show ? green : dark, p => GoalMark(p, had && show), name, done && ceNew[i] ? "You won: " + CeibahPrize[i] : had ? "Prize already won" : "Prize: " + CeibahPrize[i], done && ceNew[i] ? gold : soft); y += rowH + gap; } if (wide) y = top;
            if (done)
            {
                PageRow(new Rect(rx, y, cw, 42f), dark, p => MothIcon(p, 14f), $"You got {ceMoths} moths", null, soft); y += 42f + gap; PageRow(new Rect(rx, y, cw, 42f), dark, p => { if (ceFirst) { GUI.color = new Color(1f, 0.78f, 0.16f); GUI.DrawTexture(new Rect(p.x - 14f, p.y - 14f, 28f, 28f), heart); GUI.color = Color.white; } else GoalMark(p, true, 14f); }, wonNow ? $"La Misteriosa: {Clock_(bossTime)}" : ceFirst ? "First time: a golden heart!" : $"Best time: {Clock_(save.ceibahBest)}", null, soft); y += 42f + gap + 12f;
                if (PageButton(new Rect(rx, y, cw, 48f), mapAfter ? "To the map" : "Back to the island", new Color(0.27f, 0.7f, 0.4f))) { trailPage = 0; for (int i = 0; i < 3; i++) ceNow[i] = ceNew[i] = false; wonNow = false; if (mapAfter) { mapAfter = false; tab = 1; paused = true; } } y += 55f; if (PageButton(new Rect(rx, y, cw, 48f), "Play again", new Color(0.85f, 0.6f, 0.18f))) { trailPage = 0; Through(() => EnterLevelFive(true)); } return;
            }
            Label(new Rect(rx, y, cw, 24f), save.ceibahBest > 0f ? $"Best time: {Clock_(save.ceibahBest)}" : "", mid, new Color(1f, 0.93f, 0.75f)); y += 30f; var go = trailPage == 15 ? ceOut : ceIn; if (saved) { if (PageButton(new Rect(rx, y, cw, 60f), save.ceibahAt == (int)Ce.Ending ? "See the ending" : save.ceibahAt >= (int)Ce.Nest ? "Back to La Misteriosa" : "Go on where you were", new Color(0.85f, 0.6f, 0.18f), 20)) { trailPage = 0; Through(() => EnterLevelFive(false)); return; } y += 67f; }
            if (PageButton(new Rect(rx, y, cw, saved ? 48f : 60f), "Play again", new Color(0.27f, 0.7f, 0.4f), saved ? 17 : 23)) { trailPage = 0; Through(() => EnterLevelFive(true)); return; } y += saved ? 55f : 67f; if (PageButton(new Rect(rx, y, cw, 48f), trailPage == 15 ? "Shortcut: Giant Tree Climb" : "Shortcut: Ancient Forest", new Color(0.55f, 0.38f, 0.88f))) { trailPage = 0; Through(() => { Vector3 at = go.Spot(0f, 0f, -6.5f); at.y = land.Height(at.x, at.z); go.open = 1f; StandAt(at, go.yaw + 180f); land.Update(at, true); ceAsk = 4f; }); return; } y += 55f; if (PageButton(new Rect(rx, y, cw, 48f), "Stay here", new Color(0.3f, 0.38f, 0.5f))) { trailPage = 0; ceAsk = 5f; }
        }

        // ---------------------------------------------------------------- the doors: Ancient Forest in, Giant Tree Climb out. They borrow level 1's carved doors

        void SetUpCeibahDoors()
        {
            course = Course.None;      // static: it would outlive a restart of the scene
            Doors By(string area, float ahead) { int k = System.Array.FindIndex(map.areas, a => a.name.StartsWith(area)); var l = map.areas[Mathf.Max(0, k)]; Vector3 lamp = new Vector3(l.lx, l.ly, l.lz), at = DoorPlace(lamp, lamp, 26f, 56f, ahead); var d = MakeDoors(at, Bearing(lamp, at), null, true); foreach (var b in breaks.ToArray()) { Vector3 q = Quaternion.Euler(0f, -d.yaw, 0f) * (b.mid - at); if (Mathf.Abs(q.x) < 10f && q.z > -14f && q.z < 5f) { plants.Show(b.item, false); breaks.Remove(b); } } return d; }
            ceIn = By("Ancient Forest", 60f); ceOut = By("Giant Tree Climb", 250f); Light(ceIn, CeibahOpen); Light(ceOut, CeibahBeaten); if (CeibahBeaten) ceIn.ajar = ceOut.ajar = 0.25f;
        }
        void StepCeibahDoors(float dt, Vector3 me)
        {
            if (ceIn == null) return; if (WoodsBeaten && !ceIn.lit && (save.doorsSeen & 32) == 0 && doorsSoon <= 0f && trailPage == 0 && !changeBack && !Talking && fightT <= 0f && film == null && !Racing && ride == null && mount == null && woodsAsk < 3.4f) { doorsNext = 4; doorsSoon = 1.4f; }
            float n0 = Vector3.Distance(me, ceIn.at), n1 = Vector3.Distance(me, ceOut.at), n = Mathf.Min(n0, n1); StepDoors(ceIn, dt, n0); StepDoors(ceOut, dt, n1); var d = n0 < n1 ? ceIn : ceOut; if (n > 26f) { ceAsk = 0f; return; } if (ceAsk > 0f) ceAsk -= dt; if (!d.lit) { if (n < 9f && toastT <= 0f && mode == Mode.Walk) Toast(d == ceOut ? "Something opens these doors from the inside" : "The vines still hold these doors shut"); return; }
            if (n < 22f && !toldDoor5 && d == ceIn && !Talking) { toldDoor5 = true; Toast("Level 5: Ancient Forest. The doors are open"); } if (mode == Mode.Fly && n < 10f && toastT <= 0f) Toast("Land to go in"); if (mode != Mode.Walk || mount != null || ceAsk > 0f) return;
            Vector3 l = Quaternion.Euler(0f, -d.yaw, 0f) * (me - d.at); if (l.z < 0.2f || l.z > 4f || Mathf.Abs(l.x) > 3.2f || l.y < -2f || l.y > 4f) return; if (CeibahBeaten) { trailPage = d == ceIn ? 15 : 16; pageT = 9f; return; } Through(() => EnterLevelFive(false));
        }

        // ---------------------------------------------------------------- her own spot on the map, hidden until he has met her

        /// <summary>Her face: two big eyes, a beak and a crescent moon. Red eyes until she is free, gold after that.</summary>
        void OwlIcon(Vector2 p, float r) { Color c = BossDone ? new Color(1f, 0.79f, 0.27f) : new Color(0.92f, 0.30f, 0.26f), b = new Color(0.34f, 0.21f, 0.16f), eye = BossDone ? new Color(1f, 0.82f, 0.25f) : new Color(1f, 0.33f, 0.25f); float beat = BossDone ? 0f : 1.1f * Mathf.Sin(Time.unscaledTime * 3f); TouchHud.Disc(p.x, p.y, r + beat, b, c); for (int s = -1; s <= 1; s += 2) { TouchHud.Disc(p.x + s * r * 0.40f, p.y - r * 0.05f, r * 0.34f, new Color(0.96f, 0.90f, 0.78f), Color.clear); TouchHud.Disc(p.x + s * r * 0.40f, p.y - r * 0.05f, r * 0.25f, eye, Color.clear); TouchHud.Disc(p.x + s * r * 0.40f, p.y - r * 0.05f, r * 0.12f, new Color(0.07f, 0.04f, 0.06f), Color.clear); } TouchHud.Disc(p.x, p.y + r * 0.34f, r * 0.13f, new Color(0.95f, 0.70f, 0.22f), Color.clear); TouchHud.Disc(p.x, p.y - r * 0.60f, r * 0.17f, Color.white, Color.clear); TouchHud.Disc(p.x + r * 0.08f, p.y - r * 0.66f, r * 0.15f, b, Color.clear); }
        /// <summary>The card of her spot: fight her again, or see the ending again.</summary>
        bool BossCard(Rect c, float cw) { float y = c.yMax - 50f; bool end = BossDone; float bw = end ? (cw - 40f) * 0.5f : cw - 32f; var a = new Rect(c.x + 16f, y, bw, 40f); Box(a, new Color(0.27f, 0.7f, 0.4f), 20f); button.fontSize = 16; Label(a, BossDone ? "Fight again" : "Try again", button, Color.white); if (Tap(a)) { if (place == Place.Out) FightAgain(); else Toast("Leave this place first"); return true; } if (!end) return false; var b = new Rect(c.x + 24f + bw, y, bw, 40f); Box(b, new Color(0.55f, 0.38f, 0.88f), 20f); Label(b, "The ending", button, Color.white); if (Tap(b)) { if (place == Place.Out) SeeEnding(); else Toast("Leave this place first"); return true; } return false; }

        // ---------------------------------------------------------------- Nyx's gold scale: from the ending on she wears it everywhere

        Transform wornScale; Renderer scaleGlow; void StepScale()
        {
            bool wears = (save.ceibah & EndSeen) != 0 && film == null; if (wornScale == null) { if (!wears || nyxRig == null) return; wornScale = Spawn("GoldScale", nyxView.position, Quaternion.identity, 1f, ScaleGold).transform; var chest = nyxRig.Bone("thorax"); wornScale.position = ScaleSpot; wornScale.rotation = nyxView.rotation * Quaternion.Euler(-28f, 0f, 0f); wornScale.SetParent(chest != null ? chest : nyxView, true); } if (wornScale.gameObject.activeSelf != wears) wornScale.gameObject.SetActive(wears);
        }
        Material scaleGold; Material ScaleGold { get { if (scaleGold != null) return scaleGold; scaleGold = Suit("KinPropsPalette", 0.1f, 0.25f); var t = new Texture2D(64, 2, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; for (int i = 0; i < 64; i++) { t.SetPixel(i, 0, i == 2 ? new Color(0.93f, 0.60f, 0.12f) : i == 4 ? new Color(1f, 0.86f, 0.42f) : new Color(1f, 0.72f, 0.20f)); t.SetPixel(i, 1, new Color(0.26f, 0.16f, 0.03f)); } t.Apply(false); scaleGold.SetTexture("_BaseMap", t); return scaleGold; } }

        void SeeCeibahDoors(float which) { var d = which < 1f ? ceIn : ceOut; if (place != Place.Out) LeaveInside(); Light(d, true); Vector3 p = d.Spot(0f, 0f, -17f); p.y = land.Height(p.x, p.z); ceAsk = 9f; StandAt(p, d.yaw); land.Update(p, true); Debug.Log($"[Tour] doors 5 at {d.at} yaw {d.yaw:0}"); }
        void GoEnd() { mapLevel = null; ceCut = false; EnterCeibah((int)Ce.Ending); } void TourNest() { ceCut = false; EnterCeibah((int)Ce.Nest); } void TourFive() { save.woods |= WoodsWon; EnterLevelFive(true); } void TourLose() { hearts = 1; halfGone = false; safeT = 0f; bool was = noHurt; noHurt = false; Hurt("Tour"); noHurt = was; } void TourMapCard() { mapLevel = bossSpot; tab = 1; paused = true; }
    }
}
