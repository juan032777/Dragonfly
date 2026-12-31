using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// A test player (editor key Z, or ?dev on the web page): it presses the same buttons a person does and plays the realm from start to finish at
    /// two and a half times normal speed, writing down when things happen (in game seconds). For checking that the realm can be won and how long it takes.
    /// </summary>
    public partial class RealmLevel
    {
        bool bot, botMet; float botT, botSide = 1f, botStuck, botJump, botLand, botHold; Vector3 botWas; string botLog = "", botGoal = "";
        /// <summary>Z starts a fresh run from the very beginning; Z again takes over by hand; shift+Z lets it carry on from where you are.</summary>
        void ToggleBot() { if (!bot && UnityEngine.InputSystem.Keyboard.current.shiftKey.isPressed) { introDone = toldHow = true; BotOn(); return; } if (!bot) { NewRun(); FlexNyx.Save.GameState.Data.boosts.sawInfinite = false; FlexNyx.Save.GameState.Data.boosts.jar = 0f; FlexNyx.Save.GameState.Save(); PlayerPrefs.SetInt("RealmBot", 1); Time.timeScale = 1f; UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name); } else BotOn(); }
        void BotOn() { diffOpen = false; PlayerPrefs.SetInt("RealmBot", 0); bot = !bot; Time.timeScale = bot ? 2.5f : 1f; botWas = Me; Debug.Log(bot ? "[Bot] on" : "[Bot] off\n" + botLog); }
        void BotNote(string what) { if (!bot) return; int t = (int)save.runTime; string s = $"{t / 60}:{t % 60:00} {what} (hearts lost {save.heartsLost})"; botLog += s + "\n"; Debug.Log("[Bot] " + s); if (what == "WON") { bot = false; Time.timeScale = 1f; Debug.Log("[Bot] RUN\n" + botLog); System.IO.Directory.CreateDirectory("Builds/shots"); System.IO.File.WriteAllText("Builds/shots/bot.txt", botLog); } }
        int botCamps, botDrops, botClues, botFrogs; bool botPart, botRace, botDown, botAll;
        static readonly Vector3[] BotStones = { new Vector3(-2f, 0f, 36.6f), new Vector3(1.6f, 0f, 40.4f), new Vector3(4f, 0f, 44.6f), new Vector3(0.6f, 0f, 48f), new Vector3(-3.4f, 0f, 50.8f), new Vector3(-1.2f, 0f, 55.2f), new Vector3(1.4f, 0f, 58.6f), new Vector3(0f, 0f, 62.5f) };

        float shotT, botLost; int shotN; Vector3 shotWas;
        /// <summary>A picture every few seconds and one more wherever the test player hangs for 7 seconds.</summary>
        void BotShot(string who)
        {
#if UNITY_EDITOR
            shotT += Time.unscaledDeltaTime; if (shotT > 9f) { shotT = 0f; shotN++; System.IO.Directory.CreateDirectory("Builds/shots/bot"); ScreenCapture.CaptureScreenshot($"Builds/shots/bot/{who}_{shotN:000}.jpg"); }
            if ((Me - shotWas).magnitude > 1.5f || film != null || inBlack != null || glance > 0f) { shotWas = Me; botLost = 0f; } else botLost += Time.deltaTime; if (botLost > 9f) { botLost = -20f; string s = $"HANGS at {Me.x:0.0} {Me.y:0.0} {Me.z:0.0} {who} {botGoal} {mode} hearts {hearts}"; System.IO.Directory.CreateDirectory("Builds/shots/bot"); System.IO.File.AppendAllText("Builds/shots/bot/hangs.txt", s + "\n"); ScreenCapture.CaptureScreenshot($"Builds/shots/bot/hang_{who}_{shotN:000}_{(int)Me.x}_{(int)Me.z}.jpg"); Debug.Log("[Hang] " + s); }
#endif
        }
        void BotStep(float dt)
        {
            if (bot) BotShot("out");
            if (!bot || paused || results || scene > 0f || glance > 0f || inBlack != null) return; if (!ringOpen) Time.timeScale = 2.5f; botT += dt; botJump -= dt; botHold -= dt; input.DriveBeam(false, false);
            if (nightBot > 0) { NightBot(dt); return; } if (BirdFights || bird == Bird.Turn) { BirdBot(Me); return; }
            if (!botMet && fightT > 0f) { botMet = true; BotNote("first fight"); } if (save.campsBeaten != botCamps) { botCamps = save.campsBeaten; BotNote("camp beaten: " + Count(botCamps)); } if (save.dropsWon != botDrops) { botDrops = save.dropsWon; BotNote("Light Drop won"); } if (save.clues != botClues) { botClues = save.clues; BotNote("clue"); } if (save.frogs != botFrogs) { botFrogs = save.frogs; BotNote("frog " + Count(botFrogs)); } if (save.beam && !botPart) { botPart = true; BotNote("Tractor Beam"); } if (save.raceMedal > 0 && !botRace) { botRace = true; BotNote("race: " + Medals[save.raceMedal]); } if (save.shipDown && !botDown) { botDown = true; BotNote("ship down"); } if (alarm && !botAll) { botAll = true; BotNote("all tanks broken"); }
            if (mode != Mode.Walk && mode != Mode.Fly) { input.Drive(Vector2.zero, Vector2.zero, false, false, false, false, false); return; } Vector3 me = Me; bool foot = mode == Mode.Walk, fighting = drop == DropState.Warn || drop == DropState.Fight; if ((int)(botT / 1.6f) != (int)((botT - dt) / 1.6f) && Random.value < 0.6f) botSide = -botSide; if ((me - botWas).magnitude > 2.5f) { botWas = me; botStuck = 0f; } else botStuck += dt;
            if (place != Place.Out) { BotInside(dt, me); return; } if (BotCamps(dt, me)) return;
            // What next?
            Vector3 goal; float stop = 1.2f; bool air = false; float best; Post camp = null; best = 1e9f; for (int i = 0; i < posts.Count; i++) if ((save.campsBeaten & 1 << i) == 0) { float q = Vector3.Distance(posts[i].at, me); if (q < best) { best = q; camp = posts[i]; } }
            Pick gun = null; if (!arms.HasGun) foreach (var p in picks) if (p.kind == PickKind.Gun && !p.gone && !p.carried && Vector3.Distance(p.pos, me) < 45f) gun = p; Prisoner frog = prisoners.Find(p => p.i == 0 && p.state == 0 && !Guarded(p));
            if (Racing) { goal = rings[ringNext]; air = true; botGoal = "race"; } else if (fighting) { goal = dropAt; stop = 15f; botGoal = "drop"; } else if (gun != null) { goal = gun.pos; botGoal = "gun"; } else if (!save.welcomed) { goal = FirstFight; stop = 12f; botGoal = "first fight"; } else if (hearts == 1 && foot && lanterns.Exists(l => Vector3.Distance(LanternSpot(l), me) < 60f)) { var l = lanterns.Find(q => Vector3.Distance(LanternSpot(q), me) < 60f); goal = LanternSpot(l); stop = 1f; botGoal = "lantern"; }
            else if (frog != null) { goal = frog.pos; botGoal = "frog"; } else if (camp != null) { goal = camp.at; stop = 17f; botGoal = "camp"; if (camp == posts[1]) { goal = new Vector3(330f, 26f, 307f); stop = 3f; } } else if (!save.beam) { goal = CaveDoorAt; botGoal = "cave"; } else if ((save.frogs & 2) == 0) { goal = heaps[croakHeap].pos; stop = 6f; botGoal = "sand"; } else if ((save.frogs & 4) == 0) { PinkLight to = null; best = 1e9f; foreach (var q in pinkLights) if (q.off <= 0f) { float d2 = Vector3.Distance(q.pos, me); if (d2 < best) { best = d2; to = q; } } goal = to != null ? to.pos : FrogPlace(2); air = true; botGoal = "lamps"; }
            else if (!GoalDone(Race)) { Vector3 along = (rings[1] - rings[0]).normalized; goal = rings[0]; air = true; botGoal = "to the race"; if (Vector3.Dot(me - rings[0], along) > -12f || Vector3.Angle(rings[0] - me, along) > 40f) goal = rings[0] - along * 45f; }
            else if (!save.shipDown) { Vector3 o = me - ShipAt; o.y = 0f; o = Quaternion.Euler(0f, 40f, 0f) * (o.sqrMagnitude > 1f ? o.normalized : Vector3.forward) * 38f; goal = ShipAt + o + Vector3.up * 12f; goal.y = Mathf.Max(goal.y, solids.Ground(goal.x, goal.z) + 22f); air = true; botGoal = "ship"; input.DriveBeam(PullReady, false); } else { goal = ShipDoorAt; botGoal = "board"; stop = 0.6f; }
            Vector3 d = goal - me; float flat = new Vector2(d.x, d.z).magnitude; bool noAlien = botGoal == "sand";
            Grey foe = null; best = foot ? 34f : 60f; foreach (var g in greys.all) if (g.Alive && g.state != Grey.State.Patrol) { float q = Vector3.Distance(g.pos, me); if (q < best) { best = q; foe = g; } } Beast pest = null; float pd = foot ? 11f : 30f; foreach (var b in beasts) { float q = Vector3.Distance(b.pos, me); if (q < pd) { pd = q; pest = b; } }
            if (foot)
            {
                Vector3 go = Vector3.zero; bool fire = foe != null || pest != null; if (foe != null) { Vector3 to = foe.pos - me; to.y = 0f; float m = to.magnitude; to /= Mathf.Max(0.1f, m); go = Vector3.Cross(Vector3.up, to) * botSide + to * (m > 15f || !Clear(me + Vector3.up, foe.Chest) ? 1.1f : m < 7f ? -0.8f : 0f); } else if (flat > stop) { go = d; go.y = 0f; go.Normalize(); if (pest != null && pd < 4f) go += Vector3.Cross(Vector3.up, go) * botSide; }
                Vector2 look = Vector2.zero; if (noAlien && foe == null && flat <= stop + 1f) { look.x = Mathf.Clamp(Mathf.DeltaAngle(camYaw, Bearing(me, goal)), -160f * dt, 160f * dt); fire = true; }
                bool far = foe == null && (air || flat > 55f || Mathf.Abs(d.y) > 14f || botStuck > 7f && flat > stop + 1f); bool jump = false; foreach (var s in greys.shots) if (s.on && (s.pos - me).sqrMagnitude < 30f && Random.value < 0.12f) jump = true; if (botStuck > 1.5f && flat > stop + 0.5f) { go = Quaternion.Euler(0f, 60f * botSide, 0f) * go; jump = true; } if (botJump > 0f) jump = false; if (jump) botJump = 0.5f; if (far) { botStuck = 0f; botLand = 2f; }
                BotGo(go, look, fire && !far, jump, far, foe != null && nyxNext != Job.None && nyxWait <= 0f);
            }
            else
            {
                botLand -= dt; float turn = Mathf.DeltaAngle(sim.Yaw, Bearing(me, goal)), high = 0f; for (int i = 0; i <= 4; i++) { Vector3 p = me + HubFly(sim.Yaw) * (i * 14f); high = Mathf.Max(high, solids.Ground(p.x, p.z)); }
                if (air) { float rise = Mathf.Max(goal.y, flat > 90f ? high + 20f : high + 5f) - me.y; bool ringRun = botGoal == "race" || botGoal == "to the race"; float bend = Mathf.Clamp(turn / 24f, -1f, 1f); if (botGoal == "lamps" && flat < 34f && Mathf.Abs(turn) > 50f) bend = 0f; input.Drive(new Vector2(bend, Mathf.Clamp(rise / (ringRun ? 7f : 10f), -1f, 1f)), Vector2.zero, !ringRun, Mathf.Abs(turn) < 32f && (flat > 60f || ringRun), false, false, false); return; }
                bool near = flat < stop + 26f; float want = near ? Mathf.Max(goal.y, solids.Ground(me.x, me.z)) + 5f : Mathf.Max(high, goal.y * Mathf.Clamp01(1f - (flat - 60f) / 200f)) + 26f;
                bool land = botLand <= 0f && flat < stop + 9f && CanLand && me.y - solids.Floor(me.x, me.z, me.y) < 13f; var steer = new Vector2(Mathf.Clamp(turn / 28f, -1f, 1f), Mathf.Clamp((want - me.y) / 11f, -1f, 1f)); if (near && Mathf.Abs(turn) > 70f && flat < 22f) steer.x *= Mathf.Repeat(botT, 9f) < 6f ? 1f : 0f; input.Drive(steer, Vector2.zero, foe != null || pest != null, flat > 130f && Mathf.Abs(turn) < 40f, false, land, false); if (land) botStuck = 0f;
            }
        }
        int botStone;
        void BotGo(Vector3 go, Vector2 look, bool fire, bool jump, bool call, bool nyx) { go.y = 0f; go = Vector3.ClampMagnitude(go, 1f); float c = Mathf.Cos(camYaw * Mathf.Deg2Rad), n = Mathf.Sin(camYaw * Mathf.Deg2Rad); input.Drive(new Vector2(go.x * c - go.z * n, go.x * n + go.z * c), look, fire, jump, jump, call, nyx); }

        /// <summary>In the cave and in the ship: from place to place, jumping where there is no floor.</summary>
        void BotInside(float dt, Vector3 me)
        {
            Vector3 org = place == Place.Cave ? CaveO : ShipO, l = me - org, to = l, look = Vector3.zero; bool fire = false, hop = false, press = false; float stop = 0.4f; botGoal = place == Place.Cave ? "in the cave" : "in the ship";
            Grey foe = null; float best = 26f; foreach (var g in greys.all) if (g.Alive) { float q = Vector3.Distance(g.pos, me); if (q < best && Clear(me + Vector3.up, g.Chest)) { best = q; foe = g; } } Beast pest = null; float pd = 12f; foreach (var b in beasts) { float q = Vector3.Distance(b.pos, me); if (q < pd) { pd = q; pest = b; } }
            if (place == Place.Cave)
            {
                if (l.z < 32.4f) to = new Vector3(-1.2f, 0f, 33.2f); else if (l.z < 61.5f) { if (l.z < 34.2f) botStone = 0; Vector3 on = l - BotStones[botStone]; on.y = 0f; if (walk.OnGround && on.magnitude < 1.5f && botStone < BotStones.Length - 1) botStone++; to = BotStones[botStone]; hop = true; }
                else if (!doorOpen) { to = new Vector3(0f, 0f, 77f); GlowShroom dark = null; foreach (var s in glowShrooms) if (s.door && s.lit <= 0f) dark = s; if (l.z > 75f && dark != null) { look = dark.cap - org; fire = true; } }
                else if (!save.beam) to = new Vector3(0f, 0f, 104.8f); else if (crackDeck != null) { if (!Loaded) { to = new Vector3(2f, 0f, 95f); look = new Vector3(5.2f, 0f, 96.5f); press = Vector3.Distance(l, to) < 0.8f && beamCan && botHold <= 0f; } else { to = new Vector3(2f, 0f, 103.5f); look = new Vector3(10.2f, 0f, 103.5f); press = Vector3.Distance(l, to) < 0.8f && loadT > 1.2f && Mathf.Abs(Mathf.DeltaAngle(camYaw, Bearing(l, look))) < 6f; } } else to = l.x < 8f && Mathf.Abs(l.z - 103.5f) > 1f ? new Vector3(7f, 0f, 103.5f) : new Vector3(26f, 0f, 103.5f);
            }
            else if (alarm) { if (l.z < 100f) to = new Vector3(0f, 0f, 102f); else { Panel next = null; foreach (var p in panels) if (p.fall < 0f && p.pos.z - org.z > l.z + 1.2f && (next == null || p.pos.z < next.pos.z - 0.1f || Mathf.Abs(p.pos.z - next.pos.z) < 0.1f && Mathf.Abs(p.pos.x - me.x) < Mathf.Abs(next.pos.x - me.x))) next = p; to = next != null ? next.pos - org : new Vector3(0f, 0f, 142f); hop = to.z - l.z > 4.2f || next == null; } }
            else if (l.z < 20f && !storeSeen) to = new Vector3(0f, 0f, 20.5f); else if (l.z < 40f && finds.Count > 0) { var f = finds[0].pos - org; to = l.x < 5.5f ? Mathf.Abs(l.z - 28f) > 1f ? new Vector3(0f, 0f, 28f) : new Vector3(7f, 0f, 28f) : new Vector3(Mathf.Min(f.x, 14f), 0f, Mathf.Clamp(f.z, 22f, 33f)); }
            else if (powered < 3) BotPower(l, ref to, ref look, ref press); else if (l.x < -3f && l.z < 40f) to = Mathf.Abs(l.z - 28f) > 1f ? new Vector3(-7f, 0f, 28f) : new Vector3(0f, 0f, 28f); else if (l.x > 3f && l.z < 40f) to = Mathf.Abs(l.z - 28f) > 1f ? new Vector3(7f, 0f, 28f) : new Vector3(0f, 0f, 28f); else if (guardDoor != null) to = new Vector3(0f, 0f, 46f); else if (l.z < 64f) to = new Vector3(0f, 0f, 65f); else { Tank t = tanks.Find(q => !q.open); if (t != null) { to = new Vector3(t.pos.x < org.x ? -1.5f : 1.5f, 0f, t.pos.z - org.z); look = t.pos - org; fire = Vector3.Distance(l, to) < 3f; } }
            Vector3 go = to - l; go.y = 0f; float flat = go.magnitude; go = flat < stop ? Vector3.zero : Vector3.ClampMagnitude(go / 1.4f, 1f); bool jump = false;
            if (hop) { if (walk.OnGround && flat > 1.4f && botJump <= 0f) { jump = true; botJump = 0.35f; } else if (!walk.OnGround && walk.VY < -4f && flat > 1.8f && botJump <= 0f) { jump = true; botJump = 0.8f; } }
            else if (foe != null && !alarm) { Vector3 a = foe.pos - me; a.y = 0f; float m = a.magnitude; a /= Mathf.Max(0.1f, m); go = Vector3.Cross(Vector3.up, a) * botSide * 0.8f + a * (m > 14f ? 1f : m < 5f ? -0.8f : 0f); fire = true; look = Vector3.zero; } else if (pest != null) { fire = true; if (pd < 3.5f) go += (me - pest.pos).normalized; }
            if (!hop && botStuck > 2f && flat > 1f) { go = Quaternion.Euler(0f, 70f * botSide, 0f) * go; if (botJump <= 0f) { jump = true; botJump = 0.7f; } }
            Vector2 turn = Vector2.zero; if (look != Vector3.zero) { float a = Mathf.DeltaAngle(camYaw, Bearing(l, look)); turn.x = Mathf.Clamp(a, -170f * dt, 170f * dt); if (Mathf.Abs(a) > 25f) fire = false; } BotGo(go, turn, fire, jump, false, foe != null && nyxNext != Job.None && nyxWait <= 0f); if (press) { input.DriveBeam(true, true); botHold = 0.8f; }
        }

        int nightBot; float nightT, nightSay; bool nightSeen;
        /// <summary>shift+N: plays the night's small stories to the end, one after another: catch the Trickster, follow the fox to her treasure, the siren's shell, the Secret Grove and out again.</summary>
        void StartNightBot() { save.shell = save.pearl = save.groveChest = save.trickster = save.foxGift = false; botLog = ""; bot = true; introDone = toldHow = true; nightStop = 2; NightTour(); nightBot = 1; nightT = 0f; nightSeen = false; botWas = Me; Time.timeScale = 2.5f; }
        void NightNext(string what) { BotNote($"night {nightBot}, {nightT:0} s: {what}"); nightBot++; nightT = 0f; nightSeen = false; Hush(); if (nightBot == 2) foxWait = 0f; if (nightBot == 3) { nightStop = 8; NightTour(); } if (nightBot == 5) { nightBot = 0; bot = false; Time.timeScale = 1f; System.IO.Directory.CreateDirectory("Builds/shots"); System.IO.File.WriteAllText("Builds/shots/night.txt", botLog); input.Drive(Vector2.zero, Vector2.zero, false, false, false, false, false); Debug.Log("[Bot] NIGHT\n" + botLog); } }
        void NightBot(float dt)
        {
            nightT += dt; if (nightT > 200f) { NightNext($"GAVE UP at {Me} prank {prank} fox {foxState} step {foxStep}/{foxWay.Count} flow {flow:0.0} slipped {slipped}"); return; } Vector3 me = Me, to = me; float stop = 0.3f;
            if (nightBot == 1) { if (prank != Prank.Off) { nightSeen = true; if (prank == Prank.Run) to = trick.pos; } else if (nightSeen) { NightNext(save.trickster ? "caught the Trickster" : "he gave up or got away"); return; } else trickWait = Mathf.Min(trickWait, 0f); }
            if (nightBot == 2) { if (giftT > 0f) { NightNext("opened the fox's treasure"); return; } if (foxState != FoxDoes.Off) { nightSeen = true; to = fox.pos; stop = 3f; } else if (gift != null) to = giftAt; else if (nightSeen) { NightNext("he led to a hidden chest: " + foxGoal); return; } else { foxWait = Mathf.Min(foxWait, 0f); Hush(); } }
            if (nightBot == 3) { if (save.shell) { NightNext("got the shell"); return; } if (flow > 0.95f) to = slipped ? shellView.gameObject.activeSelf ? ShellAt : me : siren != null ? siren.pos : me; }
            if (nightBot == 4) { if (place == Place.Grove) { nightSeen = true; to = GroveO + (!save.pearl ? new Vector3(0f, 0f, 19f) : !save.groveChest ? new Vector3(-7.6f, 0f, 20f) : new Vector3(0f, 0f, l_(me).z > 9f ? 8f : 0.4f)); } else if (nightSeen && save.pearl && save.groveChest) { NightNext("Moon Pearl, chest, and out again"); return; } else to = Falls(0f, 0f, l_(me, 1).z < -9f ? -8f : -1.5f); }
            Vector3 go = to - me; go.y = 0f; float flat = go.magnitude; go = flat < stop ? Vector3.zero : go.normalized; bool jump = false; if (botStuck > 1.2f && flat > stop + 1f) { go = Quaternion.Euler(0f, 60f * botSide, 0f) * go; if (botJump <= 0f) { jump = true; botJump = 0.7f; } } if ((me - botWas).magnitude > 2f) { botWas = me; botStuck = 0f; } else if (go != Vector3.zero) botStuck += dt; BotGo(go, Vector2.zero, false, jump, false, false);
            Vector3 l_(Vector3 p, int f = 0) => f == 0 ? p - GroveO : Quaternion.Inverse(Quaternion.Euler(0f, map.night.cliff.yaw, 0f)) * (p - Falls(0f, 0f, 0f));
        }
        static Vector3 HubFly(float yaw) => Hub.HubFlight.Dir(yaw, 0f);
    }
}
