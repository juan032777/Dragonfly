using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The night people. The forest folk sit round their jar of fireflies near the frog village: shy at first, friends once Flex stands still for them.
    /// The Trickster grabs a few moths, laughs and runs; catch him and he gives them back with some of his own. The mystic fox appears far off, looks
    /// back, and leads to something hidden. None of them can be hurt.
    /// </summary>
    public partial class RealmLevel
    {
        const int Fox = 0, Elder = 1, Granny = 2, Trick = 3, Sprout = 4, SirenWho = 5; static readonly string[] FolkNames = { "", "Kibbler", "Auntie Sea Moss", "Yippee", "Little Sprout", "" }; static readonly float[] FolkTall = { 1.75f, 1.32f, 1.43f, 1.12f, 0.82f, 2.1f };
        class Person { public int who, line; public Transform root; public CharacterRig rig; public Vector3 pos, home; public float yaw, t; public bool told; public void Place() { root.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f)); } }
        Material nightSuit, veil; Vector3 FolkSpot => Spot3(map.night.folk); readonly List<Person> folk = new List<Person>(); Lamp folkLamp;

        Person NewPerson(int who)
        {
            if (nightSuit == null) { nightSuit = new Material(Resources.Load<Shader>("Realm/RealmSuit")); nightSuit.SetTexture("_BaseMap", Raw("NightPalette", 64, 2, TextureFormat.RGBA32)); nightSuit.SetFloat("_Lift", 0.42f); nightSuit.SetFloat("_Shine", 0.25f); veil = new Material(Resources.Load<Shader>("Realm/RealmVeil")); }
            var p = new Person { who = who, root = new GameObject("Night person " + who).transform }; p.root.SetParent(transform, false); p.rig = CharacterRig.SpawnNight(p.root, who, FolkTall[who]); if (p.rig != null) foreach (var r in p.rig.Renderers) { var m = r.sharedMaterials; for (int i = 0; i < m.Length; i++) m[i] = m[i] != null && m[i].name.StartsWith("NightGlass") ? who == SirenWho ? veil : glass : nightSuit; r.sharedMaterials = m; r.receiveShadows = false; } p.root.gameObject.SetActive(false); return p;
        }
        void ShowPerson(Person p, bool on) { if (p != null && p.root.gameObject.activeSelf != on) p.root.gameObject.SetActive(on); }

        void SetUpFolk()
        {
            if (map.night == null) return; Spawn("FolkCamp", FolkSpot, Quaternion.Euler(0f, 62f, 0f), 1f); folkLamp = new Lamp { pos = FolkSpot + Vector3.up * 1.6f, reach = 15f, color = new Color(1f, 0.78f, 0.4f) }; outLamps.Add(folkLamp); outLamps.Add(foxLamp);
            foreach (int w in new[] { Elder, Granny, Sprout }) { var p = NewPerson(w); float a = w * 2.1f; p.home = OnGround(FolkSpot + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 2.95f); p.pos = p.home; p.yaw = Bearing(p.pos, FolkSpot); folk.Add(p); }
            // The bowl on the river bank nearest to the camp, half a step from the water (P, Dec 31). Full from dusk on, empty in the morning; nothing explains it.
            for (float r = 4f; r < 140f && bowlFull == null; r += 1f) for (int i = 0; i < 48; i++) { Vector3 d = Dir_(i * 7.5f), q = FolkSpot + d * r; if (land.Height(q.x, q.z) > -0.05f) continue; q -= d * 0.7f; for (int k = 0; k < 6 && land.Height(q.x, q.z) < 0.12f; k++) q -= d * 0.3f; bowlAt = OnGround(q); bowlFull = Spawn("SeaMossBowl", bowlAt, Quaternion.Euler(0f, i * 7.5f, 0f), 1f, WreckMat); bowlEmpty = Spawn("SeaMossBowlEmpty", bowlAt, Quaternion.Euler(0f, i * 7.5f, 0f), 1f, WreckMat); break; }
        }
        GameObject bowlFull, bowlEmpty; Vector3 bowlAt; bool bowlSeen, bowlAsked;
        void StepBowl(Vector3 me) { if (bowlFull == null || bowlEmpty == null) return; bool full = Night || RealmLight.Dark > 0.35f; if (bowlFull.activeSelf != full) bowlFull.SetActive(full); if (bowlEmpty.activeSelf == full) bowlEmpty.SetActive(!full); if (!bowlSeen && (me - bowlAt).sqrMagnitude < 12f) bowlSeen = true; }
        Vector3 OnGround(Vector3 p) { p.y = land.Height(p.x, p.z); return p; }

        /// <summary>One step on foot in about this direction, round trees and rocks, never into water or off a ledge.</summary>
        bool Stroll(ref Vector3 pos, Vector3 dir, float step, out Vector3 went)
        {
            dir.y = 0f; dir.Normalize(); for (int i = 0; i < 8; i++)
            {
                float turn = (i + 1) / 2 * 27f * (i % 2 == 0 ? 1f : -1f); went = Quaternion.Euler(0f, turn, 0f) * dir; Vector3 p = pos + went * step, q; p.y = solids.Floor(p.x, p.z, pos.y + 0.6f); if (p.y < 0.35f || Mathf.Abs(p.y - pos.y) > 0.25f + step * 0.75f) continue; q = p; if (solids.Push(ref q, 0.45f, 1f)) continue; pos = p; return true;
            }
            went = dir; return false;
        }

        // ---------------------------------------------------------------- the folk round their jar

        static readonly string[][] FolkTalk =
        {
            new[] { "Kibbler|Sit, sit. Not on that one, that one's Auntie Sea Moss's.", "Kibbler|I know every old story in this forest. Come back whenever you like. I never sleep. At my age you're afraid you'll miss something." },
            new[] { "Kibbler|My grandfather built a stone bridge under Ceibah's cliffs, down by the lake. There is no river under it.", "Kibbler|People laughed. But my grandfather was not a stupid man.", "Flex|He built a bridge over nothing?", "Kibbler|That's what I said. And he said: 'You'll see.'" },
            new[] { "Kibbler|The moths and the fireflies made a deal, long ago. One of them for the day, one of them for the night. So it's never quite dark here.", "Nyx|That's beautiful.", "Kibbler|It was the fireflies who lost the coin toss." },
            new[] { "Auntie Sea Moss|Look at you, all bones! Well, all metal. You should eat something.", "Auntie Sea Moss|You look tired, baby. Sea moss.", "Auntie Sea Moss|My grandma swore she heard a waterfall out there. We looked for it every single day. Never found a drop.", "Nyx|Somebody must have seen it.", "Auntie Sea Moss|Nobody. But she heard it, and my grandma's ears were THIS big." },
            new[] { "Auntie Sea Moss|If a little fellow with an acorn on his head runs off with your things, that's my nephew. Just catch him. He likes it.", "Flex|He likes being caught?", "Auntie Sea Moss|Nobody ever plays with him, dear." },
            new[] { "Little Sprout|Look! LOOK! I caught one! My very first one!", "Little Sprout|Do you think he's mad at me?", "Nyx|I think he likes the ride.", "Little Sprout|I'm letting him go tomorrow. Or when I'm a hundred." },
            new[] { "Little Sprout|Are you a real knight?", "Flex|Yes.", "Little Sprout|Is she a real dragon?", "Nyx|DragonFLY. And yes.", "Little Sprout|I'm a real sprout." },
        };
        static readonly int[][] FolkLines = { null, new[] { 0, 1, 2 }, new[] { 3, 4 }, null, new[] { 5, 6 } };
        float shyT, stillT; bool hiding, toldShy;

        void StepFolk(float dt, Vector3 me) { StepBowl(me); StepCampfire(dt, me); StepTrick(dt, me); StepFox(dt, me); }
        void FolkGoHome() { foreach (var p in folk) ShowPerson(p, false); if (folkLamp != null) folkLamp.power = 0f; hiding = false; EndTrick(true); EndFox(90f); }

        void StepCampfire(float dt, Vector3 me)
        {
            if (folk.Count == 0) return; float far = Vector3.Distance(FolkSpot, me); bool near = far < 120f, foot = mode == Mode.Walk; folkLamp.power = 0.55f * RealmLight.Dark; if (near && far < 70f && Mathf.Repeat(Time.time, 0.5f) < dt) fx.Mote(FolkSpot + Vector3.up * 1.0f + Random.insideUnitSphere * 0.4f, Vector3.up * 0.5f, FlyGold, 0.18f, 1.5f);
            foreach (var p in folk) ShowPerson(p, near); if (!near) { hiding = false; foreach (var p in folk) p.pos = p.home; return; }
            if (!save.folkFriend)
            {
                // Shy: they run off when somebody walks up, and come back if he keeps still.
                if (!hiding && far < 14f && fightT <= 0f) { hiding = true; shyT = 0f; stillT = 0f; fx.Play("Pop", 0.6f, 0.2f); if (!toldShy && !Talking) { toldShy = true; Say("Flex", "Did those mushrooms just run away?"); Say("Nyx", "They're shy! Stand still, by their light. Let them come to you."); } }
                if (hiding) { shyT += dt; stillT = foot && far < 11f && walk.Velocity.magnitude < 0.4f && !input.Fire ? stillT + dt : 0f; if (far > 26f && shyT > 3f) hiding = false; if (stillT > 3.2f && shyT > 3f) { hiding = false; save.folkFriend = true; GameState.Save(); fx.Play("Chime", 0.7f); Say("Kibbler", "Hm. He stands still. Greys never stand still."); Say("Auntie Sea Moss", "Then he's welcome. Come, dear, come into the light."); } }
            }
            foreach (var p in folk)
            {
                p.t += dt; float d = Vector3.Distance(p.pos, me); Vector3 want = p.home; if (hiding) { Vector3 away = p.home - me; away.y = 0f; want = p.home + (away.sqrMagnitude > 0.1f ? away.normalized : Vector3.forward) * 9f; } Vector3 go = want - p.pos; go.y = 0f; bool speaking = sayT > 0f && saying.who == FolkNames[p.who];
                if (go.magnitude > 0.35f && Stroll(ref p.pos, go, Mathf.Min(go.magnitude, (hiding ? 6.2f : 2.2f) * dt), out var went)) { p.yaw = Mathf.MoveTowardsAngle(p.yaw, Mathf.Atan2(went.x, went.z) * Mathf.Rad2Deg, 540f * dt); p.rig?.Play(hiding ? "Run" : "Walk", 0.15f, hiding ? 1.3f : 1.2f); }
                else { float look = d < 13f ? Bearing(p.pos, me) : Bearing(p.pos, FolkSpot); p.yaw = Mathf.MoveTowardsAngle(p.yaw, look, 220f * dt); if (p.rig != null) { if (speaking) p.rig.Play("Talk", 0.15f); else if (Mathf.Repeat(p.t + p.who * 3.1f, 13f) < 1.9f && !hiding) p.rig.Play("Laugh", 0.2f); else p.rig.Play("Idle", 0.2f); } }
                p.Place(); if (d > 5.5f && p.told && !Talking) p.told = false; if (!save.folkFriend || !foot || d > 2.9f || p.told || Talking || fightT > 0f) continue; if (p.who == Granny && bowlSeen && !bowlAsked) { bowlAsked = p.told = true; Say("Auntie Sea Moss", "You look tired, baby. Sea moss."); Say("Flex", "Who's the bowl for?"); Say("Auntie Sea Moss", "An old friend, baby."); continue; } PersonTalks(p);
            }
        }

        // ---------------------------------------------------------------- the Trickster

        enum Prank { Off, Come, Dash, Laugh, Run } Prank prank; Person trick; float trickWait = 75f, prankT, chaseT, turnT, zig; int loot;
        void StepTrick(float dt, Vector3 me)
        {
            bool foot = mode == Mode.Walk, busy = drop == DropState.Warn || drop == DropState.Fight || Racing;
            if (prank == Prank.Off)
            {
                trickWait -= dt; if (trickWait > 0f || !foot || busy || fightT > 0f || Talking || foxState != FoxDoes.Off || GameState.Data.wallet.moths < 12 || Vector3.Distance(FolkSpot, me) < 45f || Vector3.Distance(Falls(0f, 0f, 0f), me) < 60f) return; if (!NearSpot(16f, cam.aspect < 1f ? 13f : 26f, out var at)) { trickWait = 3f; return; }
                if (trick == null) trick = NewPerson(Trick); trick.pos = at; trick.yaw = Bearing(at, me); prank = Prank.Come; prankT = 0f; loot = 0; ShowPerson(trick, true); fx.Burst(at + Vector3.up * 0.5f, new Color(0.75f, 0.55f, 0.3f), 16, 2.5f, 0.25f, 0.5f); fx.Play("Pop", 0.5f); return;
            }
            prankT += dt; float d = Vector3.Distance(trick.pos + Vector3.up * 0.8f, me); Vector3 to = me - trick.pos; if (busy || d > 75f) { EndTrick(true); return; }
            switch (prank)
            {
                case Prank.Come:
                    Move(to, 7.6f); if (prankT > 12f || !foot) { EndTrick(false); return; } if (d > 1.5f) break; loot = Mathf.Min(20, GameState.Data.wallet.moths); GameState.Data.wallet.moths -= loot; GameState.MarkDirty(); prank = Prank.Dash; prankT = chaseT = 0f; fx.Play("Whoosh", 0.7f); fx.Burst(me, new Color(0.8f, 0.7f, 1f), 26, 4f, 0.3f, 0.6f); heartShake = 0.2f; Big($"He took {loot} moths!"); break;
                case Prank.Dash: Move(-to, 11.5f); if (prankT > 0.95f) { prank = Prank.Laugh; prankT = 0f; Say("Yippee", "Hee hee hee! Finders keepers!"); trick.rig?.Restart("Laugh"); } break;
                case Prank.Laugh: trick.yaw = Mathf.MoveTowardsAngle(trick.yaw, Bearing(trick.pos, me), 500f * dt); if (prankT > 1.5f || d < 3.5f) { prank = Prank.Run; prankT = 0f; if (!save.trickster) Toast("Catch him!"); } break;
                case Prank.Run:
                    chaseT += dt; turnT -= dt; if (turnT <= 0f) { turnT = Random.Range(0.7f, 1.6f); zig = Random.Range(-48f, 48f); } if (d < 26f) Move(Quaternion.Euler(0f, zig, 0f) * -to, (d < 5f ? 7.4f : 6.4f) * Mathf.Lerp(1f, 0.8f, chaseT / 40f)); else { trick.yaw = Bearing(trick.pos, me); if (Mathf.Repeat(prankT, 3f) < dt) trick.rig?.Restart("Laugh"); }
                    if (d < (foot ? 1.6f : 3.4f)) { Caught(true); return; } if (chaseT > 45f) { Caught(false); return; } break;
            }
            trick.Place();
            void Move(Vector3 dir, float speed) { if (Stroll(ref trick.pos, dir, speed * dt, out var went)) { trick.yaw = Mathf.MoveTowardsAngle(trick.yaw, Mathf.Atan2(went.x, went.z) * Mathf.Rad2Deg, 900f * dt); trick.rig?.Play("Run", 0.1f, Mathf.Clamp(speed / 4.2f, 1f, 2.2f)); } else { zig = Random.Range(-170f, 170f); trick.rig?.Play("Idle", 0.15f); } }
        }
        void Caught(bool fair)
        {
            int extra = !fair ? 0 : save.trickster ? 10 : 25; GameState.AddMoths(loot); Moths(extra, trick.pos + Vector3.up); Hush(); if (fair) { save.trickster = true; fx.Play("Star", 0.9f); fx.Play("MothGold", 0.7f); Big($"Got him! {loot} moths back, and {extra} more"); Say("Yippee", "All right, all right! You're fast for a tin can."); Say("Yippee", "Same time tomorrow?"); } else { Say("Yippee", "Pff... pff... You can have them. I've got... a stitch."); Toast("He gives your moths back"); } loot = 0; EndTrick(false); trickWait = 330f; GameState.Save();
        }
        void EndTrick(bool give) { if (give && loot > 0) { GameState.AddMoths(loot); mothJump = 0.35f; Toast("He dropped your moths"); } loot = 0; if (prank != Prank.Off && trick != null) { fx.Burst(trick.pos + Vector3.up * 0.6f, new Color(0.75f, 0.55f, 0.3f), 22, 3f, 0.3f, 0.6f); fx.Play("Pop", 0.5f); ShowPerson(trick, false); } prank = Prank.Off; trickWait = Mathf.Max(trickWait, 60f); }

        /// <summary>No hill in between.</summary>
        bool Seen(Vector3 a, Vector3 b) { for (int i = 1; i < 9; i++) { Vector3 p = Vector3.Lerp(a, b, i / 9f); if (land.Height(p.x, p.z) > p.y) return false; } return true; }
        /// <summary>Dry, open ground this far away, more or less where the camera looks.</summary>
        bool NearSpot(float far, float wide, out Vector3 at)
        {
            Vector3 me = Me; at = me; for (int i = 0; i < 14; i++) { Vector3 p = me + Quaternion.Euler(0f, camYaw + Random.Range(-wide, wide), 0f) * Vector3.forward * far * Random.Range(0.85f, 1.2f); p.y = solids.Floor(p.x, p.z, me.y + 5f); var q = p; if (p.y < 0.5f || Mathf.Abs(p.y - me.y) > far * 0.22f || land.Slope(p.x, p.z, out _) > 0.5f || solids.Push(ref q, 0.7f, 1.2f) || !Clear(me + Vector3.up * 1.2f, p + Vector3.up) || !Seen(me + Vector3.up * 1.9f, p + Vector3.up * 0.5f)) continue; at = p; return true; } return false;
        }

        // ---------------------------------------------------------------- the mystic fox

        enum FoxDoes { Off, Look, Lead, There } FoxDoes foxState; Person fox; float foxWait = 40f, foxT, lookT; Vector3 foxGoal; Transform gift, giftLid; Vector3 giftAt; float giftT; readonly List<Vector3> foxWay = new List<Vector3>(); int foxStep; readonly Lamp foxLamp = new Lamp { reach = 9f, color = new Color(0.8f, 0.86f, 1f) };
        void StepFox(float dt, Vector3 me)
        {
            StepGift(dt, me); if (foxState == FoxDoes.Off)
            {
                foxWait -= dt; if (foxWait > 0f || mode != Mode.Walk || fightT > 0f || Talking || drop != DropState.Off || prank != Prank.Off || Racing || gift != null || Vector3.Distance(FolkSpot, me) < 40f || Vector3.Distance(Falls(0f, 0f, 0f), me) < 80f) return; if (!NearSpot(12.5f, cam.aspect < 1f ? 13f : 26f, out var at) || !FoxPlan(at)) { foxWait = 4f; return; }
                if (fox == null) fox = NewPerson(Fox); fox.pos = at; fox.yaw = Bearing(at, foxGoal); foxState = FoxDoes.Look; foxT = 0f; foxStep = 0; ShowPerson(fox, true); fox.rig?.Restart("LookBack"); fx.Play("Chime", 0.45f); Moons(at + Vector3.up * 0.8f, 24); if (!save.foxGift) { Say("Nyx", "Flex. Don't move. Over there."); Say("Nyx", "I think he wants us to follow him."); } else Toast("Something silver moves between the trees..."); return;
            }
            foxT += dt; Vector3 to = me - fox.pos; float d = to.magnitude; if (d > 62f || drop == DropState.Fight) { EndFox(100f); return; } if (Mathf.Repeat(foxT, 0.22f) < dt) Moons(fox.pos + Vector3.up * 1.2f - Quaternion.Euler(0f, fox.yaw, 0f) * Vector3.forward * 0.5f, 1); foxLamp.pos = fox.pos + Vector3.up * 1.3f; foxLamp.power = 0.4f * RealmLight.Dark;
            switch (foxState)
            {
                case FoxDoes.Look: if (mode == Mode.Walk && !input.Looking) camYaw = Mathf.MoveTowardsAngle(camYaw, Bearing(walk.Position, fox.pos), 40f * dt); if (foxT > 2.6f) { foxState = FoxDoes.Lead; foxT = 0f; } break;
                case FoxDoes.Lead:
                    if (foxStep >= foxWay.Count) { foxState = FoxDoes.There; foxT = 0f; if (gift == null && giftNeeded) MakeGift(foxGoal); break; }
                    bool wait = d > 17f && lookT > 0f || d > 15.5f; if (d > 15.5f) lookT = 0.4f; else lookT -= dt; if (wait) { if (Mathf.Repeat(foxT, 3.4f) < dt) fox.rig?.Restart("LookBack"); break; }
                    { float speed = d < 6.5f ? 9f : d < 10f ? 5.2f : 3.2f; if (foxT % 3.4f < 0.01f) foxT += 0.02f; Vector3 aim = foxWay[foxStep] - fox.pos; aim.y = 0f; if (aim.magnitude < 0.8f) { foxStep++; break; } fox.pos += aim.normalized * Mathf.Min(aim.magnitude, speed * dt); fox.pos.y = Mathf.MoveTowards(fox.pos.y, solids.Floor(fox.pos.x, fox.pos.z, fox.pos.y + 0.8f), 7f * dt); fox.yaw = Mathf.MoveTowardsAngle(fox.yaw, Mathf.Atan2(aim.x, aim.z) * Mathf.Rad2Deg, 260f * dt); fox.rig?.Play(speed > 4.5f ? "Run" : "Walk", 0.2f, speed > 4.5f ? speed / 6f : 1.1f); } break;
                case FoxDoes.There:
                    fox.yaw = Mathf.MoveTowardsAngle(fox.yaw, Bearing(fox.pos, me), 160f * dt); fox.rig?.Play("Idle", 0.25f); if (d < 6.5f || foxT > 40f) { Moons(fox.pos + Vector3.up * 0.9f, 70); fx.Play("Chime", 0.6f); if (!save.foxGift && !Talking) Say("Flex", "He's gone. Just like that."); EndFox(240f); return; } break;
            }
            fox.Place();
        }
        void Moons(Vector3 at, int n) { for (int i = 0; i < n; i++) fx.Mote(at + Random.insideUnitSphere * (n > 1 ? 0.8f : 0.35f), new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(0.3f, 1.1f), Random.Range(-0.4f, 0.4f)), new Color(0.88f, 0.92f, 1f), Random.Range(0.18f, 0.36f), Random.Range(0.9f, 1.8f)); }
        void EndFox(float wait) { foxState = FoxDoes.Off; foxWait = wait; foxLamp.power = 0f; ShowPerson(fox, false); }

        bool giftNeeded;
        /// <summary>Finds something worth showing: a hidden chest you haven't opened, or a good quiet place for a buried one. The whole way is tried out first, so she never gets stuck.</summary>
        bool FoxPlan(Vector3 from)
        {
            foreach (var c in chests) if (c.hidden && !c.open && (c.pos - from).sqrMagnitude < 130f * 130f && Mathf.Abs(c.pos.y - land.Height(c.pos.x, c.pos.z)) < 1.2f && FoxRoute(from, c.pos, 3.2f)) { foxGoal = foxWay[foxWay.Count - 1]; giftNeeded = false; return true; }
            for (int i = 0; i < 7; i++) { Vector3 g = OnGround(from + Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * Random.Range(45f, 72f)), q = g; if (g.y < 0.8f || land.Slope(g.x, g.z, out _) > 0.35f || solids.Push(ref q, 1.6f, 1.5f) || !FoxRoute(from, g, 1.6f)) continue; foxGoal = g; giftNeeded = true; return true; } return false;
        }
        bool FoxRoute(Vector3 from, Vector3 to, float close)
        {
            foxWay.Clear(); Vector3 p = from; float longest = (to - from).magnitude * 1.35f + 6f; for (float run = 0f; run < longest; run += 1f) { Vector3 d = to - p; d.y = 0f; if (d.magnitude < close) return foxWay.Count > 4; if (!Stroll(ref p, d, 1f, out _)) return false; if (foxWay.Count > 5 && (foxWay[foxWay.Count - 5] - p).sqrMagnitude < 4f) return false; foxWay.Add(p); } return false;
        }

        void MakeGift(Vector3 at) { giftAt = OnGround(at + Quaternion.Euler(0f, fox.yaw, 0f) * Vector3.forward * 1.2f); gift = new GameObject("What the fox knew").transform; gift.SetParent(transform, false); gift.SetPositionAndRotation(giftAt, Quaternion.Euler(0f, fox.yaw, 0f)); Part("Chest", gift, Vector3.zero, 0.8f); giftLid = new GameObject("lid").transform; giftLid.SetParent(gift, false); giftLid.localPosition = new Vector3(0f, 0.584f, 0.4f); Part("ChestLid", giftLid, Vector3.zero, 0.8f); giftT = 0f; }
        void StepGift(float dt, Vector3 me)
        {
            if (gift == null) return; float d = Vector3.Distance(giftAt + Vector3.up * 0.5f, me); if (giftT > 0f) { giftT += dt; giftLid.localRotation = Quaternion.Euler(105f * Mathf.SmoothStep(0f, 1f, giftT * 2.2f), 0f, 0f); if (giftT > 14f || d > 40f) { Destroy(gift.gameObject); gift = null; } return; } if (d > 170f) { Destroy(gift.gameObject); gift = null; return; }
            if (d < 40f && Mathf.Repeat(Time.time, 0.4f) < dt) fx.Mote(giftAt + Vector3.up * 0.7f + Random.insideUnitSphere * 0.7f, Vector3.up * 0.5f, new Color(0.9f, 0.93f, 1f), 0.3f, 1.3f); if (mode != Mode.Walk || d > 2f) return;
            giftT = 0.01f; bool first = !save.foxGift; save.foxGift = true; fx.Play("Crack", 0.7f); fx.Play("MothGold", 0.9f); fx.Burst(giftAt + Vector3.up, new Color(0.85f, 0.9f, 1f), 60, 5f, 0.4f, 1.1f); Moths(first ? 50 : 30, giftAt + Vector3.up); if (first) { save.golden++; soulFlash = 1.6f; Big("Golden heart!"); } else { Drop(PickKind.Heart, Gun.None, 0, giftAt + new Vector3(1.3f, 1.4f, 0f)); Drop(PickKind.Ammo, Gun.None, 0, giftAt + new Vector3(-1.3f, 1.4f, 0f)); Big("The fox's treasure!"); } GameState.Save();
        }
    }
}
