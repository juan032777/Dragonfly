using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// What keeps the realm busy between the big fights: Greys walking up and down the paths, eight gun and ammo crates beside them, and every few
    /// minutes a supply ship that crosses the sky. Shoot it from Nyx's back and it goes down trailing smoke, with a crate in it.
    /// The places come from Tools/realm/life.py.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- patrols

        class Patrol { public Vector3[] way; public GreyKind[] who; public int group; public bool here; public float away; }
        readonly List<Patrol> patrols = new List<Patrol>(); const int PatrolGroup = 200, MostGreys = 8;

        void SetUpLife()
        {
            if (map.patrols != null) foreach (var r in map.patrols)
            {
                var p = new Patrol { way = new Vector3[r.p.Length / 2], who = new GreyKind[r.who.Length], group = PatrolGroup + patrols.Count }; for (int i = 0; i < p.way.Length; i++) p.way[i] = new Vector3(r.p[2 * i], land.Height(r.p[2 * i], r.p[2 * i + 1]), r.p[2 * i + 1]); for (int i = 0; i < p.who.Length; i++) p.who[i] = r.who[i] == 'T' ? GreyKind.Trooper : GreyKind.Scout; p.way = OutsideHavens(p.way); patrols.Add(p);
            }
            if (map.crates != null) foreach (var c in map.crates) AddSupply(new Vector3(c.x, land.Height(c.x, c.z), c.z), c.what, false);
            var s = Spawn("GreyShip", Vector3.up * 400f, Quaternion.identity, SupplyScale); supplyShip = new GameObject("Supply ship").transform; supplyShip.SetParent(transform, false); if (s != null) { var turn = s.transform.localRotation; s.transform.SetParent(supplyShip, false); s.transform.localPosition = Vector3.zero; s.transform.localRotation = turn; } supplyShip.gameObject.SetActive(false); supplyGlow = fx.Glow(transform, Pink, 1f); supplyGlow.enabled = false; shipBody = supplyShip.GetComponentsInChildren<Renderer>(true);
            var sm = new Material(shadow.GetComponent<Renderer>().sharedMaterial) { color = Color.white, renderQueue = 3050 }; for (int i = 0; i < 40; i++) { var t = Quad("Smoke", 1f, new Material(sm)); t.gameObject.SetActive(false); puffs.Add(new Puff { view = t, look = t.GetComponent<Renderer>() }); }
        }

        void StepPatrols(float dt, Vector3 me)
        {
            bool busy = drop == DropState.Warn || drop == DropState.Fight;
            foreach (var p in patrols)
            {
                if (!save.welcomed && !p.here) continue; if (p.away > 0f) p.away -= dt; float near = 1e9f; int k = -1; float best = 1e9f; for (int i = 0; i < p.way.Length; i++) { float d = Vector3.Distance(p.way[i], me); near = Mathf.Min(near, d); float off = Mathf.Abs(d - 75f); if (d > 48f && off < best) { best = off; k = i; } }
                if (!p.here)
                {
                    if (p.away > 0f || busy || near > 125f || k < 0 || AliveGreys + p.who.Length > MostGreys) continue; p.here = true; int step = Random.value < 0.5f ? 1 : -1;
                    for (int i = 0; i < p.who.Length; i++) { var g = AddGrey(p.who[i], p.way[k] + new Vector3(i * 1.7f, 1f, i * 1.1f), p.group, 24f, false); g.route = p.way; g.leg = Mathf.Clamp(k + step, 0, p.way.Length - 1); g.step = step; g.side = (i - (p.who.Length - 1) * 0.5f) * 1.8f; }
                }
                else if (greys.Alive(p.group) == 0) { p.here = false; p.away = 240f; if (near < 90f) { fx.Play("Star", 0.5f); Toast("Patrol beaten"); if (arms.NeedsAmmo) Drop(PickKind.Ammo, Gun.None, 0, NearestOn(p, me) + Vector3.up * 1.5f); } }
                else if (near > 170f) { p.here = false; SendAway(p.group); }
            }
        }
        static Vector3 NearestOn(Patrol p, Vector3 me) { Vector3 at = p.way[0]; foreach (var w in p.way) if ((w - me).sqrMagnitude < (at - me).sqrMagnitude) at = w; return at; }
        void SendAway(int group) { for (int i = greys.all.Count - 1; i >= 0; i--) if (greys.all[i].group == group) { Undress(greys.all[i]); greys.all.RemoveAt(i); } }

        // ---------------------------------------------------------------- crates with guns and ammo

        /// <summary>what: 0 Spark Pistol, 1 Comet Rifle, 2 ammo and a heart, 3 = out of the supply ship: some of everything.</summary>
        class Supply { public Transform view, beam; public Renderer look; public Vector3 pos; public int what; public bool gone, once; public float back, t; }
        readonly List<Supply> supplies = new List<Supply>();

        Supply AddSupply(Vector3 at, int what, bool once)
        {
            var go = Spawn("SupplyCrate", at, Quaternion.Euler(0f, at.x * 37f, 0f), once ? 1f : 0.78f); var s = new Supply { pos = at, what = what, once = once, view = go != null ? go.transform : new GameObject("Crate").transform };
            Color c = what == 1 || what == 3 ? new Color(1f, 0.55f, 0.18f) : what == 0 ? new Color(0.2f, 0.75f, 1f) : new Color(0.35f, 0.9f, 0.75f); s.beam = Beam("Crate light", 0.5f, once ? 60f : 38f, c, out s.look); s.beam.position = at - Vector3.up * 0.3f; supplies.Add(s); return s;
        }

        void StepSupplies(float dt, Vector3 me)
        {
            for (int i = supplies.Count - 1; i >= 0; i--)
            {
                var s = supplies[i]; s.t += dt;
                if (s.gone) { s.back -= dt; if (s.back <= 0f && (s.pos - me).sqrMagnitude > 110f * 110f) { s.gone = false; s.view.gameObject.SetActive(true); s.beam.gameObject.SetActive(true); } continue; }
                float eye = Vector3.Distance(s.pos, cam.transform.position); bool lit = eye < (s.once ? 900f : 330f); if (s.look.enabled != lit) s.look.enabled = lit; if (lit) { float wide = Mathf.Max(0.5f, eye * 0.010f); s.beam.localScale = new Vector3(wide, s.once ? 60f : 38f, wide); s.look.sharedMaterial.SetFloat("_Power", Mathf.Lerp(0.3f, 0.95f, eye / 80f)); }
                if (s.once && eye < 400f && (int)(s.t * 3f) != (int)((s.t - dt) * 3f)) Smoke(s.pos + Vector3.up * 1.2f + Random.insideUnitSphere * 0.7f, new Vector3(0.7f, 3.2f, 0.3f), 2.4f, 4f);     // smoke shows the way
                bool foot = mode == Mode.Walk; if ((foot || mode == Mode.Fly) && Vector3.Distance(me + (foot ? Vector3.up * 0.9f : Vector3.zero), s.pos + Vector3.up * 0.8f) < (foot ? 2.3f : 5f)) OpenSupply(s);
            }
        }

        void OpenSupply(Supply s)
        {
            Vector3 at = s.pos + Vector3.up; fx.Play("Crack", 0.9f); fx.Play("Chime", 0.6f); fx.Burst(at, new Color(0.4f, 0.7f, 1f), 34, 4.5f, 0.35f, 0.8f); Moths(s.once ? 15 : 5, at + Vector3.up * 0.4f); Vector3 P(float x, float z) => at + new Vector3(x, 0.8f, z);
            if (s.what != 2)
            {
                var g = s.what == 1 ? Gun.Comet : s.what == 0 ? Gun.Spark : arms.Holds(Gun.Comet) ? Gun.Spark : Gun.Comet; Drop(PickKind.Gun, g, GunInfo.Of(g).load * 2, P(0f, 1.5f));     // a gun you already hold turns into ammo for it
            }
            if (s.what >= 2) { Drop(PickKind.Ammo, Gun.None, 0, P(1.6f, -0.5f)); Drop(PickKind.Heart, Gun.None, 0, P(-1.6f, -0.5f)); if (!arms.HasGun && s.what == 2) Drop(PickKind.Gun, Gun.Spark, GunInfo.Of(Gun.Spark).load * 2, P(0f, 1.5f)); }
            if (s.once) { Destroy(s.view.gameObject); Destroy(s.beam.gameObject); supplies.Remove(s); } else { s.gone = true; s.back = 240f; s.view.gameObject.SetActive(false); s.beam.gameObject.SetActive(false); }
        }

        // ---------------------------------------------------------------- the supply ship

        enum Cargo { Away, Cross, Falling }
        Cargo cargo; float cargoWait = 80f, cargoT, cargoHp, cargoHurt, cargoShot, smokeT; Vector3 cargoAt, cargoDir, crashFrom, crashAt; Transform supplyShip; Renderer supplyGlow; Renderer[] shipBody; bool aimShip, toldShip; MaterialPropertyBlock shipFlash; const float SupplyScale = 0.36f, CargoSpeed = 12.5f, CargoLife = 7f;
        bool ShipThere => cargo == Cargo.Cross; float CargoRange(float range, bool foot) => range * (foot ? 1.7f : 1.3f);

        void StepSupplyShip(float dt, Vector3 me)
        {
            bool fly = mode == Mode.Fly, there = (fly || mode == Mode.Walk) && !Racing; cargoT += dt; if (cargoHurt > 0f) cargoHurt -= dt; supplyGlow.enabled = false;
            switch (cargo)
            {
                case Cargo.Away:
                    if (there && save.welcomed && drop == DropState.Off && !calling) cargoWait -= dt; if (cargoWait > 0f || !there || drop != DropState.Off || fightT > 0f) return;
                    // It comes in from the side and crosses the picture about 45 m ahead of you.
                    if (new Vector2(me.x, me.z).magnitude > 540f && fly) { cargoWait = 6f; return; } float side = Random.value < 0.5f ? 1f : -1f, a = fly ? sim.Yaw : camYaw; Vector3 ahead = Quaternion.Euler(0f, a, 0f) * Vector3.forward, across = Quaternion.Euler(0f, a, 0f) * Vector3.right * side, from = me + (fly ? ahead * 135f + across * 100f : ahead * 58f + across * 120f); cargoDir = (fly ? ahead * 0.5f - across : ahead * 0.06f - across).normalized;
                    from.y = CargoHeight(from, me); cargoAt = from; cargo = Cargo.Cross; cargoT = 0f; cargoHp = CargoLife; cargoShot = 3f; supplyShip.gameObject.SetActive(true); fx.Play("Beam", 0.5f); Toast("A Grey supply ship!"); if (!toldShip) { toldShip = true; tip = fly ? "Shoot it down! It's full of supplies" : "Call Nyx and shoot it down! It's full of supplies"; tipT = 5f; } break;
                case Cargo.Cross:
                    cargoAt += cargoDir * CargoSpeed * dt; cargoAt.y = Mathf.MoveTowards(cargoAt.y, CargoHeight(cargoAt, me), 7f * dt); supplyShip.SetPositionAndRotation(cargoAt + Vector3.up * Mathf.Sin(cargoT * 1.3f) * 0.6f, Quaternion.Euler(6f, Mathf.Atan2(cargoDir.x, cargoDir.z) * Mathf.Rad2Deg + cargoT * 25f, 4f)); Flash(cargoHurt > 0f ? 0.7f : 0f);
                    float d = Vector3.Distance(cargoAt, me); if (cargoHp < CargoLife * 0.55f && (smokeT -= dt) <= 0f) { smokeT = 0.14f; Smoke(cargoAt, Vector3.up * 1.5f, 2.2f, 1.6f); }
                    // It shoots back: slowly, with a glow first.
                    if (d < 75f && there) { cargoShot -= dt; if (cargoShot < 0.8f) { supplyGlow.enabled = true; supplyGlow.transform.SetPositionAndRotation(cargoAt - Vector3.up * 1.6f, cam.transform.rotation); supplyGlow.transform.localScale = Vector3.one * Mathf.Lerp(4.2f, 0.6f, cargoShot / 0.8f); LevelFx.SetGlow(supplyGlow, Pink * Mathf.Lerp(1.2f, 0.3f, cargoShot / 0.8f)); } if (cargoShot <= 0f) { cargoShot = 2.6f; Vector3 aim = me + (fly ? sim.Forward * sim.Speed * (d / 26f) * 0.75f : Vector3.zero) + Random.insideUnitSphere * d * 0.04f; greys.Fire(cargoAt - Vector3.up * 1.8f, aim - cargoAt, 26f); fx.Play("Zap", 0.5f, 0.08f); } }
                    if (cargoT > 25f && d > 230f || cargoT > 70f) { cargo = Cargo.Away; cargoWait = 110f; supplyShip.gameObject.SetActive(false); } break;
                case Cargo.Falling:
                    float k = Mathf.Clamp01(cargoT / 3.4f); Vector3 p = Vector3.Lerp(crashFrom, crashAt, k); p.y = Mathf.Lerp(crashFrom.y, crashAt.y, k * k) + Mathf.Sin(k * Mathf.PI) * 3f; cargoAt = p; supplyShip.SetPositionAndRotation(p, Quaternion.Euler(Mathf.Sin(cargoT * 5f) * 24f * k, cargoT * 260f, 20f * k)); Flash(0f); if ((smokeT -= dt) <= 0f) { smokeT = 0.07f; Smoke(p, Vector3.up * 1.2f, 3f, 3.2f); fx.Burst(p, new Color(1f, 0.5f, 0.15f), 3, 3f, 0.7f, 0.5f); }
                    if (k < 1f) return; cargo = Cargo.Away; cargoWait = Random.Range(150f, 210f); supplyShip.gameObject.SetActive(false); fx.Play("Boom", 1f); shake = Mathf.Max(shake, Vector3.Distance(p, me) < 60f ? 0.6f : 0.2f); fx.Burst(crashAt + Vector3.up, new Color(1f, 0.55f, 0.2f), 70, 10f, 0.8f, 1.1f); for (int i = 0; i < 9; i++) Smoke(crashAt + Vector3.up + Random.insideUnitSphere * 1.6f, Random.insideUnitSphere * 2.5f + Vector3.up * 2.4f, 4f, 3f);
                    AddSupply(crashAt, 3, true); Toast("It's down! Follow the smoke"); break;
            }
        }
        float CargoHeight(Vector3 p, Vector3 me) { float g = 0f; for (int i = 0; i < 4; i++) { var q = p + cargoDir * i * 16f; g = Mathf.Max(g, solids.Ground(q.x, q.z)); } return g + Mathf.Clamp(me.y + 3f - g, 27f, 62f); }     // over the trees, level with a flying player
        void Flash(float f) { if (shipFlash == null) shipFlash = new MaterialPropertyBlock(); shipFlash.SetColor("_Tint", Color.Lerp(Color.white, new Color(3f, 2.4f, 1.8f), f)); foreach (var r in shipBody) r.SetPropertyBlock(f > 0f ? shipFlash : null); }

        /// <summary>Is p inside the ship? (for shots)</summary>
        bool InShip(Vector3 p) { if (!ShipThere) return false; Vector3 d = p - cargoAt; return new Vector2(d.x, d.z).sqrMagnitude < 5.4f * 5.4f && Mathf.Abs(d.y) < 2.6f; }
        void HitShip(float power, Vector3 at)
        {
            cargoHp -= power; cargoHurt = 0.08f; fx.Play("Armor", 0.5f, 0.1f, 0.05f); fx.Burst(at, new Color(1f, 0.75f, 0.4f), 8, 3.4f, 0.3f, 0.35f); if (cargoHp > 0f) return;
            cargo = Cargo.Falling; cargoT = 0f; crashFrom = cargoAt; fx.Play("Boom", 0.8f); fx.Play("LevelClear", 0.5f); fx.Burst(cargoAt, new Color(1f, 0.6f, 0.25f), 50, 8f, 0.7f, 0.9f); shake = 0.3f; save.ships++; Big("Got it!"); nyxRig?.Face("Happy", 1.2f);
            // Somewhere open to come down, ahead of it if possible.
            bool found = false; for (int r = 0; r < 7 && !found; r++) for (int i = 0; i < 10 && !found; i++) { float turn = (i % 2 == 0 ? 1f : -1f) * (i + 1) / 2 * 36f; var p = cargoAt + Quaternion.Euler(0f, turn, 0f) * cargoDir * (34f + r * 16f); p.y = land.Height(p.x, p.z); if (Open(p)) { crashAt = p; found = true; } }
            if (!found) { Vector3 me = Me; var p = me; p.y = land.Height(p.x, p.z); float best = 1e9f; foreach (var l in lanterns) { var q = new Vector3(l.area.lx + 5f, l.area.ly, l.area.lz + 5f); if ((q - me).sqrMagnitude < best) { best = (q - me).sqrMagnitude; p = q; } } crashAt = p; crashAt.y = Mathf.Max(0.3f, solids.Floor(p.x, p.z, p.y + 1f)); }
        }

        // ---------------------------------------------------------------- smoke

        class Puff { public Transform view; public Renderer look; public Vector3 pos, vel; public float t, life, size; }
        readonly List<Puff> puffs = new List<Puff>(); int nextPuff;
        void Smoke(Vector3 at, Vector3 vel, float size, float life) { if (quick) return; var p = puffs[nextPuff++ % puffs.Count]; p.pos = at; p.vel = vel + Random.insideUnitSphere * 0.5f; p.t = 0f; p.life = life * Random.Range(0.8f, 1.2f); p.size = size * Random.Range(0.8f, 1.25f); p.view.gameObject.SetActive(true); }
        void StepSmoke(float dt)
        {
            var turn = cam.transform.rotation * Quaternion.Euler(-90f, 0f, 0f); foreach (var p in puffs) { if (p.t >= p.life) { if (p.view.gameObject.activeSelf) p.view.gameObject.SetActive(false); continue; } p.t += dt; float k = p.t / p.life; p.pos += p.vel * dt; p.view.SetPositionAndRotation(p.pos, turn); p.view.localScale = Vector3.one * p.size * Mathf.Lerp(0.6f, 2.4f, k); p.look.sharedMaterial.color = new Color(0.24f, 0.25f, 0.28f, 0.62f * Mathf.Clamp01(k * 8f) * (1f - k)); }
        }

        void StepLife(float dt) { Vector3 me = Me; StepPatrols(dt, me); StepSupplies(dt, me); StepSupplyShip(dt, me); StepSmoke(dt); }

        void LifeSigns(Vector3 me, float w, float h)
        {
            if (cargo == Cargo.Cross && Vector3.Distance(cargoAt, me) < 260f) ShipSign(cargoAt, me, w, h, 30f); if (cargo == Cargo.Falling) return; Supply s = null; float best = arms.HasGun && !arms.NeedsAmmo ? 0f : 160f; foreach (var q in supplies) { if (q.gone) continue; float d = Vector3.Distance(q.pos, me); if (q.once) d *= 0.2f; if (d < (q.once ? 160f : best)) { best = d; s = q; } }
            if (s != null) Sign(s.pos + Vector3.up * 2f, me, s.once ? new Color(0.95f, 0.5f, 0.15f, 0.95f) : new Color(0.16f, 0.36f, 0.62f, 0.92f), s.what == 1 || s.what == 3 ? (int)Gun.Comet : (int)Gun.Spark, null, w, h);
        }
    }
}
