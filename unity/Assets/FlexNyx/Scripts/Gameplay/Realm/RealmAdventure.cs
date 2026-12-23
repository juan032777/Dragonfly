using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>Small tools the big adventures share: treasure chests that belong to a story, free places on the ground, posts that block.</summary>
    public partial class RealmLevel
    {
        class Prize { public Vector3 pos; public Transform view, lid, beam; public Renderer look; public System.Action got; public float t; public bool open; }
        readonly List<Prize> prizes = new List<Prize>();
        /// <summary>A chest with a light over it. got runs when Flex opens it (and should save).</summary>
        Prize AddPrize(Vector3 at, float yaw, Color light, System.Action got, float size = 1.15f)
        {
            var l = new Prize { pos = at, got = got, view = new GameObject("Treasure").transform }; l.view.SetParent(transform, false); l.view.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f)); Part("Chest", l.view, Vector3.zero, size); l.lid = new GameObject("lid").transform; l.lid.SetParent(l.view, false); l.lid.localPosition = new Vector3(0f, 0.73f, 0.5f) * size; Part("ChestLid", l.lid, Vector3.zero, size); l.beam = Beam("Treasure light", 0.6f, 70f, light, out l.look); l.beam.position = at; prizes.Add(l); return l;
        }
        void StepPrize(float dt)
        {
            Vector3 me = Me; for (int i = prizes.Count - 1; i >= 0; i--)
            {
                var l = prizes[i]; float d = Vector3.Distance(l.pos + Vector3.up * 0.5f, me); if (l.open) { l.t += dt; l.lid.localRotation = Quaternion.Euler(105f * Mathf.SmoothStep(0f, 1f, l.t * 2.2f), 0f, 0f); if (l.t > 12f && d > 45f) { Destroy(l.view.gameObject); Destroy(l.beam.gameObject); prizes.RemoveAt(i); } continue; }
                float eye = Vector3.Distance(l.pos, cam.transform.position), wide = Mathf.Max(0.6f, eye * 0.010f); bool on = eye < 700f; if (l.look.enabled != on) l.look.enabled = on; l.beam.localScale = new Vector3(wide, 70f, wide); l.look.sharedMaterial.SetFloat("_Power", Mathf.Lerp(0.3f, 0.75f, eye / 120f)); if (mode == Mode.Fly && d < 10f && toastT <= 0f && !Racing) Toast("Land to open the chest"); if (mode != Mode.Walk || d > 2.2f) continue;
                l.open = true; l.beam.gameObject.SetActive(false); fx.Play("Crack", 0.7f); fx.Play("MothGold", 0.9f); fx.Play("LevelClear", 0.8f); soulFlash = 1.6f; fx.Burst(l.pos + Vector3.up, Gold, 80, 6f, 0.45f, 1.2f); nyxRig?.Face("Happy", 1.5f); l.got(); GameState.Save();
            }
        }

        // ---------------------------------------------------------------- difficulty

        bool diffOpen; bool PageOpen => noteOpen || featherOpen || diffOpen;
        void SetHearts() { int was = maxHearts; maxHearts = Mathf.Min(8, Difficulty.RealmHearts + save.heartPieces / 3); if (maxHearts > was) hearts += maxHearts - was; hearts = Mathf.Clamp(hearts, 0, maxHearts); }
        /// <summary>The first time you play, and once after three game overs.</summary>
        void DifficultyPage(float w, float h)
        {
            bool offer = Difficulty.Picked; GUI.color = new Color(0.02f, 0.07f, 0.1f, 0.82f); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; float y = h * (Wide ? 0.16f : 0.27f); big.fontSize = 27; Label(new Rect(0f, y, w, 36f), offer ? "Want a gentler forest?" : "How do you like it?", big, new Color(1f, 0.93f, 0.7f)); y += 46f; Label(new Rect(24f, y, w - 48f, 44f), offer ? "More hearts and more time. Nothing you've found is lost." : "You can change this any time, in Settings.", mid, Color.white); y += 58f;
            string[] n = { "Easy", "Normal", "Hard" }; Color[] c = { new Color(0.27f, 0.68f, 0.42f), new Color(0.25f, 0.5f, 0.86f), new Color(0.85f, 0.4f, 0.24f) }; for (int i = 0; i < (offer ? 1 : 3); i++) { if (Btn(w * 0.5f, y, offer ? "Yes, Easy" : n[i], c[i])) Pick(i); if (!offer) Label(new Rect(20f, y + 50f, w - 40f, 20f), Difficulty.Lines[i], button, new Color(0.82f, 0.9f, 1f)); y += offer ? 62f : 82f; } if (offer && Btn(w * 0.5f, y, "No, I've got this", new Color(0.3f, 0.38f, 0.5f))) Pick(Difficulty.Level);
            void Pick(int k) { if (offer) Difficulty.Offered(); Difficulty.Level = k; diffOpen = false; SetHearts(); hearts = maxHearts; fx.Play("Chime", 0.7f); GameState.Save(); }
        }

        /// <summary>Test keys: shift+1 the bird hunts Greys, 2 he grabs Flex, 3 the fight beside a cold stone, 4 the feather's strike.</summary>
        void AdvTest(int k)
        {
            save.welcomed = introDone = toldHow = true; Hush(); if (k == 1) { EndBird(false); if (!stormOn) StartStorm(); stormT = Omen; storm = 0.8f; birdCame = true; StartHunt(); }
            if (k == 2 && bird == Bird.Duel && mode == Mode.Fly) { birdAt = sim.Position + Vector3.up * 3f; Grab(); }
            if (k == 3) { foreach (var s in stones) { int i = stones.IndexOf(s); if ((save.stones & 1 << i) != 0) continue; LeaveInside(); flexView.gameObject.SetActive(false); rider?.SetVisible(true); sim.Reset(s.pos + new Vector3(0f, 12f, -26f), 0f); camPos = sim.Position - Vector3.forward * 7f; Set(Mode.Fly); land.Update(sim.Position, true); if (bird == Bird.Off) { stormOn = true; stormT = Omen; storm = 1f; birdCame = true; BirdComes(); } break; } }
            if (k == 4) { save.thunder = true; EndBird(false); StartStrike(); }
        }

        int advStop = -1;
        void AdvTour(bool same)
        {
            save.welcomed = introDone = toldHow = true; diffOpen = false; Hush(); if (ride != null) { ride.end = null; EndRide(ride); OutFlying(new Vector3(0f, 60f, -300f), 0f); } if (gunner != null) OffCannon(); rideAuto = true; cameToYou = true; stormWait = 999f; if (!same) advStop++; else if (advStop < 0) advStop = 0; Vector3 Near(Vector3 c, float r) { for (int i = 0; i < 24; i++) { var p = c + Quaternion.Euler(0f, 180f + i * 15f, 0f) * Vector3.forward * r; p.y = land.Height(p.x, p.z); var q = p; if (p.y > 0.5f && Mathf.Abs(p.y - c.y) < 6f && !solids.Push(ref q, 0.6f, 1.6f)) return p; } return c; }
            void Go(Vector3 at, Vector3 see) { if (place != Place.Out) LeaveInside(); at.y = solids.Floor(at.x, at.z, at.y + 1f); StandAt(at, Bearing(at, see)); land.Update(at, true); } void Clear_(int i) { posts[i].here = true; posts[i].away = 0f; SendAway(posts[i].group); }
            var stops = new System.Action[] {
                () => { foreach (var l in looks) Explore(l.at, 200f); foreach (var l in lanterns) l.lit = true; paused = true; tab = 1; },
                () => { paused = false; Clear_(3); if (tower != null) Go(Near(towerAt, 24f), towerAt); },
                () => { Clear_(2); Go(Near(cannonAt, 3.6f), cannonAt); },
                () => { Clear_(1); save.beam = true; Go(new Vector3(332f, 25.5f, 306f), Yard + new Vector3(12f, 0f, -12f)); },
                () => CaveSlide(),
                () => Through(() => { Hush(); if (place != Place.Out) LeaveInside(); StartRide(RideKind.Wreck, () => OutFlying(new Vector3(0f, 60f, -300f), 0f)); }),
                () => { Go(poolAt + Dir_(giYaw + 160f) * 17f, poolAt); foreach (var f in faces) if (!f.on) { f.on = true; f.turn += 180f; } poolWant = 1f; },
                () => { if (gi == Giant_.Climb) { var l = giLedges[6]; Go(l.at, giAt); } },
                () => { foreach (var m in moonMarks) if (!m.lit) LightMoon(m); },
                () => { Go(branch[1].at, Tree); treeFoot = true; },
                () => { Go(branch[14].at, Tree); treeFoot = true; },
                () => { Go(eggHome, Tree); treeFoot = true; },
                () => { Go(topNest + new Vector3(-1f, 0f, -3f), topNest + new Vector3(0f, 0f, 20f)); treeFoot = true; },
                () => { Go(frogAt + bigFrog.forward * 13f, frogAt); foreach (var f in snacks) f.got = true; },
                () => Through(GoToParty),
                () => Through(() => { Hush(); LeaveInside(); StartRide(RideKind.Pike, () => OutFlying(new Vector3(200f, 40f, -300f), 0f)); }),
                () => { Go(new Vector3(-60f, 9f, -440f), Vector3.zero); if (mount == null) ToggleFrog(); } };
            Debug.Log("[Adv] stop " + (advStop % stops.Length)); stops[advStop % stops.Length]();
        }

        /// <summary>The nearest free, flat, dry spot to here (the same one every time).</summary>
        Vector3 OpenNear(float x, float z, float reach) { for (float r = 0f; r <= reach; r += 4f) for (int i = 0; i < 16; i++) { float a = i * 0.3927f + r; var p = new Vector3(x + Mathf.Sin(a) * r, 0f, z + Mathf.Cos(a) * r); p.y = land.Height(p.x, p.z); if (Open(p)) return p; if (r == 0f) break; } return new Vector3(x, Mathf.Max(0.3f, land.Height(x, z)), z); }
        /// <summary>Something upright that blocks: a stone, a post, a leg of a tower.</summary>
        RealmLayout.Deck Pillar(Vector3 at, float r, float high) { var d = new RealmLayout.Deck { kind = "disc", x = at.x, z = at.z, y = at.y + high, y2 = at.y + high, a = r, b = r, thick = high + 1f }; solids.Add(d); return d; }
        /// <summary>The middle of the highest floating island.</summary>
        Vector3 TopIsle() { Vector3 best = new Vector3(0f, -1f, 0f); foreach (var p in map.props) if (p.name == "SkyIsle") { float y = solids.Floor(p.x, p.z, 400f); if (y > best.y) best = new Vector3(p.x, y, p.z); } return best; }
    }
}
