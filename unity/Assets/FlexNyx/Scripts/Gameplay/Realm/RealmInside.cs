using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Places you walk into: Glowshroom Caves (here) and the cargo ship (RealmBoard.cs). They sit high above the map where nobody can see them; a short
    /// black fade carries Flex in and out. Rooms come from Tools/realm/places.py, both the walls (EarthLayout.json) and the models (props_realm.py).
    /// The cave: a hall, a dark drop with stepping stones you light by shooting mushrooms, a round door that opens while three mushrooms glow at the
    /// same time, and the room where the particle accelerator fell.
    /// </summary>
    public partial class RealmLevel
    {
        enum Place { Out, Cave, Ship, Grove, Frog, Crab, Trail, Beach, House, River, Woods, Ceibah }
        Place place; static readonly Vector3 CaveO = new Vector3(0f, 600f, 0f), ShipO = new Vector3(320f, 600f, 0f); Vector3 CaveDoorAt => new Vector3(-395f, land.Height(-395f, -209f), -209f); Vector3 comeBack; float comeYaw;

        // ---------------------------------------------------------------- black fade, a look at something, lamps

        float black, blackDir; System.Action inBlack;
        /// <summary>Fades to black, does something nobody should see, and fades back.</summary>
        void Through(System.Action then) { if (Movies.MovieNight.On) { then?.Invoke(); return; } if (inBlack != null) return; inBlack = then; blackDir = 3.2f; }
        void StepBlack(float dt) { if (blackDir == 0f) return; black += blackDir * dt; if (black >= 1.15f && blackDir > 0f) { var a = inBlack; a?.Invoke(); inBlack = null; blackDir = -2.2f; } else if (black <= 0f && blackDir < 0f) { black = 0f; blackDir = 0f; } }

        float glance, glanceLong, glanceDrift = 2.2f; Vector3 glanceFrom; System.Func<Vector3> glanceTo; string glanceWords; System.Action glanceThen;
        /// <summary>The game stops for a moment and the camera shows something far away. Three taps end it when he has seen it before.</summary>
        void Glance(Vector3 from, System.Func<Vector3> to, float time, string words, System.Action then = null, [System.Runtime.CompilerServices.CallerMemberName] string who = "") { glanceId = who + words.Substring(0, Mathf.Min(8, words.Length)); glance = glanceLong = time; glanceFrom = from; glanceTo = to; glanceWords = words; glanceThen = then; glanceDrift = 2.2f; }
        void StepGlance(float dt)
        {
            if (film != null) { StepFilm(dt); return; } if (glanceTo == null) { glance = 0f; return; }
            glance -= dt; float t = glanceLong - glance; if (SkipAsked(glanceId, t)) { glance = 0f; Hush(); } Vector3 to = glanceTo(), side = Vector3.Cross(Vector3.up, to - glanceFrom).normalized; cam.transform.SetPositionAndRotation(glanceFrom + side * (t - glanceLong * 0.5f) * glanceDrift, Quaternion.LookRotation(to - glanceFrom)); cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, cam.aspect < 1f ? 60f : 44f, 6f * dt); StepShipOut(dt); GiantInGlance(dt); CrabsInGlance(dt);
            if (glance > 0f) return; glance = 0f; MarkScene(glanceId); var a = glanceThen; glanceThen = null; a?.Invoke(); if (glance > 0f) return; cam.fieldOfView = Fov; if (mode == Mode.Walk) camPos = WalkCameraWant(); else camPos = sim.Position - sim.Forward * tuning.camBack + Vector3.up * tuning.camUp;
        }

        class Lamp { public Vector3 pos; public float reach, power; public Color color; }
        readonly List<Lamp> lamps = new List<Lamp>(); readonly Vector4[] lampAt = new Vector4[6], lampColor = new Vector4[6]; readonly List<Lamp> lampPick = new List<Lamp>();
        Lamp AddLamp(Vector3 at, float reach, Color c, float power = 1f) { var l = new Lamp { pos = at, reach = reach, color = c, power = power }; lamps.Add(l); return l; }
        void SendLamps()
        {
            bool dark = place != Place.Out || RealmLight.Dark > 0.02f; if (!dark) { Shader.SetGlobalFloat("_RealmLamps", 0f); return; } Vector3 me = Me + cam.transform.forward * 5f; lampPick.Clear(); foreach (var l in place == Place.Out ? outLamps : lamps) if (l.power > 0.02f && (l.pos - me).sqrMagnitude < (place == Place.Out ? (l.reach + 42f) * (l.reach + 42f) : 60f * 60f)) lampPick.Add(l); lampPick.Sort((a, b) => ((a.pos - me).magnitude - a.reach).CompareTo((b.pos - me).magnitude - b.reach));
            Shader.SetGlobalFloat("_RealmLamps", Mathf.Clamp(lampPick.Count, 1, 6)); for (int i = 0; i < 6; i++) { if (i < lampPick.Count) { var l = lampPick[i]; lampAt[i] = new Vector4(l.pos.x, l.pos.y, l.pos.z, 1f / l.reach); lampColor[i] = l.color * l.power * 2.1f; } else { lampAt[i] = new Vector4(0f, -999f, 0f, 1f); lampColor[i] = Vector4.zero; } } Shader.SetGlobalVectorArray("_RealmLamp", lampAt); Shader.SetGlobalVectorArray("_RealmLampColor", lampColor);
        }

        // ---------------------------------------------------------------- going in and out

        GameObject caveRoot, shipRoot; Vector3 checkpoint; float checkYaw;
        void GoInside(Place where, Vector3 local, float yaw)
        {
            comeBack = where == Place.Grove ? FallsSpot(0f, -5.6f) : where == Place.Cave ? CaveDoorAt + new Vector3(0f, 0f, -6f) : ShipDoorAt + new Vector3(-6f, 0f, 0f); comeYaw = where == Place.Grove ? map.night.cliff.yaw + 180f : where == Place.Cave ? 180f : 270f; place = where; DropLoad(); greys.shots.ForEach(s => s.on = false); while (beasts.Count > 0) { var b = beasts[0]; if (b.nest != null) b.nest.here = false; Forget(b); } while (souls.Count > 0) RemoveSoul(souls[0]);
            lamps.Clear(); if (where == Place.Grove) BuildGrove(); else if (where == Place.Cave) BuildCave(); else BuildShip(); Vector3 at = (where == Place.Grove ? GroveO : where == Place.Cave ? CaveO : ShipO) + local; InsideLook(true); checkpoint = at; checkYaw = yaw; StandAt(at, yaw); SaveGuns();
        }
        void LeaveInside()
        {
            if (place == Place.Out) return; DropLoad(); LeaveTrail(); LeaveBeach(); LeaveCrabs(); LeaveHouse(); LeaveRiver(); LeaveWoods(); LeaveCeibah(); place = Place.Out; if (caveRoot != null) caveRoot.SetActive(false); if (shipRoot != null) shipRoot.SetActive(false); if (groveRoot != null) groveRoot.SetActive(false); if (partyRoot != null) partyRoot.gameObject.SetActive(false); marks.RemoveAll(m => m.inside); ClearLoose(true); foreach (var d in walls) solids.Remove(d); walls.Clear(); for (int i = greys.all.Count - 1; i >= 0; i--) if (greys.all[i].group >= 200) { Undress(greys.all[i]); greys.all.RemoveAt(i); } while (beasts.Count > 0) Forget(beasts[0]); for (int i = picks.Count - 1; i >= 0; i--) if (picks[i].pos.y > 500f) Remove(picks[i]); swarmOn = false; InsideLook(false); SendLamps();
        }
        void StepOut() { Vector3 at = comeBack; float yaw = comeYaw; Through(() => { LeaveInside(); at.y = land.Height(at.x, at.z); StandAt(at, yaw); land.Update(at, true); }); }
        void InsideLook(bool on)
        {
            sky.gameObject.SetActive(!on); cam.farClipPlane = on ? 170f : 1700f; mood = 0f; Shader.SetGlobalVector("_RealmOut", Vector4.zero); if (on) { float g = place == Place.Ship ? 0.6f : 1f; still.SetFloat("_Glow", g); glowMat.SetFloat("_Glow", 1.15f); } if (!on) { RealmLight.Clock(Clock); RealmLight.Mood(cam, 0f); RealmLight.Fog(260f, 1500f); fx.PlayMusic(RealmMusic, 2f); return; }
            if (place == Place.House) RealmLight.Inside(cam, new Color(0.80f, 0.74f, 0.68f), new Color(0.60f, 0.52f, 0.50f), new Color(0.17f, 0.15f, 0.31f), 40f, 160f, 1.0f); else if (place == Place.Grove) RealmLight.Inside(cam, new Color(0.50f, 0.60f, 0.78f), new Color(0.32f, 0.44f, 0.52f), new Color(0.05f, 0.12f, 0.18f), 22f, 95f, 0.7f); else if (place == Place.Cave) RealmLight.Inside(cam, new Color(0.34f, 0.32f, 0.48f), new Color(0.20f, 0.19f, 0.32f), new Color(0.035f, 0.03f, 0.07f), 14f, 75f, 0.42f); else RealmLight.Inside(cam, new Color(0.40f, 0.47f, 0.50f), new Color(0.24f, 0.29f, 0.32f), new Color(0.05f, 0.08f, 0.10f), 30f, 130f, 0.75f);
        }
        /// <summary>Walls that can open: doors, the cracked wall, floor panels that fall.</summary>
        readonly List<RealmLayout.Deck> walls = new List<RealmLayout.Deck>();
        RealmLayout.Deck Wall(Vector3 mid, float halfX, float halfZ, float high) { var d = new RealmLayout.Deck { kind = "box", x = mid.x, z = mid.z, y = mid.y + high, y2 = mid.y + high, a = halfX, b = halfZ, thick = high }; solids.Add(d); walls.Add(d); return d; }
        void Unwall(RealmLayout.Deck d) { if (d == null) return; solids.Remove(d); walls.Remove(d); }
        GameObject In(GameObject root, string model, Vector3 at, Quaternion turn, float size = 1f, Material m = null) { var g = Spawn(model, at, turn, size, m); if (g != null) g.transform.SetParent(root.transform, true); return g; }
        void Check(Vector3 local, float yaw, Vector3 org) { checkpoint = org + local; checkYaw = yaw; }

        void StepPlaces(float dt)
        {
            if (inBlack != null) return; bool foot = mode == Mode.Walk; Vector3 me = Me;
            if (place == Place.Out)
            {
                float d = Vector3.Distance(me, CaveDoorAt); if (d < 60f) StepCaveMouth(dt, d); if (d < 14f && mode == Mode.Fly && toastT <= 0f && !Racing) Toast("Land to go into the cave"); if (foot && me.z > CaveDoorAt.z - 1.5f && Mathf.Abs(me.x + 395f) < 5.5f && d < 7f) Through(() => GoInside(Place.Cave, new Vector3(0f, 0f, 2.5f), 0f)); StepBoarding(dt, me, foot); if (inBlack == null) StepHouses(dt, me, foot); if (inBlack == null) StepCrabDoor(dt, me); if (inBlack == null) StepTrailDoors(dt, me); if (inBlack == null) StepBeachDoors(dt, me); StepBogDoors(dt, me); StepWoodsDoors(dt, me); StepCeibahDoors(dt, me); return;
            }
            if (place == Place.River || place == Place.Woods || place == Place.Ceibah) { if (place == Place.Ceibah && nestOn) StepNest(dt); } else if (place == Place.House) StepHouse(dt, me - HouseO, foot); else if (place == Place.Trail) StepTrail(dt, me - TrailRoute.O, foot); else if (place == Place.Beach) StepBeach(dt, me - BeachRoute.O, foot); else if (place == Place.Crab) StepCrabs(dt, me - CrabO, foot); else if (place == Place.Frog) StepParty(dt, me - PartyO, foot); else if (place == Place.Grove) StepGrove(dt, me - GroveO, foot); else if (place == Place.Cave) StepCave(dt, me - CaveO, foot); else StepShipIn(dt, me - ShipO, foot);
        }
        void StepCaveMouth(float dt, float d) { if (d < 34f && Mathf.Repeat(Time.time, 1.1f) < dt) fx.Mote(CaveDoorAt + new Vector3(Random.Range(-4f, 4f), Random.Range(1f, 5f), 2f), new Vector3(0f, 0.4f, -0.8f), new Color(0.4f, 1f, 0.95f), 0.4f, 2.2f); }

        // ---------------------------------------------------------------- Glowshroom Caves

        class GlowShroom { public Transform view; public Renderer[] look; public Lamp lamp; public float lit, stay; public Vector3 cap; public Color color; public bool door; }
        readonly List<GlowShroom> glowShrooms = new List<GlowShroom>(); Material dimMat, brightMat; RealmLayout.Deck doorWall, crackDeck; Transform doorView, crackView, partView, bat; float doorT, batT; bool doorOpen, toldDark, toldDoor, toldBat, cavePeople; Mark crackMark;

        void BuildCave()
        {
            if (dimMat == null) { dimMat = new Material(still); dimMat.SetFloat("_Glow", 0.4f); dimMat.SetColor("_Tint", new Color(0.7f, 0.7f, 0.8f)); brightMat = new Material(still); brightMat.SetFloat("_Glow", 1.7f); }
            if (caveRoot != null) Destroy(caveRoot); caveRoot = new GameObject("Glowshroom Caves inside"); caveRoot.transform.SetParent(transform, false); glowShrooms.Clear(); doorOpen = save.beam; doorT = 0f; cavePeople = false; batT = 0f;
            In(caveRoot, "CaveInside", CaveO, Quaternion.identity); AddLamp(CaveO + new Vector3(0f, 6f, -1f), 26f, new Color(1f, 0.95f, 0.8f), 1.1f); AddLamp(CaveO + new Vector3(6f, 4.5f, 15f), 15f, new Color(0.6f, 0.45f, 1f), 1f); AddLamp(CaveO + new Vector3(-6f, 3.5f, 9f), 13f, new Color(0.3f, 0.95f, 0.9f), 0.9f); AddLamp(CaveO + new Vector3(0f, 2f, 27f), 9f, new Color(1f, 0.4f, 0.8f), 0.5f);
            void Shroom(float x, float y, float z, float tiltX, float tiltZ, bool pink, float stay, bool door) { var turn = Quaternion.Euler(tiltX, 0f, tiltZ); var at = CaveO + new Vector3(x, y, z); var g = In(caveRoot, pink ? "LightShroomP" : "LightShroomC", at, turn, door ? 1.35f : 1.05f, dimMat); var c = pink ? new Color(1f, 0.5f, 0.85f) : new Color(0.35f, 1f, 0.95f); var s = new GlowShroom { view = g.transform, look = g.GetComponentsInChildren<Renderer>(), stay = stay, door = door, color = c, cap = at + turn * Vector3.up * (door ? 2.4f : 1.9f), lamp = null }; s.lamp = AddLamp(s.cap + turn * Vector3.up * 0.8f, door ? 21f : 19f, c, 0.3f); glowShrooms.Add(s); marks.Add(new Mark { pos = s.cap, r = door ? 1.7f : 1.35f, inside = true, live = () => s.lit < s.stay - 1.5f, hit = (p, d) => LightUp(s) }); }
            Shroom(-7f, 1.0f, 32f, 0f, -48f, false, 14f, false); Shroom(7f, 1.4f, 41f, 0f, 48f, true, 14f, false); Shroom(-7f, 1.2f, 49f, 0f, -48f, false, 14f, false); Shroom(7f, 1.2f, 57f, 0f, 48f, true, 14f, false);
            Shroom(-10.6f, 0f, 80f, 0f, -8f, false, 13f, true); Shroom(10.6f, 0f, 85f, 0f, 8f, true, 13f, true); Shroom(0f, 7.6f, 67f, 58f, 0f, false, 13f, true);      // the last one is behind you
            doorView = In(caveRoot, "CaveDoor", CaveO + new Vector3(0f, doorOpen ? -6.4f : 0f, 91.5f), Quaternion.identity).transform; doorWall = doorOpen ? null : Wall(CaveO + new Vector3(0f, 0f, 91.5f), 3.2f, 0.6f, 7f);
            bat = new GameObject("Bat asleep").transform; bat.SetParent(caveRoot.transform, false); bat.position = CaveO + new Vector3(3.6f, 0f, 22f); Part("BatAsleep", bat, Vector3.zero, 1.25f); In(caveRoot, "GreyPod", CaveO + new Vector3(0f, 0f, 109.5f), Quaternion.Euler(0f, 12f, 0f), 1.1f); AddLamp(CaveO + new Vector3(0f, 5f, 104f), 19f, new Color(0.75f, 0.6f, 1f), 1.1f); AddLamp(CaveO + new Vector3(24f, 3f, 103.5f), 15f, new Color(1f, 0.96f, 0.82f), 1.2f); var day = fx.Glow(caveRoot.transform, new Color(1f, 0.97f, 0.85f), 9f); day.transform.SetPositionAndRotation(CaveO + new Vector3(26.6f, 3f, 103.5f), Quaternion.Euler(0f, 90f, 0f));
            partView = null; if (!save.beam) { partView = new GameObject("Particle accelerator").transform; partView.SetParent(caveRoot.transform, false); partView.position = CaveO + new Vector3(0f, 1.9f, 104.8f); Part("Accelerator", partView, Vector3.zero, 1.25f, brightMat); fx.Glow(partView, new Color(0.7f, 0.5f, 1f) * 0.8f, 4f); }
            crackDeck = Wall(CaveO + new Vector3(10.5f, 0f, 103.5f), 0.6f, 2.8f, 6f); crackView = In(caveRoot, "CrackWall", CaveO + new Vector3(10.4f, 0f, 103.5f), Quaternion.Euler(0f, 90f, 0f), 1.05f).transform; crackMark = new Mark { pos = CaveO + new Vector3(10.2f, 1.9f, 103.5f), r = 2.3f, inside = true, live = () => crackDeck != null, heavy = true, hit = (p, d) => BreakCrack() }; marks.Add(crackMark);
            foreach (var b in new[] { new Vector3(-5.5f, 0f, 98f), new Vector3(-7f, 0f, 102f), new Vector3(5.2f, 0f, 96.5f), new Vector3(-6.5f, 0f, 83f) }) AddLoose("CaveBoulder", CaveO + b, 0.85f, 1.05f, false, true);
            caveRoot.SetActive(true);
        }
        void LightUp(GlowShroom s) { bool was = s.lit > 0f; s.lit = s.stay; fx.Play("Chime", 0.6f, 0.12f); fx.Burst(s.cap, s.color, 26, 3.5f, 0.3f, 0.7f); foreach (var r in s.look) r.sharedMaterial = brightMat; if (!s.door || doorOpen) return; int n = 0; foreach (var q in glowShrooms) if (q.door && q.lit > 0f) n++; if (n == 3) { doorOpen = true; Unwall(doorWall); doorWall = null; doorT = 0.001f; fx.Play("Boom", 0.8f); fx.Play("Star", 0.9f); shake = 0.8f; Big("The door opens!"); foreach (var q in glowShrooms) if (q.door) q.lit = 9999f; } else if (!was) Big(n + " of 3 lights"); }
        void BreakCrack() { if (crackDeck == null) return; Unwall(crackDeck); crackDeck = null; Destroy(crackView.gameObject); fx.Play("Boom", 1f); fx.Play("Crack", 0.9f); shake = 1f; fx.Burst(crackMark.pos, new Color(0.7f, 0.65f, 0.9f), 80, 8f, 0.6f, 1.1f); for (int i = 0; i < 6; i++) Smoke(crackMark.pos + Random.insideUnitSphere * 1.5f, new Vector3(1.5f, 1f, 0f), 2.4f, 1.6f); Big("A way out!"); }

        void StepCave(float dt, Vector3 l, bool foot)
        {
            // Mushrooms glow for a while, flicker at the end, and go out.
            foreach (var s in glowShrooms)
            {
                float want = 0.3f; if (s.lit > 0f) { s.lit -= dt; want = s.lit < 3f ? 0.55f + 0.35f * Mathf.Sin(s.lit * 9f) : 1.25f; if (s.lit <= 0f) { foreach (var r in s.look) r.sharedMaterial = dimMat; fx.Play("Pop", 0.3f); } } s.lamp.power = Mathf.MoveTowards(s.lamp.power, want, dt * 4f);
                float k = s.lit > s.stay - 0.3f ? 1f + (s.lit - s.stay + 0.3f) * 0.6f : 1f; s.view.localScale = s.view.localScale.normalized * (s.door ? 1.35f : 1.05f) * 1.7320508f * k * ShroomUnit(s);
            }
            if (doorT > 0f && doorT < 2.2f) { doorT += dt; doorView.position = CaveO + new Vector3(Mathf.Sin(doorT * 40f) * 0.05f, -6.6f * Mathf.SmoothStep(0f, 1f, doorT / 2f), 91.5f); }
            if (bat != null) { batT += dt; float near = Vector3.Distance(l, new Vector3(3.6f, 0f, 22f)); bat.localRotation = Quaternion.Euler(0f, 25f, Mathf.Sin(batT * 1.3f) * 9f) ; if (near < 5f && !toldBat) { toldBat = true; Say("Flex", "Is that bat asleep standing up?"); Say("Nyx", "He's embarrassed about it. Just walk on."); } }
            if (partView != null) { partView.rotation = Quaternion.Euler(Mathf.Sin(Time.time) * 12f, Time.time * 60f, 0f); partView.position = CaveO + new Vector3(0f, 1.9f + 0.15f * Mathf.Sin(Time.time * 2f), 104.8f); if ((int)(Time.time * 3f) != (int)((Time.time - dt) * 3f)) fx.Mote(partView.position + Random.insideUnitSphere * 1.2f, Vector3.up * 0.4f, new Color(0.75f, 0.55f, 1f), 0.35f, 1f); }
            if (mode == Mode.Rescue || !foot) return;
            if (l.y < -7f) { fx.Play("Whoosh", 0.8f); Hurt("Nyx pulls you out of the dark"); if (mode == Mode.Walk) StartRescue(checkpoint); return; }
            if (l.z > 60.5f && l.z < 66f && checkpoint.z < CaveO.z + 60f) Check(new Vector3(0f, 0f, 62.5f), 0f, CaveO); if (l.z > 69f && checkpoint.z < CaveO.z + 68f) Check(new Vector3(0f, 0f, 70f), 0f, CaveO); if (l.z > 94f && checkpoint.z < CaveO.z + 93f) Check(new Vector3(0f, 0f, 95f), 0f, CaveO);
            if (l.z > 27.5f && !toldDark) { toldDark = true; Say("Flex", "I can't see a thing."); Say("Nyx", "Shoot the mushrooms. They light up when you wake them!"); }
            if (l.z > 60f && !cavePeople) { cavePeople = true; foreach (var p in new[] { new Vector3(-7f, 0f, 76f), new Vector3(6f, 0f, 79f), new Vector3(0f, 0f, 87f) }) AddBeast(p.z > 86f ? Critter.Beetle : Critter.Wisp, CaveO + p + (p.z > 86f ? Vector3.zero : Vector3.up * 2f), null).life = 9999f; }
            if (l.z > 70f && !toldDoor && !doorOpen) { toldDoor = true; Say("Nyx", "Three mushrooms on the door, and three in this room. All of them at the same time, I think. Look behind you, too."); }
            if (partView != null && (partView.position - Me - Vector3.up).sqrMagnitude < 5f) TakePart();
            if (l.x > 24.5f) CaveSlide(); if (l.z < 1.2f) { StepOut(); if (save.beam && l.x > 24f) Say("Flex", "Fresh air. Now let's see what else this can lift."); }
        }
        float shroomUnit; float ShroomUnit(GlowShroom s) { if (shroomUnit == 0f) { var p = props.Get("LightShroomC"); shroomUnit = p != null ? p.transform.localScale.x : 1f; } return shroomUnit; }

        void TakePart()
        {
            Hush(); save.beam = true; Destroy(partView.gameObject); partView = null; fx.Burst(Me + Vector3.up * 1.3f, new Color(0.75f, 0.55f, 1f), 90, 7f, 0.5f, 1.2f); fx.Play("LevelClear", 1f); fx.Play("Magnet", 0.8f); shake = 0.4f; Big("Tractor Beam!"); GoalFinished(ThePart); Say("Flex", "The accelerator fits my glove blaster. I can move things with it!"); Say("Nyx", "Then move us out of here. That wall over there looks cracked."); tip = "BEAM grabs a boulder. Press it again to throw it at the cracked wall"; tipT = 9f; GameState.Save();
        }
    }
}
