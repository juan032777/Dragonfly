using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Eight weapons nobody can miss: Nyx brings the Spark Pistol in the first minute, every beaten alien leaves its gun, special ones come from the big
    /// adventures, and every kind found once hangs on the rack in the frog village. Also what the bubble, acorn and storm guns do, and the four power-ups
    /// (Lightning Jar, slow time, ghost, magnet) with their one button.
    /// </summary>
    public partial class RealmLevel
    {
        bool Knows_(Gun g) => (save.gunsKnown & 1 << (int)g) != 0;
        void Know(Gun g) { if (g <= Gun.Cannon || Knows_(g)) return; save.gunsKnown |= 1 << (int)g; var b = GameState.Data.bag; b.Add(b.weapons, GunInfo.Of(g).name); GameState.MarkDirty(); }

        Transform rack; Vector3 rackAt; float rackYaw; readonly List<Pick> racked = new List<Pick>(); bool toldRack; float giftWait = 22f;
        static readonly Gun[] RackOrder = { Gun.Spark, Gun.GreyBlaster, Gun.GreyRifle, Gun.Comet, Gun.GreyLance, Gun.Bubble, Gun.Acorn, Gun.Storm };
        void SetUpWeapons()
        {
            for (int i = 0; i < 2; i++) if (arms.slot[i] != Gun.None) Know(arms.slot[i]); rackAt = FlatNear(new Vector3(-98f, land.Height(-98f, -470f), -470f), 12f, 22f, new Vector3(-108f, 0f, -487f)); rackYaw = Bearing(rackAt, new Vector3(-98f, 0f, -474f)); rack = new GameObject("Weapon rack").transform; rack.SetParent(transform, false); rack.SetPositionAndRotation(rackAt, Quaternion.Euler(0f, rackYaw, 0f)); Part("GunRack", rack, Vector3.zero);
            solids.Add(new RealmLayout.Deck { kind = "box", x = rackAt.x, z = rackAt.z, y = rackAt.y + 1.6f, y2 = rackAt.y + 1.6f, a = 3.4f, b = 0.35f, yaw = rackYaw, thick = 2f });
            for (int i = 0; i < 8; i++) { var p = Drop(PickKind.Gun, RackOrder[i], GunInfo.Of(RackOrder[i]).load * 2, rackAt + Quaternion.Euler(0f, rackYaw, 0f) * new Vector3(-2.8f + i * 0.8f, 1f, 0.75f)); p.spot = p.rack = true; p.home = p.pos; p.gone = true; p.view.gameObject.SetActive(false); racked.Add(p); }
        }
        void StepWeapons(float dt)
        {
            bool foot = mode == Mode.Walk; Vector3 me = Me; float d = Vector3.Distance(me, rackAt); if (d < 80f) foreach (var p in racked) { bool want = Knows_(p.gun) && !arms.Holds(p.gun) && (!p.gone || d > 5f); if (p.gone && want) { p.gone = false; p.pos = p.home; p.t = 1f; p.ammo = GunInfo.Of(p.gun).load * 2; p.view.gameObject.SetActive(true); } else if (!p.gone && !want && !p.carried) { p.gone = true; p.view.gameObject.SetActive(false); } p.post.enabled = false; }
            if (d < 9f && foot && !toldRack && save.gunsKnown != 0) { toldRack = true; tip = "The village weapon rack: every gun you find hangs here for good"; tipT = 6f; }
            // Presents, brought by Nyx: the pistol in the first minute, and the special guns after their adventures.
            giftWait -= dt; if (giftWait > 0f || !foot || job != Job.None || Talking || Seated || fightT > 0f || nyxDizzy > 0f || !introDone) return; giftWait = 2f; Gun g = !save.gunGift && !Knows_(Gun.Spark) ? Gun.Spark : save.thunder && !Knows_(Gun.Storm) ? Gun.Storm : Did(Big_.Frog) && !Knows_(Gun.Bubble) ? Gun.Bubble : (Did(Big_.Glide) || Did(Big_.Egg)) && !Knows_(Gun.Acorn) ? Gun.Acorn : Gun.None; if (g == Gun.None) return;
            if (g == Gun.Spark) { save.gunGift = true; Say("Nyx", "Look what I found! It's a bit sparky."); } else Toast(g == Gun.Storm ? "A piece of the storm: the Storm Cannon!" : g == Gun.Bubble ? "The frogs' Bubble Blaster!" : "The owls' Acorn Launcher!"); Know(g); jobPick = Drop(PickKind.Gun, g, GunInfo.Of(g).load * 3, nyxView.position + Vector3.up * 2f); jobPick.carried = true; jobPick.post.enabled = false; job = Job.Bring; jobT = 0f; fx.Play("Chime", 0.9f);
        }
        /// <summary>A beaten alien's gun stays on the ground with a light on it. Never more than six lie about.</summary>
        void LeaveGun(Gun g, Vector3 at) { int n = 0; Pick old = null; foreach (var p in picks) if (p.kind == PickKind.Gun && !p.spot && !p.carried) { n++; if (old == null || p.t > old.t) old = p; } if (n >= 6) Remove(old); if (arms.Holds(g)) { Drop(PickKind.Ammo, Gun.None, 0, at); return; } Drop(PickKind.Gun, g, GunInfo.Of(g).load, at); }

        // ---------------------------------------------------------------- bubbles, acorns, lightning

        class Bub { public Vector3 pos, vel; public Grey who; public float t; public Transform view; } readonly List<Bub> bubs = new List<Bub>(); class Nut { public Vector3 pos, vel; public float t; public int hops; public Transform view; } readonly List<Nut> nuts = new List<Nut>(); LineRenderer[] jolts; float joltT; static readonly Color Soap = new Color(0.7f, 0.95f, 1f);
        /// <summary>The three guns that don't shoot plain bolts. True if this was one of them.</summary>
        bool Special(Gun g, Vector3 at, bool foot)
        {
            if (g != Gun.Bubble && g != Gun.Acorn && g != Gun.Storm) return false; Vector3 from = at + aimDir * (foot ? 0.9f : 1.8f); kick = 1f; fx.Play(GunInfo.Of(g).sound, 0.7f, 0.12f); float extra = foot ? 0f : sim.Speed;
            if (g == Gun.Bubble) { var b = new Bub { pos = from, vel = aimDir * (24f + extra), view = Piece("Bubble", Hub.HubArt.LowSphere(14, 10), glass) }; b.view.localScale = Vector3.one * 0.7f; bubs.Add(b); }
            else if (g == Gun.Acorn) { var n = new Nut { pos = from, vel = aimDir * (23f + extra) + Vector3.up * 4.5f, view = new GameObject("Acorn shot").transform }; n.view.SetParent(transform, false); Part("CaveBoulder", n.view, Vector3.zero, 0.26f); nuts.Add(n); }
            else
            {
                if (jolts == null) { jolts = Bolts(6); foreach (var l in jolts) Fade(l, 0f, Volt); } joltT = 0.22f; int k = 0; Vector3 was = from; var hit = new HashSet<object>(); Vector3 aim = aimGrey != null ? aimGrey.Chest : aimBeast != null ? aimBeast.Mid : aimBird ? BirdChest : aimShip ? cargoAt : aimMark != null ? aimMark.pos : from + aimDir * 22f;
                void Leap(Vector3 to) { Zigzag(jolts[k], was, to, 9, 0.7f, 0.5f, 0.13f); k++; was = to; fx.Burst(to, Volt, 10, 4f, 0.3f, 0.35f); }
                Leap(aim); if (aimGrey != null) { hit.Add(aimGrey); HitGrey(aimGrey, 2.2f, aimDir, aim, true); } else if (aimBeast != null) { hit.Add(aimBeast); HitBeast(aimBeast, 2.2f, aimDir); } else if (aimBird) { HitBird(2.2f, aim); return true; } else if (aimShip) { HitShip(2.2f, aim); return true; } else { HitMark(aim, 2.2f, aimDir, false); foreach (var q in breaks) if (!q.item.gone && (q.mid - aim).sqrMagnitude < 2f) { BreakOpen(q); break; } }
                while (k < 5) { Grey next = null; Beast nb = null; float best = 10f; foreach (var q in greys.all) if (q.Alive && !hit.Contains(q)) { float m = Vector3.Distance(q.Chest, was); if (m < best) { best = m; next = q; } } foreach (var q in beasts) if (!hit.Contains(q)) { float m = Vector3.Distance(q.Mid, was); if (m < best) { best = m; nb = q; next = null; } } if (next == null && nb == null) break; if (nb != null) { hit.Add(nb); Leap(nb.Mid); HitBeast(nb, 1.6f, Vector3.up); } else { hit.Add(next); Leap(next.Chest); HitGrey(next, 1.6f, Vector3.up, next.Chest, true); if (next.Alive) greys.Stun(next, 0.5f); } }
            }
            return true;
        }
        void StepSpecials(float dt)
        {
            if (joltT > 0f && jolts != null) { joltT -= dt; float a = Mathf.Clamp01(joltT * 6f); foreach (var l in jolts) if (l.enabled || a <= 0f) Fade(l, a, Volt); if (joltT <= 0f) foreach (var l in jolts) { Fade(l, 0f, Volt); } }
            for (int i = nuts.Count - 1; i >= 0; i--)
            {
                var n = nuts[i]; n.t += dt; n.vel.y -= 20f * dt; Vector3 p = n.pos + n.vel * dt; bool bang = n.t > 2.4f || NearFoe(p, 1.1f, null) || HitMark(p, 4f, n.vel, false) || InBird(p); float y = Mathf.Max(solids.Floor(p.x, p.z, n.pos.y + 0.3f), 0f) + 0.2f; if (p.y < y) { p.y = y; if (++n.hops > 2) bang = true; n.vel = new Vector3(n.vel.x * 0.72f, Mathf.Abs(n.vel.y) * 0.62f, n.vel.z * 0.72f); fx.Play("Ting", 0.4f, 0.2f); } else if (solids.Inside(p, 0.25f)) { n.vel = new Vector3(-n.vel.x, n.vel.y, -n.vel.z) * 0.5f; p = n.pos; if (++n.hops > 2) bang = true; } n.pos = p; n.view.position = p; n.view.Rotate(500f * dt, 80f * dt, 0f); if (!bang) continue; if (InBird(p)) HitBird(4f, p); Bang(p, 4f, 3.6f, null); foreach (var q in breaks) if (!q.item.gone && (q.mid - p).sqrMagnitude < 7f) { BreakOpen(q); break; } fx.Burst(p, new Color(0.9f, 0.62f, 0.3f), 34, 7f, 0.35f, 0.6f); Destroy(n.view.gameObject); nuts.RemoveAt(i);
            }
            for (int i = bubs.Count - 1; i >= 0; i--)
            {
                var b = bubs[i]; b.t += dt; if (b.who == null) { b.vel = Vector3.MoveTowards(b.vel, b.vel.normalized * 6f, 22f * dt); b.pos += b.vel * dt; foreach (var g in greys.all) if (g.Alive && (g.Chest - b.pos).sqrMagnitude < 2.4f && !bubs.Exists(q => q.who == g)) { b.who = g; b.t = 0f; fx.Play("Pop", 0.7f, 0.1f); greys.Wake(g.group); if (g.HasShield) greys.PullShield(g); break; } for (int q = beasts.Count - 1; q >= 0 && b.who == null; q--) if ((beasts[q].Mid - b.pos).sqrMagnitude < 2.2f) { HitBeast(beasts[q], 2f, b.vel); b.t = 9f; break; } if (b.who == null && HitMark(b.pos, 0.5f, b.vel, false)) b.t = 9f; b.view.position = b.pos; b.view.localScale = Vector3.one * Mathf.Lerp(0.5f, 1.1f, b.t); if (b.t > 2.4f || solids.Inside(b.pos, 0.3f)) Burst(b, false); continue; }
                if (!b.who.Alive) { Burst(b, false); continue; } greys.Stun(b.who, 0.4f); b.who.pos += new Vector3(Mathf.Sin(b.t * 1.7f), 1.05f, Mathf.Cos(b.t * 1.3f)) * dt * 0.8f; b.who.yaw += 80f * dt; b.pos = b.who.Chest; b.view.position = b.pos; b.view.localScale = Vector3.one * (2.5f + 0.1f * Mathf.Sin(b.t * 7f)); if ((b.pos - Me - Vector3.up * 0.8f).magnitude < (mode == Mode.Fly ? 3f : 2.1f) || b.t > 5.5f) Burst(b, true);
            }
            void Burst(Bub b, bool hurt) { fx.Play("Pop", 0.9f, 0.15f); fx.Burst(b.pos, Soap, 30, 5f, 0.3f, 0.5f); Destroy(b.view.gameObject); bubs.Remove(b); if (hurt && b.who != null && b.who.Alive) HitGrey(b.who, 5f, Vector3.up, b.pos, true); }
        }

        // ---------------------------------------------------------------- power-ups: one button

        static readonly string[] ItemNames = { "Lightning Jar", "Slow time", "Ghost", "Magnet" }, ItemDoes = { "Nyx is Infinite for 20 seconds", "Everything slows down for 8 seconds", "Aliens can't see you for 10 seconds", "Moths and souls fly to you for 20 seconds" }; static readonly Color[] ItemColors = { new Color(0.95f, 0.72f, 0.15f), new Color(0.35f, 0.6f, 0.95f), new Color(0.62f, 0.5f, 0.85f), new Color(0.9f, 0.35f, 0.4f) };
        int ItemCount(int i) { var b = GameState.Data.boosts; return i == 0 ? b.infinite : i == 1 ? b.slowMo : i == 2 ? b.ghost : b.magnet; }
        void ItemAdd(int i, int n) { var b = GameState.Data.boosts; if (i == 0) b.infinite += n; else if (i == 1) b.slowMo += n; else if (i == 2) b.ghost += n; else b.magnet += n; GameState.MarkDirty(); }
        /// <summary>A power-up found in the world: goes into the bag and onto the item button.</summary>
        void GiveItem(int i) { ItemAdd(i, 1); save.itemPick = i; Toast($"{ItemNames[i]}! {ItemDoes[i]}"); if (!toldItem) { toldItem = true; tip = "Tap the round item button to use it, hold it to pick another"; tipT = 6f; } } bool toldItem;
        int itemOn = -1; float itemT; float ItemLong => itemOn == 1 ? 8f : itemOn == 2 ? 10f : 20f; bool Ghosted => itemOn == 2; bool Magnet => itemOn == 3; bool JarOn => itemOn == 0;
        bool ItemShown => !Seated && (mode == Mode.Walk || mode == Mode.Fly) && (itemOn >= 0 || ItemCount(0) + ItemCount(1) + ItemCount(2) + ItemCount(3) > 0); Vector2 ItemAt => new Vector2(W * 0.13f + 2f, H - (Wide ? 262f : 334f));
        void NextItem() { for (int k = 1; k <= 4; k++) { int i = (save.itemPick + k) % 4; if (ItemCount(i) > 0) { save.itemPick = i; fx.Play("GunFlip", 0.5f); Toast(ItemNames[i] + ": " + ItemDoes[i]); return; } } }
        float itemSwap;
        void StepItems(float dt)
        {
            if (itemOn >= 0)
            {
                itemT += itemOn == 1 ? Time.unscaledDeltaTime : dt; if (itemOn == 1 && !paused && !ringOpen && !bot) Time.timeScale = itemT < 7.6f ? 0.42f : 1f; if (JarOn) { if (mode != Mode.Fly || BirdFights || place != Place.Out || Racing) { EndItem(); return; } StepJar(dt); }
                if (Magnet) { Vector3 me = Me; for (int i = 0; i < moths.Count; i++) { var m = moths[i]; if (m.gone || Night || (m.pos - me).sqrMagnitude > 20f * 20f) continue; plants.Show(m, false); save.moths.Add(i); GameState.AddMoths(1); mothCount++; save.runMoths++; mothFlash = 1.4f; fx.Play("Moth", 0.6f, 0.1f); fx.Mote(m.pos, (me - m.pos) * 1.4f, new Color(0.85f, 0.75f, 1f), 0.6f, 0.7f); } for (int i = souls.Count - 1; i >= 0; i--) if ((souls[i].pos - me).sqrMagnitude < 24f * 24f) souls[i].pos = Vector3.MoveTowards(souls[i].pos, nyxView.position, 22f * dt); for (int i = souls.Count - 1; i >= 0; i--) if ((souls[i].pos - nyxView.position).sqrMagnitude < 3f) EatSoul(souls[i]); }
                if (itemT > ItemLong) EndItem();
            }
            if (!ItemShown) return; if (ItemCount(save.itemPick) <= 0 && itemOn < 0) NextItem(); if (input.ItemHeld > 0.32f && itemSwap <= 0f) { itemSwap = 0.7f; NextItem(); } if (itemSwap > 0f) itemSwap -= Time.unscaledDeltaTime; if (!input.ItemReleased || input.ItemHeld > 0.32f || itemOn >= 0) return; int pick = save.itemPick; if (ItemCount(pick) <= 0) return;
            if (Racing || place != Place.Out || gi == Giant_.Climb) { Toast("Not here"); fx.Play("Ting", 0.4f); return; } if (pick == 0 && (mode != Mode.Fly || BirdFights)) { Toast(BirdFights ? "Not while he's here. Catch his own bolt!" : "Get on Nyx first"); fx.Play("Ting", 0.4f); return; }
            ItemAdd(pick, -1); itemOn = pick; itemT = 0f; Big(ItemNames[pick] + "!"); if (pick == 0) StartJar(); else { fx.Play(pick == 1 ? "SlowMo" : pick == 2 ? "Ghost" : "Magnet", 1f); fx.Burst(Me + Vector3.up, ItemColors[pick], 50, 6f, 0.4f, 0.9f); } GameState.Save();
        }
        void EndItem() { if (itemOn < 0) return; int was = itemOn; itemOn = -1; if (was == 1) Time.timeScale = bot ? 2.5f : 1f; if (was == 0) { gold.End(); ApplySpeed(); fx.PlayMusic(RealmMusic, 1.5f); } }
        void StartJar() { if (gold == null) { gold = gameObject.AddComponent<InfiniteForm>(); gold.Init(fx, nyxRig.Renderers); } gold.Begin(); fx.Play("InfiniteOn", 1f, 0f); fx.PlayMusic("Infinite", 0.4f); shake = 0.6f; tuning.cruiseSpeed = FlySpeeds[save.flySpeed] * 1.7f; nyxRig?.Face("Shout", 1.5f); }
        /// <summary>Infinite in the open world: fast, nothing hurts her, and she goes through crates, creatures and soldiers.</summary>
        void StepJar(float dt)
        {
            gold.Tick(itemT, sim.Position, 0f); gold.TakeShake(); safeT = Mathf.Max(safeT, 0.02f); Vector3 me = sim.Position; if (Random.value < dt * 30f) fx.Mote(me - sim.Forward * 1.5f + Random.insideUnitSphere * 0.8f, sim.Forward * sim.Speed * 0.4f, new Color(1f, 0.8f, 0.25f), 0.5f, 0.6f);
            for (int i = beasts.Count - 1; i >= 0; i--) if (i < beasts.Count && (beasts[i].Mid - me).sqrMagnitude < 14f) HitBeast(beasts[i], 9f, sim.Forward); foreach (var g in greys.all.ToArray()) if (g.Alive && (g.Chest - me).sqrMagnitude < 12f) HitGrey(g, 9f, sim.Forward, g.Chest, true); foreach (var b in breaks) if (!b.item.gone && (b.mid - me).sqrMagnitude < 11f) { BreakOpen(b); break; } if (InShip(me)) HitShip(1.2f, me); if (bigJolt <= 0f) { bigJolt = 0.5f; HitMark(me, 3f, sim.Forward, true); } else bigJolt -= dt;
        }
        float bigJolt;
        void ItemHud()
        {
            { var b = BagAt; TouchHud.Disc(b.x, b.y, 21f, new Color(0.62f, 0.4f, 0.2f, 0.95f), new Color(1f, 1f, 1f, 0.95f)); GUI.color = new Color(1f, 0.9f, 0.7f); GUI.DrawTexture(new Rect(b.x - 9f, b.y - 5f, 18f, 14f), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(1f, 0.9f, 0.7f), 0f, 4f); GUI.DrawTexture(new Rect(b.x - 6f, b.y - 11f, 12f, 9f), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(1f, 0.9f, 0.7f), 2.4f, 4f); GUI.color = Color.white; }
            if (!ItemShown) return; int i = itemOn >= 0 ? itemOn : save.itemPick; var at = ItemAt; Color c = ItemColors[i]; c.a = itemOn >= 0 ? 1f : 0.93f; TouchHud.Disc(at.x, at.y, 28f, c, Color.white); big.fontSize = 24; Label(new Rect(at.x - 28f, at.y - 20f, 56f, 32f), new[] { "8", "½", "?", "U" }[i], big, Color.white); button.fontSize = 13; Label(new Rect(at.x - 30f, at.y + 8f, 60f, 18f), itemOn >= 0 ? Mathf.CeilToInt(ItemLong - itemT) + " s" : "x" + ItemCount(i), button, Color.white);
        }
        Vector2 BagAt => PauseAt + new Vector2(Wide ? -64f : 0f, Wide ? 0f : 66f);
        void OpenBag() { paused = true; settings = false; tab = 3; fx.Play("Pop", 0.4f); }

        /// <summary>What he owns in this realm is also in the game's one shared bag, for the other worlds and levels to ask for.</summary>
        void FillBag() { var b = GameState.Data.bag; void K(bool has, string id) { if (has) b.Add(b.keys, id); } K(save.beam, "Tractor Beam"); K(GoalDone(Frogs), "Frog choir's lullaby"); K(GoalDone(Race), "Sky feather"); K(save.thunder, "Storm feather"); K(save.shell, "Siren's shell"); K(Did(Big_.Frog), "Frog whistle"); K(Did(Big_.Giant), "Moon Shot"); K(Did(Big_.Glide), "Glide"); if (save.pearl) b.Add(b.treasures, "Moon Pearl"); if (save.page) b.Add(b.treasures, "Sketchbook page"); if (save.lunch) b.Add(b.treasures, "Alien lunch"); }
    }
}
