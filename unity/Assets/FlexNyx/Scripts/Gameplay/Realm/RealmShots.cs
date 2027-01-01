using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// FIRE in the realm, on foot and from Nyx's back, with the glove blaster or a found gun (numbers in RealmArms.cs). Shots go where Flex faces
    /// and lean toward the nearest thing worth hitting; he keeps running the way the joystick says and only his upper body turns to aim.
    /// Crates, pots, rotten logs and puffballs break and come back a few minutes after you leave.
    /// </summary>
    public partial class RealmLevel
    {
        class Bolt { public Transform view; public Renderer look; public Vector3 pos, dir; public float left, power, fair; public bool on, orange; public GunInfo gun; public Gun which; }
        class Break { public RealmPlants.Item item; public Vector3 mid; public float size; }
        readonly List<Bolt> bolts = new List<Bolt>(); readonly List<Break> breaks = new List<Break>(); Material boltBlue, boltOrange;
        float sinceShot = 9f, tapT, fireHeldT, aimBlend; int nextHeart = 4;
        /// <summary>Where he is aiming while FIRE is in use, and the alien or crate there.</summary>
        Vector3 aimDir = Vector3.forward; Grey aimGrey; Break aimBreak; bool Target => aimMark != null || aimShip || aimBird || aimGrey != null || aimBeast != null || aimBreak != null; bool Aiming => fireHeldT > 0f && place != Place.House;

        void SetUpBreakables()
        {
            foreach (var k in map.breaks) if (plants.items.TryGetValue(k, out var l)) foreach (var it in l) breaks.Add(new Break { item = it, size = (k == "Puffball" ? 1.05f : k == "RottenLog" ? 1.1f : 0.8f) * it.scale, mid = it.pos + Vector3.up * (k == "RottenLog" ? 0.45f : 0.6f) * it.scale });
            var mesh = Hub.HubArt.LowSphere(); Material Glow(Color c, Color e) { var m = new Material(Resources.Load<Material>("ShaderKeep/LitGlow")); m.color = c; m.SetColor("_BaseColor", c); m.SetColor("_EmissionColor", e); return m; }
            boltBlue = Glow(new Color(0.4f, 0.95f, 1f), new Color(0.55f, 2.1f, 2.5f)); boltOrange = Glow(new Color(1f, 0.6f, 0.25f), new Color(2.6f, 1.0f, 0.2f)); boltPink = Glow(new Color(1f, 0.62f, 0.55f), new Color(2.6f, 0.75f, 0.55f));
            for (int i = 0; i < 48; i++) { var t = Piece("Shot", mesh, boltBlue); t.gameObject.SetActive(false); bolts.Add(new Bolt { view = t, look = t.GetComponent<Renderer>() }); }
        }

        bool Clear(Vector3 a, Vector3 b) { if (sideOn) return SideClear(a, b); int n = Mathf.CeilToInt(Vector3.Distance(a, b) / 1.5f); for (int i = 1; i < n; i++) if (solids.Inside(Vector3.Lerp(a, b, i / (float)n), 0.2f)) return false; return true; }

        /// <summary>
        /// Finds what to aim at. On foot: aliens almost anywhere you can see or face, crates only straight ahead. Flying: near the middle.
        /// </summary>
        void FindTarget(Vector3 at, float range, bool foot, bool moving)
        {
            if (sideOn) { SideTarget(at, range); return; } Vector3 face = foot ? Quaternion.Euler(0f, walk.Yaw, 0f) * Vector3.forward : FlyAim, view = foot ? Quaternion.Euler(0f, camYaw, 0f) * Vector3.forward : FlyAim; var keep = aimGrey; var keepB = aimBeast; aimGrey = null; aimBeast = null; aimBreak = null; aimShip = aimBird = false; aimMark = null; float score = float.MaxValue; bool wide = !foot && Hovering;
            foreach (var g in greys.all)
            {
                if (!g.Alive) continue; Vector3 d = g.Chest - at; float m = d.magnitude; if (m > range) continue; float a = Vector3.Angle(face, d), b = Vector3.Angle(view, d), open = foot ? (m < 13f ? 180f : 75f) : wide ? 85f : 22f; if (Mathf.Min(a, b) > open) continue;
                float s = m + Mathf.Min(a, b * 0.9f) * range / (foot ? 130f : 50f) - (g == keep ? 4f : 0f); if (s < score && Clear(at, g.Chest)) { score = s; aimGrey = g; }
            }
            foreach (var g in beasts)
            { if (g.asleep) continue;
                if (g.doing == Doing.Leave) continue; Vector3 d = g.Mid - at; float m = d.magnitude; if (m > range) continue; float a = Vector3.Angle(face, d), b = Vector3.Angle(view, d), open = foot ? (m < 9f ? 180f : 60f) : wide ? 85f : 24f; if (Mathf.Min(a, b) > open) continue;
                float s = m + 3f + Mathf.Min(a, b * 0.9f) * range / (foot ? 130f : 50f) - (g == keepB ? 4f : 0f); if (s < score && Clear(at, g.Mid)) { score = s; aimBeast = g; aimGrey = null; }
            }
            if (ShipThere) { Vector3 d = cargoAt - at, e = new Vector3(d.x, foot ? 0f : d.y, d.z); if (d.magnitude < CargoRange(range, foot) && Mathf.Min(Vector3.Angle(face, e), Vector3.Angle(view, e)) < (foot ? 60f : 30f) && d.magnitude * 0.6f < score) { aimShip = true; aimGrey = null; aimBeast = null; return; } }
            if (bird == Bird.Duel) { Vector3 d = BirdChest - at, e = new Vector3(d.x, foot ? 0f : d.y, d.z); if (d.magnitude < range * 1.1f && Mathf.Min(Vector3.Angle(face, e), Vector3.Angle(view, e)) < (foot ? 70f : 34f) && d.magnitude * 0.5f < score) { aimBird = true; aimGrey = null; aimBeast = null; return; } }
            if (aimGrey == null) foreach (var k in marks) if (k.pull > 0f && k.live()) { Vector3 d = k.pos - at, flat = new Vector3(d.x, foot ? 0f : d.y, d.z); if (d.magnitude < range * 1.15f && (aimBeast == null || (aimBeast.Mid - at).magnitude > 7f) && Mathf.Min(Vector3.Angle(face, flat), Vector3.Angle(view, flat)) < (foot ? 62f : wide ? 60f : 22f) && Clear(at, Vector3.MoveTowards(k.pos, at, k.r + 0.3f))) { aimBeast = null; aimMark = k; return; } }
            if (aimGrey != null || aimBeast != null) return;
            foreach (var b in breaks)
            {
                if (b.item.gone) continue; Vector3 d = b.mid - at; float m = d.magnitude; if (m > range || m < 0.3f) continue; float a = Vector3.Angle(face, d); if (foot && !moving) a = Mathf.Min(a, Vector3.Angle(view, d)); if (a > (foot ? 30f : wide ? 32f : 15f) && m > 2.2f) continue;
                float s = m + a * range / 45f; if (s < score && Clear(at, b.mid)) { score = s; aimBreak = b; }
            }
            foreach (var k in marks)
            {
                if (k.heavy || !k.live()) continue; Vector3 d = k.pos - at; float m = d.magnitude; if (m > range * 1.15f || m < 0.3f) continue; Vector3 flat = new Vector3(d.x, foot ? 0f : d.y, d.z); float a = Vector3.Angle(face, flat); if (foot && (!moving || k.foe)) a = Mathf.Min(a, Vector3.Angle(view, flat)); if (a > (foot ? k.foe ? 62f : 32f : wide ? 40f : 20f) && m > 2.6f) continue;
                float s = m * 0.8f + a * range / 45f - k.pull; if (s < score && Clear(at, Vector3.MoveTowards(k.pos, at, k.r + 0.3f))) { score = s; aimBreak = null; aimMark = k; }
            }
        }
        /// <summary>Where a flying creature will be when the shot gets there.</summary>
        Vector3 Lead(Vector3 at, bool foot, float fly = 62f) { var b = aimBeast; if (b.side_ != null) return b.Mid; Vector3 v = b.air && b.doing != Doing.Attack ? sim.Forward * sim.Speed : b.doing == Doing.Attack && Sorts[(int)b.kind].way == Way.Air ? b.vel : Vector3.zero; return b.Mid + v * (Vector3.Distance(at, b.Mid) / (fly + (foot ? 0f : sim.Speed))); }
        Vector3 FlyAim => Hub.HubFlight.Dir(sim.Yaw + flyLook, sim.Pitch * 0.8f);

        /// <summary>One bolt from this hand toward what he aims at.</summary>
        float outfitShot;
        /// <summary>How warm an automatic is (0 to 1), whose turn it is with a pair, how much of a hit counts against a boss, and the flashes at the muzzles.</summary>
        float gunHeat, bossK = 1f, pairShot; int pairHand; readonly Renderer[] muzzle = new Renderer[2]; readonly float[] muzzleT = new float[2]; readonly Dictionary<Gun, Material> boltOf = new Dictionary<Gun, Material>();
        static Color Tint(GunInfo g) => new Color(g.r, g.g, g.b);
        Material BoltOf(Gun g) { if (boltOf.TryGetValue(g, out var m)) return m; Color c = Tint(GunInfo.Of(g)); m = new Material(boltBlue); m.color = c; m.SetColor("_BaseColor", c); m.SetColor("_EmissionColor", c * 2.6f); return boltOf[g] = m; }
        /// <summary>The kick of a shot: his arms, a flash, a little shake.</summary>
        void Recoil(GunInfo gun, int hand, Vector3 at)
        {
            kick = 1f; if (gun.shake > 0f) shake = Mathf.Max(shake, gun.shake); if (gun.flash <= 0f) return; if (muzzle[hand] == null) muzzle[hand] = fx.Glow(transform, Color.black, 1f);
            var r = muzzle[hand]; r.enabled = true; muzzleT[hand] = 0.055f; r.transform.SetPositionAndRotation(at, cam.transform.rotation * Quaternion.Euler(0f, 0f, Random.value * 90f)); r.transform.localScale = Vector3.one * gun.flash * (mode == Mode.Fly ? 1.7f : 1f) * Random.Range(0.85f, 1.15f); LevelFx.SetGlow(r, Color.Lerp(Tint(gun), Color.white, 0.35f) * 1.25f);
        }
        void OneShot(GunInfo gun, Gun which, Vector3 from, Vector3 at, bool foot, int hand = 0)
        {
            Bolt b = null; foreach (var q in bolts) if (!q.on) { b = q; break; } if (b == null) return; float speed = gun.speed + (foot ? 0f : sim.Speed), range = foot ? gun.range : gun.range * 2.1f; Vector3 to = at + aimDir * range - from; if ((from - at).sqrMagnitude > 9f) from = at + aimDir; float near = aimGrey != null ? Vector3.Distance(at, aimGrey.Chest) : aimBeast != null ? Vector3.Distance(at, aimBeast.Mid) : aimBreak != null ? Vector3.Distance(at, aimBreak.mid) : aimMark != null ? Vector3.Distance(at, aimMark.pos) : range; to = at + aimDir * Mathf.Max(2f, near) - from;
            b.on = true; b.pos = from; b.dir = (to.sqrMagnitude > 0.5f ? to.normalized : aimDir) * speed; b.left = (aimBird ? 95f : aimShip ? CargoRange(range, foot) * 1.15f : range) / speed; b.power = gun.power; b.fair = bossK; b.gun = gun; b.which = which; b.orange = gun.orange; b.look.sharedMaterial = which == Gun.Cannon ? GloveBolt : BoltOf(which);
            float big = (foot ? 1f : 1.6f) * (which == Gun.Cannon ? 0.8f : 1f); b.view.localScale = new Vector3(gun.width, gun.width, gun.length) * big; b.view.gameObject.SetActive(true); Turn(b); fx.Play(gun.sound, gun.loud, 0.07f, 0.05f); fx.Burst(from, Tint(gun), 3, 1.4f, 0.16f, 0.16f); Recoil(gun, hand, from);
        }

        void StepShots(float dt)
        {
            sinceShot += dt; sinceThrow = Loaded ? 0f : sinceThrow + dt; if (tapT > 0f) tapT -= dt; if (fireHeldT > 0f) fireHeldT -= dt; bool foot = mode == Mode.Walk, can = (foot || mode == Mode.Fly && !BirdHas && !riverOn && course != Course.Catch) && gunner == null; if (input.FirePressed) tapT = 0.15f;
            for (int i = 0; i < 2; i++) if (muzzleT[i] > 0f && (muzzleT[i] -= dt) <= 0f) muzzle[i].enabled = false; gunHeat = Mathf.MoveTowards(gunHeat, 0f, sinceShot > 0.2f ? dt * 1.6f : 0f); pairShot += dt;
            aimBlend = Mathf.MoveTowards(aimBlend, Aiming ? 1f : 0f, dt * 7f);
            if (can && (input.Fire || tapT > 0f) && !ringOpen && !Loaded && !scopeOn && !(foot && HasBeam && loadT < 0.3f && sinceThrow < 0.35f))
            {
                var gun = GunInfo.Of(arms.Current); var act = arms.Current == Gun.Cannon ? GloveAs : arms.Current; bool outfit = act != arms.Current;      // an outfit's special is an extra: the glove never gets weaker
                bool moving = foot && input.Steer.magnitude > 0.15f; Vector3 at = foot ? walk.Position + Vector3.up * 1.1f : sim.Position + Vector3.up * 0.5f; fireHeldT = 0.4f;
                FindTarget(at, sideOn ? Mathf.Min(gun.range, 42f) : foot ? gun.range : gun.range * 2.1f, foot, moving); Vector3 dir = aimShip ? cargoAt + cargoDir * CargoSpeed * Vector3.Distance(at, cargoAt) / (gun.speed + (foot ? 0f : sim.Speed)) - at : aimBird ? BirdLead(at, foot) - at : aimGrey != null ? aimGrey.Chest - at : aimBeast != null ? Lead(at, foot, gun.speed) - at : aimBreak != null ? aimBreak.mid - at : aimMark != null ? aimMark.pos - at : foot ? Quaternion.Euler(0f, walk.Yaw, 0f) * Vector3.forward : FlyAim; aimDir = dir.normalized;
                float wait = gun.Wait(gunHeat); for (int n = 0; n < 2 && (tapT > 0f && sinceShot >= gun.every || input.Fire && sinceShot >= wait); n++)
                {
                    // Holding FIRE keeps the beat even when the pictures come slower than the shots.
                    tapT = 0f; sinceShot = input.Fire && sinceShot < wait * 3f ? sinceShot - wait : 0f; if (gun.warm > 0f) { gunHeat = Mathf.Min(1f, gunHeat + wait / gun.warm); wait = gun.Wait(gunHeat); } var held = foot ? armWalk : armRide; var other = arms.Pair ? Gun.None : arms.Second; int hand = gun.pair ? pairHand = 1 - pairHand : 0; bossK = gun.Fair(GunInfo.BossMost, gunHeat) * (other != Gun.None ? 0.6f : 1f); held?.Kick(hand, gun.kick); if (outfit && !sideOn && Time.time - outfitShot > GunInfo.Of(act).holdEvery * 2f) { outfitShot = Time.time; Special(act, at, foot, true); } if (outfit || sideOn || !Special(act, at, foot)) OneShot(gun, arms.Current, held != null ? held.Muzzle(hand, aimDir, at + aimDir * (foot ? 0.9f : 1.8f)) : at, at, foot, hand);
                    if (other != Gun.None) { held?.Kick(1, GunInfo.Of(other).kick); if (sideOn || !Special(other, at, foot)) OneShot(GunInfo.Of(other), other, held != null ? held.Muzzle(1, aimDir, at) : at, at, foot, 1); arms.SpendSecond(); if (arms.Second == Gun.None) GunChanged(false); }
                    if (arms.Spend()) { Toast(GunInfo.Of(emptied).name + " is empty"); fx.Play("GunFlip", 0.7f); GunChanged(); break; } if (arms.Pair) LightLoad();
                    if (arms.Current != Gun.Cannon) emptied = arms.Current;
                }
            }
            StepMoonShot(dt, can, foot ? walk.Position + Vector3.up * 1.1f : sim.Position + Vector3.up * 0.5f);
            foreach (var b in bolts)
            {
                if (!b.on) continue; b.left -= dt; Vector3 step = b.dir * dt, struck = b.pos; bool hit = false; int parts = Mathf.Max(3, Mathf.CeilToInt(step.magnitude / 0.6f)); bossK = b.fair; hitGun = b.which; greys.ShieldK = b.gun.shield;
                for (int i = 1; i <= parts && !hit; i++)
                {
                    Vector3 p = struck = b.pos + step * (i / (float)parts);
                    foreach (var g in greys.all) if (g.Alive && Mathf.Abs(p.y - g.Chest.y) < 1.05f && (p.x - g.pos.x) * (p.x - g.pos.x) + (p.z - g.pos.z) * (p.z - g.pos.z) < 0.75f * 0.75f) { HitGrey(g, b.power, b.dir, p, false); hit = true; break; }
                    if (!hit) for (int q = beasts.Count - 1; q >= 0; q--) { var c = beasts[q]; float wide = c.air ? 1.5f : 0.95f; if (c.doing != Doing.Leave && (c.Mid - p).sqrMagnitude < wide * wide) { HitBeast(c, b.power, b.dir); hit = true; break; } }
                    if (!hit && InBird(p)) { HitBird(b.power, p); hit = true; break; }
                    if (!hit && InShip(p)) { HitShip(b.power, p); hit = true; break; }
                    if (!hit) for (int q = supplies.Count - 1; q >= 0; q--) if (!supplies[q].gone && (supplies[q].pos + Vector3.up * 0.7f - p).sqrMagnitude < 1.7f) { OpenSupply(supplies[q]); hit = true; break; }
                    if (!hit && HitMark(p, b.power, b.dir, false)) hit = true;
                    if (!hit) foreach (var k in breaks) if (!k.item.gone && (k.mid - p).sqrMagnitude < (k.size + 0.35f) * (k.size + 0.35f)) { BreakOpen(k); hit = true; break; }
                    if (!hit && (sideOn ? SideInside(p) : solids.Inside(p, 0.2f) || p.y < 0f)) { fx.Burst(p, p.y < 0f ? new Color(0.8f, 1f, 1f) : new Color(1f, 0.85f, 0.55f), 7, 2.2f, 0.2f, 0.3f); hit = true; }
                }
                if (hit && b.gun != null && b.gun.sparks > 0) { fx.Burst(struck, Tint(b.gun), b.gun.sparks, 2.4f + 0.12f * b.gun.sparks, 0.24f, 0.35f); if (b.gun.sparks > 9) fx.Play("GunHit", 0.5f, 0.1f, 0.05f); } b.pos += step; Turn(b); if (hit || b.left <= 0f) { b.on = false; b.view.gameObject.SetActive(false); }
            }
            bossK = greys.ShieldK = 1f; hitGun = Gun.None;
            // Broken things come back once you are well away. Landing on a puffball pops it too.
            foreach (var k in breaks)
            {
                if (k.item.gone) { k.item.back -= dt; if (k.item.back <= 0f && (k.mid - Me).sqrMagnitude > 90f * 90f) plants.Show(k.item, true); }
                else if (foot && k.item.kind == "Puffball" && !walk.OnGround && walk.VY < 0f && (k.mid - walk.Position).sqrMagnitude < 1.7f * 1.7f) BreakOpen(k);
            }
        }
        Gun emptied; float kick, sinceThrow = 9f;
        static void Turn(Bolt b) => b.view.SetPositionAndRotation(b.pos, Quaternion.LookRotation(b.dir));

        void BreakOpen(Break k)
        {
            plants.Show(k.item, false); k.item.back = 150f; string kind = k.item.kind;
            Color c = kind == "Puffball" ? new Color(1f, 0.92f, 0.8f) : kind == "Pot" ? new Color(0.9f, 0.5f, 0.25f) : new Color(0.85f, 0.6f, 0.32f); fx.Burst(k.mid, c, kind == "Puffball" ? 40 : 22, kind == "Puffball" ? 5f : 3.6f, kind == "Puffball" ? 0.7f : 0.3f, 0.8f);
            if (kind == "Puffball")
            {
                fx.Play("Pop", 1f, 0.08f);
                if (mode == Mode.Walk && Vector3.Distance(walk.Position, k.item.pos) < 5f) { walk.Launch(19f); Toast("Whoosh!"); fx.Play("Wind", 0.7f); }
                return;
            }
            fx.Play(kind == "Pot" ? "Shatter" : "Crack", 0.8f, 0.08f); int n = 3; if (Random.value < 0.18f) { n = 12; fx.Play("MothGold", 0.8f); }
            if (hearts < maxHearts && --nextHeart <= 0) { nextHeart = 4; Heal("A heart!"); }
            if (kind == "Crate" && arms.HasGun && arms.NeedsAmmo && Random.value < 0.35f) Drop(PickKind.Ammo, Gun.None, 0, k.mid);
            Moths(n, k.mid + Vector3.up * 0.4f);
        }
        void Heal(string why) { if (hearts >= maxHearts && !halfGone) return; if (halfGone) halfGone = false; else hearts++; heartShake = 0.4f; fx.Play("Star", 0.8f); if (why != null) Toast(why); }
        void Moths(int n, Vector3 at) { if (Golden) n *= 2; Earn(n); fx.Play("Moth", 0.6f, 0.06f); fx.Burst(at, new Color(0.45f, 0.6f, 1f), Mathf.Min(n * 2, 80), 2.4f, 0.28f, 0.7f); }
    }
}
