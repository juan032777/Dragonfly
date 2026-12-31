using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The Greys' cargo ship with the forest's moths. Outside: it hangs over the meadow in a shield that gets thinner with every camp beaten; when the
    /// other four objectives are done, Flex pulls it down with the Tractor Beam from Nyx's back. Inside, on foot: guards in the halls, a storeroom of odd
    /// finds, and the hold with the moths in glowing tanks. Break them all and the ship comes apart: run.
    /// </summary>
    public partial class RealmLevel
    {
        const float ShipHigh = 150f, ShipYaw = 90f; Transform cargoShip, bubble; Renderer bubbleLook; float pull, pullShot, shieldFlash, shipSpin, landT; RealmLayout.Deck shipHull, shipHead; GameObject shipRamp, shipMouth; bool toldPull, toldDoorShip, doorTalk; float ShipFloor => land.Height(60f, -360f);
        Vector3 ShipAt { get { float y = save.shipDown ? ShipFloor : Mathf.Lerp(ShipHigh, ShipFloor, pull * pull * (3f - 2f * pull)); return new Vector3(60f, y, -360f); } }
        Vector3 ShipDoorAt => new Vector3(42.5f, land.Height(42.5f, -360f), -360f);
        int CampsLeft => posts.Count - Count(save.campsBeaten);
        /// <summary>Everything else is done and the player is flying close to it: hold BEAM.</summary>
        bool PullReady => mode == Mode.Fly && place == Place.Out && !save.shipDown && !save.awake && ReadyForShip && Vector3.Distance(Me, ShipAt + Vector3.up * 4f) < PullFar; const float PullFar = 80f, PullTime = 13f;

        void SetUpShip()
        {
            cargoShip = new GameObject("Cargo ship").transform; cargoShip.SetParent(transform, false); Part("CargoShip", cargoShip, Vector3.zero); shipRamp = Part("CargoRamp", cargoShip, Vector3.zero); shipMouth = Part("CargoMouth", cargoShip, Vector3.zero); bubble = Piece("Shield", Hub.HubArt.LowSphere(22, 14), new Material(Resources.Load<Shader>("Realm/RealmBubble"))); bubbleLook = bubble.GetComponent<Renderer>(); bubbleLook.sharedMaterial.SetTexture("_Noise", noise); bubbleLook.sharedMaterial.SetColor("_Color", BeamGreen); bubble.localScale = new Vector3(44f, 30f, 44f); if (save.awake) { cargoShip.gameObject.SetActive(false); bubble.gameObject.SetActive(false); } else if (save.shipDown) LandShip();
        }
        /// <summary>On the ground: the mouth is open, the tongue is out, and nobody walks or flies through it.</summary>
        void LandShip() { ShipMouth(true); if (shipHull == null) { shipHead = new RealmLayout.Deck { kind = "box", x = 48f, z = -360f, y = ShipFloor + 9.8f, y2 = ShipFloor + 9.8f, a = 6.2f, b = 3.4f, yaw = ShipYaw, thick = 11f }; solids.Add(shipHead); shipHull = new RealmLayout.Deck { kind = "box", x = 60f, z = -360f, y = ShipFloor + 8.4f, y2 = ShipFloor + 8.4f, a = 8.8f, b = 15f, yaw = ShipYaw, thick = 11f }; solids.Add(shipHull); } }

        void ClearHull() { if (shipHull == null) return; solids.Remove(shipHull); solids.Remove(shipHead); shipHull = shipHead = null; }
        void ShipMouth(bool open) { if (shipRamp != null && shipRamp.activeSelf != open) shipRamp.SetActive(open); if (shipMouth != null && shipMouth.activeSelf == open) shipMouth.SetActive(!open); }

        /// <summary>The ship as you see it from outside.</summary>
        void StepShipOut(float dt)
        {
            if (cargoShip == null || save.awake && scene <= 0f) return; Vector3 at = ShipAt; bool down = save.shipDown; ShipMouth(down); if (shieldFlash > 0f) shieldFlash -= dt; if (landT > 0f) landT -= dt; float t = Time.time, sway = down ? 0f : 1f; float shake_ = tractorPull && !down ? 0.25f : 0f; cargoShip.SetPositionAndRotation(at + new Vector3(Mathf.Sin(t * 31f) * shake_, Mathf.Sin(t * 0.7f) * 0.9f * sway * (1f - pull), Mathf.Sin(t * 27f) * shake_), Quaternion.Euler(Mathf.Sin(t * 0.5f) * 1.5f * sway + (tractorPull ? Mathf.Sin(t * 9f) * 2f : 0f), ShipYaw, Mathf.Sin(t * 0.63f) * 1.5f * sway));
            if (!down && mode == Mode.Fly && place == Place.Out) { Vector3 o = sim.Position - at - Vector3.up * 4.6f + Vector3.right * 2f; float m = new Vector3(o.x / 20f, o.y / 8.5f, o.z / 12f).magnitude; if (m < 1f && m > 0.01f) sim.Position += o * (1f / m - 1f) * Mathf.Min(1f, 9f * dt); }     // you slide off the hull
            int left_ = CampsLeft; bool on = left_ > 0 && !down; if (bubble.gameObject.activeSelf != on) bubble.gameObject.SetActive(on); if (on) { bubble.position = at + Vector3.up * 4f; float flick = shieldFlash > 0f ? 1.6f * Mathf.Abs(Mathf.Sin(shieldFlash * 7f)) : 0f; bubbleLook.sharedMaterial.SetFloat("_Power", 0.15f + 0.22f * left_ + 0.05f * Mathf.Sin(t * 1.4f) + flick); }
        }

        /// <summary>After a camp is beaten: a look at the ship as its shield gets thinner.</summary>
        void ShieldWeaker() { int n = CampsLeft; Glance(new Vector3(12f, ShipHigh + 6f, -417f), () => ShipAt + Vector3.up * 4f, 3.4f, n > 0 ? $"The ship's shield is weaker: {n} of {posts.Count} left" : "The ship's shield is gone!", () => { if (n == 0) GoalFinished(Camps); }); shieldFlash = 2.6f; fx.Play("Shatter", 0.7f); fx.Play("Zap", 0.5f); }

        // ---------------------------------------------------------------- pulling it down

        bool tractorPull;
        void StepPull(float dt)
        {
            tractorPull = false; if (save.awake || save.shipDown || place != Place.Out) return; Vector3 me = Me, at = ShipAt + Vector3.up * 1f; float d = Vector3.Distance(me, ShipAt + Vector3.up * 4f);
            if (!ReadyForShip) { if (mode == Mode.Fly && d < 60f && toastT <= 0f && CampsLeft > 0) Toast($"Its shield is too strong. {CampsLeft} camp{(CampsLeft == 1 ? "" : "s")} still feed it"); else if (mode == Mode.Fly && d < 60f && toastT <= 0f) Toast(!save.beam ? "We need something to pull it down with" : !GoalDone(Race) ? "Too much wind up here. Nyx needs something to hold on with" : "The pilot is wide awake. A lullaby would help"); return; }
            if (PullReady) { airWait = Mathf.Max(airWait, 4f); if (!toldPull) { toldPull = true; Say("Nyx", "The frogs are singing their lullaby. The pilot's asleep, and with the sky feather I can hold us steady. Now!"); tip = "Hold BEAM and stay close to the ship"; tipT = 7f; if (greys != null) for (int i = 0; i < 3; i++) fx.Play("Croak", 0.6f, 0.3f); } }
            if (PullReady && input.Beam)
            {
                tractorPull = true; if (sim.Speed > 3f) sim.Speed = Mathf.MoveTowards(sim.Speed, 3f, 60f * dt); sim.Yaw = Mathf.MoveTowardsAngle(sim.Yaw, Bearing(me, at), 70f * dt); sim.Position.y = Mathf.MoveTowards(sim.Position.y, Mathf.Max(at.y + 9f, solids.Ground(me.x, me.z) + 14f), 16f * dt); { Vector3 o = sim.Position - at; o.y = 0f; float m = Mathf.Max(1f, o.magnitude); o *= Mathf.MoveTowards(m, 36f, 9f * dt) / m; sim.Position.x = at.x + o.x; sim.Position.z = at.z + o.z; } pull = Mathf.Min(1f, pull + dt / PullTime); TractorLine(sim.Position + Vector3.up * 0.8f, at, 0.9f); shake = Mathf.Max(shake, 0.12f); if (Mathf.Repeat(Time.time, 0.5f) < dt) fx.Play("Magnet", 0.35f, 0.15f); if ((smokeT -= dt) <= 0f) { smokeT = 0.2f; if (pull > 0.4f) Smoke(at + Random.insideUnitSphere * 6f, Vector3.up * 3f, 4f, 2f); }
                pullShot -= dt; if (pullShot <= 0f) { pullShot = 2.1f; Vector3 aim = me + sim.Forward * sim.Speed * (d / 24f) * 0.6f + Random.insideUnitSphere * d * 0.07f; greys.Fire(at - Vector3.up * 1.5f, aim - at, 24f); fx.Play("Zap", 0.5f, 0.1f); }
            }
            else if (pull > 0f) { pull = Mathf.Max(0f, pull - dt * 0.03f); if (d > PullFar && toastT <= 0f && mode == Mode.Fly) Toast("Too far away! Fly closer to the ship"); }
            if (pull < 1f) return; save.shipDown = true; LandShip(); fx.Play("Boom", 1f); fx.Play("Crack", 1f); shake = 1.6f; for (int i = 0; i < 14; i++) Smoke(ShipAt + new Vector3(Random.Range(-15f, 15f), 1f, Random.Range(-9f, 9f)), Random.insideUnitSphere * 3f + Vector3.up * 2f, 5f, 3f); fx.Burst(ShipAt + Vector3.up * 2f, new Color(1f, 0.8f, 0.5f), 110, 14f, 0.9f, 1.4f); fx.Play("LevelClear", 0.8f); Big("It's down!"); Say("Nyx", "We did it! The door is on the side of the village. Land by the ramp."); GameState.Save();
        }

        void StepBoarding(float dt, Vector3 me, bool foot)
        {
            if (!save.shipDown || save.awake) return; float d = Vector3.Distance(me, ShipDoorAt); if (d < 45f && mode == Mode.Fly && toastT <= 0f) Toast("Land by the ramp"); if (!foot) return;
            if (d < 13f && !doorTalk) { doorTalk = true; if (!save.boarded) { Say("Flex", "..."); Say("Flex", "The last time I was on one of these, they had me in a cage."); Say("Nyx", "I know. That's why I'm going in first."); Say("Flex", "Right behind you."); } }
            if (d < 3.6f && (save.boarded || !Talking)) Through(() => GoInside(Place.Ship, new Vector3(0f, 0f, 2.5f), 0f));
        }

        // ---------------------------------------------------------------- inside

        class Tank { public Vector3 pos; public Transform view, glass, moths; public float hp = 3f, hurt; public bool open; public Lamp lamp; }
        class Panel { public Vector3 pos; public Transform view; public RealmLayout.Deck deck; public float fall = -1f; public int row; }
        readonly List<Tank> tanks = new List<Tank>(); readonly List<Panel> panels = new List<Panel>(); readonly List<Lamp> shipLamps = new List<Lamp>(); RealmLayout.Deck guardDoor, tailDoor; Transform guardDoorView, tailDoorView; float guardDoorT, tailDoorT, alarmT, tailT, sweep; int stage, tankWave; bool alarm, storeSeen, holdSeen;
        const int HallGroup = 201, GuardGroup = 202, HoldGroup = 203; string ShipLine => alarm ? "Run!" : !holdSeen && powered < 3 && hallSeen ? $"Power cells  {powered}/3" : holdSeen ? $"Break the tanks  {tanks.FindAll(t => t.open).Count}/{tanks.Count}" : "Find the hold";

        void BuildShip()
        {
            if (shipRoot != null) Destroy(shipRoot); shipRoot = new GameObject("Cargo ship inside"); shipRoot.transform.SetParent(transform, false); tanks.Clear(); panels.Clear(); shipLamps.Clear(); alarm = storeSeen = holdSeen = false; stage = tankWave = 0; guardDoorT = tailDoorT = alarmT = tailT = 0f; save.boarded = true; swarmOn = false;
            In(shipRoot, "ShipInside", ShipO, Quaternion.identity); void L(float x, float y, float z, float reach, float p = 0.8f) { var l = AddLamp(ShipO + new Vector3(x, y, z), reach, z > 62f && z < 98f ? new Color(0.80f, 0.74f, 1f) : new Color(0.86f, 1f, 0.94f), p * 1.05f); shipLamps.Add(l); } L(0f, 5f, 7f, 15f); L(0f, 5f, 20f, 14f); L(0f, 5f, 36f, 14f); L(11f, 5f, 28f, 14f, 1f); L(0f, 6f, 52f, 18f, 1f); L(0f, 10f, 66f, 24f, 1f); L(0f, 10f, 94f, 24f, 1f); L(0f, 7f, 108f, 17f, 0.9f); L(0f, 7f, 122f, 17f, 0.9f); L(0f, 7f, 137f, 17f, 0.9f); Wall(ShipO + new Vector3(0f, 0f, 80f), 1.7f, 1.7f, 0.8f);
            // What stands about in the rooms (Tools/art/props_ship.py): the cage, crates, shelves, counter, desks, tables, racks and lockers.
            void B(float x, float z, float hx, float hz, float high) => Wall(ShipO + new Vector3(x, 0f, z), hx, hz, high); B(-4.7f, 5.2f, 1.25f, 2.3f, 3.7f); B(4.75f, 10.6f, 0.8f, 2.2f, 1.35f); B(16.25f, 28f, 0.7f, 7.2f, 3.7f); B(10.2f, 34.3f, 3.3f, 0.55f, 0.74f); B(6.1f, 22f, 0.65f, 0.65f, 1.1f); B(8.3f, 57.6f, 0.85f, 0.85f, 0.9f); B(-8.3f, 57.4f, 0.9f, 0.9f, 0.8f); B(9.6f, 47.2f, 0.4f, 1.35f, 2.5f); B(9.6f, 53.6f, 0.4f, 1.35f, 2.5f); B(-9.45f, 49f, 0.5f, 1.7f, 2.3f); foreach (float s in new[] { -1f, 1f }) { B(s * 7f, 50f, 1.3f, 0.7f, 1.0f); B(s * 14.3f, 70.1f, 0.95f, 2f, 1.7f); B(s * 14.6f, 88f, 1.1f, 1.75f, 1.4f); }
            guardDoor = Wall(ShipO + new Vector3(0f, 0f, 61.5f), 3.2f, 0.6f, 6f); guardDoorView = In(shipRoot, "LockDoor", ShipO + new Vector3(0f, 0f, 61.4f), Quaternion.identity).transform; tailDoor = Wall(ShipO + new Vector3(0f, 0f, 98.5f), 3.7f, 0.6f, 7f); tailDoorView = In(shipRoot, "LockDoor", ShipO + new Vector3(0f, 0f, 98.4f), Quaternion.identity, 1.15f).transform;
            for (int i = 0; i < 6; i++)
            {
                var p = ShipO + new Vector3(i % 2 == 0 ? -7f : 7f, 0f, 73f + i / 2 * 9.5f); var t = new Tank { pos = p, view = In(shipRoot, "MothTank", p, Quaternion.Euler(0f, i % 2 == 0 ? -90f : 90f, 0f)).transform }; var g = In(shipRoot, "TankGlass", p, Quaternion.identity, 1f, glass); t.glass = g != null ? g.transform : null; t.moths = new GameObject("Moths in the tank").transform; t.moths.SetParent(shipRoot.transform, false); t.moths.position = p; t.lamp = AddLamp(p + new Vector3(i % 2 == 0 ? 2.6f : -2.6f, 4f, -2f), 15f, new Color(0.75f, 0.6f, 1f), 1.2f); tanks.Add(t); Wall(p, 1.7f, 1.7f, 7f);
                marks.Add(new Mark { pos = p + Vector3.up * 3.2f, r = 2.5f, inside = true, live = () => !t.open, hit = (pw, d) => HitTank(t, pw) }); marks.Add(new Mark { pos = p + Vector3.up * 1.4f, r = 2.2f, inside = true, live = () => !t.open, hit = (pw, d) => HitTank(t, pw) });
            }
            for (int r = 0; r < 12; r++) for (int s = 0; s < 2; s++) { if (r == 4 || r == 8 || r == 6 && s == 0 || r == 10 && s == 1) continue; var p = ShipO + new Vector3(s == 0 ? -2.25f : 2.25f, 0f, 101f + r * 3.4f); panels.Add(new Panel { pos = p, row = r, view = In(shipRoot, "TailPanel", p, Quaternion.identity).transform, deck = Wall(p - Vector3.up * 0.4f, 2.2f, 1.68f, 0.4f) }); }
            var out_ = Quad("Open sky", 9.2f, new Material(seedMat)); out_.SetParent(shipRoot.transform, true); out_.SetPositionAndRotation(ShipO + new Vector3(0f, 4.4f, 140.7f), Quaternion.Euler(-90f, 0f, 0f)); var om = out_.GetComponent<Renderer>().sharedMaterial; om.color = new Color(0.5f, 0.8f, 1f); om.SetColor("_BaseColor", om.color); om.SetColor("_EmissionColor", new Color(0.45f, 0.8f, 1.1f)); var shine_ = fx.Glow(shipRoot.transform, new Color(0.7f, 0.9f, 1f), 13f); shine_.transform.SetPositionAndRotation(ShipO + new Vector3(0f, 4.5f, 139f), Quaternion.identity); AddLamp(ShipO + new Vector3(0f, 5f, 139f), 26f, new Color(0.75f, 0.92f, 1f), 1.6f);
            AddLoose("Crate", ShipO + new Vector3(-2.6f, 0f, 24f), 0.6f, 1.1f, true, true); AddLoose("Crate", ShipO + new Vector3(2.8f, 0f, 33f), 0.6f, 1.1f, true, true); AddLoose("Crate", ShipO + new Vector3(-6.5f, 0f, 47f), 0.6f, 1.2f, true, true); AddLoose("Crate", ShipO + new Vector3(7f, 0f, 56f), 0.6f, 1.2f, true, true); AddLoose("Crate", ShipO + new Vector3(5f, 0f, 65f), 0.6f, 1.2f, true, true);
            Drop(PickKind.Ammo, Gun.None, 0, ShipO + new Vector3(8f, 1f, 32.8f)); Drop(PickKind.Ammo, Gun.None, 0, ShipO + new Vector3(12f, 1f, 32.8f)); Drop(PickKind.Heart, Gun.None, 0, ShipO + new Vector3(10f, 1f, 23f)); Drop(PickKind.Gun, Gun.GreyRifle, 40, ShipO + new Vector3(7f, 1f, 23f)); Drop(PickKind.Heart, Gun.None, 0, ShipO + new Vector3(-7f, 1f, 45f)); Drop(PickKind.Ammo, Gun.None, 0, ShipO + new Vector3(4.5f, 1f, 66f));
            finds.Clear(); Find("HeartGem", new Vector3(14.6f, 1.2f, 23.5f), () => { save.golden++; soulFlash = 1.6f; Big("Golden heart!"); }, 1.7f); if (!save.page) Find("PagePaper", new Vector3(14.6f, 1.2f, 28f), () => { save.page = true; Big("Sketchbook page!"); Say("Flex", "A drawing of this ship... from the inside. Somebody else was locked up in here."); Say("Nyx", "Then we'll find them too."); }, 1f); if (!save.lunch) Find("AlienLunch", new Vector3(10.2f, 0.75f, 34f), () => { save.lunch = true; Big("Alien lunch!"); Say("Flex", "Somebody left their lunch."); Say("Nyx", "It's looking at me."); Say("Flex", "It's coming with us. For science."); }, 1f);
            BuildPower(); AddGrey(GreyKind.Scout, ShipO + new Vector3(-1.5f, 0f, 31f), HallGroup, 14f, false); AddGrey(GreyKind.Scout, ShipO + new Vector3(1.5f, 0f, 35f), HallGroup, 14f, false); AddGrey(GreyKind.Scout, ShipO + new Vector3(-1f, 0f, 39f), HallGroup, 14f, false); AddGrey(GreyKind.Trooper, ShipO + new Vector3(-4f, 0f, 57f), GuardGroup, 12f, false); AddGrey(GreyKind.Shield, ShipO + new Vector3(0f, 0f, 53f), GuardGroup, 12f, false); AddGrey(GreyKind.Scout, ShipO + new Vector3(5f, 0f, 58f), GuardGroup, 12f, false); shipRoot.SetActive(true);
        }
        class FindIt { public Vector3 pos; public Transform view; public System.Action got; } readonly List<FindIt> finds = new List<FindIt>();
        void Find(string model, Vector3 local, System.Action got, float size) { var v = new GameObject(model).transform; v.SetParent(shipRoot.transform, false); v.position = ShipO + local; Part(model, v, Vector3.zero, size, model == "HeartGem" ? glowMat : null); fx.Glow(v, Gold * 0.5f, 2.4f); finds.Add(new FindIt { pos = v.position, view = v, got = got }); }

        void HitTank(Tank t, float power)
        {
            if (t.open) return; t.hp -= power; t.hurt = 0.2f; fx.Play("Ting", 0.6f, 0.15f, 0.05f); fx.Burst(t.pos + new Vector3(t.pos.x < ShipO.x ? 1.8f : -1.8f, 2.6f, 0f), new Color(0.7f, 1f, 1f), 8, 3f, 0.25f, 0.4f); if (t.hp > 0f) return;
            t.open = true; t.moths.gameObject.SetActive(false); if (t.glass != null) Destroy(t.glass.gameObject); fx.Play("Shatter", 1f); fx.Play("MothGold", 0.9f); fx.Burst(t.pos + Vector3.up * 3f, new Color(0.7f, 1f, 1f), 70, 7f, 0.4f, 0.9f); fx.Burst(t.pos + Vector3.up * 3f, new Color(0.8f, 0.7f, 1f), 60, 5f, 0.35f, 1.6f); shake = 0.5f; nyxRig?.Face("Happy", 1.5f); Moths(15, t.pos + Vector3.up * 3f); swarmOn = true; int n = tanks.FindAll(q => q.open).Count; swarmCount = n * 50; Big(n < tanks.Count ? $"Free! {n} of {tanks.Count}" : "All of them are free!");
            if ((n == 2 || n == 4) && tankWave == n / 2) { tankWave++; for (int i = 0; i < (n == 4 ? 4 : 3); i++) AddGrey(n == 4 && i == 2 ? GreyKind.Shield : i == 1 ? GreyKind.Trooper : GreyKind.Scout, ShipO + new Vector3(-5f + i * 5f, 11f, 90f), HoldGroup, 30f, true).late = i * 0.4f; Toast("More guards!"); fx.Play("Alarm", 0.6f); }
            if (n == tanks.Count) StartAlarm();
        }
        void StartAlarm() { alarm = true; alarmT = 0f; greys.Recall(HoldGroup); fx.PlayMusic("LightDrop", 0.4f); fx.Play("Alarm", 1f); fx.Play("Boom", 1f); shake = 1.4f; Unwall(tailDoor); tailDoor = null; tailDoorT = 0.001f; Check(new Vector3(0f, 0f, 95f), 0f, ShipO); Say("Nyx", "The whole ship is coming apart! The back door's open. Run!"); }

        void StepShipIn(float dt, Vector3 l, bool foot)
        {
            foreach (var t in tanks) { if (t.hurt > 0f) t.hurt -= dt; if (!t.open) { float turn = Time.time * (26f + 90f * t.hurt) + t.pos.z * 40f; if ((t.pos - Me).sqrMagnitude < 4900f) for (int i = 0; i < 11; i++) { float a = turn * (i % 2 == 0 ? 1f : -1f) + i * 131f; MothAt(t.pos + Dir_(a) * (0.55f + 0.05f * (i % 5)) * 1.3f + Vector3.up * (1.7f + 0.42f * i), 0.5f, i + t.pos.z, false, a + (i % 2 == 0 ? 90f : -90f)); } } t.lamp.power = t.open ? Mathf.MoveTowards(t.lamp.power, 0.15f, dt) : 0.65f + 0.15f * Mathf.Sin(Time.time * 2f + t.pos.z) + t.hurt * 3f; } foreach (var f in finds) f.view.SetPositionAndRotation(f.pos + Vector3.up * 0.12f * Mathf.Sin(Time.time * 2f + f.pos.x), Quaternion.Euler(0f, Time.time * 50f, 0f));
            StepPower(dt, l, foot); MothsHelp(dt); if (guardDoor != null && greys.Alive(GuardGroup) == 0 && stage >= 1 && powered < 3 && l.z > 52f && toastT <= 0f) Toast("The big door has no power. The power room is off the hallway"); if (guardDoor != null && greys.Alive(GuardGroup) == 0 && stage >= 1 && powered >= 3) { Unwall(guardDoor); guardDoor = null; guardDoorT = 0.001f; fx.Play("Beam", 0.8f); fx.Play("Star", 0.7f); Toast("The big door opens"); Check(new Vector3(0f, 0f, 58f), 0f, ShipO); }
            if (guardDoorT > 0f && guardDoorT < 1.5f) { guardDoorT += dt; guardDoorView.position = ShipO + new Vector3(0f, -5.4f * Mathf.SmoothStep(0f, 1f, guardDoorT / 1.2f), 61.4f); } if (tailDoorT > 0f && tailDoorT < 1.5f) { tailDoorT += dt; tailDoorView.position = ShipO + new Vector3(0f, -6.4f * Mathf.SmoothStep(0f, 1f, tailDoorT / 1.2f), 98.4f); }
            if (alarm)
            {
                // A slow pink pulse, well under two a second, sparks and shaking.
                // The little lights in the honeycomb go out from the front to the back: those moths are coming too.
                Shader.SetGlobalVector("_RealmOut", new Vector4(ShipO.z + 60f + alarmT * 14f, ShipO.x, 0f, l.z < 99f || alarmT < 4f ? 1f : 0f)); alarmT += dt; float p = 0.55f + 0.45f * Mathf.Sin(alarmT * 5f); foreach (var q in shipLamps) { q.color = Color.Lerp(new Color(0.86f, 1f, 0.94f), new Color(1f, 0.28f, 0.22f), 0.85f); q.power = 0.35f + 0.75f * p; } if (Mathf.Repeat(alarmT, 2.6f) < dt) { fx.Play("Alarm", 0.5f); fx.Play("Boom", 0.4f, 0.2f); shake = Mathf.Max(shake, 0.7f); } if (Mathf.Repeat(alarmT, 0.35f) < dt) { Vector3 s = Me + new Vector3(Random.Range(-7f, 7f), Random.Range(3f, 7f), Random.Range(2f, 16f)); fx.Burst(s, new Color(1f, 0.7f, 0.3f), 14, 5f, 0.3f, 0.7f); Smoke(s, Vector3.down, 2.2f, 1.2f); }
                if (l.z > 99.5f && mode != Mode.Rescue) { tailT += dt; if (tailT > 2.2f) sweep += 5.6f * dt; } else if (l.z < 99f && tailT > 0f) ResetTail();
                foreach (var q in panels) { if (q.fall < 0f) { bool on = foot && walk.OnGround && Mathf.Abs(Me.x - q.pos.x) < 2.3f && Mathf.Abs(Me.z - q.pos.z) < 1.8f; if (on || q.pos.z - ShipO.z - 101f < sweep - 2f) { q.fall = 0f; fx.Play("Crack", 0.35f, 0.2f, 0.08f); } continue; } if (q.fall > 5f) continue; q.fall += dt; if (q.fall < 0.85f) { q.view.position = q.pos + Random.insideUnitSphere * 0.06f; continue; } if (q.deck != null) { Unwall(q.deck); q.deck = null; } float f = q.fall - 0.85f; q.view.SetPositionAndRotation(q.pos + Vector3.down * f * f * 9f, Quaternion.Euler(f * 50f, 0f, f * 30f) * (props.Get("TailPanel") != null ? props.Get("TailPanel").transform.localRotation : Quaternion.identity)); }
            }
            if (mode == Mode.Rescue || !foot) return;
            if (l.y < -7f) { fx.Play("Whoosh", 0.8f); Hurt("Nyx catches you"); ResetTail(); if (mode == Mode.Walk) StartRescue(checkpoint); return; }
            for (int i = finds.Count - 1; i >= 0; i--) if ((finds[i].pos - Me - Vector3.up * 0.8f).sqrMagnitude < 3.4f) { var f = finds[i]; finds.RemoveAt(i); Destroy(f.view.gameObject); fx.Play("Star", 0.9f); fx.Burst(f.pos, Gold, 40, 4f, 0.35f, 0.9f); f.got(); GameState.Save(); }
            if (l.x > 5.5f && l.z < 36f && !storeSeen) { storeSeen = true; Toast("A storeroom!"); Check(new Vector3(0f, 0f, 28f), 0f, ShipO); } if (stage < 1 && l.z > 43f) { stage = 1; Check(new Vector3(0f, 0f, 41f), 0f, ShipO); greys.Wake(GuardGroup); }
            if (!holdSeen && l.z > 63f) { holdSeen = true; tankWave = 1; Check(new Vector3(0f, 0f, 64f), 0f, ShipO); Say("Nyx", "There they are. All of them. Flex, break the glass!"); for (int i = 0; i < 3; i++) AddGrey(i == 1 ? GreyKind.Trooper : GreyKind.Scout, ShipO + new Vector3(-7f + i * 7f, 0f, 88f + i % 2 * 4f), HoldGroup, 30f, false); greys.Wake(HoldGroup); }
            if (l.z < 1.2f) { if (alarm) { if (toastT <= 0f) Toast("That way is blocked. Out the back!"); } else StepOut(); }
            if (alarm && l.z > 138.5f) { Hush(); Through(() => { alarm = false; StartRide(RideKind.Wreck, FlyHomeNow); if (!Did(Big_.Power)) Done(Big_.Power); }); }
        }
        void ResetTail() { tailT = 0f; sweep = 0f; foreach (var q in panels) { q.fall = -1f; q.view.SetPositionAndRotation(q.pos, props.Get("TailPanel") != null ? props.Get("TailPanel").transform.localRotation : Quaternion.identity); if (q.deck == null) q.deck = Wall(q.pos - Vector3.up * 0.4f, 2.2f, 1.68f, 0.4f); } }
    }
}
