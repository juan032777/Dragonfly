using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The secret crab cave (claude/crab-king-design.md). Dance with the crabs of Crab Cove, they tap on the rocks, and a door slides open for good.
    /// Inside: glowing pools, stepping stones in a sea that rises and falls, and the hall of the Crab King. He plays a short tune, you play it back
    /// (three rounds), everybody dances, he bows, and his treasure is yours. Nobody here can be hurt. Models: CrabCave ... in Tools/art/props_adventure.py.
    /// </summary>
    public partial class RealmLevel
    {
        const int CrabOpen = 1, CrabSong = 2, CrabPrize = 4, HeartInCave = 8;
        static readonly Vector3 CrabO = new Vector3(-960f, 600f, 0f), KingAt = new Vector3(0f, 1.15f, 117.1f), Floor_ = new Vector3(0f, 0f, 104f); bool CrabFriend => (save.crab & CrabSong) != 0; bool CoveFriend => (save.crab & CrabOpen) != 0;

        // ---------------------------------------------------------------- the hidden door at Crab Cove

        Vector3 crabDoor; const float CrabYaw = 270f; Transform slab; RealmLayout.Deck slabWall; float slabT; int tapN; readonly List<BeastView> pals = new List<BeastView>();
        Vector3 DoorSpot(float x, float y, float z) => crabDoor + Quaternion.Euler(0f, CrabYaw, 0f) * new Vector3(x, y, z);
        void SetUpCrabDoor()
        {
            crabDoor = new Vector3(429f, land.Height(431f, -322f), -322f); crabCave = DoorSpot(0f, 0f, -5f); crabCave.y = land.Height(crabCave.x, crabCave.z); var turn = Quaternion.Euler(0f, CrabYaw, 0f); Spawn("CrabWall", crabDoor, turn, 1f); slab = Spawn("CrabSlab", DoorSpot(0f, 0f, 0.55f), turn, 1f).transform;
            for (int i = breaks.Count - 1; i >= 0; i--) if ((breaks[i].mid - crabDoor).sqrMagnitude < 110f) { plants.Show(breaks[i].item, false); breaks[i].item.back = 1e9f; breaks.RemoveAt(i); }      // nothing in the doorway
            RealmLayout.Deck Rock(float x, float z, float a, float b, float high) { var p = DoorSpot(x, 0f, z); var d = new RealmLayout.Deck { kind = "box", x = p.x, z = p.z, y = crabDoor.y + high, y2 = crabDoor.y + high, a = a, b = b, yaw = CrabYaw, thick = high + 4f }; solids.Add(d); return d; }
            Rock(-6.7f, 2f, 2.75f, 2.6f, 7.6f); Rock(6.7f, 2f, 2.75f, 2.6f, 7.6f); Rock(-10.4f, 3.4f, 2.2f, 2f, 2.6f); Rock(10.4f, 3.4f, 2.2f, 2f, 2.6f); Rock(0f, 6.6f, 6f, 2.4f, 9.4f); { var g = fx.Glow(transform, new Color(0.10f, 0.34f, 0.46f), 1f); g.transform.position = DoorSpot(0f, 2.4f, 2.6f); g.transform.rotation = turn; g.transform.localScale = new Vector3(8f, 7f, 1f); } if ((save.crab & CrabOpen) != 0) slab.position += Vector3.down * 7.4f; else slabWall = Rock(0f, 0.7f, 4f, 0.45f, 6.6f);
        }
        /// <summary>The crabs have led you here. The camera watches them knock.</summary>
        void CrabsKnock()
        {
            conga = 5; slabT = 0f; tapN = 0; beatEnd = null; fx.StopMusic(0.5f); walk.Velocity = Vector2.zero; Vector3 at = crabCave + new Vector3(1.5f, 0f, 0f); StandAt(at, CrabYaw, true); Glance(DoorSpot(-0.6f, 4.2f, -12.5f), () => DoorSpot(0f, 2.6f, 0f), 7.4f, "", () => { OpenDoor(); conga = 4; congaFrom = crabCave; Scatter(); Big("The rock is a door!"); Toast("The crabs ran inside. Follow them"); }); glanceDrift = 0.3f;
        }
        void OpenDoor() { if ((save.crab & CrabOpen) != 0) return; save.crab |= CrabOpen; if (slabWall != null) { solids.Remove(slabWall); slabWall = null; } slab.position = DoorSpot(0f, -7.4f, 0.55f); for (int i = beasts.Count - 1; i >= 0; i--) if (beasts[i].kind == Critter.Crab) { if (beasts[i].nest != null) beasts[i].nest.here = false; Forget(beasts[i]); } Done(Big_.Conga); }
        static readonly float[] Knocks = { 0.5f, 1.0f, 1.25f, 1.5f, 2.0f, 2.5f, 2.75f, 3.0f }; static readonly int[] KnockNotes = { 0, 2, 3, 2, 0, 3, 4, 6 };
        void CrabsInGlance(float dt)
        {
            if (conga != 5) return; float was = slabT; slabT += dt; float hop = 0f; for (int i = 0; i < Knocks.Length; i++) { float d = slabT - Knocks[i]; if (d > -0.09f && d < 0.14f) hop = 1f - Mathf.Abs(d - 0.02f) / 0.13f; if (was < Knocks[i] && slabT >= Knocks[i]) { fx.Play("Crack", 0.35f, 0.02f); fx.Play("Fid" + KnockNotes[i], 0.6f, 0f); fx.Burst(DoorSpot(Random.Range(-2.4f, 2.4f), 1f, 0f), new Color(1f, 0.8f, 0.6f), 10, 2.4f, 0.2f, 0.5f); } }
            for (int i = 0; i < crabs.Count; i++)
            {
                float x = -3.2f + i * 6.4f / Mathf.Max(1, crabs.Count - 1), run = Mathf.Clamp01((slabT - 5.6f - i * 0.10f) / 1.1f); Vector3 p = DoorSpot(Mathf.Lerp(x, x * 0.6f, run), 0f, Mathf.Lerp(-1.1f - 0.5f * (i % 2) + 0.45f * hop, 3f, run)); p.y = Mathf.Max(solids.Ground(p.x, p.z), crabDoor.y) + (run > 0f && run < 1f ? 0.3f * Mathf.Abs(Mathf.Sin(slabT * 11f + i)) : 0.12f * hop); crabs[i].root.gameObject.SetActive(run < 1f);
                crabs[i].root.SetPositionAndRotation(p, Quaternion.Euler(-24f * hop, CrabYaw, 5f * Mathf.Sin(slabT * 6f + i)));
            }
            if (slabT > 3.5f) { float k = Mathf.SmoothStep(0f, 1f, (slabT - 3.5f) / 2f); if (was <= 3.5f) { fx.Play("Boom", 0.8f); fx.Play("Star", 0.7f); } slab.position = DoorSpot(k < 1f ? 0.05f * Mathf.Sin(slabT * 44f) : 0f, -7.4f * k, 0.55f); if (k < 1f && Mathf.Repeat(slabT, 0.12f) < dt) fx.Burst(DoorSpot(Random.Range(-3.5f, 3.5f), 0.3f, -0.4f), new Color(0.85f, 0.78f, 0.66f), 8, 2.5f, 0.5f, 0.8f); }
            float bob = Mathf.Abs(Mathf.Sin(slabT * 6.28f)) * 0.12f; flexView.position = walk.Position + Vector3.up * bob; nyxView.position = Vector3.Lerp(nyxView.position, DoorSpot(-5.2f, 3.2f + 0.15f * Mathf.Sin(slabT * 3f), -3.5f), 3f * dt); nyxView.rotation = Quaternion.Euler(0f, CrabYaw, 0f);
        }
        void StepCrabDoor(float dt, Vector3 me)
        {
            float d = Vector3.Distance(me, crabDoor); if (d < 40f && (save.crab & CrabOpen) != 0)
            {
                if (d < 12f && mode == Mode.Fly && toastT <= 0f && !Racing) Toast("Land to go in"); if (Mathf.Repeat(Time.time, 1.2f) < dt) fx.Mote(DoorSpot(Random.Range(-3f, 3f), Random.Range(0.5f, 4f), 0f), new Vector3(0.8f, 0.3f, 0f), new Color(0.4f, 0.9f, 1f), 0.35f, 2f);
                if (mode == Mode.Walk && mount == null) { Vector3 l = Quaternion.Euler(0f, -CrabYaw, 0f) * (me - crabDoor); if (l.z > 0.9f && l.z < 5f && Mathf.Abs(l.x) < 4f && l.y > -1.5f && l.y < 4f) { Through(GoToCrabs); return; } }
            }
            // Friends for good: a few crabs of the cove come and dance beside you.
            float c = Vector3.Distance(me, cove); bool show = CoveFriend && conga == 0 && c < 75f && mode == Mode.Walk && fightT <= 0f; if (show && pals.Count == 0) for (int i = 0; i < 4; i++) { var v = BeastLook(Critter.Crab); v.glow.enabled = false; v.root.position = cove + Dir_(i * 90f) * 6f; pals.Add(v); }
            if (!show) { if (pals.Count > 0) { foreach (var v in pals) PutAway(v); pals.Clear(); } return; }
            for (int i = 0; i < pals.Count; i++) { Vector3 want = me + BesideMe(i, 4) * 3.2f, p = Vector3.MoveTowards(pals[i].root.position, want, 5.2f * dt); if ((p - want).sqrMagnitude > 900f) p = want; p.y = Mathf.Max(solids.Ground(p.x, p.z), 0f); HopCrab(pals[i], p, me, Time.time * 2f + i * 0.5f); }
        }
        /// <summary>A place around Flex that is never between him and the camera.</summary>
        Vector3 BesideMe(int i, int n) => Dir_(camYaw + Mathf.Lerp(-98f, 98f, n > 1 ? i / (n - 1f) : 0.5f) + 13f * Mathf.Sin(Time.time * 0.9f + i));
        void PutAway(BeastView v) { v.root.gameObject.SetActive(false); if (!spareBeasts.TryGetValue(v.kind, out var s)) spareBeasts[v.kind] = s = new Stack<BeastView>(); s.Push(v); }
        void HopCrab(BeastView v, Vector3 floor, Vector3 see, float beat, float high = 0.35f) { v.root.gameObject.SetActive(true); v.root.SetPositionAndRotation(floor + Vector3.up * high * Mathf.Abs(Mathf.Sin(beat * Mathf.PI)), Quaternion.Euler(0f, Bearing(floor, see) + 22f * Mathf.Sin(beat * Mathf.PI), 13f * Mathf.Sin((beat + 0.3f) * Mathf.PI))); }

        // ---------------------------------------------------------------- the cave

        GameObject crabRoot; Transform tide, throne; readonly Transform[] chestsIn = new Transform[3]; CharacterRig king; Texture2D kingColors; Material kingMat; float crabT, sea; Lamp kingLamp; readonly List<Lamp> poolLamps = new List<Lamp>(); readonly List<BeastView> hallCrabs = new List<BeastView>(); readonly List<Vector3> hallAt = new List<Vector3>(); bool toldTide, toldKing;
        /// <summary>x, z, radius, top: the same as CRAB_STONES in props_adventure.py. The low ones go under when the sea comes up.</summary>
        static readonly Vector4[] CrabStones = { new Vector4(0f, 44.5f, 2.0f, 0.45f), new Vector4(2.2f, 48.9f, 1.7f, -0.75f), new Vector4(-0.6f, 53.0f, 1.7f, -0.75f), new Vector4(-3.2f, 57.2f, 2.2f, 0.45f), new Vector4(-0.6f, 61.4f, 1.7f, -0.75f), new Vector4(2.6f, 65.2f, 1.7f, -0.75f), new Vector4(1.0f, 69.6f, 1.7f, -0.75f), new Vector4(-1.8f, 73.6f, 2.2f, 0.45f), new Vector4(0.8f, 77.8f, 1.7f, -0.75f), new Vector4(0f, 81.6f, 1.5f, 0.1f) };
        static readonly Vector3[] SeaChests = { new Vector3(9.2f, 0f, 29f), new Vector3(-4.1f, 0.45f, 57.9f), new Vector3(16.2f, 0f, 118.4f) };

        void GoToCrabs()
        {
            Hush(); place = Place.Crab; DropLoad(); DropRide(); greys.shots.ForEach(s => s.on = false); while (beasts.Count > 0) { var b = beasts[0]; if (b.nest != null) b.nest.here = false; Forget(b); } while (souls.Count > 0) RemoveSoul(souls[0]); foreach (var v in pals) PutAway(v); pals.Clear(); lamps.Clear(); poolLamps.Clear(); comeBack = DoorSpot(0f, 0f, -4.5f); comeYaw = CrabYaw - 180f;
            if (crabRoot == null)
            {
                crabRoot = new GameObject("Crab cave"); crabRoot.transform.SetParent(transform, false); In(crabRoot, "CrabCave", CrabO, Quaternion.identity); tide = In(crabRoot, "CrabTide", CrabO + new Vector3(0f, -1f, 62f), Quaternion.identity).transform;
                kingColors = Raw("CrabPalette", 64, 2, TextureFormat.RGBA32); kingMat = new Material(Resources.Load<Shader>("Realm/RealmSuit")); kingMat.SetTexture("_BaseMap", kingColors); kingMat.SetFloat("_Lift", 0.42f);
                throne = new GameObject("Throne").transform; throne.SetParent(crabRoot.transform, false); throne.SetPositionAndRotation(CrabO + new Vector3(0f, 0f, 118f), Quaternion.Euler(0f, 180f, 0f)); Dress_(CharacterRig.SpawnBig(throne, 5)); var k = new GameObject("The Crab King").transform; k.SetParent(crabRoot.transform, false); k.SetPositionAndRotation(CrabO + KingAt, Quaternion.Euler(0f, 180f, 0f)); king = CharacterRig.SpawnBig(k, 4); Dress_(king);
                void Dress_(CharacterRig r) { if (r == null) return; foreach (var q in r.Renderers) { q.sharedMaterials = q.sharedMaterials.Length > 1 ? new[] { kingMat, kingMat } : new[] { kingMat }; q.receiveShadows = false; if (q is SkinnedMeshRenderer s) s.updateWhenOffscreen = true; } }
            }
            crabRoot.SetActive(true); for (int i = 0; i < 3; i++) { if (chestsIn[i] == null) chestsIn[i] = In(crabRoot, "SeaTreasure", CrabO + SeaChests[i], Quaternion.Euler(0f, i == 0 ? -70f : i == 1 ? 40f : 60f, 0f), 1.1f).transform; chestsIn[i].gameObject.SetActive((save.crab & 16 << i) == 0); }
            RealmLayout.Deck D(string kind, float x, float z, float top, float a, float b, float thick, float yaw = 0f) { var d = new RealmLayout.Deck { kind = kind, x = CrabO.x + x, z = CrabO.z + z, y = CrabO.y + top, y2 = CrabO.y + top, a = a, b = b, yaw = yaw, thick = thick }; solids.Add(d); walls.Add(d); return d; }
            D("box", 0f, 7f, 0f, 5.5f, 7.5f, 1.5f); D("box", 0f, 27f, 0f, 12f, 13f, 1.5f); D("box", 0f, 86.5f, 0f, 5.5f, 2.6f, 1.5f); D("disc", 0f, 108f, 0f, 20.8f, 20.8f, 1.5f); foreach (var s in CrabStones) D("disc", s.x, s.y, s.w, s.z, s.z, 5f);
            for (int s = -1; s <= 1; s += 2) { D("box", s * 5f, 7f, 8f, 0.5f, 7f, 8f); D("box", s * 11.5f, 27f, 10f, 0.5f, 13f, 10f); D("box", s * 7.75f, 13.5f, 10f, 3.3f, 0.5f, 10f); D("box", s * 10.6f, 40.4f, 11f, 0.6f, 0.4f, 15f); D("box", s * 10.5f, 62f, 11f, 0.5f, 22f, 15f); D("box", s * 7.25f, 84.5f, 11f, 2.75f, 0.5f, 15f); D("box", s * 5f, 86.5f, 8f, 0.5f, 2.5f, 8f); }
            for (int i = 1; i < 24; i++) { float a = 180f + i * 15f; if (Mathf.Abs(Mathf.DeltaAngle(a, 180f)) < 20f) continue; D("box", Mathf.Sin(a * Mathf.Deg2Rad) * 20.6f, 108f + Mathf.Cos(a * Mathf.Deg2Rad) * 20.6f, 9f, 2.9f, 0.6f, 9f, a); } D("box", 0f, -0.7f, 7f, 5f, 0.5f, 7f); for (int s = -1; s <= 1; s += 2) D("box", s * 6.1f, 88.7f, 9f, 1.4f, 0.6f, 9f);
            D("disc", 0f, 118.55f, 0.45f, 5.2f, 5.2f, 0.6f); D("disc", 0f, 118.55f, 0.85f, 4.4f, 4.4f, 1f); D("disc", 0f, 118.55f, 1.15f, 3.7f, 3.7f, 1.3f); D("disc", 0f, 118f, 8f, 3.1f, 3.1f, 8f); D("disc", 0f, 122f, 9f, 4.5f, 4.5f, 9f);
            InsideLook(true); RealmLight.Inside(cam, new Color(0.56f, 0.66f, 0.92f), new Color(0.34f, 0.44f, 0.62f), new Color(0.05f, 0.11f, 0.24f), 26f, 115f, 0.7f); var blue = new Color(0.35f, 0.85f, 1f);
            foreach (var p in new[] { new Vector3(-7.4f, 1.6f, 21f), new Vector3(7.4f, 1.6f, 26f), new Vector3(-7f, 1.6f, 34f), new Vector3(0f, 1f, 50f), new Vector3(0f, 1f, 64f), new Vector3(0f, 1f, 78f), new Vector3(-10f, 1.8f, 100f), new Vector3(11f, 1.8f, 101f), new Vector3(0f, 2f, 92f) }) poolLamps.Add(AddLamp(CrabO + p, 14f, blue, 0.75f)); AddLamp(CrabO + new Vector3(0f, 4f, 3f), 13f, new Color(1f, 0.92f, 0.78f), 0.8f); kingLamp = AddLamp(CrabO + new Vector3(0f, 7f, 109f), 19f, new Color(1f, 0.80f, 0.52f), 1.05f); AddLamp(CrabO + new Vector3(-6f, 4f, 113f), 9f, new Color(1f, 0.75f, 0.5f), 0.6f); AddLamp(CrabO + new Vector3(6f, 4f, 113f), 9f, new Color(1f, 0.75f, 0.5f), 0.6f);
            hall = Hall.Nap; hallT = 0f; king?.Play("Nap", 0f); Strings(0.25f); for (int i = 0; i < 8; i++) { var v = BeastLook(Critter.Crab); v.glow.enabled = false; hallCrabs.Add(v); hallAt.Add(CrabO + new Vector3((i % 2 == 0 ? -1f : 1f) * (1.6f + i * 0.2f), 0f, 8f + i * 1.7f)); }
            if ((save.crab & (CrabSong | CrabPrize)) == CrabSong) KingChest(); crabT = 0f; checkpoint = CrabO + new Vector3(0f, 0f, 3f); checkYaw = 0f; StandAt(checkpoint, 0f); SaveGuns(); fx.PlayMusic("CrabCave", 1.5f); if (!CrabFriend) Big("The crabs' secret cave");
        }
        void LeaveCrabs() { if (crabRoot != null) crabRoot.SetActive(false); foreach (var v in hallCrabs) PutAway(v); hallCrabs.Clear(); hallAt.Clear(); if (place != Place.Crab) return; beatEnd = null; beatNotes = null; for (int i = prizes.Count - 1; i >= 0; i--) if (prizes[i].pos.y > 500f) { Destroy(prizes[i].view.gameObject); Destroy(prizes[i].beam.gameObject); prizes.RemoveAt(i); } }

        void StepCrabs(float dt, Vector3 l, bool foot)
        {
            float was = crabT; crabT += dt; float up = Mathf.Sin(crabT * 0.62f); sea = -1.15f + 1.05f * up; tide.position = CrabO + new Vector3(0.25f * Mathf.Sin(crabT * 0.9f), sea, 62f); foreach (var p in poolLamps) p.power = 0.62f + 0.16f * Mathf.Sin(crabT * 1.3f + p.pos.z) + 0.55f * glowNote; glowNote = Mathf.MoveTowards(glowNote, 0f, dt * 2.6f); if (glowNote > 0f || stringWas > 0.26f) Strings(0.25f + 0.75f * glowNote);
            if (Mathf.Repeat(crabT, 0.35f) < dt) fx.Mote(Me + new Vector3(Random.Range(-9f, 9f), Random.Range(0.5f, 6f), Random.Range(-3f, 14f)), new Vector3(Random.Range(-0.3f, 0.3f), 0.25f, 0f), new Color(0.35f, 0.9f, 1f), 0.22f, 3f); if (l.z > 36f && l.z < 86f && Mathf.Repeat(crabT, 0.25f) < dt) { var s = CrabStones[Random.Range(0, CrabStones.Length)]; if (s.w < sea + 0.3f) fx.Mote(CrabO + new Vector3(s.x + Random.Range(-s.z, s.z), sea + 0.15f, s.y + Random.Range(-s.z, s.z)), Vector3.up * 0.4f, new Color(0.8f, 1f, 1f), 0.3f, 0.8f); }
            StepPrize(dt); StepBeats(dt); StepKing(dt, l, foot); DanceCrabs(dt, l); if (mode == Mode.Rescue || !foot) return;
            for (int i = 0; i < 3; i++) if (chestsIn[i].gameObject.activeSelf && Vector3.Distance(Me, chestsIn[i].position) < 1.9f) { save.crab |= 16 << i; chestsIn[i].gameObject.SetActive(false); Moths(15, Me + Vector3.up); fx.Play("MothGold", 0.8f); fx.Burst(chestsIn[i].position + Vector3.up * 0.6f, Gold, 50, 5f, 0.35f, 1f); Toast("Treasure from the sea!"); GameState.Save(); }
            if (l.z > 33f && l.z < 40f && checkpoint.z < CrabO.z + 30f) Check(new Vector3(0f, 0f, 36.5f), 0f, CrabO); if (l.z > 34f && l.z < 60f && !toldTide) { toldTide = true; Toast("The sea breathes in here. Cross while it's low"); } if (l.z > 54.6f && l.z < 60f && checkpoint.z < CrabO.z + 56f && walk.OnGround) Check(new Vector3(-3.2f, 0.45f, 57.2f), 0f, CrabO); if (l.z > 71f && l.z < 76f && checkpoint.z < CrabO.z + 72f && walk.OnGround) Check(new Vector3(-1.8f, 0.45f, 73.6f), 0f, CrabO); if (l.z > 86f && checkpoint.z < CrabO.z + 85f) Check(new Vector3(0f, 0f, 87f), 0f, CrabO); if (l.z < 38f && checkpoint.z > CrabO.z + 40f) Check(new Vector3(0f, 0f, 37f), 180f, CrabO);
            if (l.z > 40f && l.z < 84f && l.y < Mathf.Max(sea - 0.45f, -2.4f)) { fx.Play("Whoosh", 0.8f); fx.Burst(Me + Vector3.up * 0.4f, new Color(0.6f, 0.95f, 1f), 60, 6f, 0.4f, 0.9f); Through(() => { StandAt(checkpoint, checkYaw); Toast("The sea carries you back"); }); return; }      // no heart lost: nobody means you any harm in here
            if (l.z < 1.1f) StepOut();
        }

        // ---------------------------------------------------------------- small crabs: they lead the way, listen, and dance round you on the way out

        void DanceCrabs(float dt, Vector3 l)
        {
            bool inHall = l.z > 86f, early = l.z < 39f, wild = hall == Hall.Party || hall == Hall.Bow; Vector3 me = Me; for (int i = 0; i < hallCrabs.Count; i++)
            {
                float turn = i * 45f + crabT * (wild ? 34f : 16f); Vector3 at = hallAt[i], want; if (early) want = CrabFriend ? me + BesideMe(i, 8) * 3f : CrabO + new Vector3((i % 2 == 0 ? -1f : 1f) * (1.6f + i * 0.2f), 0f, Mathf.Min(38f, l.z + 6f + i * 1.6f)); else if (!inHall) want = CrabO + new Vector3((i - 3.5f) * 0.9f, 0f, 87f + i % 2); else if (hall == Hall.Rest && l.z < 104f && i % 2 == 0) want = me + BesideMe(i / 2, 4) * 3f; else want = CrabO + (wild ? new Vector3(0f, 0f, 106.3f) + Dir_(turn) * 5.6f : new Vector3(Mathf.Sin((i - 3.5f) * 0.36f) * 11f, 0f, 115f - Mathf.Cos((i - 3.5f) * 0.36f) * 10f));
                if (early && at.z > CrabO.z + 60f) at = CrabO + new Vector3((i - 3.5f) * 1.6f, 0f, 38f); else if (!early && at.z < CrabO.z + 60f) at = CrabO + new Vector3((i - 3.5f) * 0.9f, 0f, 87f + i % 2); at = Vector3.MoveTowards(at, want, (wild ? 9f : 6.5f) * dt); at.y = CrabO.y; at.x = Mathf.Clamp(at.x, CrabO.x - (at.z < CrabO.z + 14f || at.z > CrabO.z + 80f && at.z < CrabO.z + 90f ? 3.8f : 17f), CrabO.x + (at.z < CrabO.z + 14f || at.z > CrabO.z + 80f && at.z < CrabO.z + 90f ? 3.8f : 17f)); hallAt[i] = at;
                HopCrab(hallCrabs[i], at, inHall && !wild && hall != Hall.Rest ? CrabO + KingAt : wild ? CrabO + new Vector3(0f, 0f, 106.3f) : me, crabT * (wild ? 3.6f : 2f) + i * 0.5f, hall == Hall.Listen || hall == Hall.Tune ? 0.10f : wild ? 0.6f : 0.35f);
            }
        }

        /// <summary>In front of the king the camera sits lower and looks up, so his whole face is in the picture. 0 to 1.</summary>
        float KingView => place == Place.Crab ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(90f, 97f, walk.Position.z - CrabO.z)) : 0f;

        // ---------------------------------------------------------------- the king and his song

        enum Hall { Nap, Wake, Tune, Listen, Party, Bow, Rest } Hall hall; float hallT, glowNote, stringWas; int kingRound, kingNext, firstHits; bool kingAgain; int[] beatNotes; readonly List<float> tuneAt = new List<float>(); int[] tune;
        /// <summary>Five tunes: notes (0 to 7: G A B D E F# G A) and how many half beats each lasts. Three parts of 3, 4 and 6 notes.</summary>
        static readonly int[][] TuneNotes = { new[] { 0, 2, 3, 3, 2, 3, 4, 4, 3, 2, 1, 2, 0 }, new[] { 3, 4, 6, 6, 4, 3, 2, 2, 3, 4, 3, 1, 0 }, new[] { 2, 1, 0, 0, 2, 3, 6, 6, 5, 4, 3, 2, 3 }, new[] { 6, 5, 6, 4, 4, 3, 4, 3, 2, 3, 1, 2, 0 }, new[] { 0, 3, 2, 1, 4, 3, 2, 3, 4, 5, 6, 4, 6 } };
        static readonly int[][] TuneLong = { new[] { 2, 2, 2, 2, 1, 1, 2, 2, 1, 1, 2, 2, 2 }, new[] { 2, 1, 2, 2, 2, 1, 2, 1, 1, 2, 2, 2, 2 }, new[] { 2, 2, 2, 1, 1, 2, 2, 2, 1, 1, 2, 2, 2 }, new[] { 1, 1, 2, 2, 1, 1, 2, 2, 2, 1, 1, 2, 2 }, new[] { 2, 2, 2, 2, 2, 1, 2, 1, 1, 1, 1, 2, 2 } };
        static readonly int[] PartFrom = { 0, 3, 7, 13 }; const float HalfBeat = 0.34f;

        /// <summary>How brightly his fiddle strings glow (their colour is square 21 of CrabPalette).</summary>
        void Strings(float k) { if (kingColors == null || Mathf.Abs(k - stringWas) < 0.02f) return; stringWas = k; kingColors.SetPixel(21, 1, new Color(0.28f, 0.92f, 1f) * k); kingColors.Apply(false); }
        void KingNote(int n, float loud) { fx.Play("Fid" + n, loud, 0f, 0f); glowNote = 1f; for (int i = 0; i < 3; i++) fx.Mote(CrabO + KingAt + new Vector3(-3.0f + Random.Range(-0.6f, 0.6f), 4.6f + 0.2f * n, -2.6f), new Vector3(Random.Range(-1.2f, 0.6f), 1.8f, -1f), i == 0 ? Gold : new Color(0.55f, 0.95f, 1f), 0.4f, 1.5f); }
        void StartTune()
        {
            int today = System.DateTime.Now.Year * 1000 + System.DateTime.Now.DayOfYear; if (save.crabDay != 0 && save.crabDay != today) save.crabTune = (save.crabTune + 1) % 5; save.crabDay = today; kingRound = 0; firstHits = 0; kingAgain = false; fx.StopMusic(0.8f); PlayPart();
        }
        void PlayPart()
        {
            hall = Hall.Tune; hallT = -0.7f; kingNext = 0; int t = Mathf.Clamp(save.crabTune, 0, 4), a = PartFrom[kingRound], n = PartFrom[kingRound + 1] - a; tune = new int[n]; tuneAt.Clear(); float at = 0f; for (int i = 0; i < n; i++) { tune[i] = TuneNotes[t][a + i]; tuneAt.Add(at); at += TuneLong[t][a + i] * HalfBeat; } tuneAt.Add(at); king?.Play("Play", 0.35f, 1.33f / (HalfBeat * 4f));
        }
        void YourTurn()
        {
            hall = Hall.Listen; king?.Play("Listen", 0.35f); tip = "Your turn! Tap JUMP"; tipT = 3.2f; beats.Clear(); beatWas.Clear(); foreach (var x in tuneAt) { if (beats.Count == tune.Length) break; beats.Add(1.7f + x); beatWas.Add(0); } beatT = 0f; beatHits = beatNext = 0; beatNotes = tune; beatEnd = Played;
        }
        void Played(int hits)
        {
            beatNotes = null; if (!kingAgain) firstHits += hits; if (hits < tune.Length) { kingAgain = true; Toast("He smiles, and plays it again"); PlayPart(); hallT = -1.3f; return; }
            kingAgain = false; fx.Play("Star", 0.7f); Big(kingRound == 0 ? "Lovely!" : kingRound == 1 ? "He likes it!" : "Everybody dance!"); if (++kingRound < 3) { PlayPart(); hallT = -1.5f; return; }
            hall = Hall.Party; hallT = 0f; king?.Play("Dance", 0.3f, 1.2f); fx.PlayMusic("CrabReel", 0.2f); fx.Play("LevelClear", 0.7f);
        }
        void KingChest()
        {
            Vector3 at = CrabO + new Vector3(3.6f, 0f, 109.5f); var l = AddPrize(at, 200f, Gold, () =>
            {
                save.crab |= CrabPrize; bool first = !save.crabGift; save.crabGift = true; Moths(60, at + Vector3.up); if (first) { save.golden++; GiveItem(3); } if ((save.hearts9 & 1 << HeartInCave) == 0) TakeHeart(HeartInCave, at + Vector3.up * 1.3f); else Big("The king's treasure!"); GameState.Save();
            }); l.beam.localScale = new Vector3(0.6f, 9f, 0.6f);
        }
        void StepKing(float dt, Vector3 l, bool foot)
        {
            hallT += dt; bool here = foot && l.z > 91f; switch (hall)
            {
                case Hall.Nap: if (!here || l.z < 95f || Talking) return; hall = Hall.Wake; hallT = 0f; king?.Restart("Wake"); fx.Play("Pop", 0.6f); if (!toldKing) { toldKing = true; Big("The Crab King"); } return;
                case Hall.Wake: if (hallT > 2.3f) StartTune(); return;
                case Hall.Tune:
                    if (!here) { hall = Hall.Rest; hallT = 0f; king?.Play("Idle", 0.4f); fx.PlayMusic("CrabCave", 1.5f); return; }
                    while (kingNext < tune.Length && hallT >= tuneAt[kingNext]) KingNote(tune[kingNext++], 0.95f); if (kingNext >= tune.Length && hallT > tuneAt[tune.Length] + 0.35f) YourTurn(); return;
                case Hall.Listen: if (!here && BeatOn) { beatEnd = null; beatNotes = null; hall = Hall.Rest; hallT = 0f; king?.Play("Idle", 0.4f); fx.PlayMusic("CrabCave", 1.5f); } return;
                case Hall.Party:
                    if (Mathf.Repeat(hallT, 0.278f) < dt) glowNote = Mathf.Max(glowNote, 0.7f); if (Mathf.Repeat(hallT, 0.6f) < dt) fx.Burst(CrabO + new Vector3(Random.Range(-9f, 9f), Random.Range(4f, 8f), Random.Range(97f, 112f)), Random.value < 0.5f ? Gold : new Color(0.5f, 0.95f, 1f), 16, 3f, 0.3f, 1.1f);
                    // Flex dances too, unless you want to walk about.
                    if (foot && input.Steer.sqrMagnitude < 0.04f) { if (walk.OnGround && Mathf.Repeat(hallT, 0.556f) < dt) walk.Launch(4.4f); walk.Yaw += 260f * dt; } nyxView.position += Vector3.up * 0.5f * Mathf.Sin(hallT * 11.3f) * dt * 6f; nyxView.Rotate(0f, 0f, 24f * Mathf.Sin(hallT * 5.6f)); if (hallT < 11.2f) return; hall = Hall.Bow; hallT = 0f; king?.Restart("Bow"); return;
                case Hall.Bow:
                    if (hallT < 2.1f) return; hall = Hall.Rest; hallT = 0f; king?.Play("Idle", 0.4f); bool first = !CrabFriend, best = firstHits > save.crabBest; save.crab |= CrabSong; if (best) save.crabBest = firstHits; fx.Play("LevelClear", 0.9f); if (first) { KingChest(); Say("Nyx", "He's better than you, Flex. And he was asleep."); Toast("His treasure is for you"); } else { Moths(best ? 25 : 10, CrabO + new Vector3(0f, 2f, 106f)); Toast($"{firstHits} of 13 notes the first time" + (best ? ". Your best!" : $". Your best: {save.crabBest}")); } GameState.Save(); return;
                case Hall.Rest: if (here && l.z > 104f && toastT <= 0f && tipT <= 0f && !Talking && Mathf.Repeat(hallT, 9f) > 6f && Mathf.Repeat(hallT - dt, 9f) <= 6f) Toast("Jump in front of him to play again"); if (here && l.z > 104f && hallT > 2f && walk.JustJumped && !Talking) StartTune(); return;
            }
        }
    }
}
