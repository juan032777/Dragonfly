using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Eight weapons nobody can miss: Nyx brings the Spark Pistol in the first minute, every beaten alien leaves its gun, special ones come from the big
    /// adventures, and every kind found once hangs on the rack in the frog village. Also what the bubble, acorn and storm guns do.
    /// </summary>
    public partial class RealmLevel
    {
        /// <summary>The guns he owns are in the game's main save, so they go with him to every world. Older saves kept them in this realm.</summary>
        GunSave Owned { get { var o = GameState.Data.guns; if (!o.moved) { o.moved = true; if (save.gunsKnown != 0 || save.gun0 >= 0 || save.gun1 >= 0) { o.known |= save.gunsKnown; o.gun0 = save.gun0; o.gun1 = save.gun1; o.ammo0 = save.ammo0; o.ammo1 = save.ammo1; } GameState.MarkDirty(); } return o; } }
        bool Knows_(Gun g) => (Owned.known & 1 << (int)g) != 0;
        void Know(Gun g) { if (g <= Gun.Cannon || Knows_(g)) return; Owned.known |= 1 << (int)g; var b = GameState.Data.bag; b.Add(b.weapons, GunInfo.Of(g).name); GameState.MarkDirty(); }

        Transform rack; Vector3 rackAt; float rackYaw; readonly List<Pick> racked = new List<Pick>(); bool toldRack; float giftWait = 22f;
        static readonly Gun[] RackOrder = { Gun.Spark, Gun.Hornet, Gun.GreyBlaster, Gun.GreyRifle, Gun.Comet, Gun.GreyLance, Gun.Bubble, Gun.Acorn, Gun.Storm };
        void SetUpWeapons()
        {
            for (int i = 0; i < 2; i++) if (arms.slot[i] != Gun.None) Know(arms.slot[i]); rackAt = FlatNear(new Vector3(-98f, land.Height(-98f, -470f), -470f), 12f, 22f, new Vector3(-108f, 0f, -487f)); rackYaw = Bearing(rackAt, new Vector3(-98f, 0f, -474f)); rack = new GameObject("Weapon rack").transform; rack.SetParent(transform, false); rack.SetPositionAndRotation(rackAt, Quaternion.Euler(0f, rackYaw, 0f)); Part("GunRack", rack, Vector3.zero);
            SetUpRackSign(); solids.Add(new RealmLayout.Deck { kind = "box", x = rackAt.x, z = rackAt.z, y = rackAt.y + 1.6f, y2 = rackAt.y + 1.6f, a = 3.4f, b = 0.35f, yaw = rackYaw, thick = 2f });
            for (int i = 0; i < RackOrder.Length; i++) { var p = Drop(PickKind.Gun, RackOrder[i], GunInfo.Of(RackOrder[i]).load * 2, rackAt + Quaternion.Euler(0f, rackYaw, 0f) * new Vector3(-2.8f + i * 0.7f, 1f, 0.75f)); p.spot = p.rack = true; p.home = p.pos; p.gone = true; p.view.gameObject.SetActive(false); racked.Add(p); }
        }
        void StepWeapons(float dt)
        {
            bool foot = mode == Mode.Walk; Vector3 me = Me; float d = Vector3.Distance(me, rackAt); StepRack(dt, d); if (d < 80f) foreach (var p in racked) { bool want = Knows_(p.gun) && !arms.Holds(p.gun) && (!p.gone || d > 5f); if (p.gone && want) { p.gone = false; p.pos = p.home; p.t = 1f; p.ammo = GunInfo.Of(p.gun).load * 2; p.view.gameObject.SetActive(true); } else if (!p.gone && !want && !p.carried) { p.gone = true; p.view.gameObject.SetActive(false); } p.post.enabled = false; }
            if (d < 9f && foot && !toldRack && Owned.known != 0) { toldRack = true; tip = "The village weapon rack: every gun you find hangs here for good"; tipT = 6f; }
            // Presents, brought by Nyx: the pistol in the first minute, and the special guns after their adventures.
            giftWait -= dt; if (giftWait > 0f || !foot || job != Job.None || Talking || Seated || fightT > 0f || nyxDizzy > 0f || !introDone) return; giftWait = 2f; Gun g = !save.gunGift && !Knows_(Gun.Spark) ? Gun.Spark : save.welcomed && !welcomeMore && !Knows_(Gun.Hornet) && picks.Find(q => q.gun == Gun.Hornet && q.kind == PickKind.Gun && !q.rack) == null ? Gun.Hornet : save.thunder && !Knows_(Gun.Storm) ? Gun.Storm : Did(Big_.Frog) && !Knows_(Gun.Bubble) ? Gun.Bubble : (Did(Big_.Glide) || Did(Big_.Egg)) && !Knows_(Gun.Acorn) ? Gun.Acorn : Gun.None; if (g == Gun.None) return;
            if (g == Gun.Spark) { save.gunGift = true; Say("Nyx", "Look what I found! It's a bit sparky."); } else if (g == Gun.Hornet) Say("Nyx", "It buzzes. It bit me. It's yours."); else Toast(g == Gun.Storm ? "A piece of the storm: the Storm Cannon!" : g == Gun.Bubble ? "The frogs' Bubble Blaster!" : "The owls' Acorn Launcher!"); Know(g); jobPick = Drop(PickKind.Gun, g, GunInfo.Of(g).load * 3, nyxView.position + Vector3.up * 2f); jobPick.carried = true; jobPick.post.enabled = false; job = Job.Bring; jobT = 0f; fx.Play("Chime", 0.9f);
        }
        /// <summary>A beaten alien's gun stays on the ground with a light on it. Never more than six lie about.</summary>
        void LeaveGun(Gun g, Vector3 at) { int n = 0; Pick old = null; foreach (var p in picks) if (p.kind == PickKind.Gun && !p.spot && !p.carried) { n++; if (old == null || p.t > old.t) old = p; } if (n >= 6) Remove(old); if (arms.Holds(g)) return; if (picks.Exists(q => q.kind == PickKind.Gun && q.gun == g && !q.gone && (q.pos - at).sqrMagnitude < 900f)) return; Drop(PickKind.Gun, g, GunInfo.Of(g).load, at); }

        // ---------------------------------------------------------------- bubbles, acorns, lightning

        class Bub { public Vector3 pos, vel; public Grey who; public float t; public bool hurt, free; public Transform view; } readonly List<Bub> bubs = new List<Bub>(); class Nut { public Vector3 pos, vel; public float t, power, fair; public int hops; public Transform view; } readonly List<Nut> nuts = new List<Nut>(); LineRenderer[] jolts; float joltT; static readonly Color Soap = new Color(0.7f, 0.95f, 1f);
        /// <summary>The three guns that don't shoot plain bolts. True if this was one of them.</summary>
        bool Special(Gun g, Vector3 at, bool foot, bool outfit = false)
        {
            if (g != Gun.Bubble && g != Gun.Acorn && g != Gun.Storm) return false; Vector3 from = at + aimDir * (foot ? 0.9f : 1.8f); var info = GunInfo.Of(g); float hard = outfit ? 0.67f : 1f; fx.Play(info.sound, info.loud, 0.12f); Recoil(info, 0, from); float extra = foot ? 0f : sim.Speed;
            if (g == Gun.Bubble) { var b = new Bub { pos = from, vel = aimDir * (24f + extra), free = foot && (aimGrey == null || (aimGrey.Chest - at).sqrMagnitude > 170f) && (aimBeast == null || (aimBeast.Mid - at).sqrMagnitude > 170f) && (aimMark == null || (aimMark.pos - at).sqrMagnitude > 170f), view = Piece("Bubble", Hub.HubArt.LowSphere(14, 10), glass) }; b.view.localScale = Vector3.one * 0.7f; bubs.Add(b); }
            else if (g == Gun.Acorn) { var n = new Nut { power = info.power * hard, fair = bossK, pos = from, vel = aimDir * (23f + extra) + Vector3.up * 4.5f, view = new GameObject("Acorn shot").transform }; n.view.SetParent(transform, false); Part("CaveBoulder", n.view, Vector3.zero, 0.26f); nuts.Add(n); }
            else
            {
                if (jolts == null) { jolts = Bolts(6); foreach (var l in jolts) Fade(l, 0f, Volt); } joltT = 0.22f; int k = 0; Vector3 was = from; var hit = new HashSet<object>(); Vector3 aim = aimGrey != null ? aimGrey.Chest : aimBeast != null ? aimBeast.Mid : aimBird ? BirdChest : aimShip ? cargoAt : aimMark != null ? aimMark.pos : from + aimDir * 22f;
                void Leap(Vector3 to) { Zigzag(jolts[k], was, to, 9, 0.7f, 0.5f, 0.13f); k++; was = to; fx.Burst(to, Volt, 10, 4f, 0.3f, 0.35f); }
                Leap(aim); if (aimGrey != null) { hit.Add(aimGrey); HitGrey(aimGrey, info.power * hard, aimDir, aim, true); } else if (aimBeast != null) { hit.Add(aimBeast); HitBeast(aimBeast, info.power * hard, aimDir); } else if (aimBird) { HitBird(info.power * hard, aim); return true; } else if (aimShip) { HitShip(info.power * hard, aim); return true; } else { hitGun = Gun.Storm; HitMark(aim, info.power * hard, aimDir, false); foreach (var q in breaks) if (!q.item.gone && (q.mid - aim).sqrMagnitude < 2f) { BreakOpen(q); break; } hitGun = Gun.None; }
                while (k < 5) { Grey next = null; Beast nb = null; float best = 10f; foreach (var q in greys.all) if (q.Alive && !hit.Contains(q)) { float m = Vector3.Distance(q.Chest, was); if (m < best) { best = m; next = q; } } foreach (var q in beasts) if (!hit.Contains(q)) { float m = Vector3.Distance(q.Mid, was); if (m < best) { best = m; nb = q; next = null; } } if (next == null && nb == null) break; if (nb != null) { hit.Add(nb); Leap(nb.Mid); HitBeast(nb, info.jump * hard, Vector3.up); } else { hit.Add(next); Leap(next.Chest); HitGrey(next, info.jump * hard, Vector3.up, next.Chest, true); if (next.Alive) greys.Stun(next, 0.5f); } }
            }
            return true;
        }
        int bitsToAmmo;
        /// <summary>Every few beaten creatures fill up a gun by themselves: in the levels no alien drops anything.</summary>
        void AmmoBit(Vector3 at) { if (!arms.NeedsAmmo || ++bitsToAmmo < 3) return; bitsToAmmo = 0; if (!arms.Reload()) return; fx.Play("Reload", 0.5f); fx.Burst(at, new Color(0.7f, 1f, 1f), 12, 2.4f, 0.28f, 0.45f); if (toastT <= 0f) Toast("Ammo"); if (arms.Pair) LightLoad(); SaveGuns(); }
        void StepSpecials(float dt)
        {
            if (joltT > 0f && jolts != null) { joltT -= dt; float a = Mathf.Clamp01(joltT * 6f); foreach (var l in jolts) if (l.enabled || a <= 0f) Fade(l, a, Volt); if (joltT <= 0f) foreach (var l in jolts) { Fade(l, 0f, Volt); } }
            for (int i = nuts.Count - 1; i >= 0; i--)
            {
                var n = nuts[i]; n.t += dt; bossK = n.fair; hitGun = Gun.Acorn; n.vel.y -= 20f * dt; Vector3 p = n.pos + n.vel * dt; bool bang = n.t > 2.4f || NearFoe(p, 1.1f, null) || HitMark(p, n.power, n.vel, false) || InBird(p); float y = Mathf.Max(solids.Floor(p.x, p.z, n.pos.y + 0.3f), 0f) + 0.2f; if (p.y < y) { p.y = y; if (++n.hops > 2) bang = true; n.vel = new Vector3(n.vel.x * 0.72f, Mathf.Abs(n.vel.y) * 0.62f, n.vel.z * 0.72f); fx.Play("Ting", 0.4f, 0.2f); } else if (solids.Inside(p, 0.25f)) { n.vel = new Vector3(-n.vel.x, n.vel.y, -n.vel.z) * 0.5f; p = n.pos; if (++n.hops > 2) bang = true; } n.pos = p; n.view.position = p; n.view.Rotate(500f * dt, 80f * dt, 0f); if (!bang) continue; if (InBird(p)) HitBird(n.power, p); Bang(p, n.power, 3.6f, null); foreach (var q in breaks) if (!q.item.gone && (q.mid - p).sqrMagnitude < 10f) BreakOpen(q); foreach (var q in secrets) if (q.kind == Riddle.Rock && q.state == 0 && Near_(q) && (q.mark.pos - p).sqrMagnitude < 9f) HitSecret(q, n.power, n.vel); hitGun = Gun.None; fx.Burst(p, new Color(0.9f, 0.62f, 0.3f), 34, 7f, 0.35f, 0.6f); Destroy(n.view.gameObject); nuts.RemoveAt(i);
            }
            bossK = 1f; hitGun = Gun.None; for (int i = bubs.Count - 1; i >= 0; i--)
            {
                var b = bubs[i]; b.t += dt; if (b.who == null) { b.vel = Vector3.MoveTowards(b.vel, b.vel.normalized * 6f, 22f * dt); b.pos += b.vel * dt; foreach (var g in greys.all) if (g.Alive && (g.Chest - b.pos).sqrMagnitude < 2.4f && !bubs.Exists(q => q.who == g)) { b.who = g; b.t = 0f; fx.Play("Pop", 0.7f, 0.1f); greys.Wake(g.group); if (g.HasShield) greys.PullShield(g); break; } for (int q = beasts.Count - 1; q >= 0 && b.who == null; q--) if ((beasts[q].Mid - b.pos).sqrMagnitude < 2.2f) { HitBeast(beasts[q], 2f, b.vel); b.t = 9f; b.hurt = true; break; } hitGun = Gun.Bubble; if (b.who == null && HitMark(b.pos, 0.5f, b.vel, false)) { b.t = 9f; b.hurt = true; } hitGun = Gun.None; b.view.position = b.pos; b.view.localScale = Vector3.one * Mathf.Lerp(0.5f, 1.1f, b.t); if (b.t > (b.free ? 0.36f : 1.8f) || solids.Inside(b.pos, 0.3f)) { if (RestBubble(b)) bubs.RemoveAt(i); else Burst(b, false); } continue; }
                if (!b.who.Alive) { Burst(b, false); continue; } greys.Stun(b.who, 0.4f); b.who.pos += new Vector3(Mathf.Sin(b.t * 1.7f), 1.05f, Mathf.Cos(b.t * 1.3f)) * dt * 0.8f; b.who.yaw += 80f * dt; b.pos = b.who.Chest; b.view.position = b.pos; b.view.localScale = Vector3.one * (2.5f + 0.1f * Mathf.Sin(b.t * 7f)); if ((b.pos - Me - Vector3.up * 0.8f).magnitude < (mode == Mode.Fly ? 3f : 2.1f) || b.t > 5.5f) Burst(b, true);
            }
            void Burst(Bub b, bool hurt) { fx.Play("Pop", 0.9f, 0.15f); fx.Burst(b.pos, Soap, 30, 5f, 0.3f, 0.5f); Destroy(b.view.gameObject); bubs.Remove(b); if (hurt && b.who != null && b.who.Alive) HitGrey(b.who, GunInfo.Of(Gun.Bubble).power, Vector3.up, b.pos, true); }
        }

        Vector2 BagAt => PauseAt + new Vector2(Wide ? -64f : 0f, Wide ? 0f : 66f);
        void OpenBag() { paused = true; settings = false; tab = 3; if (bagPage > 1) bagPage = 0; fx.Play("Pop", 0.4f); }

        /// <summary>What he owns in this realm is also in the game's one shared bag, for the other worlds and levels to ask for.</summary>
        void FillBag() { var b = GameState.Data.bag; void K(bool has, string id) { if (has) b.Add(b.keys, id); } K(save.beam, "Tractor Beam"); K(GoalDone(Frogs), "Frog choir's lullaby"); K(GoalDone(Race), "Sky feather"); K(save.thunder, "Storm feather"); K(save.shell, "Siren's shell"); K(Did(Big_.Frog), "Frog whistle"); K(Did(Big_.Giant), "Moon Shot"); K(Did(Big_.Glide), "Glide"); if (save.pearl) b.Add(b.treasures, "Moon Pearl"); if (save.page) b.Add(b.treasures, "Sketchbook page"); if (save.lunch) b.Add(b.treasures, "Alien lunch"); }
    }
}
