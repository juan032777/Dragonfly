using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Save Haven (claude/safe-houses-and-scope.md, step 2): a small house near the lantern of every open-world area. Only Flex and Nyx can go through the curtain of light in its door.
    /// Inside is one little room seen from the front and above, like a doll's house: the bed (all hearts, and morning or evening), the rack with his guns, the mirror, Nyx's cushion, the window and a shelf.
    /// Walking in saves. Whoever goes on from a save wakes up in there. Models: Tools/art/props_house.py.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- change these

        /// <summary>How far from the lantern the house may stand; from how far away it is drawn; how big Nyx is in the room.</summary>
        const float HouseNear = 8f, HouseFar = 18f, HouseSeen = 260f, NyxInRoom = 0.5f;
        /// <summary>The camera of the room: where it stands and what it looks at (metres from the middle of the floor), upright and sideways.</summary>
        static readonly Vector3 RoomEye = new Vector3(0f, 6.4f, -9.6f), RoomLook = new Vector3(0f, 0.75f, -0.1f), RoomEyeWide = new Vector3(0f, 4.6f, -7.4f);

        // ----------------------------------------------------------------

        class House_ { public Vector3 at; public float yaw; public GameObject view; public Transform door; public Renderer glow; public Vector3 Spot(float x, float y, float z) => at + Quaternion.Euler(0f, yaw, 0f) * new Vector3(x, y, z); }
        readonly List<House_> houses = new List<House_>(); static readonly Vector3 HouseO = new Vector3(960f, 600f, 0f); Material houseMat, houseLight; GameObject roomRoot; int houseNow = -1; bool atRack, toldHouse, doorRest; readonly List<GameObject> roomGuns = new List<GameObject>();
        static readonly Vector3 BedAt = new Vector3(-1.62f, 0f, 0.55f), RackSpot = new Vector3(-2.155f, 0f, 1.849f), GlassAt = new Vector3(2.1f, 0f, -0.55f), CushionAt = new Vector3(1.02f, 0f, -1.55f);

        void SetUpHouses()
        {
            houseMat = new Material(Resources.Load<Shader>("Realm/RealmSuit")); houseMat.SetTexture("_BaseMap", Raw("HousePalette", 64, 2, TextureFormat.RGBA32)); houseMat.SetFloat("_Lift", 0.12f); houseMat.SetFloat("_Shine", 0.1f); houseLight = new Material(houseMat); houseLight.SetFloat("_Lift", 0f); houseLight.SetVector("_Dim", new Vector4(0.12f, 0.12f, 0.12f, 0f));
            // The model has two holes beside the arch of the door: a piece of wall behind it.
            var wallMesh = new Mesh { name = "Wall behind the door", vertices = new[] { new Vector3(-0.95f, 0f, -2.90f), new Vector3(-0.95f, 2.68f, -2.90f), new Vector3(0.95f, 2.68f, -2.90f), new Vector3(0.95f, 0f, -2.90f) }, normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back }, uv = new[] { new Vector2(0.0078125f, 0f), new Vector2(0.0078125f, 0f), new Vector2(0.0078125f, 0f), new Vector2(0.0078125f, 0f) }, triangles = new[] { 0, 1, 2, 0, 2, 3 } }; wallMesh.RecalculateBounds();
            foreach (var a in map.areas)
            {
                Vector3 lamp = new Vector3(a.lx, a.ly, a.lz), at = HousePlace(lamp); var h = new House_ { at = at, yaw = Bearing(lamp, at) }; houses.Add(h);      // the door looks to -z of the model: toward the lantern
                h.view = new GameObject("Save Haven, " + a.name); h.view.transform.SetParent(transform, false); h.view.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, h.yaw, 0f)); In(h.view, "HouseOut", at, Quaternion.Euler(0f, h.yaw, 0f), 1f, houseMat); var d = In(h.view, "HouseDoor", at, Quaternion.Euler(0f, h.yaw, 0f), 1f, houseLight); h.door = d != null ? d.transform : null; { var w = Piece("Wall behind the door", wallMesh, houseMat); w.SetParent(h.view.transform, false); w.localPosition = Vector3.zero; w.localRotation = Quaternion.identity; }
                h.glow = fx.Glow(h.view.transform, new Color(1f, 0.82f, 0.45f) * 0.5f, 3.4f); h.glow.transform.position = h.Spot(0f, 1.2f, -3.35f); h.view.SetActive(false); solids.Add(new RealmLayout.Deck { kind = "disc", x = at.x, z = at.z, y = at.y + 4.4f, y2 = at.y + 4.4f, a = 3.05f, b = 3.05f, thick = 6f });
                plants.Clear(new Vector2(at.x, at.z), 4.0f); { Vector3 p = h.Spot(0f, 0f, -5f); plants.Clear(new Vector2(p.x, p.z), 2.2f); }
            }
        }
        /// <summary>The flattest free place round the lantern, with a free way to its door.</summary>
        Vector3 HousePlace(Vector3 lamp)
        {
            Vector3 best = lamp + Vector3.forward * HouseNear; float score = 1e9f; for (float r = HouseNear; r <= HouseFar; r += 1.5f) for (int i = 0; i < 24; i++)
            {
                Vector3 f = Dir_(i * 15f), p = lamp + f * r; p.y = land.Height(p.x, p.z); if (p.y < 1f) continue; float bad = Mathf.Abs(p.y - lamp.y) * 1.2f + (r - HouseNear) * 0.35f, lo = p.y, hi = p.y;
                for (int k = 0; k < 10; k++) { Vector3 q = p + Dir_(k * 36f) * 3.3f; float y = land.Height(q.x, q.z); lo = Mathf.Min(lo, y); hi = Mathf.Max(hi, y); if (Mathf.Abs(solids.Floor(q.x, q.z, y + 3f) - y) > 0.3f) bad += 8f; } bad += (hi - lo) * 5f;
                { Vector3 w = p; if (solids.Push(ref w, 3.7f, 3f)) bad += 14f; } for (float u = 4.4f; u < r - 1f; u += 1f) { Vector3 q = p - f * u; q.y = land.Height(q.x, q.z); Vector3 w = q; if (solids.Push(ref w, 0.8f, 1.5f)) bad += 5f; bad += Mathf.Abs(q.y - p.y) * 0.8f; }
                void Off(Vector3 o, float room) { float d = Vector2.Distance(new Vector2(o.x, o.z), new Vector2(p.x, p.z)); if (d < room) bad += (room - d) * 4f; } foreach (var t in talkers) Off(t.pos, 7.5f); Off(rackAt, 8f); Off(mirrorAt, 7f); Off(new Vector3(map.start.x, 0f, map.start.z), 11f); foreach (var d in new[] { doorIn, doorOut, beachIn, beachOut }) if (d != null) Off(d.at, 15f); foreach (var c in chests) Off(c.pos, 6f); Off(CaveDoorAt, 14f);
                if (bad < score) { score = bad; best = p; best.y = Mathf.Lerp(lo, hi, 0.35f); }
            }
            return best;
        }

        void StepHouses(float dt, Vector3 me, bool foot)
        {
            // Just come out, thumb still pulling down: that would lead straight back in. Let go once and the door is open again.
            if (doorRest && input.Steer.magnitude < 0.2f) doorRest = false;
            for (int i = 0; i < houses.Count; i++)
            {
                var h = houses[i]; float d = Vector3.Distance(cam.transform.position, h.at); bool on = d < HouseSeen; if (h.view.activeSelf != on) h.view.SetActive(on); if (!on) continue; h.glow.transform.rotation = cam.transform.rotation; LevelFx.SetGlow(h.glow, new Color(1f, 0.82f, 0.45f) * (0.42f + 0.10f * Mathf.Sin(Time.time * 2f + i)));
                if (d < 34f && Mathf.Repeat(Time.time + i * 0.1f, 0.5f) < dt) fx.Mote(h.Spot(Random.Range(-0.6f, 0.6f), 0.1f, -3.3f), Vector3.up * 0.7f, new Color(1f, 0.88f, 0.5f), 0.2f, 1.6f);
                if (!foot || !walk.OnGround || inBlack != null || Loaded || doorRest) continue; Vector3 q = me - h.Spot(0f, 0f, -3.5f); q.y = 0f; if (q.magnitude < 0.95f && Mathf.Abs(me.y - h.at.y) < 1.6f) { int k = i; fx.Play("Chime", 0.6f); Through(() => IntoHouse(k)); return; }
            }
        }

        // ---------------------------------------------------------------- inside

        void IntoHouse(int i)
        {
            i = Mathf.Clamp(i, 0, houses.Count - 1); houseNow = i; var h = houses[i]; comeBack = h.Spot(0f, 0f, -5.6f); comeBack.y = land.Height(comeBack.x, comeBack.z); comeYaw = h.yaw + 180f; place = Place.House; DropLoad(); DropRide(); greys.shots.ForEach(s => s.on = false); while (beasts.Count > 0) { var b = beasts[0]; if (b.nest != null) b.nest.here = false; Forget(b); } while (souls.Count > 0) RemoveSoul(souls[0]);
            if (roomRoot == null) { roomRoot = new GameObject("Save Haven inside"); roomRoot.transform.SetParent(transform, false); In(roomRoot, "HouseIn", HouseO, Quaternion.identity, 1f, houseMat); In(roomRoot, "Mirror", HouseO + GlassAt, Quaternion.Euler(0f, 250f, 0f), 0.62f); foreach (float x in new[] { -1.35f, 1.35f }) { var g = fx.Glow(roomRoot.transform, new Color(1f, 0.8f, 0.45f) * 0.45f, 1.6f); g.transform.SetPositionAndRotation(HouseO + new Vector3(x, 2.12f, 2.2f), Quaternion.Euler(25f, 0f, 0f)); } }
            roomRoot.SetActive(true); lamps.Clear(); AddLamp(HouseO + new Vector3(0f, 2.6f, 0f), 9f, new Color(1f, 0.85f, 0.6f), 0.18f);
            Wall(HouseO + new Vector3(0f, -1f, 0f), 3.4f, 3.4f, 1f); Wall(HouseO + BedAt, 0.62f, 1.15f, 0.62f); Wall(HouseO + new Vector3(0f, 0f, 2.7f), 0.7f, 0.25f, 1.0f); Wall(HouseO + GlassAt + new Vector3(0.1f, 0f, 0f), 0.3f, 0.4f, 1.6f); Wall(HouseO + CushionAt, 0.55f, 0.42f, 0.9f);
            InsideLook(true); atMirror = atRack = true; HangGuns(); StandAt(HouseO + new Vector3(-0.1f, 0f, -0.6f), 180f); camYaw = 0f; HouseCamera(0f); checkpoint = walk.Position; checkYaw = 180f; safeT = 0.5f; bobT = 0f; SaveGuns(); SaveNear(new Vector3(map.areas[i].lx, map.areas[i].ly, map.areas[i].lz)); GameState.Save(); Toast("Saved"); if (!toldHouse) { toldHouse = true; tip = "The bed fills your hearts. Walk to the front to go out"; tipT = 6f; }
        }
        /// <summary>His own guns on the wall; what he holds is not there.</summary>
        void HangGuns()
        {
            foreach (var g in roomGuns) if (g != null) Destroy(g); roomGuns.Clear(); Vector3 along = new Vector3(0.651f, 0f, 0.759f), out_ = new Vector3(0.759f, 0f, -0.651f); int n = 0; foreach (var g in RackOrder)
            {
                if (!Knows_(g) || arms.Holds(g)) continue; int row = n / 4, col = n % 4; n++; if (row > 1) { row = 2; col = 0; } var hold = new GameObject("On the wall").transform; hold.SetParent(roomRoot.transform, false); hold.position = HouseO + RackSpot + along * (-0.72f + 0.48f * col) + out_ * 0.17f + Vector3.up * (1.52f - 0.5f * row); hold.rotation = Quaternion.LookRotation(along, Vector3.up); var m = GunModel(g, hold, 0.5f); if (m != null) m.transform.localRotation = (guns.Get(GunInfo.Of(g).model) ?? props.Get(GunInfo.Of(g).model)).transform.localRotation; roomGuns.Add(hold.gameObject);
            }
        }
        void LeaveHouse() { if (houseNow < 0) return; houseNow = -1; calmT = 0f; if (roomRoot != null) roomRoot.SetActive(false); nyxView.localScale = Vector3.one; }

        bool AtBed => place == Place.House && inBlack == null && mode == Mode.Walk && Flat(walk.Position - HouseO - BedAt) < 1.75f && !AtRack; bool AtRack => place == Place.House && inBlack == null && mode == Mode.Walk && Flat(walk.Position - HouseO - RackSpot) < 1.45f && Owned.known != 0; static float Flat(Vector3 v) => new Vector2(v.x, v.z).magnitude;
        void StepHouse(float dt, Vector3 l, bool foot)
        {
            // The round room; the front is open, and walking out there leaves.
            Vector3 p = walk.Position - HouseO; float r = Flat(p); if (foot && inBlack == null && p.z < -2.45f && Mathf.Abs(p.x) < 1.25f) { LeaveRoom(); return; } if (r > 2.72f) { float y = walk.Position.y; Vector3 q = p * (2.72f / r); walk.Position = new Vector3(HouseO.x + q.x, y, HouseO.z + q.z); SyncFlex(); } if (p.y < -0.5f) { walk.Position = HouseO + new Vector3(0f, 0f, -0.6f); SyncFlex(); }
            calmT = Mathf.Max(calmT, 0.2f); nyxView.localScale = Vector3.one * NyxInRoom; nyxView.SetPositionAndRotation(HouseO + CushionAt + new Vector3(-0.1f, 0.62f + 0.03f * Mathf.Sin(Time.time * 1.6f), 0f), Quaternion.Euler(0f, 118f, 0f)); nyxRig?.Play("Hover", 0.2f, 0.55f); if (r < 2.8f && Mathf.Repeat(Time.time, 1.3f) < dt) fx.Mote(HouseO + new Vector3(Random.Range(-2f, 2f), Random.Range(0.6f, 2.2f), Random.Range(-1.5f, 2f)), Vector3.up * 0.08f, new Color(1f, 0.9f, 0.6f) * 0.6f, 0.07f, 3f);
            float m = Flat(p - GlassAt); if (m > 1.5f) atMirror = false; else if (m < 0.85f && !atMirror && walk.OnGround) { atMirror = true; fx.Play("Chime", 0.6f); paused = true; settings = false; tab = 3; bagPage = 2; outfitFlex = false; outfitPage = 0; } if (buyT > 0f) buyT -= Time.unscaledDeltaTime;
        }
        void LeaveRoom() { Vector3 at = comeBack; float yaw = comeYaw; fx.Play("Whoosh", 0.4f); Through(() => { LeaveInside(); at.y = land.Height(at.x, at.z); StandAt(at, yaw); land.Update(at, true); Shelter(at); doorRest = true; GameState.Save(); }); }
        void HouseCamera(float dt)
        {
            bool tall = cam.aspect < 1f; Vector3 lean = (walk.Position - HouseO) * 0.12f; lean.y = 0f; Vector3 eye = HouseO + (tall ? RoomEye : RoomEyeWide) + lean, look = HouseO + RoomLook + lean * 1.5f; camYaw = 0f; camPitch = 0f; camPos = dt <= 0f ? eye : Vector3.Lerp(camPos, eye, 1f - Mathf.Exp(-5f * dt)); cam.fieldOfView = tall ? 2f * Mathf.Atan(Mathf.Tan(17.2f * Mathf.Deg2Rad) / Mathf.Max(0.42f, cam.aspect)) * Mathf.Rad2Deg : 40f; cam.transform.SetPositionAndRotation(camPos, Quaternion.LookRotation(look - eye));
        }

        // ---------------------------------------------------------------- the buttons at the bed and at the rack

        Rect BedBox(int i) { float w = 172f, x = W * 0.5f + (i == 0 ? -w - 5f : 5f); return new Rect(x, H * (Wide ? 0.62f : 0.735f), w, 46f); }
        readonly List<Gun> wall_ = new List<Gun>(); Rect RackBox(int i, int many) { const float s = 57f, gap = 6f; int cols = Mathf.Min(5, many), row = i / 5, inRow = Mathf.Min(5, many - row * 5); float x = W * 0.5f - (inRow * (s + gap) - gap) * 0.5f + (i % 5) * (s + gap); return new Rect(x, H * (Wide ? 0.50f : 0.665f) + row * (s + gap), s, s); }
        void WallGuns() { wall_.Clear(); foreach (var g in RackOrder) if (Knows_(g)) wall_.Add(g); }
        bool HouseTouch(Vector2 g) { if (place != Place.House) return false; if (AtBed) return BedBox(0).Contains(g) || BedBox(1).Contains(g); if (!AtRack) return false; WallGuns(); for (int i = 0; i < wall_.Count; i++) if (RackBox(i, wall_.Count).Contains(g)) return true; return false; }
        void HouseHud()
        {
            if (place != Place.House || paused || black > 0.3f) return;
            if (AtBed) for (int i = 0; i < 2; i++) { var r = BedBox(i); bool night = i == 1; Box(new Rect(r.x - 2f, r.y - 2f, r.width + 4f, r.height + 4f), new Color(1f, 1f, 1f, 0.9f), 24f); Box(r, night ? new Color(0.30f, 0.28f, 0.62f, 0.97f) : new Color(0.86f, 0.52f, 0.2f, 0.97f), 23f); SkyIcon(night, new Vector2(r.x + 25f, r.center.y), 28f); button.fontSize = 14; Label(new Rect(r.x + 40f, r.y, r.width - 46f, r.height), night ? "Sleep till night" : "Sleep till morning", button, Color.white); if (Tap(r)) { Sleep_(night); return; } }
            if (!AtRack) return; WallGuns(); for (int i = 0; i < wall_.Count; i++) { var g = wall_[i]; var r = RackBox(i, wall_.Count); bool hand = arms.Holds(g); Box(new Rect(r.x - 2f, r.y - 2f, r.width + 4f, r.height + 4f), hand ? new Color(0.5f, 1f, 0.62f, 0.95f) : new Color(1f, 1f, 1f, 0.85f), 13f); Box(r, hand ? new Color(0.13f, 0.31f, 0.27f, 0.97f) : new Color(0.12f, 0.2f, 0.3f, 0.97f), 11f); GunPic(g, new Vector2(r.center.x, r.center.y), 46f, true); if (Tap(r)) TakeFromWall(g); }
        }
        void TakeFromWall(Gun g) { bool had = arms.Holds(g); EndLoan(); if (!arms.Take(g, GunInfo.Of(g).load * 2, true)) { Toast("It's full"); return; } fx.Play("Reload", 0.9f); if (!had) fx.Play("Chime", 0.5f); Toast(had ? "More ammo: " + GunInfo.Of(g).name : GunInfo.Of(g).name + "!"); GunChanged(); LightLoad(); SaveGuns(); HangGuns(); GameState.Save(); }
        /// <summary>All hearts, and it is morning or night outside when he wakes up.</summary>
        void Sleep_(bool night) { if (inBlack != null) return; fx.Play("Chime", 0.6f); Through(() => { MoveClock(night ? SunsetAt + HalfTurn + 30f : 60f); hearts = maxHearts; halfGone = false; StandAt(HouseO + new Vector3(-0.35f, 0f, 0.1f), 180f); camYaw = 0f; HouseCamera(0f); InsideLook(true); SaveGuns(); GameState.Save(); Big(night ? "Good evening!" : "Good morning!"); }); }

        /// <summary>For the test tour: where the houses stand.</summary>
        void HouseList() { for (int i = 0; i < houses.Count; i++) { var h = houses[i]; var a = map.areas[i]; Debug.Log($"[House] {i} {a.name} at {h.at.x:0},{h.at.y:0.0},{h.at.z:0} yaw {h.yaw:0}, {Vector2.Distance(new Vector2(a.lx, a.lz), new Vector2(h.at.x, h.at.z)):0.0} m from the lantern"); } }
        void KnowAll() { foreach (var g in RackOrder) Know(g); }
        void HouseFront(int i, float back = 9f) { if (place != Place.Out) LeaveInside(); var h = houses[i]; Vector3 p = h.Spot(1.5f, 0f, -3f - back); p.y = land.Height(p.x, p.z) + 0.2f; StandAt(p, h.yaw); land.Update(p, true); }
    }
}
