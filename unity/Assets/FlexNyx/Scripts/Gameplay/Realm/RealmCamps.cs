using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// What makes three of the alien camps different from the first one. Ancient Forest: a Sniper on a wooden tower; hide behind trunks and shoot the
    /// tower's legs. Tropical Beach: when the guards are beaten, climb on their big cannon and shoot down what lands from the sky for 40 seconds. The
    /// castle: the Captain in his walking machine (RealmWalker.cs). Each is played until it is won once; a camp counts as beaten only after it.
    /// </summary>
    public partial class RealmLevel
    {
        /// <summary>Big adventures done, as bits in save.bigs. The numbers are in players' saves: never change them.</summary>
        enum Big_ { Tower, Cannon, Walker, Slide, Power, Giant, Glide, Egg, Frog, Conga, Wave, Gerald, Concert, Swallowed, Folk, Horde }
        bool Did(Big_ b) => (save.bigs & 1 << (int)b) != 0; void Done(Big_ b) { save.bigs |= 1 << (int)b; GameState.Save(); }

        void SetUpCamps()
        {
            for (int i = 1; i < posts.Count; i++) if ((save.campsBeaten & 1 << i) != 0 && !Did(i == 1 ? Big_.Walker : i == 2 ? Big_.Cannon : Big_.Tower)) posts[i].away = 0f;
            if (!Did(Big_.Tower)) BuildTower(FlatNear(posts[3].at, 11f, 16f, new Vector3(-13f, 0f, 392f))); cannonAt = FlatNear(posts[2].at, 8f, 14f, posts[2].at + Vector3.one * 500f); BuildCannon(); SetUpWalker();
        }
        /// <summary>The flattest free spot on a ring around here, away from something else.</summary>
        Vector3 FlatNear(Vector3 c, float r0, float r1, Vector3 not)
        {
            Vector3 best = c; float score = 1e9f; for (float r = r0; r <= r1; r += 2f) for (int i = 0; i < 24; i++) { float a = i * 0.2618f; var p = new Vector3(c.x + Mathf.Sin(a) * r, 0f, c.z + Mathf.Cos(a) * r); p.y = land.Height(p.x, p.z); if (p.y < 0.6f) continue; float s = Mathf.Abs(p.y - c.y); for (int k = 0; k < 6; k++) { float x = p.x + Mathf.Sin(k) * 2.8f, z = p.z + Mathf.Cos(k) * 2.8f; s += Mathf.Abs(land.Height(x, z) - p.y) * 2f; } var q = p; if (solids.Push(ref q, 3f, 3f)) s += 20f; q = p; if (r1 > 30f && solids.Push(ref q, 9f, 6f)) s += 15f; not.y = p.y; if (Vector3.Distance(not, p) < 8f) s += 20f; if (s < score) { score = s; best = p; } } return best;
        }

        /// <summary>The guards of camp i are gone. True while its own adventure still has to be won.</summary>
        bool CampBusy(int i, float dt) => i == 1 ? WalkerBusy() : i == 2 ? !Did(Big_.Cannon) : i == 3 && !Did(Big_.Tower);
        void StepCamps(float dt) { StepTower(dt); StepCannon(dt); StepWalker(dt); }

        // ---------------------------------------------------------------- the Sniper's tower

        class Leg { public Transform view; public RealmLayout.Deck deck; public float hp = 4f, shakeT; public Vector3 at; }
        Transform tower; Vector3 towerAt, laserAt; readonly List<Leg> legs = new List<Leg>(); CharacterRig sniper; Transform sniperView; LineRenderer laser; float laserT, laserWait, towerFall = -1f, towerYaw; bool toldTower; enum Laser { Sweep, Lock, Rest } Laser laserDo;
        const float TowerHigh = 9f; Vector3 LaserEye => sniperView.position + Vector3.up * 1.25f + sniperView.forward * 0.6f;

        void BuildTower(Vector3 at)
        {
            towerAt = at; tower = new GameObject("Sniper tower").transform; tower.SetParent(transform, false); tower.position = at; Part("SnipeTower", tower, Vector3.zero); foreach (float x in new[] { -2f, 2f }) foreach (float z in new[] { -2f, 2f })
                {
                    var g = new Leg { view = new GameObject("leg").transform, at = at + new Vector3(x, 0f, z) }; g.view.SetParent(tower, false); g.view.localPosition = new Vector3(x, 0f, z); Part("TowerLeg", g.view, Vector3.zero); g.deck = Pillar(g.at, 0.32f, 8f); legs.Add(g); foreach (float y in new[] { 1.4f, 3.2f }) marks.Add(new Mark { pos = g.at + Vector3.up * y, r = 1.05f, foe = true, live = () => towerFall < 0f && g.hp > 0f && tower != null, hit = (p, d) => HitLeg(g, p) });
                }
            sniperView = new GameObject("Sniper").transform; sniperView.SetParent(tower, false); sniperView.localPosition = Vector3.up * TowerHigh; sniper = CharacterRig.SpawnGrey(sniperView, 3, 1.7f * GreyTall); if (sniper != null) { foreach (var r in sniper.Renderers) { r.sharedMaterials = new[] { suit, glass }; r.receiveShadows = false; } sniper.Play("Aim", 0f); }
            laser = NewLine(true); Fade(laser, 0f, Pink); laserAt = at + Vector3.forward * 20f; towerYaw = 0f;
        }
        void HitLeg(Leg g, float power)
        {
            g.hp -= power; g.shakeT = 0.3f; fx.Play("Crack", 0.5f, 0.15f, 0.05f); fx.Burst(g.at + Vector3.up * 1.8f, new Color(0.75f, 0.5f, 0.28f), 12, 4f, 0.25f, 0.5f); fightT = 6f; if (g.hp > 0f) return; Destroy(g.view.gameObject); solids.Remove(g.deck); fx.Play("Crack", 1f); fx.Burst(g.at + Vector3.up * 2f, new Color(0.75f, 0.5f, 0.28f), 50, 7f, 0.4f, 0.9f); int n = legs.FindAll(q => q.hp <= 0f).Count;
            if (n < 2) { Big("One leg down!"); tower.rotation = Quaternion.LookRotation(Vector3.forward) * Quaternion.Euler((g.at.z - towerAt.z) * 2.2f, 0f, -(g.at.x - towerAt.x) * 2.2f); return; }
            Vector3 lean = Vector3.zero; foreach (var q in legs) if (q.hp <= 0f) lean += q.at - towerAt; if (lean.sqrMagnitude < 0.1f) lean = Me - towerAt; lean.y = 0f; towerYaw = Mathf.Atan2(lean.x, lean.z) * Mathf.Rad2Deg; towerFall = 0f; foreach (var q in legs) if (q.hp > 0f) solids.Remove(q.deck); fx.Play("Crack", 1f); fx.Play("Whoosh", 0.8f); Fade(laser, 0f, Pink); Big("Timber!");
        }
        void StepTower(float dt)
        {
            if (tower == null) return; float d = Vector3.Distance(Me, towerAt); bool show = d < 420f; if (tower.gameObject.activeSelf != show) tower.gameObject.SetActive(show); foreach (var g in legs) if (g.shakeT > 0f && g.view != null) { g.shakeT -= dt; g.view.localPosition = g.at - towerAt + Random.insideUnitSphere * 0.08f * (g.shakeT > 0f ? 1f : 0f); }
            if (towerFall >= 0f)
            {
                float was = towerFall; towerFall += dt; float k = Mathf.Clamp01(towerFall / 1.5f); tower.rotation = Quaternion.AngleAxis(86f * k * k, Quaternion.Euler(0f, towerYaw, 0f) * Vector3.right); if (was < 1.5f && towerFall >= 1.5f) { shake = 1.2f; fx.Play("Boom", 1f); Vector3 top = towerAt + Quaternion.Euler(0f, towerYaw, 0f) * Vector3.forward * 9f; for (int i = 0; i < 8; i++) Smoke(top + Random.insideUnitSphere * 3f, Vector3.up * 2f, 3.5f, 2f); fx.Burst(top + Vector3.up, new Color(0.75f, 0.5f, 0.28f), 90, 9f, 0.5f, 1.1f); fx.Play("Beamed", 1f); fx.Burst(top + Vector3.up * 2f, BeamGreen, 60, 5f, 0.4f, 1.4f); Moths(10, top + Vector3.up); save.aliens++; AddSoul(top + Vector3.up * 1.5f, true, false); Destroy(sniperView.gameObject); Drop(PickKind.Gun, Gun.GreyLance, GunInfo.Of(Gun.GreyLance).load * 2, top + Vector3.up); Done(Big_.Tower); if (greys.Alive(posts[3].group) == 0 && !posts[3].here) { CampBeaten(3); } }
                if (towerFall > 9f && d > 60f) { Destroy(tower.gameObject); tower = null; marks.RemoveAll(m => m.live == null); } return;
            }
            Vector3 me = mode == Mode.Walk ? walk.Position + Vector3.up * 0.95f : Me; bool awake = d < 62f && (mode == Mode.Walk || mode == Mode.Fly) && !Talking && !BirdFights && !Sheltered && !Unseen; if (!awake) { Fade(laser, 0f, Pink); laserDo = Laser.Sweep; laserT = 0f; laserAt = Vector3.Lerp(laserAt, towerAt + new Vector3(Mathf.Sin(Time.time * 0.3f), 0f, Mathf.Cos(Time.time * 0.3f)) * 22f, dt); return; }
            if (!toldTower) { toldTower = true; Say("Nyx", "Red light! He has us in his sights. Get behind a tree when it finds you."); Say("Flex", "And that tower has wooden legs. I like wooden legs."); }
            fightT = Mathf.Max(fightT, 2f); Vector3 eye = LaserEye; sniperView.rotation = Quaternion.Slerp(sniperView.rotation, Quaternion.Euler(0f, Bearing(towerAt, laserAt), 0f), 8f * dt); bool clear = greys.Clear(eye + (me - eye).normalized * 3.5f, me); laserT += dt;
            switch (laserDo)
            {
                case Laser.Sweep: { Vector3 want = me + new Vector3(Mathf.Sin(Time.time * 1.7f), 0f, Mathf.Cos(Time.time * 1.3f)) * (clear ? 0.8f : 4f); laserAt = Vector3.MoveTowards(laserAt, want, (mode == Mode.Fly ? 24f : 9.5f) * dt); Beam_(0.10f, 0.45f); if (clear && Vector3.Distance(laserAt, me) < 1.6f && laserT > 1.6f) { laserDo = Laser.Lock; laserT = 0f; fx.Play("Charge", 0.7f); } break; }
                case Laser.Lock: { if (laserT < 0.55f) laserAt = Vector3.MoveTowards(laserAt, me, 12f * dt); Beam_(0.10f + laserT * 0.16f, 0.6f + laserT * 0.4f); if (laserT < 1.1f * Mathf.Lerp(1f, Difficulty.Room, 0.5f)) break; laserDo = Laser.Rest; laserT = 0f; laserWait = 1.9f; fx.Play("Zap", 1f); fx.Play("Comet", 0.5f); sniper?.Restart("Fire"); Vector3 dir = (laserAt - eye).normalized; float along = Vector3.Dot(me - eye, dir), off = (eye + dir * along - me).magnitude; float reach = 70f; for (float s = 3.5f; s < reach; s += 0.8f) if (solids.Inside(eye + dir * s, 0.25f)) { reach = s; break; } laserAt = eye + dir * reach; fx.Burst(laserAt, Pink, 20, 5f, 0.3f, 0.4f); if (off < (mode == Mode.Fly ? 1.5f : 0.75f) && along < reach && !noHurt) { fx.Burst(me, Pink, 24, 4f, 0.3f, 0.5f); Hurt("The Sniper got you! Use the trees"); } break; }
                case Laser.Rest: Beam_(0.5f * Mathf.Clamp01(0.25f - laserT) * 4f, Mathf.Clamp01(1f - laserT * 4f)); if (laserT > laserWait) { laserDo = Laser.Sweep; laserT = 0f; } sniper?.Play("Aim", 0.2f); break;
            }
            void Beam_(float wide, float a) { Vector3 dir = laserAt - eye, end = laserAt; for (float s = 3.5f; s < dir.magnitude; s += 1f) if (solids.Inside(eye + dir.normalized * s, 0.25f)) { end = eye + dir.normalized * s; break; } Straight(laser, eye, end, wide, wide * 0.4f); Fade(laser, a, new Color(1f, 0.16f, 0.25f)); }
        }

        // ---------------------------------------------------------------- the cannon on the beach

        class Gunner_ { public float yaw, pitch = 24f, t, wait, next, kick; public int shot, landed; } Gunner_ gunner; Vector3 cannonAt; Transform cannonBase, cannonGun; bool toldCannon; float cannonHot; class Pod { public Vector3 pos, to; public float v; public Transform view; public Transform light; } readonly List<Pod> pods = new List<Pod>(); const float CannonTime = 40f; int podsShot;
        void BuildCannon()
        {
            cannonBase = new GameObject("Alien cannon").transform; cannonBase.SetParent(transform, false); cannonBase.position = cannonAt; Part("CannonBase", cannonBase, Vector3.zero); cannonGun = new GameObject("gun").transform; cannonGun.SetParent(cannonBase, false); cannonGun.localPosition = Vector3.up * 2.35f; Part("CannonGun", cannonGun, Vector3.zero); cannonGun.localRotation = Quaternion.Euler(-18f, 0f, 0f); Pillar(cannonAt, 1.9f, 1.2f); if (Did(Big_.Cannon)) { cannonGun.localRotation = Quaternion.Euler(28f, 30f, 12f); cannonHot = 1f; }
        }
        void StepCannon(float dt)
        {
            float d = Vector3.Distance(Me, cannonAt); bool show = d < 420f; if (cannonBase.gameObject.activeSelf != show) cannonBase.gameObject.SetActive(show); if (Did(Big_.Cannon) && gunner == null) { if (d < 60f && Mathf.Repeat(Time.time, 0.5f) < dt) Smoke(cannonGun.position + cannonGun.forward * 3f, Vector3.up * 1.5f, 1.4f, 2f); StepPods(dt); return; }
            if (gunner == null)
            {
                StepPods(dt); bool free = greys.Alive(posts[2].group) == 0 && posts[2].here; if (!free) { cannonBase.Rotate(0f, 9f * dt, 0f); if (d < 34f && toastT <= 0f && !toldCannon && mode == Mode.Walk) { toldCannon = true; Say("Flex", "That's a very big cannon."); Say("Nyx", "And they stopped watching it to watch you. Beat the guards, then climb on."); } return; }
                bool guns_ = greys.shots.Exists(s => s.on); if (d < 40f && toastT <= 0f && d > 4f) Toast(mode == Mode.Fly ? "Land by the cannon" : "Climb on the cannon!"); if (mode == Mode.Walk && d < 4.2f && !Loaded && walk.OnGround && !guns_) { gunner = new Gunner_ { yaw = cannonBase.eulerAngles.y, next = 1.6f }; podsShot = 0; fx.Play("Charge", 0.8f); fx.PlayMusic("LightDrop", 0.4f); Big("Here they come!"); tip = "Aim with your left thumb, FIRE to blast them out of the sky"; tipT = 5f; flexRig?.Play("Idle", 0.1f); }
                return;
            }
        }
        /// <summary>Runs instead of walking while Flex sits on the cannon.</summary>
        void Gunner(float dt)
        {
            var g = gunner; g.t += dt; g.wait -= dt; g.kick = Mathf.Max(0f, g.kick - dt * 5f); Vector2 st = input.Steer; g.yaw += st.x * 105f * dt + input.Look.x; g.pitch = Mathf.Clamp(g.pitch + st.y * 62f * dt + input.Look.y * 0.6f, -6f, 78f); cannonBase.rotation = Quaternion.Euler(0f, g.yaw, 0f); cannonGun.localRotation = Quaternion.Euler(-g.pitch, 0f, 0f); Vector3 dir = cannonGun.rotation * Vector3.forward, eye = cannonGun.position, seat = cannonAt + cannonBase.rotation * new Vector3(0f, 1.0f, -2.0f);
            walk.Position = seat; bodyYaw = g.yaw; SyncFlex(); flexRig?.Play("Idle", 0.2f); nyxView.position = Vector3.Lerp(nyxView.position, seat + cannonBase.rotation * new Vector3(3.2f, 3f, 1f), 3f * dt); nyxView.rotation = cannonBase.rotation; nyxRig?.Play("Hover", 0.2f);
            Vector3 want = eye - Quaternion.Euler(-g.pitch * 0.62f, g.yaw, 0f) * Vector3.forward * 8.5f + Vector3.up * 2.6f; want.y = Mathf.Max(want.y, solids.Ground(want.x, want.z) + 0.8f); camPos = Vector3.Lerp(camPos, want, 1f - Mathf.Exp(-12f * dt)); cam.transform.SetPositionAndRotation(camPos + (shake > 0f ? Random.insideUnitSphere * 0.08f * shake : Vector3.zero), Quaternion.LookRotation(eye + dir * 30f - camPos)); cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Fov + 4f, 4f * dt); camYaw = g.yaw; shadow.gameObject.SetActive(false);
            // A little help: the shot bends to the nearest pod it nearly points at.
            Pod aim = null; float best = 9f; foreach (var p in pods) { float a = Vector3.Angle(dir, p.pos - eye); if (a < best) { best = a; aim = p; } } if (input.Fire && g.wait <= 0f) { g.wait = 0.3f; g.kick = 1f; fx.Play("Boom", 0.45f, 0.12f); fx.Play("Comet", 0.6f, 0.08f); shake = Mathf.Max(shake, 0.25f); Vector3 from = eye + dir * 4.5f; fx.Burst(from, Lime, 14, 6f, 0.4f, 0.3f); if (aim != null) { blasts.Add(new Blast { pos = from, pod = aim }); g.shot++; } else blasts.Add(new Blast { pos = from, dir = dir * 95f }); }
            StepPods(dt); g.next -= dt; float left_ = CannonTime - g.t; if (g.next <= 0f && left_ > 3f) { g.next = Mathf.Lerp(2.7f, 1.5f, g.t / CannonTime) * Difficulty.Room; float a = (g.yaw + Random.Range(-65f, 65f)) * Mathf.Deg2Rad, r = Random.Range(26f, 48f); var to = cannonAt + new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r); to.y = solids.Ground(to.x, to.z); if (to.y < 0.4f) { a += Mathf.PI * 0.6f; to = cannonAt + new Vector3(Mathf.Sin(a) * 26f, 0f, Mathf.Cos(a) * 26f); to.y = Mathf.Max(0.3f, solids.Ground(to.x, to.z)); } var p = new Pod { to = to, pos = to + new Vector3(Random.Range(-14f, 14f), 78f, Random.Range(-14f, 14f)), view = new GameObject("Pod").transform }; p.v = 78f / 8.5f; p.view.SetParent(transform, false); Part("GreyShip", p.view, Vector3.up * 0.6f, 0.13f); p.light = Beam("Pod light", 1.2f, 80f, Lime, out var look); look.sharedMaterial.SetFloat("_Power", 0.35f); p.light.position = to; pods.Add(p); fx.Play("Beam", 0.35f, 0.2f); }
            if (input.ActionPressed) { OffCannon(); Toast("You left the cannon. Climb on to try again"); return; }
            if (g.t < CannonTime) return; OffCannon(); cannonHot = 1f; shake = 1.1f; fx.Play("Boom", 1f); fx.Play("Crack", 1f); fx.Burst(cannonGun.position, new Color(1f, 0.6f, 0.3f), 90, 10f, 0.6f, 1f); for (int i = 0; i < 10; i++) Smoke(cannonGun.position + Random.insideUnitSphere * 2f, Vector3.up * 3f, 3f, 2.4f); cannonGun.localRotation = Quaternion.Euler(28f, 30f, 12f); walk.Position += cannonBase.rotation * Vector3.back * 2.5f; walk.Reset(new Vector3(walk.Position.x, solids.Floor(walk.Position.x, walk.Position.z, walk.Position.y), walk.Position.z), g.yaw); Big("It's melting!"); Moths(10 + podsShot * 2, cannonGun.position); Say("Flex", podsShot > 11 ? $"{podsShot} of them! I'm keeping count forever." : "It was like that when we found it."); Done(Big_.Cannon);
        }
        void OffCannon() { gunner = null; fx.PlayMusic(RealmMusic, 1.5f); foreach (var p in pods) { Destroy(p.view.gameObject); Destroy(p.light.gameObject); } pods.Clear(); camPos = WalkCameraWant(); }
        class Blast { public Vector3 pos, dir; public Pod pod; public float t; public Renderer view; } readonly List<Blast> blasts = new List<Blast>();
        void StepPods(float dt)
        {
            for (int i = blasts.Count - 1; i >= 0; i--)
            {
                var b = blasts[i]; b.t += dt; if (b.view == null) b.view = fx.Glow(transform, Lime, 2.2f); if (b.pod != null) { if (!pods.Contains(b.pod)) { b.pod = null; b.dir = b.dir.sqrMagnitude < 1f ? Vector3.up * 95f : b.dir; } else { b.dir = (b.pod.pos + Vector3.up - b.pos).normalized * 95f; if ((b.pod.pos + Vector3.up - b.pos).magnitude < 95f * dt + 1.5f) { Pop(b.pod); podsShot++; b.t = 99f; } } } b.pos += b.dir * dt; b.view.transform.SetPositionAndRotation(b.pos, cam.transform.rotation); bool land_ = b.pos.y < solids.Ground(b.pos.x, b.pos.z) + 0.3f; if (land_) Bang(b.pos, 4f, 4f, null); if (b.t > 2f || land_) { Destroy(b.view.gameObject); blasts.RemoveAt(i); }
            }
            for (int i = pods.Count - 1; i >= 0; i--)
            {
                var p = pods[i]; p.pos = Vector3.MoveTowards(p.pos, p.to, p.v * dt); p.view.SetPositionAndRotation(p.pos, Quaternion.Euler(0f, Time.time * 90f, 0f)); if (p.pos.y > p.to.y + 0.1f) continue; Destroy(p.view.gameObject); Destroy(p.light.gameObject); pods.RemoveAt(i); fx.Play("Crack", 0.6f); shake = Mathf.Max(shake, 0.4f); fx.Burst(p.to + Vector3.up, new Color(0.9f, 0.8f, 0.6f), 26, 5f, 0.4f, 0.7f); if (greys.Alive(posts[2].group) < 4) AddGrey(GreyKind.Scout, p.to, posts[2].group, 40f, false); greys.Wake(posts[2].group);
            }
        }
        void Pop(Pod p) { pods.Remove(p); fx.Play("Boom", 0.8f, 0.15f); shake = Mathf.Max(shake, 0.3f); fx.Burst(p.pos + Vector3.up, new Color(0.7f, 1f, 0.45f), 60, 9f, 0.5f, 0.9f); fx.Burst(p.pos + Vector3.up, BeamGreen, 30, 5f, 0.4f, 1.1f); Destroy(p.view.gameObject); Destroy(p.light.gameObject); Moths(1, p.pos); save.aliens++; }
        void CampHud(float w, float h)
        {
            if (ride != null) return; if (gunner != null) { var r = new Rect(w * 0.5f - 110f, HeartsY + 58f, 220f, 14f); Box(new Rect(r.x - 3f, r.y - 3f, r.width + 6f, r.height + 6f), new Color(0.05f, 0.1f, 0.18f, 0.7f), 10f); Box(new Rect(r.x, r.y, r.width * Mathf.Clamp01(1f - gunner.t / CannonTime), r.height), new Color(0.6f, 1f, 0.35f), 7f); button.fontSize = 14; Label(new Rect(0f, r.yMax + 4f, w, 20f), $"{podsShot} shot down", button, Color.white); Vector3 v = cam.WorldToViewportPoint(cannonGun.position + cannonGun.forward * 40f); TouchHud.Disc(v.x * w, (1f - v.y) * h, 9f, new Color(0.6f, 1f, 0.35f, 0.6f), Color.white); }
            WalkerHud(w, h);
        }
    }
}
