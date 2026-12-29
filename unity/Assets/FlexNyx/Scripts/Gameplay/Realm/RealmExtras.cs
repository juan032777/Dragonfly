using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>Reasons to keep exploring: five treasure drawings, nine heart pieces, how much of each area is done, and the Horde Beacon.</summary>
    public partial class RealmLevel
    {
        void SetUpExtras() { SetUpDrawings(); SetUpHeartPieces(); if (save.dropsWon >= 5) BuildBeacon(); }
        void StepExtras(float dt) { Vector3 me = Me; StepDrawings(dt, me); StepHeartPieces(dt, me); StepHorde(dt, me); }

        // ---------------------------------------------------------------- the treasure drawings: stand where it was drawn, look the same way

        class Sketch { public Vector3 at, dig, see; public Transform view, soil; public float look; } readonly List<Sketch> sketches = new List<Sketch>(); int drawOpen = -1; Texture2D sketchPics; static readonly Vector3 Nowhere = Vector3.one * 5000f;
        bool Has(int i) => (save.drawings & 1 << i) != 0; bool Dug(int i) => (save.drawings & 32 << i) != 0;
        void SetUpDrawings()
        {
            sketchPics = Resources.Load<Texture2D>("Realm/Sketches"); void S(int area, float r, Vector3 dig, Vector3 see) { var a = map.areas[area]; var s = new Sketch { at = FlatNear(new Vector3(a.lx, land.Height(a.lx, a.lz), a.lz), 9f, 17f, new Vector3(a.lx, 0f, a.lz)), dig = dig, see = see }; if (Vector2.Distance(new Vector2(s.at.x, s.at.z), new Vector2(map.start.x, map.start.z)) < 8f) s.at = FlatNear(new Vector3(a.lx, land.Height(a.lx, a.lz), a.lz), 9f, 17f, new Vector3(map.start.x, 0f, map.start.z)); int i = sketches.Count; if (!Has(i)) { s.view = Spawn("Drawing", s.at + Vector3.up * 0.15f, Quaternion.Euler(0f, Bearing(s.at, new Vector3(a.lx, 0f, a.lz)), 0f), 0.9f)?.transform; } sketches.Add(s); }
            Vector3 mouth = new Vector3(-395f, land.Height(-395f, -204f) + 4f, -204f), castle = new Vector3(330f, 40f, 325f), pool = poolAt + Vector3.up * 3f, temple = new Vector3(460f, 9f, -76f), beach = new Vector3(-406f, 6f, -400f);
            S(0, 0f, SightSpot(castle, 56f, 84f), castle); S(9, 0f, SightSpot(pool, 18f, 34f), pool); S(8, 0f, SightSpot(temple, 62f, 86f), temple); S(6, 0f, FlatNear(mouth - Vector3.up * 4f, 26f, 40f, Nowhere), mouth); S(1, 0f, SightSpot(beach, 26f, 44f), beach);
        }
        /// <summary>A flat dry spot at this distance with nothing in the way of the view.</summary>
        Vector3 SightSpot(Vector3 to, float r0, float r1)
        {
            Vector3 best = new Vector3(to.x, land.Height(to.x, to.z), to.z); float score = 1e9f; for (float r = r0; r <= r1; r += 4f) for (int i = 0; i < 36; i++)
            {
                float a = i * 0.1745f; var p = new Vector3(to.x + Mathf.Sin(a) * r, 0f, to.z + Mathf.Cos(a) * r); p.y = land.Height(p.x, p.z); if (p.y < 0.8f || solids.Hill(p.x, p.z) > p.y) continue; var q = p; if (solids.Push(ref q, 1.6f, 2f)) continue; float s = 0f; for (int k = 0; k < 6; k++) s += Mathf.Abs(land.Height(p.x + Mathf.Sin(k) * 2f, p.z + Mathf.Cos(k) * 2f) - p.y); Vector3 eye = p + Vector3.up * 2.4f, side = Vector3.Cross(Vector3.up, (to - eye).normalized);
                for (int k = -2; k < 18; k++) { float u = k / 24f; for (int j = -1; j <= 1; j++) { var c = Vector3.LerpUnclamped(eye, to, u) + side * j * 3f; if (land.Height(c.x, c.z) > c.y) s += 6f; c.y -= 1f; if (solids.Push(ref c, 0.9f, 2f)) s += j == 0 ? 8f : 4f; } } { Vector3 v = to - p, b = bellAt - p; v.y = b.y = 0f; float along = Vector3.Dot(b, v.normalized); if (along > 0f && along < v.magnitude && (b - v.normalized * along).magnitude < 9f) s += 60f; } if (s < score) { score = s; best = p; }
            } return best;
        }
        void StepDrawings(float dt, Vector3 me)
        {
            bool foot = mode == Mode.Walk; for (int i = 0; i < sketches.Count; i++)
            {
                var s = sketches[i]; if (!Has(i)) { if (s.view == null) continue; float d = Vector3.Distance(me, s.at); if (d < 60f && Mathf.Repeat(Time.time, 0.5f) < dt) fx.Mote(s.at + Vector3.up * 1.2f + Random.insideUnitSphere * 0.6f, Vector3.up * 0.4f, new Color(1f, 0.93f, 0.7f), 0.35f, 1f); if (foot && d < 2.4f && !Talking) { save.drawings |= 1 << i; Destroy(s.view.gameObject); fx.Play("Chime", 0.8f); drawOpen = i; Toast("A drawing. It's in your bag"); GameState.Save(); } continue; }
                if (Dug(i) || !foot || Vector3.Distance(me, s.dig) > 5.5f || Talking || fightT > 0f) { s.look = 0f; continue; }
                bool same = Mathf.Abs(Mathf.DeltaAngle(camYaw, Bearing(s.dig, s.see))) < 34f; s.look = same ? s.look + dt : 0f; if (!same) { if (toastT <= 0f) Toast("This is the place... which way was the artist looking?"); continue; }
                if (s.soil == null) { s.soil = Spawn("DigMark", s.dig, Quaternion.identity, 1f)?.transform; fx.Play("Chime", 0.5f); Toast("That's the view in the drawing! Digging..."); } if (Mathf.Repeat(s.look, 0.3f) < dt) { fx.Play("Pop", 0.4f, 0.2f); fx.Burst(s.dig + Vector3.up * 0.3f, new Color(0.55f, 0.4f, 0.25f), 14, 5f, 0.3f, 0.6f); }
                if (s.look < 1.6f) continue; int k = i; save.drawings |= 32 << i; GameState.Save(); if (s.soil != null) Destroy(s.soil.gameObject); fx.Play("Crack", 0.8f); AddPrize(s.dig, Bearing(s.dig, me), Gold, () => { Moths(50, s.dig + Vector3.up); GiveItem(k % 4); if (Count(save.drawings >> 5) == 5) { save.golden++; Big("All five treasures!"); } else Big("Treasure!"); });
            }
        }
        int lastSketch = -1; void NextDrawing() { for (int pass = 0; pass < 2; pass++) for (int k = 1; k <= 5; k++) { int i = (lastSketch + k) % 5; if (Has(i) && (pass == 1 || !Dug(i))) { lastSketch = drawOpen = i; fx.Play("Pop", 0.4f); return; } } }
        void DrawingPage(float w, float h)
        {
            GUI.color = new Color(0f, 0.02f, 0.05f, 0.84f); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; float pw = Mathf.Min(w - 36f, (h - Top - 130f) * 4f / 3f), ph = pw * 0.75f; var r = new Rect((w - pw) * 0.5f, (h - ph) * 0.5f - 22f, pw, ph); if (sketchPics != null) GUI.DrawTextureWithTexCoords(r, sketchPics, new Rect(drawOpen % 3 / 3f, drawOpen < 3 ? 0.5f : 0f, 1f / 3f, 0.5f));
            button.fontSize = 16; Label(new Rect(16f, r.yMax + 8f, w - 32f, 44f), Dug(drawOpen) ? "You found this one" : "Stand where this was drawn, and look the same way", button, new Color(1f, 0.93f, 0.7f)); button.fontSize = 14; Label(new Rect(0f, r.yMax + 56f, w, 24f), "Tap to put it away", button, Color.white); if (Tap(new Rect(0f, 0f, w, h))) { drawOpen = -1; fx.Play("Pop", 0.4f); }
        }

        // ---------------------------------------------------------------- the heart pieces: three make a heart

        class HeartBit { public Vector3 at; public Transform view; public bool told; } readonly List<HeartBit> pieces = new List<HeartBit>();
        void SetUpHeartPieces()
        {
            Vector3 A(int i) { var a = map.areas[i]; return new Vector3(a.x, land.Height(a.x, a.z), a.z); }
            foreach (var at in new[] { FlatNear(A(0), 56f, 76f, Nowhere), FlatNear(A(1), 56f, 82f, Nowhere), HighSpot(-372f, -66f, 50f), FlatNear(A(3), 62f, 90f, Nowhere), FlatNear(A(4), 88f, 112f, Nowhere), branch[8].at, FlatNear(A(6), 60f, 90f, Nowhere), HighSpot(-452f, -330f, 46f), crabDoor }) pieces.Add(new HeartBit { at = at + Vector3.up * 1.5f });
            for (int i = 0; i < pieces.Count; i++) if (i != HeartInCave && (save.hearts9 & 1 << i) == 0) pieces[i].view = Spawn("HeartPiece", pieces[i].at, Quaternion.identity, 1.25f)?.transform;
        }
#if UNITY_EDITOR
        int snap = -1, snapT; float snapFov; RenderTexture snapTo;
        /// <summary>For making the drawings (test key only): a clean picture of the view, without Flex, Nyx or buttons.</summary>
        void StepSnap()
        {
            if (snap < 0 || ++snapT < 90) return; var s = sketches[snap]; flexView.gameObject.SetActive(false); nyxView.gameObject.SetActive(false); if (flyer != null) flyer.root.gameObject.SetActive(false); if (snapT == 90) { snapFov = cam.fieldOfView; snapTo = new RenderTexture(1024, 768, 24); }
            Vector3 eye = s.dig + Vector3.up * 2.6f; cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(s.see + Vector3.up * 1.5f - eye)); if (snapT < 93) { cam.targetTexture = snapTo; cam.fieldOfView = 58f; return; }
            var was = RenderTexture.active; RenderTexture.active = snapTo; var t = new Texture2D(1024, 768, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0f, 0f, 1024f, 768f), 0, 0); RenderTexture.active = was; cam.targetTexture = null; cam.fieldOfView = snapFov; System.IO.Directory.CreateDirectory("Builds/shots"); System.IO.File.WriteAllBytes($"Builds/shots/dr/v{snap}.png", ImageConversion.EncodeToPNG(t)); Destroy(t); snapTo.Release(); flexView.gameObject.SetActive(true); nyxView.gameObject.SetActive(true); snap = -1;
        }
#else
        int snap, snapT; void StepSnap() { }
#endif
        void TestDrawing(int i) { if (Clock > 900f) MoveClock(500f); var s = sketches[i]; LeaveInside(); StandAt(s.dig, Bearing(s.dig, s.see)); camPitch = 0f; land.Update(s.dig, true); snap = i; snapT = 0; surWait = 99f; tip = null; tipT = toastT = 0f; Debug.Log($"[Adv] drawing {i} at {s.dig}, sees {s.see}"); }
        void TakeHeart(int i, Vector3 at) { save.hearts9 |= 1 << i; save.heartPieces++; int n = save.heartPieces % 3; SetHearts(); fx.Play("Star", 0.9f); fx.Burst(at, new Color(1f, 0.45f, 0.55f), 50, 6f, 0.4f, 1f); if (n == 0) { hearts = maxHearts; fx.Play("LevelClear", 0.9f); Big("A new heart!"); } else { Big("Heart piece"); Toast($"{n} of 3 for a new heart"); } GameState.Save(); }
        void StepHeartPieces(float dt, Vector3 me)
        {
            for (int i = 0; i < pieces.Count; i++)
            {
                var p = pieces[i]; if (p.view == null) continue; float d = Vector3.Distance(me + (mode == Mode.Walk ? Vector3.up * 0.9f : Vector3.zero), p.at); if (d > 90f) continue; p.view.SetPositionAndRotation(p.at + Vector3.up * 0.2f * Mathf.Sin(Time.time * 2f), Quaternion.Euler(0f, Time.time * 80f, 0f)); if (d < 26f && !p.told) { p.told = true; fx.Play("Chime", 0.35f); } if (Mathf.Repeat(Time.time + i, 0.3f) < dt) fx.Mote(p.at + Random.insideUnitSphere * 0.7f, Vector3.up * 0.5f, new Color(1f, 0.45f, 0.55f), 0.35f, 0.9f);
                if (d > (mode == Mode.Fly ? 5f : 2.3f) || Racing) continue; Destroy(p.view.gameObject); p.view = null; TakeHeart(i, p.at);
            }
        }

        // ---------------------------------------------------------------- how much is done, area by area

        bool areaPage; const int Lands = 10; readonly int[] landDone = new int[Lands], landAll = new int[Lands]; int allDone, allCount;
        void CountAll()
        {
            for (int i = 0; i < Lands; i++) landDone[i] = landAll[i] = 0; void C(Vector3 p, bool got) { int best = 0; float near = 1e9f; for (int i = 0; i < Lands; i++) { float x = p.x - map.areas[i].x, z = p.z - map.areas[i].z; if (x * x + z * z < near) { near = x * x + z * z; best = i; } } landAll[best]++; if (got) landDone[best]++; }
            foreach (var c in chests) C(c.pos, c.open); for (int i = 0; i < 3; i++) C(FrogPlace(i), (save.frogs & 1 << i) != 0); for (int i = 0; i < posts.Count; i++) C(posts[i].at, (save.campsBeaten & 1 << i) != 0); for (int i = 0; i < looks.Count; i++) C(looks[i].at, (save.looks & 1 << i) != 0); for (int i = 0; i < pieces.Count; i++) C(pieces[i].at, (save.hearts9 & 1 << i) != 0); for (int i = 0; i < sketches.Count; i++) { C(sketches[i].at, Has(i)); C(sketches[i].dig, Dug(i)); } foreach (var g in geralds) C(g.top, (save.gerald & 1 << g.i) != 0); foreach (var l in lanterns) C(new Vector3(l.area.lx, 0f, l.area.lz), l.lit); for (int i = 0; i < stones.Count; i++) C(stones[i].pos, (save.stones & 1 << i) != 0);
            void B(Big_ b, Vector3 p) => C(p, Did(b)); B(Big_.Tower, posts[3].at); B(Big_.Cannon, posts[2].at); B(Big_.Walker, posts[1].at); B(Big_.Slide, CaveDoorAt); B(Big_.Giant, poolAt); B(Big_.Glide, Tree); B(Big_.Egg, Tree); B(Big_.Gerald, Tree); B(Big_.Frog, frogAt); B(Big_.Conga, cove); if ((save.crab & CrabOpen) != 0) C(crabDoor, (save.crab & CrabPrize) != 0); C(bellAt, save.waveMedal > 0); Vector3 home = new Vector3(-98f, 0f, -482f); B(Big_.Concert, home); C(home, save.dropsWon >= 5); C(CaveDoorAt, save.beam); C(new Vector3(49f, 0f, 380f), save.raceMedal > 0); C(Vector3.zero, save.awake); C(Vector3.zero, save.thunder); allDone = allCount = 0; for (int i = 0; i < Lands; i++) { allDone += landDone[i]; allCount += landAll[i]; } save.percent = Percent;
        }
        /// <summary>Everything on the list makes 99. The last one is behind the night waterfall, and nothing here ever says so.</summary>
        int Percent => Mathf.FloorToInt(99f * allDone / Mathf.Max(1, allCount)) + (allDone >= allCount && save.pearl && save.groveChest ? 1 : 0);
        void AreaPage(float x, float y, float w, float h)
        {
            CountAll(); big.fontSize = 30; Label(new Rect(x, y, w, 38f), Percent + "%", big, new Color(1f, 0.86f, 0.4f)); y += 44f; int cols = Wide ? 2 : 1, rows = (Lands + cols - 1) / cols; float gap = 6f, rh = Mathf.Min(44f, (h - 44f - 50f) / rows - gap), cw = (w - 10f * (cols - 1)) / cols; for (int i = 0; i < Lands; i++)
            {
                var r = new Rect(x + i % cols * (cw + 10f), y + i / cols * (rh + gap), cw, rh); bool all = landDone[i] >= landAll[i], known = save.seen.Contains(map.areas[i].name) || Drawn(map.areas[i].x, map.areas[i].z); Box(r, new Color(0.12f, 0.2f, 0.3f)); float k = landAll[i] > 0 ? landDone[i] / (float)landAll[i] : 1f; if (k > 0f) Box(new Rect(r.x, r.y, Mathf.Max(r.height * 0.6f, r.width * k), r.height), all ? new Color(0.2f, 0.52f, 0.32f) : new Color(0.2f, 0.36f, 0.52f)); words.fontSize = 14; words.alignment = TextAnchor.MiddleLeft; Plain(new Rect(r.x + 14f, r.y, r.width - 80f, r.height), known ? map.areas[i].name : "Somewhere new", words, Color.white); words.alignment = TextAnchor.MiddleRight; Plain(new Rect(r.xMax - 74f, r.y, 62f, r.height), $"{landDone[i]}/{landAll[i]}", words, new Color(1f, 0.9f, 0.6f));
            }
            var b = new Rect(x + w * 0.5f - 80f, y + rows * (rh + gap) + 4f, 160f, 36f); Box(b, new Color(0.3f, 0.38f, 0.5f), 18f); button.fontSize = 14; Label(b, "Back to the map", button, Color.white); if (Tap(b)) { areaPage = false; fx.Play("Pop", 0.4f); }
        }

        // ---------------------------------------------------------------- the Horde Beacon

        int horde; float hordeWait; Vector3 beaconAt; Transform beacon; const int HordeGroup = 70; bool toldBeacon;
        void BuildBeacon()
        {
            if (beacon != null) return; beaconAt = OpenNear(-98f, -428f, 70f); beacon = Spawn("Beacon", beaconAt, Quaternion.identity, 1f)?.transform; Block(beaconAt, Mathf.Min(1.1f, SizeOf("Beacon").x * 0.8f), 3f, 1f, true); marks.Add(new Mark { pos = beaconAt + Vector3.up * 3.6f, r = 1.3f, live = () => horde == 0 && fightT <= 0f && mode == Mode.Walk, hit = (p, d) => { horde = 1; hordeWait = 3f; Big("Here they come!"); fx.Play("Alarm", 0.9f); fx.PlayMusic("LightDrop", 0.4f); shake = 0.5f; } });
        }
        void StepHorde(float dt, Vector3 me)
        {
            if (beacon == null) { if (save.dropsWon >= 5 && drop == DropState.Off && !Talking) { BuildBeacon(); Toast("The Greys left a beacon by the village"); } return; } float d = Vector3.Distance(me, beaconAt); if (d < 70f && Mathf.Repeat(Time.time, horde > 0 ? 0.1f : 0.35f) < dt) fx.Mote(beaconAt + Vector3.up * 4.5f, Vector3.up * (horde > 0 ? 8f : 2f), BeamGreen, 0.6f, 1.4f);
            if (horde == 0) { if (!toldBeacon && d < 14f && mode == Mode.Walk && toastT <= 0f) { toldBeacon = true; Toast("Shoot the beacon to call them, wave after wave" + (save.hordeBest > 0f ? $". Best: {save.hordeBest:0}" : "")); } return; }
            if (d > (mode == Mode.Fly ? 150f : 85f)) { EndHorde(); return; } if (hordeWait > 0f) { hordeWait -= dt; if (hordeWait <= 0f) HordeWave(); return; } if (greys.Alive(HordeGroup) > 0) return; horde++; hordeWait = 3f; fx.Play("Star", 0.8f); Big($"Wave {horde - 1} beaten"); Moths(4 + horde, beaconAt + Vector3.up * 2f); Vector3 p = beaconAt + new Vector3(3.4f, 1.5f, 0f); Drop(PickKind.Ammo, Gun.None, 0, p); if (hearts < maxHearts && horde % 2 == 0) Drop(PickKind.Heart, Gun.None, 0, p - Vector3.right * 6.8f); if (horde % 5 == 0) GiveItem(horde / 5 % 4);
        }
        void HordeWave() { int n = Mathf.Min(8, 2 + (horde + 1) / 2); Big("Wave " + horde); fx.Play("Beam", 0.7f); for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2f / n + horde; GreyKind k = horde >= 3 && i % 4 == 3 ? GreyKind.Shield : (i + horde) % 3 == 0 || horde > 6 ? GreyKind.Trooper : GreyKind.Scout; AddGrey(k, beaconAt + new Vector3(Mathf.Sin(a) * 10f, 14f + i * 1.6f, Mathf.Cos(a) * 10f), HordeGroup, 60f, true); } }
        void EndHorde() { if (horde == 0) return; int beat = horde - 1; horde = 0; hordeWait = 0f; greys.Recall(HordeGroup); fx.PlayMusic(RealmMusic, 2f); bool best = beat > save.hordeBest; if (best) save.hordeBest = beat; Toast(beat == 0 ? "The beacon goes quiet" : best ? $"{beat} waves. Your best!" : $"{beat} waves. Your best is {save.hordeBest:0}"); GameState.Save(); }
        void HordeHud(float w) { if (horde == 0) return; button.fontSize = 15; Label(new Rect(0f, Wide ? Top + 28f : HeartsY + 108f, w, 22f), $"Wave {horde}   ·   best {save.hordeBest:0}", button, new Color(0.75f, 1f, 0.85f)); }
    }
}
