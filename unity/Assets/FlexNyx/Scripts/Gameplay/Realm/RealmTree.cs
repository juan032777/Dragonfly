using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The Giant Tree on foot: mossy ledges wind up round the trunk from nest to nest, with a hole through the trunk on the way, gusts of wind and owlets who
    /// roll acorns down. A fallen egg waits in the third nest; carried to the top nest unhurt it hatches, and Gerald's little sister rides on Flex's
    /// shoulder until he brings her home. From the top there is one way down: jump. That is how Flex learns to glide (hold JUMP in the air).
    /// </summary>
    public partial class RealmLevel
    {
        static readonly Vector3 Tree = new Vector3(-292f, 109.4f, 357f); readonly List<Ledge> branch = new List<Ledge>(); int treeAt = -1, treeTop; bool treeFoot, toldTree, toldTop, leaping, onTop; float acornWait = 3f, gustT = -5f, gustSide = 1f; class Acorn { public Vector3 pos; public float vy, warn, floor; public Transform view, ring; } readonly List<Acorn> acorns = new List<Acorn>();
        enum Egg_ { Nest, Carried, Hatch, Baby, Home } Egg_ egg; Transform eggView; OwletView baby; float eggT; Vector3 eggHome, topNest; Vector3 knotLow, knotHigh; float knotLowYaw, knotHighYaw;

        void SetUpTree()
        {
            float[] ang = { -178f, 20f, 140f, 255f, 330f, 440f }, y = { 109.4f, 128.58f, 141.63f, 153.58f, 165.55f, 184.82f };
            for (int k = 0; k < 5; k++)
            {
                int n = Mathf.CeilToInt((y[k + 1] - y[k]) / 1.85f); for (int i = k == 0 ? 0 : 1; i < n; i++) { float u = i / (float)n, a = Mathf.Lerp(ang[k], ang[k + 1], u), h = Mathf.Lerp(y[k], y[k + 1], u) + (k == 0 && i == 0 ? 0.6f : 0f), r = h > 175f ? 7.0f : 10.5f; AddBranch(Tree + Dir_(a) * r + Vector3.up * (h - Tree.y), a, i % 2 == 0 ? 1.55f : 1.35f); }
                Vector3 nest = k == 0 ? new Vector3(5.1f, 128.58f, 14.1f) : k == 1 ? new Vector3(10.3f, 141.63f, -12.3f) : k == 2 ? new Vector3(-14.5f, 153.58f, -3.9f) : k == 3 ? new Vector3(-7f, 165.55f, 12.1f) : new Vector3(9.9f, 184.82f, 1.7f); nest += new Vector3(Tree.x, 0f, Tree.z); branch.Add(new Ledge { at = nest }); if (k == 2) eggHome = nest + new Vector3(0.8f, 0.15f, 0.8f); if (k == 4) topNest = nest;
            }
            treeTop = branch.Count - 1; egg = Did(Big_.Egg) ? Egg_.Home : Egg_.Nest; if (egg == Egg_.Nest) { eggView = new GameObject("Owl egg").transform; eggView.SetParent(transform, false); eggView.position = eggHome; Part("OwlEgg", eggView, Vector3.zero, 0.95f); }
            // The way through the trunk: in at one side, out higher up at the other.
            Ledge lo = branch.Find(l => l.at.y > 133f), hi = branch.Find(l => l.at.y > 145f); knotLow = Hole(lo, out knotLowYaw); knotHigh = Hole(hi, out knotHighYaw);
            Vector3 Hole(Ledge l, out float yaw) { yaw = Bearing(Tree, l.at); var p = Tree + Dir_(yaw) * 8.95f; p.y = l.at.y - 0.1f; Spawn("Knot", p, Quaternion.Euler(0f, yaw, 0f), 1.0f); return l.at; }
        }
        void AddBranch(Vector3 at, float yaw, float r) { var l = new Ledge { at = at, view = Spawn("Perch", at, Quaternion.Euler(0f, yaw, 0f), r / 1.35f)?.transform, deck = new RealmLayout.Deck { kind = "disc", x = at.x, z = at.z, y = at.y, y2 = at.y, a = r, b = r, thick = 0.4f } }; solids.Add(l.deck); branch.Add(l); }

        void StepTree(float dt)
        {
            Vector3 me = Me; float d = new Vector2(me.x - Tree.x, me.z - Tree.z).magnitude; bool foot = mode == Mode.Walk; if (egg == Egg_.Baby) StepBaby(dt); if (d > 90f && !leaping) { if (egg == Egg_.Carried) EggBack(null); treeAt = -1; treeFoot = false; return; }
            if (leaping) { if (foot && !walk.OnGround) { if (walk.Gliding) { leaping = false; } return; } leaping = false; }
            if (mode == Mode.Fly || mode == Mode.Mounting) { treeFoot = false; treeAt = -1; if (egg == Egg_.Carried) EggBack("The egg stays in the tree. It's too fragile to fly with"); return; } if (!foot) return;
            if (d < 22f && me.y < 113f && walk.OnGround) { treeFoot = true; if (d < 17f && !toldTree) { toldTree = true; Say("Nyx", "There's a way up round the trunk. Want a lift?"); Say("Flex", "No. This one I climb."); } }
            for (int i = 0; i < branch.Count; i++) if (walk.OnGround && Mathf.Abs(walk.Position.y - branch[i].at.y) < 0.8f && Vector2.Distance(new Vector2(me.x, me.z), new Vector2(branch[i].at.x, branch[i].at.z)) < (branch[i].deck == null ? 5f : 1.8f)) treeAt = i;
            bool climbs = treeAt >= 0 && me.y > 111f; onTop = treeAt == treeTop && walk.OnGround; if (climbs && walk.Position.y < branch[treeAt].at.y - 7f && walk.VY < -9f && !(Did(Big_.Glide) && input.Main)) { if (treeAt == treeTop && !Did(Big_.Glide) && treeFoot) { LearnGlide(); return; } fx.Play("Flap", 0.9f); if (egg == Egg_.Carried) EggBack(null); StartRescue(branch[treeAt].at + Vector3.up * 0.1f); Toast("Nyx puts you back"); return; }
            if (onTop && !toldTop) { toldTop = true; Moths(20, me + Vector3.up); if (!treeFoot && !Did(Big_.Glide)) { Say("Nyx", "What a view. But it's only brave if you climb up on your own feet."); toldTop = false; onTop = false; treeAt = -1; } else if (!Did(Big_.Glide)) { Big("The top of the world"); Say("Flex", "There's no way down."); Say("Nyx", "There's one. You have wings under that armour, you know."); tip = "Run and jump off the edge"; tipT = 7f; } }
            if (climbs && !onTop) { StepAcorns(dt, me); if (me.y > 150f) { gustT += dt; if (gustT > 7f) { gustT = -1.3f; gustSide = -gustSide; fx.Play("Wind", 0.7f); Toast("A gust of wind!"); } if (gustT > -1f && gustT < 0f) { Vector3 o = me - Tree; o.y = 0f; Vector3 s = Vector3.Cross(Vector3.up, o.normalized) * gustSide; walk.Velocity += new Vector2(s.x, s.z) * (walk.OnGround ? 26f : 15f) * dt; if (Mathf.Repeat(Time.time, 0.05f) < dt) fx.Mote(me + Random.insideUnitSphere * 3f - s * 4f, s * 11f, Color.white, 0.18f, 0.6f); } } } else ClearAcorns();
            // Through the trunk.
            if (walk.OnGround && inBlack == null && input.Steer.y > 0.3f) { bool a = Vector3.Distance(me, knotLow) < 2f && Mathf.Abs(Mathf.DeltaAngle(walk.Yaw, knotLowYaw + 180f)) < 50f, b = Vector3.Distance(me, knotHigh) < 2f && Mathf.Abs(Mathf.DeltaAngle(walk.Yaw, knotHighYaw + 180f)) < 50f; if (a || b) { var to_ = a ? knotHigh : knotLow; float yaw = a ? knotHighYaw : knotLowYaw; fx.Play("Whoosh", 0.5f); Through(() => { StandAt(to_ + Vector3.up * 0.1f, yaw + 90f); if (a) Toast("Through the trunk and out the other side"); }); } }
            // The egg.
            eggT += dt; if (egg == Egg_.Nest) { eggView.localRotation = Quaternion.Euler(0f, 0f, 6f * Mathf.Sin(Time.time * 3f)); if (Vector3.Distance(me, eggHome) < 2.3f) { egg = Egg_.Carried; fx.Play("Chime", 0.8f); fx.Play("Hoot", 0.4f); Big("An owl egg!"); Say("Nyx", "It must have fallen. The nest at the very top is hers. Careful with it!"); hurtSeen = save.heartsLost; } }
            else if (egg == Egg_.Carried) { eggView.SetPositionAndRotation(walk.Position + Quaternion.Euler(0f, bodyYaw, 0f) * new Vector3(0f, 1.75f, 0f), Quaternion.Euler(0f, bodyYaw, 5f * Mathf.Sin(Time.time * 5f))); if (save.heartsLost != hurtSeen) { EggBack("The egg slipped! It rolled back to the nest"); return; } if (onTop) { egg = Egg_.Hatch; eggT = 0f; eggView.position = topNest + Vector3.up * 0.2f; fx.Play("Crack", 0.5f); } }
            else if (egg == Egg_.Hatch) { eggView.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(eggT * 26f) * 12f); if (Mathf.Repeat(eggT, 0.7f) < dt) fx.Play("Crack", 0.5f, 0.2f); if (eggT > 2.1f) { fx.Play("Shatter", 0.6f); fx.Play("Hoot", 0.9f); fx.Burst(eggView.position + Vector3.up * 0.6f, new Color(1f, 0.96f, 0.86f), 60, 5f, 0.35f, 1f); Destroy(eggView.gameObject); egg = Egg_.Baby; eggT = 0f; baby = new OwletView(transform, true, fx); Big("Hello!"); Say("Flex", "She thinks I'm her mum."); Say("Nyx", "She has Tumble's eyes. Let's take her home to the village."); Done(Big_.Egg); save.golden++; } }
        }
        int hurtSeen; void EggBack(string why) { egg = Egg_.Nest; eggView.position = eggHome; fx.Play("Pop", 0.5f); if (why != null) Toast(why); }
        /// <summary>The baby owl sits on his shoulder until they reach the village.</summary>
        void StepBaby(float dt)
        {
            eggT += dt; if (baby == null) return; bool foot = mode == Mode.Walk; Vector3 at = foot ? walk.Position + Quaternion.Euler(0f, bodyYaw, 0f) * new Vector3(0.36f, 1.3f, -0.05f) : Me + Quaternion.Euler(0f, sim.Yaw, 0f) * new Vector3(0.35f, 1.25f, 0.1f); float yaw = foot ? bodyYaw : sim.Yaw; baby.Pose(at, 0.32f, 0f, 0f, Mathf.Abs(Mathf.Sin(eggT * 5f)) * 25f, 1f + 0.04f * Mathf.Sin(eggT * 7f)); baby.root.rotation = Quaternion.Euler(0f, yaw + 180f, 8f * Mathf.Sin(eggT * 2.3f)); if (Mathf.Repeat(eggT, 6f) < dt) fx.Play("Hoot", 0.35f, 0.3f);
            if (Vector3.Distance(Me, new Vector3(-98f, 8f, -470f)) > 32f) return; egg = Egg_.Home; Destroy(baby.root.gameObject); baby = null; fx.Play("Hoot", 0.8f); fx.Play("Star", 0.8f); fx.Burst(Me + Vector3.up, Gold, 40, 5f, 0.3f, 1f); Moths(40, Me + Vector3.up); Toast("She's home. Tumble is a big brother now"); GameState.Save();
        }

        void LearnGlide() { Done(Big_.Glide); leaping = true; walk.glide = walk.force = true; treeAt = -1; walk.VY = -2f; if (egg == Egg_.Carried) EggBack(null); fx.Play("Flap", 1f); fx.Play("LevelClear", 1f); fx.PlayMusic("Infinite", 0.6f); glideSong = 14f; fx.Burst(walk.Position, Gold, 60, 6f, 0.4f, 1.2f); Big("Flex can glide!"); tip = "Hold JUMP in the air to glide"; tipT = 9f; Say("Flex", "I'M FLYING! NYX! LOOK!"); Say("Nyx", "I'm looking. I'm so proud I could burst."); }
        float glideSong;

        void StepAcorns(float dt, Vector3 me)
        {
            acornWait -= dt; if (acornWait <= 0f && walk.OnGround && treeAt > 3) { acornWait = Random.Range(2.6f, 4f) * Difficulty.Room; int i = Mathf.Min(treeAt + (input.Steer.magnitude > 0.3f ? 1 : 0), branch.Count - 1); if (branch[i].deck != null) { var at = branch[i].at; var a = new Acorn { pos = at + Vector3.up * 15f, floor = at.y, warn = 1f, view = new GameObject("Acorn").transform, ring = Quad("Acorn shadow", 2.6f, new Material(shadow.GetComponent<Renderer>().sharedMaterial) { color = new Color(1f, 0.35f, 0.2f, 0.55f) }) }; a.view.SetParent(transform, false); Part("CaveBoulder", a.view, Vector3.zero, 0.75f); a.view.localScale = new Vector3(1f, 1.25f, 1f); a.ring.position = at + Vector3.up * 0.08f; acorns.Add(a); fx.Play("Hoot", 0.5f, 0.2f); } }
            for (int i = acorns.Count - 1; i >= 0; i--) { var a = acorns[i]; a.warn -= dt; if (a.warn > 0f) { a.view.position = a.pos + Random.insideUnitSphere * 0.05f; continue; } a.vy -= 26f * dt; a.pos.y += a.vy * dt; a.view.position = a.pos; a.view.Rotate(300f * dt, 0f, 0f); if ((a.pos - me - Vector3.up * 0.8f).magnitude < 1.25f && !noHurt) { Hurt("Acorn!"); a.pos.y = -99f; } if (a.pos.y > a.floor) continue; if (a.pos.y > 0f) { fx.Play("Crack", 0.5f, 0.2f); fx.Burst(new Vector3(a.pos.x, a.floor + 0.3f, a.pos.z), new Color(0.75f, 0.5f, 0.28f), 16, 4f, 0.25f, 0.5f); } Destroy(a.view.gameObject); Destroy(a.ring.gameObject); acorns.RemoveAt(i); }
        }
        void ClearAcorns() { foreach (var a in acorns) { Destroy(a.view.gameObject); Destroy(a.ring.gameObject); } acorns.Clear(); }
    }
}
