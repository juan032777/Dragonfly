using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Sand you can touch (claude/fix-list-dec-28.md, number 4). Level 2's big sandcastle is a small climb: heap, low tower, big tower, a chest by the flag (the model is climbcastle in Tools/art/props_realm.py,
    /// same numbers). The small heaps are solid, break when shot or jumped on, and in every third one sits a crab. Also here: solid sides for things in the open world that only looked solid.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- change these
        /// <summary>Where the big one stands (along the beach, to the side). The moths in its chest: the first time, and later.</summary>
        const float CastleAlong = 93f, CastleAside = 11f; const int ChestFirst = 50, ChestAgain = 6, BeachChest = 1048576;
        /// <summary>The small ones: along the beach, to the side, size. Every third has a crab in it.</summary>
        static readonly float[][] SmallHeaps = { new[] { 14f, 5.5f, 1.1f }, new[] { 28f, 6.8f, 1.3f }, new[] { 41f, 5f, 1.15f }, new[] { 58f, -6f, 1.2f }, new[] { 64f, 7f, 1.0f }, new[] { 77f, 7f, 1.3f }, new[] { 104f, 6.5f, 1.15f }, new[] { 139f, 5.5f, 1.2f }, new[] { 151f, -5.5f, 1.25f }, new[] { 165f, 6f, 1.1f }, new[] { 172f, -6f, 1.2f } };
        // ----------------------------------------------------------------

        class Heap_ { public Vector3 pos; public float size, t, yaw; public Transform view, eyes; public RealmLayout.Deck deck; public bool gone, solid; public BeachCrab crab; }
        readonly List<Heap_> sandHeaps = new List<Heap_>(); Transform castleChest, castleLid; Renderer castleGlow; Vector3 castleTop; bool castleGot; float castleLidT;
        static readonly Color Sand = new Color(0.96f, 0.84f, 0.55f);

        /// <summary>A round solid thing: its top and how far down it goes.</summary>
        RealmLayout.Deck Block(Vector3 at, float r, float top, float down = 2f, bool soft = false) { var d = new RealmLayout.Deck { kind = "disc", x = at.x, z = at.z, y = at.y + top, y2 = at.y + top, a = r, b = r, thick = top + down, soft = soft }; solids.Add(d); return d; }
        RealmLayout.Deck BlockLong(Vector3 at, float halfWide, float halfLong, float yaw, float top, float down = 2f) { var d = new RealmLayout.Deck { kind = "box", x = at.x, z = at.z, y = at.y + top, y2 = at.y + top, a = halfWide, b = halfLong, yaw = yaw, thick = top + down }; solids.Add(d); return d; }

        void BuildSand()
        {
            Vector3 o = BP(BeachRoute.On(CastleAlong, CastleAside)); var sand_ = new Material(still); sand_.SetTexture("_GlowMap", sand_.GetTexture("_BaseMap")); sand_.SetFloat("_Glow", 0.24f); PutB("ClimbCastle", BeachRoute.On(CastleAlong, CastleAside), 0f, 1f, sand_); Vector3 At(float x, float z, float y = 0f) => o + new Vector3(x, y, z);
            Block(At(-5.4f, -1.6f), 2.2f, 0.55f); Block(At(-5.4f, -1.6f), 1.35f, 1.22f); Block(At(-2.3f, -3.5f), 2.0f, 2.55f); Block(At(1.7f, 0f), 2.85f, 3.95f); Block(At(5.2f, 4.4f), 1.8f, 8.6f); Block(At(-2.6f, 4.0f), 1.55f, 5.4f); Block(At(4.9f, -4.3f), 1.45f, 4.6f);
            void Wall_(float x0, float z0, float x1, float z1, float high) => BlockLong(At((x0 + x1) * 0.5f, (z0 + z1) * 0.5f), 0.6f, new Vector2(x1 - x0, z1 - z0).magnitude * 0.5f, Mathf.Atan2(x1 - x0, z1 - z0) * Mathf.Rad2Deg, high); Wall_(-2.4f, -2.2f, -2.6f, 3.2f, 1.9f); Wall_(-2.0f, 4.2f, 4.4f, 4.6f, 1.9f); Wall_(4.9f, -3.4f, 5.2f, 3.4f, 1.9f); Wall_(-1.0f, -3.9f, 4.2f, -4.3f, 1.5f);
            castleTop = At(1.5f, 0.3f, 3.95f); castleChest = new GameObject("Castle chest").transform; castleChest.SetParent(beachRoot.transform, false); castleChest.SetPositionAndRotation(castleTop, Quaternion.Euler(0f, 49f, 0f)); Part("Chest", castleChest, Vector3.zero); castleLid = new GameObject("lid").transform; castleLid.SetParent(castleChest, false); castleLid.localPosition = new Vector3(0f, 0.73f, 0.5f); Part("ChestLid", castleLid, Vector3.zero); Block(castleTop, 0.62f, 0.8f, 0.5f, true);
            castleGlow = fx.Glow(beachRoot.transform, Gold * 0.5f, 3.4f); castleGlow.transform.position = castleTop + Vector3.up * 0.8f; for (int i = 0; i < 3; i++) bits.Add(new Glint { at = At(-5.4f, -1.6f, 2.4f + 0.01f * i) + Dir_(i * 120f) * 0.7f }); for (int i = 0; i < 4; i++) bits.Add(new Glint { at = At(-2.3f, -3.5f, 3.7f) + Dir_(i * 90f) * 0.9f });
            for (int i = 0; i < SmallHeaps.Length; i++)
            {
                var q = SmallHeaps[i]; Vector3 l = BeachRoute.On(q[0], q[1], -0.06f); var h = new Heap_ { pos = BP(l), size = q[2], yaw = i * 67f, t = i * 1.3f }; h.view = new GameObject("Small heap").transform; h.view.SetParent(beachRoot.transform, false); h.view.position = h.pos; Part("SandHeap", h.view, Vector3.zero, h.size); h.deck = new RealmLayout.Deck { kind = "disc", x = h.pos.x, z = h.pos.z, y = h.pos.y + 1.1f * h.size, y2 = h.pos.y + 1.1f * h.size, a = 0.95f * h.size, b = 0.95f * h.size, thick = 1.1f * h.size + 1f, soft = true };
                if (i % 3 == 2) { h.eyes = new GameObject("eyes").transform; h.eyes.SetParent(beachRoot.transform, false); for (int k = 0; k < 2; k++) { var e = new GameObject("eye").transform; e.SetParent(h.eyes, false); e.localPosition = new Vector3(k == 0 ? -0.21f : 0.21f, 0f, 0f); e.localScale = new Vector3(k == 0 ? -1.1f : 1.1f, 1.1f, 1.1f); Part("CrabFace", e, Vector3.zero, 1f, beachMat); } h.crab = new BeachCrab { home = h.pos, hid = true, v = MakeCrab() }; h.crab.v.root.gameObject.SetActive(false); shoreCrabs.Add(h.crab); }
                sandHeaps.Add(h);
            }
            // Washed up or stuck in the sand: solid as well.
            { Vector3 z = SizeOf("Boat") * 1.1f; BlockLong(BP(BeachRoute.On(36f, 15.5f)), z.x * 0.72f, z.z * 0.86f, 60f, Mathf.Min(1.5f, z.y * 0.7f)); } Block(BP(BeachRoute.On(24f, 15f)), 0.16f, 3f, 1f, true); Block(BP(BeachRoute.On(155f, 16f)), 0.16f, 3f, 1f, true);
        }
        void ResetSand()
        {
            marks.RemoveAll(m => m.view != null && m.view.name == "Small heap"); foreach (var h in sandHeaps) { h.gone = false; h.view.gameObject.SetActive(true); if (!h.solid) { h.solid = true; solids.Add(h.deck); } var k = h; marks.Add(new Mark { pos = h.pos + Vector3.up * 0.65f * h.size, r = 1.15f * h.size, inside = true, view = h.view, live = () => !k.gone, hit = (p, d) => BreakHeap(k) }); }
        }
        /// <summary>A new run through the level: the chest is shut again.</summary>
        void ShutCastleChest() { castleGot = false; castleLidT = 0f; if (castleLid != null) castleLid.localRotation = Quaternion.identity; }

        void BreakHeap(Heap_ h)
        {
            if (h.gone) return; h.gone = true; h.view.gameObject.SetActive(false); if (h.eyes != null) h.eyes.gameObject.SetActive(false); if (h.solid) { h.solid = false; solids.Remove(h.deck); } fx.Play("Pop", 0.7f, 0.12f); fx.Burst(h.pos + Vector3.up * 0.6f, Sand, 44, 4.6f, 0.4f, 0.8f);
            if (h.crab == null) { int i = sandHeaps.IndexOf(h); Moths(1 + i % 2, h.pos + Vector3.up); return; } h.crab.gone = 0f; h.crab.s = Crab_.Away; h.crab.at = h.crab.home; fx.Play("Snap", 0.8f, 0.1f); if (TellOnce(60)) { tip = "Somebody was home"; tipT = 3f; }
        }
        void StepSand(float dt, Vector3 me, bool foot)
        {
            foreach (var h in sandHeaps)
            {
                if (h.gone) continue; Vector3 d = me - h.pos; float far = new Vector2(d.x, d.z).magnitude; bool near = far < 60f; if (!near) { if (h.eyes != null) h.eyes.gameObject.SetActive(false); continue; } h.t += dt; float wob = 0f;
                if (h.crab != null)
                {
                    // Every few seconds the heap shivers and two eyes look out of the top.
                    float u = Mathf.Repeat(h.t, 4.2f), up = Mathf.Clamp01((u - 1.0f) / 0.25f) * Mathf.Clamp01((3.1f - u) / 0.18f); wob = u < 0.9f ? Mathf.Sin(h.t * 34f) * 4.5f * Mathf.Sin(u / 0.9f * Mathf.PI) : 0f; if (u < dt && far < 16f) fx.Play("Wind", 0.25f, 0.5f); h.eyes.gameObject.SetActive(up > 0.02f); float to = Bearing(h.pos, me), look = 9f * Mathf.Sin(h.t * 2.6f); h.eyes.SetPositionAndRotation(h.pos + Vector3.up * ((1.02f + 0.24f * up) * h.size) + Dir_(to) * 0.40f * h.size, Quaternion.Euler(0f, to + 180f + look, 0f));
                }
                h.view.rotation = Quaternion.Euler(wob * 0.5f, h.yaw, wob); if (foot && mode == Mode.Walk && walk.OnGround && far < h.deck.a + 0.05f && Mathf.Abs(me.y - h.deck.y) < 0.12f) { BreakHeap(h); walk.Launch(5.5f); }
            }
            if (castleChest == null) return; bool shut = !castleGot; castleGlow.enabled = shut && (me - castleTop).sqrMagnitude < 70f * 70f; if (castleGlow.enabled) { castleGlow.transform.rotation = cam.transform.rotation; LevelFx.SetGlow(castleGlow, Gold * (0.36f + 0.14f * Mathf.Sin(Time.time * 2.4f))); if (Mathf.Repeat(Time.time, 0.7f) < dt) fx.Mote(castleTop + new Vector3(Random.Range(-0.7f, 0.7f), 0.9f, Random.Range(-0.7f, 0.7f)), Vector3.up * 0.9f, Gold, 0.3f, 1.1f); }
            if (!shut) { if (castleLidT < 1.2f) { castleLidT += dt; float k = Mathf.Clamp01(castleLidT / 0.45f); castleLid.localRotation = Quaternion.Euler(105f * (1f - (1f - k) * (1f - k)) + Mathf.Sin(Mathf.Clamp01(castleLidT - 0.45f) * 14f) * 6f * Mathf.Clamp01(1.2f - castleLidT), 0f, 0f); } return; }
            if (!foot || mode != Mode.Walk || !walk.OnGround || me.y < castleTop.y - 0.3f || Vector2.Distance(new Vector2(me.x, me.z), new Vector2(castleTop.x, castleTop.z)) > 1.9f) return;
            castleGot = true; castleLidT = 0f; bool first = (save.beach & BeachChest) == 0; fx.Play("Crack", 0.7f); fx.Play("MothGold", 0.9f); fx.Burst(castleTop + Vector3.up, Gold, first ? 70 : 24, 5f, 0.4f, 1.1f); Moths(first ? ChestFirst : ChestAgain, castleTop + Vector3.up * 1.2f); if (!first) return;
            save.beach |= BeachChest; if (hearts < maxHearts || halfGone) { hearts = maxHearts; halfGone = false; heartShake = 0.4f; } Big("Treasure!"); fx.Play("Star", 0.8f); nyxRig?.Face("Happy", 2f); Say("Nyx", "Of course you climbed it."); Say("Flex", "There was a flag."); GameState.Save();
        }

        // ---------------------------------------------------------------- the open world

        readonly List<RealmLayout.Deck> rimDecks = new List<RealmLayout.Deck>(); bool rimOn, polesDone;
        /// <summary>The boulders round the giant's pool are solid as long as they are there; so are the frogs' cages.</summary>
        void StepSolidThings()
        {
            if (!polesDone) { polesDone = true; if (map.props != null) foreach (var p in map.props) if (p.name.StartsWith("Umbrella")) Block(new Vector3(p.x, land.Height(p.x, p.z), p.z), 0.18f, 3f, 1f, true); }
            foreach (var p in prisoners) Stand(p, p.cage != null && p.state == 0, "Cage", p.pos, 0f, 1.0f); if (handSleeps == null) return; bool on = handSleeps.gameObject.activeSelf; if (on == rimOn) return; rimOn = on;
            if (rimDecks.Count == 0) foreach (Transform b in handSleeps) if (b.name.StartsWith("Boulder")) { Vector3 at = b.position; rimDecks.Add(new RealmLayout.Deck { kind = "disc", x = at.x, z = at.z, y = at.y + 2.3f, y2 = at.y + 2.3f, a = 1.65f, b = 1.65f, thick = 3f }); } foreach (var d in rimDecks) if (on) solids.Add(d); else solids.Remove(d);
        }
    }
}
