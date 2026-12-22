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
        /// <summary>Z starts a fresh run from the very beginning; Z again takes over by hand.</summary>
        void ToggleBot() { if (!bot) { NewRun(); FlexNyx.Save.GameState.Save(); PlayerPrefs.SetInt("RealmBot", 1); Time.timeScale = 1f; UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name); } else BotOn(); }
        void BotOn() { PlayerPrefs.SetInt("RealmBot", 0); bot = !bot; Time.timeScale = bot ? 2.5f : 1f; botWas = Me; Debug.Log(bot ? "[Bot] on" : "[Bot] off\n" + botLog); }
        void BotNote(string what) { if (!bot) return; int t = (int)save.runTime; string s = $"{t / 60}:{t % 60:00} {what} (hearts lost {save.heartsLost})"; botLog += s + "\n"; Debug.Log("[Bot] " + s); if (what == "WON") { bot = false; Time.timeScale = 1f; Debug.Log("[Bot] RUN\n" + botLog); System.IO.Directory.CreateDirectory("Builds/shots"); System.IO.File.WriteAllText("Builds/shots/bot.txt", botLog); } }
        int botFound, botPlaced, botCamps, botDrops;

        void BotStep(float dt)
        {
            if (!bot || paused || results || scene > 0f) return; if (!ringOpen) Time.timeScale = 2.5f; botT += dt; botJump -= dt; botHold -= dt;
            if (!botMet && fightT > 0f) { botMet = true; BotNote("first fight"); } if (save.campsBeaten != botCamps) { botCamps = save.campsBeaten; BotNote("camp beaten: " + Count(botCamps)); } if (save.dropsWon != botDrops) { botDrops = save.dropsWon; BotNote("Light Drop won"); } if (save.seedsFound != botFound) { botFound = save.seedsFound; BotNote("seed " + Count(botFound)); } if (save.seedsPlaced != botPlaced) { botPlaced = save.seedsPlaced; BotNote("placed " + Count(botPlaced)); }
            if (mode != Mode.Walk && mode != Mode.Fly) return; Vector3 me = Me; bool foot = mode == Mode.Walk, fighting = drop == DropState.Warn || drop == DropState.Fight; if ((int)(botT / 1.6f) != (int)((botT - dt) / 1.6f) && Random.value < 0.6f) botSide = -botSide;
            // What next?
            Vector3 goal; float stop = 1.2f; Seed seed = null; float best = 1e9f; foreach (var s in seeds) { float q = Vector3.Distance(s.pos, me); if (q < best) { best = q; seed = s; } } Post camp = null; best = 1e9f; for (int i = 0; i < posts.Count; i++) if ((save.campsBeaten & 1 << i) == 0) { float q = Vector3.Distance(posts[i].at, me); if (q < best) { best = q; camp = posts[i]; } }
            Pick gun = null; if (!arms.HasGun) foreach (var p in picks) if (p.kind == PickKind.Gun && !p.gone && !p.carried && Vector3.Distance(p.pos, me) < 45f) gun = p;
            if (fighting) { goal = dropAt; stop = 15f; botGoal = "drop"; } else if (gun != null) { goal = gun.pos; botGoal = "gun"; } else if (greys.Alive(WelcomeGroup) > 0) { goal = new Vector3(-97f, 9f, -455f); stop = 14f; botGoal = "welcome"; } else if (hearts == 1 && foot && lanterns.Exists(l => Vector3.Distance(LanternSpot(l), me) < 60f)) { var l = lanterns.Find(q => Vector3.Distance(LanternSpot(q), me) < 60f); goal = LanternSpot(l); stop = 1f; botGoal = "lantern"; }
            else if (seed != null) { goal = seed.pos; botGoal = "seed"; } else if (camp != null && save.seedsFound != 31) { goal = camp.at; stop = 17f; botGoal = "camp"; } else if (Has(4)) { int k = 0; float b = 1e9f; for (int i = 0; i < 5; i++) if (!full[i]) { float q = Vector3.Distance(sockets[i], me); if (q < b) { b = q; k = i; } } goal = sockets[k]; botGoal = "tree"; } else { goal = dropAt; stop = 10f; botGoal = "wait for drop"; }
            Vector3 d = goal - me; float flat = new Vector2(d.x, d.z).magnitude; if ((me - botWas).magnitude > 2.5f) { botWas = me; botStuck = 0f; } else botStuck += dt;
            Grey foe = null; best = foot ? 34f : 60f; foreach (var g in greys.all) if (g.Alive && g.state != Grey.State.Patrol) { float q = Vector3.Distance(g.pos, me); if (q < best) { best = q; foe = g; } } Beast pest = null; float pd = foot ? 11f : 30f; foreach (var b in beasts) { float q = Vector3.Distance(b.pos, me); if (q < pd) { pd = q; pest = b; } }
            if (foot)
            {
                Vector3 go = Vector3.zero; bool fire = foe != null || pest != null; if (foe != null) { Vector3 to = foe.pos - me; to.y = 0f; float m = to.magnitude; to /= Mathf.Max(0.1f, m); go = Vector3.Cross(Vector3.up, to) * botSide + to * (m > 15f || !Clear(me + Vector3.up, foe.Chest) ? 1.1f : m < 7f ? -0.8f : 0f); } else if (flat > stop) { go = d; go.y = 0f; go.Normalize(); if (pest != null && pd < 4f) go += Vector3.Cross(Vector3.up, go) * botSide; }
                bool far = foe == null && (flat > 55f || Mathf.Abs(d.y) > 14f || botStuck > 7f && flat > stop + 1f); bool jump = false; foreach (var s in greys.shots) if (s.on && (s.pos - me).sqrMagnitude < 30f && Random.value < 0.12f) jump = true; if (botStuck > 1.5f && flat > stop + 0.5f) { go = Quaternion.Euler(0f, 60f * botSide, 0f) * go; jump = true; } if (botJump > 0f) jump = false; if (jump) botJump = 0.5f;
                go = Vector3.ClampMagnitude(go, 1f); float c = Mathf.Cos(camYaw * Mathf.Deg2Rad), n = Mathf.Sin(camYaw * Mathf.Deg2Rad); if (far) { botStuck = 0f; botLand = 2f; } input.Drive(new Vector2(go.x * c - go.z * n, go.x * n + go.z * c), Vector2.zero, fire && !far, jump, jump, far, foe != null && nyxNext != Job.None && nyxWait <= 0f);
            }
            else
            {
                botLand -= dt; float turn = Mathf.DeltaAngle(sim.Yaw, Bearing(me, goal)), high = 0f; for (int i = 0; i <= 4; i++) { Vector3 p = me + HubFly(sim.Yaw) * (i * 14f); high = Mathf.Max(high, solids.Ground(p.x, p.z)); } bool near = flat < stop + 26f; float want = near ? Mathf.Max(goal.y, solids.Ground(me.x, me.z)) + 5f : Mathf.Max(high, goal.y * Mathf.Clamp01(1f - (flat - 60f) / 200f)) + 26f;
                bool land = botLand <= 0f && flat < stop + 9f && CanLand && me.y - solids.Floor(me.x, me.z, me.y) < 13f; var steer = new Vector2(Mathf.Clamp(turn / 28f, -1f, 1f), Mathf.Clamp((want - me.y) / 11f, -1f, 1f)); if (near && Mathf.Abs(turn) > 70f && flat < 22f) steer.x *= Mathf.Repeat(botT, 9f) < 6f ? 1f : 0f; input.Drive(steer, Vector2.zero, foe != null || pest != null, flat > 130f && Mathf.Abs(turn) < 40f, false, land, false); if (land) botStuck = 0f;
            }
        }
        static Vector3 HubFly(float yaw) => Hub.HubFlight.Dir(yaw, 0f);
    }
}
