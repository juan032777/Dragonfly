using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Gameplay.Hub;
using FlexNyx.Gameplay.Movies;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 3, part 6 (claude/level-3-final-plan.md): the calm flight home, Old Gulp's thank you, the three goals, the results page, the doors in the open world and the scene "The Owl's Shadow".
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>The flight home in seconds; the time goal (reckoned, not measured: about 9 minutes when nothing goes wrong).</summary>
        const float HomeLong = 34f, RiverTarget = 630f;

        // ---------------------------------------------------------------- the time, the save and what counts for the goals

        const int RiverSaved = 1, RiverWon = 2, RiverGoal = 8; bool rvCut; float riverT, rvSavedAt; int riverMiss, cvHeartsWas; readonly bool[] riverNow = new bool[3], riverNew = new bool[3];
        /// <summary>Level 3 from its doors: from the start, or from the last save point.</summary>
        void EnterBog(bool fresh)
        {
            rvCut = false; bool later = !fresh && (save.river & RiverSaved) != 0; riverT = later ? save.riverClock : 0f; riverMiss = later ? save.riverMiss : 0; if (!later) { save.river &= ~RiverSaved; rvToldAt = 1f; babyMask = 0; } float from = later ? save.riverAt : BogFrom; if (later) babyMask = from >= RdFall ? 15 : from >= RvArch ? 7 : from >= RvMid ? 3 : from >= 0f ? 1 : 0; rvSavedAt = from; EnterRiverAt(from, !later);
        }
        void StepRiverSave(float dt)
        {
            riverT += dt; if (greenTry > 0 || orangeTry > 0 || blueTry > 0 || !fallOn && !coveOn && rvZ > RdPinkLate && rvZ < RdEnd && OnBack(Pink_) == null) riverMiss |= 1; if (coveOn && cvState != Cv.Home) { if (hearts < cvHeartsWas) riverMiss |= 2; cvHeartsWas = hearts; } else cvHeartsWas = 0;
            if (rvCut || rvFrom == rvSavedAt) return; rvSavedAt = rvFrom; save.river |= RiverSaved; save.riverAt = rvFrom; save.riverClock = riverT; save.riverMiss = riverMiss; GameState.Save();
        }

        // ---------------------------------------------------------------- the flight home: the heron beside them, the babies sing the player's own tune, one note each

        List<Lullaby.Note> homeSong; int homeAt, homeSay; float homeHic = -1f;
        void StepHome(float dt)
        {
            float t = cvT; if (t <= dt * 1.5f) { homeSong = Lullaby.Part(0, 14, 22f); homeAt = homeSay = 0; homeHic = -1f; fx.StopMusic(1.5f); heron.localScale = Vector3.one * 0.75f; heronRig?.Play("Glide", 0.2f); cvAt = CV(14f, 9f, 6f); cvRock.gameObject.SetActive(false); cvArch.gameObject.SetActive(false); }
            heronRig?.Play(Mathf.Repeat(t, 7f) < 2.2f ? "Fly" : "Glide", 0.4f); HeronTo(CV(rvP.x * 0.6f + 4.4f, rvP.y * 0.7f + 3.4f + 0.5f * Mathf.Sin(t * 0.9f), 17f), Quaternion.Euler(0f, 180f, 6f * Mathf.Sin(t * 0.7f)), 1.6f, dt);
            void Line(int n, float at, string who, string text) { if (homeSay == n && t > at) { homeSay++; Say(who, text); } } Line(0, 1.5f, "Nyx", "Ready? All together now."); Line(1, 28.5f, "Flex", "They know your song.");
            const float From = 4.5f; while (homeAt < homeSong.Count && t - From > homeSong[homeAt].at) { int who = homeAt % 5; var b = OnBack(who); float pitch = Mathf.Pow(2f, (homeSong[homeAt].midi - 69f) / 12f); fx.Sing("Hum", 0.5f, pitch); fx.Sing("Croak", 0.55f, pitch * 1.4f); if (b != null) { Once(b, "Croak", 0.45f); b.hop = 0.35f; fx.Mote(b.root.position + Vector3.up * 0.8f, new Vector3(Random.Range(-0.5f, 0.5f), 1.6f, 0f), Color.HSVToRGB(new[] { 0.33f, 0.08f, 0.55f, 0.92f, 0.76f }[who], 0.5f, 1f), 0.6f, 1.6f); if (who == Green_) homeHic = t + 0.42f; } homeAt++; } hicT = 9f; if (homeHic > 0f && t > homeHic) { homeHic = -1f; var g = OnBack(Green_); if (g != null) Hiccup(g); }
            if (Mathf.Repeat(t, 0.2f) < dt) fx.Mote(CV(Random.Range(-14f, 14f), Random.Range(1f, 12f), Random.Range(10f, 40f)), Vector3.forward * 6f, new Color(1f, 0.85f, 0.6f), 0.25f, 2f); if (t > HomeLong) FilmHome();
        }

        /// <summary>Old Gulp has all five back. One big lick for everybody.</summary>
        void FilmHome()
        {
            EndJar(); Hush(); const float Long = 21f; LeaveCove(); coveRoot.SetActive(false); riverRoot.SetActive(true); heron.gameObject.SetActive(false); gulp3.gameObject.SetActive(true); foreach (var c in clouds_) foreach (var m in c.all) m.root.gameObject.SetActive(false); foreach (var b in frogBodies) b.root.gameObject.SetActive(false); float gz = BogFrom + 34f; int say = 0, beat = 0; Transform lick = Spawn("FrogTongue", Vector3.zero, Quaternion.identity, 1f, HeronMat)?.transform; if (lick != null) { lick.SetParent(riverRoot.transform, true); lick.gameObject.SetActive(false); }
            glance = glanceLong = Long + 1f; glanceWords = ""; glanceThen = null; fx.PlayMusic("BoltsLullaby", 1f); film = new Film { time = Long, end = () => { filmFlash = 0f; glance = 0f; film = null; if (lick != null) Destroy(lick.gameObject); FinishRiver(); }, step = (t, dt) =>
            {
                RiverLook(); void Line(int n, float at, string who, string text) { if (dt > 0f && say == n && t > at) { say++; Say(who, text); } } bool Beat(int n, float at) { if (dt > 0f && beat == n && t >= at) { beat++; return true; } return false; } foreach (var w in rvViews) { float dz = w.z - (gz - 10f); bool on = dz > -90f && dz < 220f; if (w.t.gameObject.activeSelf != on) w.t.gameObject.SetActive(on); }
                float k = S(0f, 3.4f, t), wet = t > 6.3f ? Mathf.Exp(-(t - 6.3f) * 1.2f) : 0f; Vector3 nyx = RV(2.6f - 2.6f * k, Mathf.Lerp(9f, 3.0f, k) + 0.15f * Mathf.Sin(t * 2f) + 0.5f * wet * Mathf.Sin(t * 22f), Mathf.Lerp(gz - 60f, gz - 15.5f, k)); PoseRide(nyx, 180f + 200f * S(9.5f, 11f, t), 0f, 26f * wet * Mathf.Sin(t * 13f), t < 3f ? "Glide" : "Hover", 1f); StepBabies(dt, 0f, 9f, t > 5.6f && t < 6.5f); gulpRig?.Play(t < 5.2f || t > 7f ? "Party" : "Open", 0.2f);
                if (Beat(0, 3.6f)) { fx.Sing("Croak", 1f, 0.55f); FrogsCheer(); foreach (var b in babies_) if (b != null && b.seat >= 0) Once(b, "Cheer", 2f); }
                Vector3 mouth = RV(0f, 3.6f, gz - 5f); if (lick != null) { bool on = t > 5.6f && t < 6.9f; if (lick.gameObject.activeSelf != on) lick.gameObject.SetActive(on); if (on) { float u = t < 6.0f ? S(5.6f, 6.0f, t) : 1f - S(6.5f, 6.9f, t); Vector3 to = nyx + Vector3.up * (1.8f * S(6.0f, 6.5f, t) - 0.6f) - mouth; lick.SetPositionAndRotation(mouth, Quaternion.LookRotation(to)); lick.localScale = new Vector3(7f, 5f, Mathf.Max(0.1f, to.magnitude * u)); } } if (Beat(1, 5.6f)) fx.Play("Boing", 1f); if (Beat(2, 6.2f)) { fx.Play("Surf", 0.8f); fx.Sing("Pop", 1f, 0.5f); shake = 0.5f; for (int i = 0; i < 3; i++) fx.Burst(nyx + Vector3.up * 0.5f * i, new Color(0.75f, 0.95f, 1f), 40, 6f, 0.5f, 1f); }
                if (dt > 0f && t > 6.5f && t < 14f && Mathf.Repeat(t, 0.22f) < dt) fx.Mote(nyx + new Vector3(Random.Range(-0.8f, 0.8f), -0.2f, Random.Range(-0.8f, 0.8f)), Vector3.down * 2.5f, new Color(0.7f, 0.93f, 1f), 0.3f, 0.7f); Line(0, 8.0f, "Flex", "One out of ten."); Line(1, 12.4f, "Flex", "You okay, Wings?"); Line(2, 15.2f, "Nyx", "Nobody gets left behind. Not on my wing.");
                if (t < 7.6f) Shot(RV(4.5f - 0.2f * t, 4.6f, Mathf.Lerp(gz - 74f, gz - 24f, k)), RV(0f, 3.4f, gz - 8f), 52f); else if (t < 11.6f) Shot(nyx + new Vector3(2.6f, 1.2f, -5.4f), nyx + Vector3.up * 0.7f, 44f); else Shot(nyx + new Vector3(-1.6f + 0.1f * (t - 11.6f), 1.5f, 4.6f), nyx + Vector3.up * 0.7f, 38f); filmFlash = S(Long - 0.7f, Long - 0.05f, t);
            } }; film.step(0f, 0f);
        }

        // ---------------------------------------------------------------- the end of the level, the three goals

        void FinishRiver()
        {
            filmFlash = 0f; if (rvCut) { Through(StepOutOfRiver); return; } bool first = (save.river & RiverWon) == 0; Fill(Charge.Level, "Level finished!", Me); save.river |= RiverWon; save.river &= ~RiverSaved; if (save.riverBest <= 0f || riverT < save.riverBest) save.riverBest = riverT; int time = (int)riverT, got = bitsGot, moths = 0; if (first) save.golden++;
            riverNow[0] = (riverMiss & 1) == 0; riverNow[1] = (riverMiss & 2) == 0; riverNow[2] = riverT <= RiverTarget; for (int i = 0; i < 3; i++) { riverNew[i] = riverNow[i] && (save.river & RiverGoal << i) == 0; if (riverNew[i]) save.river |= RiverGoal << i; } if (riverNew[0]) moths = 150; if (riverNew[1]) save.golden++; if (riverNew[2]) moths += 100; Earn(moths); GameState.Save();
            Through(() => { LeaveInside(); Light(bogOut, true); bogOut.open = 1f; bogIn.ajar = bogOut.ajar = 0.25f; Vector3 at = bogOut.Spot(0f, 0f, -6.5f); at.y = land.Height(at.x, at.z); StandAt(at, bogOut.yaw + 180f); land.Update(at, true); bogAsk = 4f; fx.PlayMusic(RealmMusic, 1f); fx.Play("LevelClear", 1f); trailPage = 8; pageT = 0f; pageTime = time; pageMoths = got; pageFirst = first; });
        }
        static readonly string[] RiverPrize = { "150 moths", "A golden heart", "100 moths" };
        /// <summary>One of the five, drawn as a round frog face.</summary>
        void FrogFace(Vector2 p, float r, int who, float t) { Color[] c = { new Color(0.45f, 0.80f, 0.33f), new Color(1f, 0.62f, 0.22f), new Color(0.35f, 0.70f, 0.98f), new Color(1f, 0.58f, 0.74f), new Color(0.66f, 0.48f, 0.95f) }; Color dark = new Color(0.08f, 0.09f, 0.14f); p.y -= Mathf.Abs(Mathf.Sin(t * 5f + who * 0.8f)) * r * 0.25f; for (int s = -1; s < 2; s += 2) TouchHud.Disc(p.x + s * r * 0.52f, p.y - r * 0.68f, r * 0.42f, c[who], dark); TouchHud.Disc(p.x, p.y, r, c[who], dark); for (int s = -1; s < 2; s += 2) { TouchHud.Disc(p.x + s * r * 0.52f, p.y - r * 0.72f, r * 0.28f, Color.white, Color.clear); TouchHud.Disc(p.x + s * r * 0.50f, p.y - r * 0.70f, r * 0.14f, dark, Color.clear); TouchHud.Disc(p.x + s * r * 0.62f, p.y + r * 0.22f, r * 0.15f, Color.Lerp(c[who], new Color(1f, 0.3f, 0.4f), 0.45f), Color.clear); } GUI.color = dark; GUI.DrawTexture(new Rect(p.x - r * 0.38f, p.y + r * 0.16f, r * 0.76f, Mathf.Max(1.5f, r * 0.08f)), Texture2D.whiteTexture); GUI.color = Color.white; }

        /// <summary>8: level 3 is done, all five sit on the page. 9 and 10: a beaten door (bog, cove) asks where you want to go.</summary>
        void RiverPage(float w, float h)
        {
            GUI.color = new Color(0.03f, 0.05f, 0.09f, 0.84f); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; bool done = trailPage == 8, wide = Wide; float cw = Mathf.Min(w - 28f, 360f), gap = 7f, lx = wide ? w * 0.5f - cw - 8f : (w - cw) * 0.5f, rx = wide ? w * 0.5f + 8f : lx; Color dark = new Color(0.12f, 0.2f, 0.3f), green = new Color(0.14f, 0.38f, 0.24f), gold = new Color(1f, 0.85f, 0.4f), soft = new Color(0.75f, 0.87f, 0.97f); pageT += Time.unscaledDeltaTime * 0.5f; bool saved = !done && (save.river & RiverSaved) != 0;
            float rowH = wide ? 50f : done ? 58f : 50f, faces = 62f, all_ = wide ? 0f : 82f + faces + 3f * (rowH + gap) + (done ? 2f * (42f + gap) + 12f + 2f * 56f : 30f + 67f + (saved ? 55f : 0f) + 110f), y = wide ? Mathf.Max(6f, Top - 6f) : Mathf.Max(Top, (h - all_) * 0.5f); big.fontSize = wide ? 28 : done ? 32 : 27; Label(new Rect(0f, y, w, 42f), done ? "Level 3 complete!" : "Level 3: Frog Bog", big, new Color(0.78f, 1f, 0.72f)); y += wide ? 34f : 42f; Label(new Rect(20f, y, w - 40f, 24f), done ? "Nobody Gets Left Behind" : "Frog Bog to Crab Cove", mid, new Color(1f, 0.93f, 0.75f)); y += wide ? 28f : 34f; for (int i = 0; i < 5; i++) if (!done || pageT > 0.12f * i) FrogFace(new Vector2(w * 0.5f + (i - 2) * 56f, y + 36f), 19f, i, done ? Time.unscaledTime : 0f); y += faces; float top = y;
            for (int i = 0; i < 3; i++) { bool had = (save.river & RiverGoal << i) != 0, show = !done || pageT > 0.7f + i * 0.45f; string name = i == 0 ? "All babies at the first try" : i == 1 ? "The heron, no heart lost" : done ? $"Under {Clock_(RiverTarget)}:  {Clock_(pageTime)}" : $"Finish under {Clock_(RiverTarget)}"; PageRow(new Rect(lx, y, cw, rowH), (done ? riverNow[i] : had) && show ? green : dark, p => GoalMark(p, had && show), name, done && riverNew[i] ? "You won: " + RiverPrize[i] : had ? "Prize already won" : "Prize: " + RiverPrize[i], done && riverNew[i] ? gold : soft); y += rowH + gap; } if (wide) y = top;
            if (done)
            {
                PageRow(new Rect(rx, y, cw, 42f), dark, p => MothIcon(p, 14f), $"You got {pageMoths} moths", null, soft); y += 42f + gap; PageRow(new Rect(rx, y, cw, 42f), dark, p => { if (pageFirst) { GUI.color = new Color(1f, 0.78f, 0.16f); GUI.DrawTexture(new Rect(p.x - 14f, p.y - 14f, 28f, 28f), heart); GUI.color = Color.white; } else GoalMark(p, true, 14f); }, pageFirst ? "First win: a golden heart!" : $"Best time: {Clock_(save.riverBest)}", null, soft); y += 42f + gap + 12f;
                if (PageButton(new Rect(rx, y, cw, 48f), "Back to the island", new Color(0.27f, 0.7f, 0.4f))) { trailPage = 0; AfterLevel(3); } y += 55f; if (PageButton(new Rect(rx, y, cw, 48f), "Play again", new Color(0.85f, 0.6f, 0.18f))) { trailPage = 0; Through(() => EnterBog(true)); } return;
            }
            Label(new Rect(rx, y, cw, 24f), $"Best time: {Clock_(save.riverBest)}", mid, new Color(1f, 0.93f, 0.75f)); y += 30f; var go = trailPage == 9 ? bogOut : bogIn; if (PageButton(new Rect(rx, y, cw, 60f), "Play again", new Color(0.27f, 0.7f, 0.4f), 23)) { trailPage = 0; Through(() => EnterBog(true)); return; } y += 67f; if (saved) { if (PageButton(new Rect(rx, y, cw, 48f), "Go on where you were", new Color(0.85f, 0.6f, 0.18f))) { trailPage = 0; Through(() => EnterBog(false)); return; } y += 55f; }
            if (PageButton(new Rect(rx, y, cw, 48f), trailPage == 9 ? "Shortcut: Crab Cove" : "Shortcut: Frog Bog", new Color(0.55f, 0.38f, 0.88f))) { trailPage = 0; Through(() => { Vector3 at = go.Spot(0f, 0f, -6.5f); at.y = land.Height(at.x, at.z); go.open = 1f; StandAt(at, go.yaw + 180f); land.Update(at, true); bogAsk = 4f; }); return; } y += 55f; if (PageButton(new Rect(rx, y, cw, 48f), "Stay here", new Color(0.3f, 0.38f, 0.5f))) { trailPage = 0; bogAsk = 5f; }
        }

        // ---------------------------------------------------------------- the doors in the open world: Frog Bog in, Crab Cove out. They borrow level 1's carved doors until they have their own

        Doors bogIn, bogOut; float bogAsk; bool toldDoor3; bool BogOpen => (save.beach & BeachWon) != 0 && (save.doorsSeen & 8) != 0; bool RiverBeaten => (save.river & RiverWon) != 0;
        void SetUpBogDoors()
        {
            Doors By(string area, float ahead) { int k = System.Array.FindIndex(map.areas, a => a.name.StartsWith(area)); var l = map.areas[Mathf.Max(0, k)]; Vector3 lamp = new Vector3(l.lx, l.ly, l.lz), at = DoorPlace(lamp, lamp, 26f, 56f, ahead); var d = MakeDoors(at, Bearing(lamp, at), null, true); foreach (var b in breaks.ToArray()) { Vector3 q = Quaternion.Euler(0f, -d.yaw, 0f) * (b.mid - at); if (Mathf.Abs(q.x) < 10f && q.z > -14f && q.z < 5f) { plants.Show(b.item, false); breaks.Remove(b); } } return d; }
            bogIn = By("Frog Bog", 90f); bogOut = By("Crab Cove", 0f); Light(bogIn, BogOpen); Light(bogOut, RiverBeaten); if (RiverBeaten) bogIn.ajar = bogOut.ajar = 0.25f;
        }
        void StepBogDoors(float dt, Vector3 me)
        {
            if (bogIn == null) return; if ((save.beach & BeachWon) != 0 && !bogIn.lit && (save.doorsSeen & 8) == 0 && doorsSoon <= 0f && trailPage == 0 && !changeBack && !Talking && fightT <= 0f && film == null && !Racing && ride == null && mount == null && beachAsk < 3.4f) { doorsNext = 2; doorsSoon = 1.4f; }
            float n0 = Vector3.Distance(me, bogIn.at), n1 = Vector3.Distance(me, bogOut.at), n = Mathf.Min(n0, n1); StepDoors(bogIn, dt, n0); StepDoors(bogOut, dt, n1); var d = n0 < n1 ? bogIn : bogOut; if (n > 26f) { bogAsk = 0f; return; } if (bogAsk > 0f) bogAsk -= dt; if (!d.lit) { if (n < 9f && toastT <= 0f && mode == Mode.Walk) Toast(d == bogOut ? "Something opens these doors from the inside" : "The vines still hold these doors shut"); return; }
            if (n < 22f && !toldDoor3 && d == bogIn && !Talking) { toldDoor3 = true; Toast("Level 3: Frog Bog. The doors are open"); } if (mode == Mode.Fly && n < 10f && toastT <= 0f) Toast("Land to go in"); if (mode != Mode.Walk || mount != null || bogAsk > 0f) return;
            Vector3 l = Quaternion.Euler(0f, -d.yaw, 0f) * (me - d.at); if (l.z < 0.2f || l.z > 4f || Mathf.Abs(l.x) > 3.2f || l.y < -2f || l.y > 4f) return; if (RiverBeaten) { trailPage = d == bogIn ? 9 : 10; return; } Through(() => EnterBog(false));
        }

        // ---------------------------------------------------------------- after level 3: The Owl's Shadow (claude/world-1-cutscenes-and-names.md, 3)

        void FilmOwlShadow(Vector3 backAt, float backYaw)
        {
            const float Long = 33f; SceneOn(DuskAt, Long); fx.PlayMusic("CrabReel", 0.8f); if (riverRoot == null) BuildRiver(); int k_ = System.Array.FindIndex(map.areas, a => a.name.StartsWith("Crab Cove")); var ar = map.areas[Mathf.Max(0, k_)]; Vector3 mid = OpenNear(ar.lx, ar.lz, 60f); land.Update(mid, true); var set = new GameObject("The Owl's Shadow"); set.transform.SetParent(transform, false); Vector3 O(float x, float y, float z) { var p = mid + new Vector3(x, 0f, z); p.y = land.Height(p.x, p.z) + y; return p; } plants.Hide(new Vector2(mid.x, mid.z), 15f, true);
            var kids = new Transform[5]; for (int i = 0; i < 5; i++) { var b = BabyOf(i); b.seat = -1; b.root.SetParent(set.transform, false); b.root.localScale = Vector3.one * 1.5f; b.root.gameObject.SetActive(true); b.rig?.Play("Cheer", 0f); kids[i] = b.root; }
            // The Great Owl from below: her body, two wings, red light in the cracks, something green in her claws.
            var owl = new GameObject("The Great Owl").transform; owl.SetParent(set.transform, false); var art = PropSet.Load("greatowl"); Transform Part_(string n, float mirror) { var h = new GameObject(n).transform; h.SetParent(owl, false); var p = art?.Get(n); if (p != null) { var g = Instantiate(p, h); g.transform.localPosition = Vector3.zero; foreach (var r in g.GetComponentsInChildren<Renderer>()) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; } } h.localScale = new Vector3(mirror * 1.5f, 1.5f, 1.5f); return h; } Part_("GreatOwl", 1f); var wr = Part_("OwlWing", -1f); var wl = Part_("OwlWing", 1f); wr.localPosition = new Vector3(0.45f, 0.35f, 0.15f); wl.localPosition = new Vector3(-0.45f, 0.35f, 0.15f); owl.localScale = Vector3.one * 7f; owl.gameObject.SetActive(false); var red = new Renderer[4]; for (int i = 0; i < 4; i++) { red[i] = fx.Glow(set.transform, Color.black, 7f); red[i].enabled = false; } var claw = fx.Glow(set.transform, Color.black, 9f); claw.enabled = false; var chest = fx.Glow(set.transform, Color.black, 0.9f); chest.enabled = false;
            var dark = Instantiate(heronDisc.gameObject, set.transform).transform; dark.gameObject.SetActive(false); int say = 0; bool hush = false, poof = false, cry = false; float level = land.Height(mid.x, mid.z);
            film = new Film { time = Long, end = () => { plants.Hide(new Vector2(mid.x, mid.z), 15f, false); for (int i = 0; i < 5; i++) { var b = BabyOf(i); b.root.SetParent(transform, false); b.root.gameObject.SetActive(false); } SceneOver(set, backAt, backYaw, 3); }, step = (t, dt) =>
            {
                void Line(int n, float at, string who, string text) { if (dt > 0f && say == n && t > at) { say++; Say(who, text); } } float T = Time.time; Vector3 fAt = O(0f, 0f, 0f), nAt = O(2.0f, 1.3f, 0.3f); float yaw = t < 9f ? 180f : t < 17.5f ? 180f + 150f * S(12f, 14f, t) : Mathf.LerpAngle(330f, 205f, S(17.5f, 18.6f, t)); walk.Position = fAt; bodyYaw = yaw; flexView.SetPositionAndRotation(fAt, Quaternion.Euler(t > 9.8f && t < 17f ? -8f : 0f, yaw, 0f)); flexRig?.Play("Idle", 0.25f); nyxView.SetPositionAndRotation(nAt + Vector3.up * 0.1f * Mathf.Sin(T * 2f), Quaternion.Euler(0f, t < 17.5f ? yaw : 235f, 0f)); nyxRig?.Play("Hover", 0.25f, 0.8f); sceneLook = fAt;
                // Everybody is happy; one sits on his head. Then the light goes, and they are gone at once.
                for (int i = 0; i < 5; i++) { bool on = t < 9.6f; if (kids[i].gameObject.activeSelf != on) kids[i].gameObject.SetActive(on); if (!on) continue; float hop = 0.55f * Mathf.Abs(Mathf.Sin(T * 5.2f + i * 0.9f)) * (t < 8.6f ? 1f : 0f), a = (i - 2) * 0.8f + 3.14f; Vector3 p = i == Pink_ ? fAt + Vector3.up * (2.02f + 0.08f * Mathf.Sin(T * 5f)) : O(2.7f * Mathf.Sin(a) + 0.4f, 0.05f + hop, 2.4f * Mathf.Cos(a)); kids[i].SetPositionAndRotation(p, Quaternion.Euler(0f, i == Pink_ ? yaw : 180f + 50f * Mathf.Sin(T * 2.6f + i), 0f)); kids[i].localScale = Vector3.one * (i == Pink_ ? 0.8f : 1.5f); if (t > 8.6f) BabyOf(i).rig?.Play("Hide", 0.1f); } if (dt > 0f && t < 8.4f && Mathf.Repeat(t, 0.62f) < dt) fx.Play("Croak", 0.45f, 0.3f, 0f);
                if (!hush && t > 8.4f && dt > 0f) { hush = true; fx.StopMusic(0.3f); fx.Play("Wind", 1f); } if (!poof && t > 9.6f && dt > 0f) { poof = true; fx.Play("Pop", 0.9f); for (int i = 0; i < 5; i++) fx.Burst(kids[i].position, Color.white, 14, 3f, 0.3f, 0.5f); } float dim = S(8.4f, 9.6f, t) * (1f - S(16.6f, 18f, t)); sceneClock = DuskAt + 60f * dim;
                { float u = (t - 8.2f) / 8.6f; bool on = u > 0f && u < 1f; dark.gameObject.SetActive(on); if (on) { dark.position = new Vector3(mid.x + 6f, level + 0.5f, Mathf.Lerp(mid.z + 95f, mid.z - 95f, u)); dark.rotation = Quaternion.identity; dark.localScale = Vector3.one * 5.2f; } }
                { float u = (t - 9.4f) / 8.0f; bool on = u > 0f && u < 1f; if (owl.gameObject.activeSelf != on) owl.gameObject.SetActive(on); foreach (var r in red) r.enabled = on; claw.enabled = on; if (on) { Vector3 p = new Vector3(mid.x + 5f, level + 30f + 2f * Mathf.Sin(T), Mathf.Lerp(mid.z + 80f, mid.z - 85f, u)); owl.SetPositionAndRotation(p, Quaternion.Euler(-74f, 0f, 0f)); float beat = 26f * Mathf.Sin(T * 2.2f); wr.localRotation = Quaternion.Euler(0f, -beat, 0f); wl.localRotation = Quaternion.Euler(0f, beat, 0f); for (int i = 0; i < 4; i++) { red[i].transform.SetPositionAndRotation(p + new Vector3((i - 1.5f) * 6.5f, -1.5f, 1f + 2f * (i % 2)), cam.transform.rotation); LevelFx.SetGlow(red[i], new Color(1f, 0.10f, 0.06f) * (0.35f + 0.15f * Mathf.Sin(T * 6f + i))); } claw.transform.SetPositionAndRotation(p + new Vector3(0f, -5f, 7f), cam.transform.rotation); LevelFx.SetGlow(claw, new Color(0.15f, 1f, 0.4f) * (0.9f + 0.1f * Mathf.Sin(T * 5f))); } if (on && !cry && u > 0.35f && dt > 0f) { cry = true; fx.Play("Hoot", 1f, 0f); fx.Play("Screech", 0.35f, 0f); shake = 0.4f; } }
                { float k = S(13.6f, 14.6f, t) * (1f - S(22f, 24f, t)) * (0.55f + 0.45f * Mathf.Sin(T * 3f)); chest.enabled = k > 0.01f; if (chest.enabled) { chest.transform.SetPositionAndRotation(fAt + Vector3.up * 1.05f + Vector3.ProjectOnPlane(cam.transform.position - fAt, Vector3.up).normalized * 0.42f, cam.transform.rotation); LevelFx.SetGlow(chest, new Color(0.15f, 1f, 0.4f) * k); } }
                Line(0, 1.2f, "Nyx", "Look at them go!"); Line(1, 4.6f, "Flex", "There's one on my head, isn't there."); Line(2, 18.4f, "Flex", "That's mine."); Line(3, 20.6f, "Nyx", "The heart?"); Line(4, 22.6f, "Flex", "I don't know how I know."); Line(5, 25.6f, "Nyx", "Nobody goes near her tree."); Line(6, 28.6f, "Flex", "Then we'll be the first.");
                if (t < 8.4f) { float k = S(0f, 8.4f, t); Cut(O(1.8f - 2.2f * k, 2.0f, -7.2f + 0.8f * k), O(0.6f, 1.2f, 0f), 42f, 1.25f); } else if (t < 11.2f) Cut(O(-3.5f, 6.5f, -10f), O(1f, 0.6f, 5f), 50f, 1.2f); else if (t < 16.6f) Shot(O(-1.4f, 1.0f, -5.5f), Vector3.Lerp(O(3f, 14f, 24f), new Vector3(mid.x + 5f, level + 30f, Mathf.Lerp(mid.z + 80f, mid.z - 85f, Mathf.Clamp(((t - 9.4f) / 8f), 0f, 0.85f))), S(11.2f, 12.4f, t)), 60f); else { float k = S(16.6f, Long, t); Cut(O(-1.6f + 1.4f * k, 1.7f, -5.0f + 0.4f * k), O(0.9f, 1.25f, 0f), 36f, 1.3f); } filmFlash = 0f;
            } }; film.step(0f, 0f);
        }
    }
}
