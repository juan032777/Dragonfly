using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Every gun has a job the glove can't do well, and twelve secrets have a gun's picture on them: a treasure that needs that gun. Never needed for the
    /// story and not part of the 100% number. If he owns the gun but left it on the rack, he gets it on loan while he is there.
    /// </summary>
    public partial class RealmLevel
    {
        enum Riddle { Honey, Rock, Sunken, Machine, Eye, Pad }
        class Secret { public int i; public Riddle kind; public Gun gun; public bool level, side, told, wrong; public Vector3 stone, at, land; public float yaw, hp = 1f, t, note, off; public int state, step; public Transform root, thing, lit, extra; public Mark mark; public Material pic; public GameObject ringOn, ringOff; public Renderer glow; public bool awake; }
        readonly List<Secret> secrets = new List<Secret>(); const int Secrets = 12; const float HoneyHp = 10f, HoneyHeal = 3f;
        /// <summary>Which gun the shot that is hitting something came from.</summary>
        Gun hitGun = Gun.None;
        static bool Automatic(Gun g) => g == Gun.Hornet || g == Gun.Comet || g == Gun.GreyRifle;
        static bool Fits(Secret s, Gun g) => s.gun == Gun.Hornet ? Automatic(g) : g == s.gun;

        void SetUpSecrets()
        {
            // Open world. Each is looked for near a well-known place, on open ground.
            Out(0, Riddle.Honey, Gun.Hornet, -160f, -440f); Out(1, Riddle.Honey, Gun.Hornet, 430f, -40f); Out(2, Riddle.Rock, Gun.Acorn, 70f, 300f); Out(3, Riddle.Rock, Gun.Acorn, 455f, -290f); Out(4, Riddle.Sunken, Gun.Bubble, 235f, -345f); Out(5, Riddle.Machine, Gun.Storm, -375f, -185f); Out(6, Riddle.Machine, Gun.Storm, -350f, -430f); Out(7, Riddle.Eye, Gun.GreyLance, 290f, 225f);
            // Levels 1 and 2.
            { var p = TrailRoute.OnWay(128f, 6.2f); var q = TrailRoute.OnWay(131f, 8.6f); In_(8, Riddle.Rock, Gun.Acorn, TRP(new Vector3(p.x, TrailRoute.Ground(p.x, p.z), p.z)), 20f, TRP(new Vector3(q.x, TrailRoute.Ground(q.x, q.z), q.z))); }
            { Vector3 o = TrailRoute.O + new Vector3(600f, 0f, 0f); Vector3 S_(float x, float h, float deep) => o + new Vector3(deep, h / 30f, x / 30f); var s = In_(9, Riddle.Pad, Gun.Bubble, S_(1035f, 0f, -1.3f), -90f, S_(1130f, 0f, 0f)); s.side = true; s.land = S_(1130f, 510f, 0f); }
            { var p = BeachRoute.On(96f, -7f); var s = In_(10, Riddle.Eye, Gun.GreyLance, BP(p), -20f, BP(p) + new Vector3(-34f, 12f, 64f)); s.land = BP(BeachRoute.On(97f, -3.2f)); }
            { Vector3 S_(float x, float h, float deep) => GloomO + new Vector3(deep, h / 30f, x / 30f); var s = In_(11, Riddle.Machine, Gun.Storm, S_(2235f, 440f, -1.3f), -90f, S_(2350f, 440f, -1.2f)); s.side = true; }
            foreach (var s in secrets) Build_(s); SecretMarks();
        }
        void Out(int i, Riddle kind, Gun gun, float x, float z)
        {
            Vector3 best = OpenNear(x, z, 60f), at = best; float score = 1e9f; Vector3 lamp = best; foreach (var a in map.areas) if ((new Vector2(a.lx - x, a.lz - z)).sqrMagnitude < (new Vector2(lamp.x - x, lamp.z - z)).sqrMagnitude || lamp == best) lamp = new Vector3(a.lx, a.ly, a.lz);
            // Clear in front of the stone, for the camera and the shots, and nobody's home.
            bool Good(Vector3 p) { if (!Open(p)) return false; foreach (var k in map.talkers) if ((new Vector2(k.x - p.x, k.z - p.z)).sqrMagnitude < 16f * 16f) return false; Vector3 f_ = Quaternion.Euler(0f, Bearing(lamp, p), 0f) * Vector3.forward, r_ = new Vector3(f_.z, 0f, -f_.x); foreach (float w in new[] { -3.3f, 0f, 3.3f }) { Vector3 b_ = p + r_ * w + Vector3.up * 1.6f, a_ = b_ - f_ * 13f; a_.y = Mathf.Max(a_.y, land.Height(a_.x, a_.z) + 1.6f); if (!Clear(a_, b_)) return false; } return true; }
            if (kind != Riddle.Sunken) for (float r = 0f; r <= 80f; r += 4f) { bool got = false; for (int k = 0; k < 16 && !got; k++) { float a = k * 0.3927f + r; var p = new Vector3(x + Mathf.Sin(a) * r, 0f, z + Mathf.Cos(a) * r); p.y = land.Height(p.x, p.z); if (Good(p)) { best = p; got = true; } } if (got) break; }
            Vector3 G(float px, float pz) => new Vector3(px, land.Height(px, pz), pz);
            if (kind == Riddle.Sunken)
            {
                for (float r = 0f; r <= 90f; r += 4f) for (int k = 0; k < 16; k++) { var p = G(x + Mathf.Sin(k * 0.3927f) * r, z + Mathf.Cos(k * 0.3927f) * r); if (p.y < 0.5f || p.y > 3.5f || land.Slope(p.x, p.z, out _) > 0.5f) continue; var q = p; if (solids.Push(ref q, 1.6f, 2f)) continue; for (int j = 0; j < 12; j++) { var w = G(p.x + Mathf.Sin(j * 0.5236f) * 9f, p.z + Mathf.Cos(j * 0.5236f) * 9f); if (w.y > -1.1f || solids.Hill(w.x, w.z) > 0f) continue; q = w; q.y = 0f; if (solids.Push(ref q, 1.6f, 2f) || r >= score) continue; score = r; best = p; at = w; } }
                at.y = Mathf.Max(at.y, -1.6f) + 0.15f; In_(i, kind, gun, best, Bearing(best, at), at).level = false; var s_ = secrets[secrets.Count - 1]; s_.land = G(best.x - Mathf.Sin(s_.yaw * Mathf.Deg2Rad) * 0.4f + Mathf.Cos(s_.yaw * Mathf.Deg2Rad) * 2.6f, best.z - Mathf.Cos(s_.yaw * Mathf.Deg2Rad) * 0.4f - Mathf.Sin(s_.yaw * Mathf.Deg2Rad) * 2.6f); return;
            }
            float yaw = Bearing(lamp, best); var turn = Quaternion.Euler(0f, yaw, 0f);
            if (kind == Riddle.Eye) { at = best + turn * new Vector3(18f, 26f, 60f); for (int k = 0; k < 24; k++) { float a = yaw + (k % 2 == 0 ? 1f : -1f) * (k + 1) / 2 * 15f; var q = best + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 64f; q.y = Mathf.Max(land.Height(q.x, q.z) + 8f, best.y + 13f); if (!Clear(best + Vector3.up * 1.4f, q) || solids.Inside(q, 3f)) continue; at = q; yaw = a; break; } }
            else { Vector3 q = best + turn * new Vector3(3.3f, 0f, 0.5f), q2 = best + turn * new Vector3(-3.3f, 0f, 0.5f); q = G(q.x, q.z); q2 = G(q2.x, q2.z); at = Mathf.Abs(q.y - best.y) <= Mathf.Abs(q2.y - best.y) ? q : q2; }
            In_(i, kind, gun, best, yaw, at).level = false; turn = Quaternion.Euler(0f, yaw, 0f); var f = best + turn * new Vector3(2.4f, 0f, -0.8f); secrets[secrets.Count - 1].land = kind == Riddle.Eye ? G(f.x, f.z) : at;
        }
        Secret In_(int i, Riddle kind, Gun gun, Vector3 stone, float yaw, Vector3 at) { var s = new Secret { i = i, kind = kind, gun = gun, stone = stone, yaw = yaw, at = at, land = at, level = true, state = (save.gunFinds & 1 << i) != 0 ? 2 : 0 }; secrets.Add(s); return s; }

        void Build_(Secret s)
        {
            s.root = new GameObject("Gun secret " + s.i).transform; s.root.SetParent(transform, false); var st = new GameObject("Stone").transform; st.SetParent(s.root, false); st.SetPositionAndRotation(s.stone, Quaternion.Euler(0f, s.yaw, 0f)); Part("SecretStone", st, Vector3.zero, s.side ? 0.85f : 1.1f);
            { float k = s.side ? 0.85f : 1.1f; Picture(s.gun, st, new Vector3(0f, 1.42f * k, -0.30f * k), 0f, 0.98f * k, out s.pic); s.ringOn = new GameObject("Ring awake"); s.ringOn.transform.SetParent(st, false); Part("StoneRingOn", s.ringOn.transform, Vector3.zero, k, glowMat); s.ringOff = new GameObject("Ring asleep"); s.ringOff.transform.SetParent(st, false); Part("StoneRingOff", s.ringOff.transform, Vector3.zero, k); s.glow = fx.Glow(st, StoneLight, 3.2f * k); s.glow.transform.localPosition = new Vector3(0f, 1.42f * k, -0.42f * k); }
            s.thing = new GameObject("Thing").transform; s.thing.SetParent(s.root, false); s.thing.position = s.at; float face = s.kind == Riddle.Eye ? 0f : s.yaw; s.thing.rotation = Quaternion.Euler(0f, face, 0f);
            switch (s.kind)
            {
                case Riddle.Honey: Part("HoneyLump", s.thing, Vector3.zero, 1.25f, Shiny); break;
                case Riddle.Rock: Part("CrackBoulder", s.thing, Vector3.down * 0.1f, 1.35f); break;
                case Riddle.Sunken: Part("Chest", s.thing, Vector3.zero, 1.2f); { var l = Part("ChestLid", s.thing, new Vector3(0f, 0.73f, 0.5f) * 1.2f, 1.2f); } break;
                case Riddle.Machine: Part("SnackMachine", s.thing, Vector3.zero, s.side ? 1f : 1.25f); s.lit = new GameObject("Lights").transform; s.lit.SetParent(s.thing, false); Part("SnackLit", s.lit, Vector3.zero, s.side ? 1f : 1.25f, glowMat); s.lit.gameObject.SetActive(s.state == 2); break;
                case Riddle.Eye: s.thing.rotation = Quaternion.LookRotation(s.at - s.stone); s.lit = new GameObject("Awake").transform; s.lit.SetParent(s.thing, false); Part("SecretEye", s.lit, Vector3.zero, 3.6f); s.extra = new GameObject("Asleep").transform; s.extra.SetParent(s.thing, false); Part("SecretEyeShut", s.extra, Vector3.zero, 3.6f); s.lit.gameObject.SetActive(s.state == 0); s.extra.gameObject.SetActive(s.state != 0); break;
                case Riddle.Pad: Part("BubbleFlower", s.thing, new Vector3(0f, 0f, 0f), 0.8f); s.extra = new GameObject("High treasure").transform; s.extra.SetParent(s.root, false); s.extra.position = s.land; Part("SeaTreasure", s.extra, Vector3.zero, 1.1f); { var gl = fx.Glow(s.extra, new Color(1f, 0.78f, 0.3f) * 0.5f, 3f); gl.transform.SetPositionAndRotation(s.land + new Vector3(-0.8f, 0.7f, 0f), Quaternion.Euler(0f, 90f, 0f)); } s.extra.gameObject.SetActive(s.state == 0); break;
            }
            Awake_(s, true); if (s.state == 2) Closed(s); s.root.gameObject.SetActive(false);
        }
        static readonly Color StoneLight = new Color(1f, 0.72f, 0.25f); const int StoneLesson = 10;
        /// <summary>Does he own a gun that opens it? Then the ring glows; without one the stone sleeps.</summary>
        bool Owns(Secret s) { for (int g = 1; g <= 9; g++) if (Knows_((Gun)g) && Fits(s, (Gun)g)) return true; return false; }
        void Awake_(Secret s, bool now)
        {
            bool a = s.state == 0 && Owns(s); if (a == s.awake && !now) return; s.awake = a; s.ringOn.SetActive(a); s.ringOff.SetActive(!a); s.glow.enabled = a; if (s.state == 0) s.pic.color = a ? Color.white : new Color(0.34f, 0.38f, 0.46f); if (s.kind == Riddle.Eye) { s.lit.gameObject.SetActive(a); s.extra.gameObject.SetActive(!a); }
        }
        /// <summary>The stone itself is solid too: a flat box, turned with it.</summary>
        void KeepOffStone(Secret s, bool foot)
        {
            if (!foot || sideOn) return; Vector3 o = walk.Position - s.stone; if (Mathf.Abs(o.y) > 2.4f) return; var turn = Quaternion.Euler(0f, s.yaw, 0f); Vector3 l = Quaternion.Inverse(turn) * o; const float X = 1.62f, Z = 0.92f; float px = X - Mathf.Abs(l.x), pz = Z - Mathf.Abs(l.z); if (px <= 0f || pz <= 0f) return;
            if (px < pz) l.x = l.x < 0f ? -X : X; else l.z = l.z < 0f ? -Z : Z; Vector3 p = s.stone + turn * new Vector3(l.x, 0f, l.z); walk.Position = new Vector3(p.x, walk.Position.y, p.z);
        }
        /// <summary>Once for each stone he can open: the camera shows for two seconds what he has to shoot at.</summary>
        void LookAtRiddle(Secret s)
        {
            if ((save.stoneLooks & 1 << s.i) != 0 || s.side || !Taught(StoneLesson) || teach != null || Talking || bot || trailAuto || !walk.OnGround) return; save.stoneLooks |= 1 << s.i; FlexNyx.Save.GameState.MarkDirty(); Vector3 to = s.mark.pos, d = to - (s.stone + Vector3.up * 1.6f); float far = d.magnitude; Vector3 flat = new Vector3(d.x, 0f, d.z).normalized;
            Vector3 from = far > 20f ? s.stone + Vector3.up * 2.2f + d * 0.55f : to - Quaternion.Euler(0f, s.yaw, 0f) * Vector3.forward * 7f + Vector3.up * 1.8f; from.y = Mathf.Max(from.y, solids.Ground(from.x, from.z) + 1.2f); fx.Play("Chime", 0.7f); Glance(from, () => s.mark.pos, 2.2f, Hint(s));
        }
        Secret stoneBy;
        Vector2 StoneSpot() { if (stoneBy == null) return new Vector2(W * 0.5f, H * 0.42f); Vector3 v = cam.WorldToViewportPoint(stoneBy.stone + Vector3.up * 1.5f); return v.z > 0f && v.x > 0.08f && v.x < 0.92f && v.y > 0.3f && v.y < 0.85f ? new Vector2(v.x * W, (1f - v.y) * H) : new Vector2(W * 0.5f, H * 0.42f); }
        Material shiny; Material Shiny { get { if (shiny == null) shiny = new Material(still); return shiny; } }
        /// <summary>A stone whose secret is found: the picture fades, and what hid it is gone.</summary>
        void Closed(Secret s) { Awake_(s, false); s.pic.color = new Color(1f, 1f, 1f, 0.35f); if (s.kind == Riddle.Honey || s.kind == Riddle.Rock || s.kind == Riddle.Sunken) s.thing.gameObject.SetActive(false); }

        /// <summary>What the guns can hit. The side views throw their marks away when he goes in, so theirs are put back each time.</summary>
        void SecretMarks()
        {
            foreach (var s in secrets)
            {
                var q = s; if (s.mark != null) { marks.Remove(s.mark); gloomMarks.Remove(s.mark); } s.mark = new Mark { foe = !s.side, pos = s.kind == Riddle.Sunken ? new Vector3(s.at.x, 0.5f, s.at.z) : s.kind == Riddle.Eye ? s.at : s.at + Vector3.up * (s.kind == Riddle.Pad ? 1.1f : s.side ? 1.2f : 1.2f), r = s.kind == Riddle.Eye ? 3.2f : s.side ? 1.3f : 1.75f, hit = (p, d) => HitSecret(q, p, d), live = () => q.state == 0 && Near_(q) && (!q.side || sideOn && Fits(q, arms.Current)) };
                if (s.side) s.mark.pos.x = (s.i == 11 ? GloomO.x : TrailRoute.O.x + 600f); if (s.i == 9 && trailRoot != null) s.mark.view = sideMark; marks.Add(s.mark); if (s.i == 11) gloomMarks.Add(s.mark);
            }
        }
        bool Near_(Secret s) => s.root.gameObject.activeSelf && s.level == (place == Place.Trail || place == Place.Beach) && (s.stone - Me).sqrMagnitude < 150f * 150f;

        void HitSecret(Secret s, float power, Vector3 dir)
        {
            Vector3 at = s.mark.pos; if (s.state != 0) return;
            if (!Fits(s, hitGun))
            {
                if (s.kind == Riddle.Honey && hitGun != Gun.None) { s.hp = Mathf.Max(0.55f, s.hp - power / HoneyHp); fx.Play("Pop", 0.35f, 0.2f, 0.06f); fx.Burst(at, new Color(1f, 0.75f, 0.2f), 5, 2.4f, 0.22f, 0.3f); if (s.hp > 0.56f || s.wrong) return; }
                else { fx.Play("Ting", 0.6f, 0.1f, 0.06f); fx.Burst(at - dir.normalized * 1.2f, new Color(0.8f, 0.82f, 0.86f), 6, 2.2f, 0.2f, 0.3f); }
                if (s.wrong && tipT > 0f || Fits(s, arms.Current)) return; s.wrong = true; tip = s.kind == Riddle.Honey ? "The honey grows back. It needs a gun that shoots faster" : "Look at the picture on the stone: it needs that gun"; tipT = 4.5f; return;
            }
            switch (s.kind)
            {
                case Riddle.Honey: s.hp -= power / HoneyHp; s.off = 0.12f; fx.Play("Pop", 0.4f, 0.25f, 0.05f); fx.Burst(at + Random.insideUnitSphere * 0.7f, new Color(1f, 0.75f, 0.2f), 8, 3.2f, 0.26f, 0.4f); if (s.hp > 0f) return; Shatter_(s, new Color(1f, 0.75f, 0.2f)); break;
                case Riddle.Rock: Shatter_(s, new Color(0.65f, 0.6f, 0.52f)); for (int i = 0; i < 4; i++) Smoke(at + Random.insideUnitSphere, Vector3.up, 2.2f, 1f); break;
                case Riddle.Sunken: s.state = 1; s.t = 0f; s.extra = Piece("Lift bubble", Hub.HubArt.LowSphere(14, 10), glass); s.extra.SetParent(s.root, false); s.extra.localScale = Vector3.zero; fx.Play("Pop", 0.8f); fx.Play("Surf", 0.6f); break;
                case Riddle.Machine: s.state = 1; s.t = 0f; s.step = 0; fx.Play("Zap", 0.9f); fx.Burst(at, Volt, 50, 6f, 0.35f, 0.7f); break;
                case Riddle.Eye: s.state = 1; s.t = 0f; fx.Play("Shatter", 0.8f); fx.Play("Chime", 1f); fx.Burst(s.at, new Color(1f, 0.55f, 0.85f), 90, 14f, 1.2f, 1.2f); s.lit.gameObject.SetActive(false); s.extra.gameObject.SetActive(true); break;
                case Riddle.Pad: s.note = 9f; s.t = 0f; if (s.lit == null) { s.lit = Piece("Bounce bubble", Hub.HubArt.LowSphere(14, 10), glass); s.lit.SetParent(s.root, false); } s.lit.gameObject.SetActive(true); s.lit.position = s.at + Vector3.up * 1.7f; fx.Play("Pop", 0.9f); fx.Burst(at, Soap, 24, 3f, 0.3f, 0.6f); if (!s.wrong) { s.wrong = true; tip = "Jump on the bubble!"; tipT = 4f; } break;
            }
        }
        void Shatter_(Secret s, Color c) { s.state = 1; s.t = 0f; s.thing.gameObject.SetActive(false); shake = Mathf.Max(shake, 0.6f); fx.Play("Boom", 0.8f); fx.Play("Shatter", 0.9f); fx.Burst(s.mark.pos, c, 90, 8f, 0.6f, 1f); Reveal(s); }
        void Reveal(Secret s) { var q = s; Vector3 p = s.land; AddPrize(p, s.kind == Riddle.Honey || s.kind == Riddle.Rock ? s.yaw : Bearing(p, Me) + 180f, Gold, () => GunWin(q, p + Vector3.up)); }
        void GunWin(Secret s, Vector3 at)
        {
            if (s.state == 2) return; s.state = 2; Closed(s); save.gunFinds |= 1 << s.i; int n = Count(save.gunFinds); Moths(50, at); if (n % 4 == 0) { save.golden++; soulFlash = 1.6f; Drop(PickKind.Ammo, Gun.None, 0, at); } Big(n == Secrets ? "Every gun secret!" : n % 4 == 0 ? "Golden heart!" : "Gun secret!"); Toast(n == Secrets ? "All 12 gun secrets. 300 moths more!" : $"Gun secret {n} of {Secrets}"); if (n == Secrets) Moths(300, at); fx.Play("LevelClear", 0.8f); fx.Play("MothGold", 0.9f); fx.Burst(at, Gold, 70, 6f, 0.4f, 1.1f); nyxRig?.Face("Happy", 1.5f); GameState.Save();
        }

        // ---------------------------------------------------------------- the loop

        void StepSecrets(float dt)
        {
            Vector3 me = Me; bool foot = mode == Mode.Walk, inLevel = place == Place.Trail || place == Place.Beach; Secret by = null; float byD = 9f;
            foreach (var s in secrets)
            {
                float d = Vector3.Distance(s.stone, me); bool on = d < 190f && s.level == inLevel && (inLevel || place == Place.Out); if (s.root.gameObject.activeSelf != on) s.root.gameObject.SetActive(on); if (!on) continue; if (d < byD && s.state < 2) { byD = d; by = s; } if (d < 25f && !s.level && (save.gunSeen & 1 << s.i) == 0) { save.gunSeen |= 1 << s.i; GameState.MarkDirty(); }
                Awake_(s, false); if (d > 14f) s.told = false; if (s.awake) { s.glow.transform.rotation = cam.transform.rotation; LevelFx.SetGlow(s.glow, StoneLight * (0.2f + 0.08f * Mathf.Sin(s.t * 2.6f))); } KeepOffStone(s, foot); if (s.awake && d < 60f && Random.value < dt * 2.5f) fx.Mote(s.stone + Quaternion.Euler(0f, s.yaw, 0f) * new Vector3(Random.Range(-0.6f, 0.6f), Random.Range(0.9f, 2.1f), -0.5f), Vector3.up * 0.4f, Gold, 0.22f, 0.9f); s.t += dt;
                switch (s.kind)
                {
                    case Riddle.Honey: if (s.state != 0) break; s.hp = Mathf.Min(1f, s.hp + HoneyHeal / HoneyHp * dt); if (s.off > 0f) s.off -= dt; s.thing.localScale = Vector3.one * (0.55f + 0.45f * s.hp + (s.off > 0f ? 0.05f * Mathf.Sin(s.t * 90f) : 0f)); KeepOff(s, 1.35f, foot); break;
                    case Riddle.Rock: if (s.state == 0) KeepOff(s, 1.6f, foot); break;
                    case Riddle.Machine: if (!s.side) KeepOff(s, 1.25f, foot); StepMachine(s, dt); break;
                    case Riddle.Sunken: StepSunken(s, dt); break;
                    case Riddle.Eye:
                        if (s.state == 0) { s.thing.position = s.at + Vector3.up * Mathf.Sin(s.t * 1.1f) * 0.5f; s.mark.pos = s.thing.position; if (s.awake && d < 45f && Random.value < dt * 5f) fx.Mote(s.stone + Vector3.up * 1.6f, (s.at - s.stone).normalized * 9f, new Color(1f, 0.6f, 0.9f), 0.35f, 1.6f); }
                        else if (s.state == 1) { if (s.t < 1.6f) fx.Mote(Vector3.Lerp(s.at, s.land + Vector3.up, s.t / 1.6f), Vector3.zero, Gold, 1.1f, 0.6f); else if (s.t - dt < 1.6f || s.step == 0) { s.step = 1; fx.Play("Star", 1f); fx.Burst(s.land + Vector3.up, Gold, 50, 5f, 0.4f, 0.9f); Reveal(s); } } break;
                    case Riddle.Pad: StepPad_(s, dt); break;
                }
            }
            foreach (var s in secrets) s.mark.pull = Fits(s, arms.Current) && (s.stone - me).sqrMagnitude < 200f ? 25f : 0f; stoneBy = by; StepLoan(dt, by, foot); StepPads(dt, foot);
        }
        /// <summary>He can't walk through it.</summary>
        void KeepOff(Secret s, float r, bool foot) { if (!foot || sideOn) return; Vector3 o = walk.Position - s.at; if (Mathf.Abs(o.y) > 2.2f) return; o.y = 0f; float m = o.magnitude; if (m < r && m > 0.01f) { Vector3 p = walk.Position + o * ((r - m) / m); walk.Position = p; } }
        void StepMachine(Secret s, float dt)
        {
            if (s.state == 2) { return; } if (s.state != 1) { if (s.t > 0.12f && Random.value < dt * 0.5f) fx.Burst(s.at + Vector3.up * (s.side ? 2.9f : 3.6f), Volt, 4, 1.4f, 0.16f, 0.25f); return; }
            bool on = s.t > 1.1f || Mathf.Sin(s.t * 47f) > 0.2f; if (s.lit.gameObject.activeSelf != on) s.lit.gameObject.SetActive(on); s.thing.localRotation = Quaternion.Euler(0f, s.yaw, s.t < 4f ? 1.6f * Mathf.Sin(s.t * 38f) : 0f); if (s.step == 0 && s.t > 1.1f) { s.step = 1; fx.Play("Chime", 1f); Toast("BZZT. Good morning! Free snacks!"); }
            Vector3 mouth = s.at + Quaternion.Euler(0f, s.yaw, 0f) * new Vector3(-0.2f, 0.5f, -0.9f) * (s.side ? 1f : 1.25f); int want = 1 + Mathf.FloorToInt((s.t - 1.2f) / 0.42f); if (s.t > 1.6f && s.step < want && s.step < 7) { s.step++; fx.Play("Pop", 0.8f, 0.2f); fx.Burst(mouth, s.step % 3 == 0 ? Soap : s.step % 3 == 1 ? new Color(1f, 0.55f, 0.85f) : Gold, 16, 4.5f, 0.42f, 0.8f); if (!s.side && s.step % 3 == 0) Drop(PickKind.Ammo, Gun.None, 0, mouth + Quaternion.Euler(0f, s.yaw + s.step * 25f - 100f, 0f) * Vector3.back * 1.2f); if (hearts < maxHearts && s.step == 5) Heal(null); }
            if (s.t > 4.4f) { s.lit.gameObject.SetActive(true); GunWin(s, mouth + Vector3.up * 0.5f); }
        }
        void StepSunken(Secret s, float dt)
        {
            Vector3 top = new Vector3(s.at.x, 0f, s.at.z); if (s.state == 0) { if (Random.value < dt * 4f) fx.Mote(top + new Vector3(Random.Range(-0.8f, 0.8f), 0.1f, Random.Range(-0.8f, 0.8f)), Vector3.up * 0.8f, Soap, 0.3f, 1f); if (Random.value < dt * 1.5f) fx.Mote(top + Vector3.up * 0.2f, Vector3.up * 0.5f, Gold, 0.4f, 1.2f); return; } if (s.state != 1 || s.step > 0) return;
            float up = Mathf.SmoothStep(0f, 1f, s.t / 1.3f), over = Mathf.SmoothStep(0f, 1f, (s.t - 1.2f) / 1.7f); Vector3 p = Vector3.Lerp(Vector3.Lerp(s.at, top + Vector3.up * 2.6f, up), s.land + Vector3.up * (1.6f * (1f - over)), over); s.thing.position = p; s.extra.position = p + Vector3.up * 0.7f; s.extra.localScale = Vector3.one * (2.7f * Mathf.Min(1f, s.t * 2.5f) + 0.1f * Mathf.Sin(s.t * 8f)); if (s.t < 1.4f && Random.value < dt * 25f) fx.Mote(p, Random.insideUnitSphere * 1.5f, Soap, 0.3f, 0.6f);
            if (s.t < 3f) return; s.step = 1; s.extra.gameObject.SetActive(false); s.thing.gameObject.SetActive(false); fx.Play("Pop", 1f); fx.Burst(p + Vector3.up * 0.7f, Soap, 40, 5f, 0.35f, 0.6f); Reveal(s);
        }
        /// <summary>The Hollow Tree: a treasure high up, and a flower that holds a big bubble for a while.</summary>
        void StepPad_(Secret s, float dt)
        {
            if (!sideOn || gloomOn || s.state != 0) return; s.extra.rotation = Quaternion.Euler(12f * Mathf.Sin(s.t * 1.7f), s.t * 60f, 0f); if (Random.value < dt * 4f) fx.Mote(s.land + Random.insideUnitSphere * 0.8f, Vector3.up * 0.4f, Gold, 0.3f, 1f); if (Mathf.Abs(SX - 1130f) < 300f && Random.value < dt * 5f) fx.Mote(s.at + Vector3.up * 1.5f, Vector3.up * 7f, Soap, 0.3f, 2f);
            float dx = SX - 1130f; if (Mathf.Abs(dx) < 62f && Mathf.Abs(SH + 30f - 520f) < 65f) { s.extra.gameObject.SetActive(false); if (s.lit != null) s.lit.gameObject.SetActive(false); GunWin(s, s.land); return; }
            if (s.note <= 0f) return; s.note -= dt; float grow = Mathf.Clamp01(s.t * 4f) * Mathf.Clamp01(s.note * 5f); s.step = 0; s.lit.localScale = new Vector3(2.7f, 2.6f + 0.1f * Mathf.Sin(s.t * 6f), 2.7f) * grow; if (s.note <= 0f) { s.lit.gameObject.SetActive(false); fx.Play("Pop", 0.6f); fx.Burst(s.lit.position, Soap, 16, 3f, 0.3f, 0.5f); return; }
            if (sf.VY > 20f && !sf.OnGround && Mathf.Abs(dx) < 66f && SH < 105f && SH > 25f) { sf.VY = -1300f; sf.OnGround = false; sf.Flutter = true; sf.CanCut = false; s.t = 0.12f; fx.Play("Pop", 0.8f); fx.Play("Whoosh", 0.8f); fx.Burst(s.lit.position, Soap, 20, 4f, 0.3f, 0.5f); }
        }

        // ---------------------------------------------------------------- big bubbles to bounce on

        class Pad { public Vector3 pos; public float t, squash; public Transform view; public Renderer glow; } readonly List<Pad> pads = new List<Pad>(); const float PadLong = 9f, PadUp = 17.5f;
        /// <summary>A bubble that caught nobody comes to rest and grows: he can bounce on it to reach high places.</summary>
        bool RestBubble(Bub b)
        {
            if (mode != Mode.Walk || sideOn || b.hurt) return false; float floor = Mathf.Max(0f, solids.Floor(b.pos.x, b.pos.z, b.pos.y + 0.5f)); if (b.pos.y - floor > 7f) return false; while (pads.Count > 1) DropPad(0); pads.Add(new Pad { pos = new Vector3(b.pos.x, floor + 1.15f, b.pos.z), view = b.view, glow = fx.Glow(transform, new Color(0.07f, 0.24f, 0.34f), 3.4f) }); fx.Play("Pop", 0.5f, 0.1f); if (!toldPad && (toldPad = true)) { tip = "Jump on the big bubble: it throws you up high"; tipT = 5f; } return true;
        }
        void DropPad(int i) { var p = pads[i]; fx.Play("Pop", 0.6f, 0.15f); fx.Burst(p.pos, Soap, 24, 4f, 0.3f, 0.5f); Destroy(p.view.gameObject); Destroy(p.glow.gameObject); pads.RemoveAt(i); }
        void StepPads(float dt, bool foot)
        {
            for (int i = pads.Count - 1; i >= 0; i--)
            {
                var p = pads[i]; p.t += dt; p.squash = Mathf.MoveTowards(p.squash, 0f, dt * 3f); if (p.t > PadLong || (p.pos - Me).sqrMagnitude > 3600f) { DropPad(i); continue; } p.view.position = Vector3.MoveTowards(p.view.position, p.pos, 9f * dt); float k = Mathf.Lerp(1.1f, 2.5f, Mathf.Clamp01(p.t * 3f)); p.view.localScale = new Vector3(k * (1f + 0.25f * p.squash), k * (1f - 0.35f * p.squash) + 0.08f * Mathf.Sin(p.t * 6f), k * (1f + 0.25f * p.squash));
                p.glow.transform.SetPositionAndRotation(p.view.position, cam.transform.rotation); LevelFx.SetGlow(p.glow, new Color(0.07f, 0.24f, 0.34f) * (p.t > PadLong - 1.5f ? 0.6f + 0.4f * Mathf.Sin(p.t * 22f) : 1f)); if (Random.value < dt * 3f) fx.Mote(p.pos + Vector3.up * 1.2f, Vector3.up * 5f, Soap, 0.24f, 1.2f);
                if (!foot || sideOn || p.t < 0.25f || walk.OnGround || walk.VY > 0f) continue; Vector3 o = walk.Position - p.pos; if (o.y > 1.35f || o.y < -1.0f || o.x * o.x + o.z * o.z > 2.2f) continue; walk.Launch(PadUp); p.squash = 1f; fx.Play("Pop", 0.9f, 0.1f); fx.Play("Whoosh", 0.6f); fx.Burst(p.pos + Vector3.up, Soap, 16, 3f, 0.3f, 0.5f);
            }
        }

        // ---------------------------------------------------------------- a gun on loan

        class Loan { public Secret s; public int slot, rounds, use; public Gun was, gun; public float done; } Loan loan; float loanRest; bool toldLoan, toldPad;
        /// <summary>By a stone he gets the gun from the picture, if he owns it but doesn't have it with him. It goes back by itself, and shots cost nothing.</summary>
        void StepLoan(float dt, Secret by, bool foot)
        {
            if (loanRest > 0f) loanRest -= dt;
            if (loan != null)
            {
                if (arms.slot[loan.slot] != loan.gun) { loan = null; return; } arms.ammo[loan.slot] = Mathf.Max(arms.ammo[loan.slot], GunInfo.Of(loan.gun).load); float d = Vector3.Distance(loan.s.stone, Me); if (loan.s.state != 0) loan.done += dt; if (loan.s.state == 0 && d < 9f) LookAtRiddle(loan.s); if (loan.done > 1.4f || d > 45f || !loan.s.root.gameObject.activeSelf) EndLoan(); return;
            }
            if (by == null || !foot || by.state != 0 || greys.all.Exists(g => g.Alive && (g.Chest - Me).sqrMagnitude < 256f) || Racing || !introDone) return; bool has = by.gun == Gun.Hornet ? arms.Holds(Gun.Hornet) || arms.Holds(Gun.Comet) || arms.Holds(Gun.GreyRifle) : arms.Holds(by.gun); if (Owns(by)) LookAtRiddle(by); if (glance > 0f) return; if (has && HasRounds(by)) { if (!by.told) { by.told = true; tip = Hint(by); tipT = 5f; for (int i = 0; i < 2; i++) if (!Fits(by, arms.Current) && Fits(by, arms.slot[i])) { arms.Use(i + 1); GunChanged(); } } return; }
            Gun g = by.gun != Gun.Hornet || Knows_(Gun.Hornet) ? by.gun : Knows_(Gun.Comet) ? Gun.Comet : Knows_(Gun.GreyRifle) ? Gun.GreyRifle : by.gun; if (!Knows_(g)) { if (!by.told && Taught(StoneLesson) && teach == null && !Talking)
            {
                by.told = true; string need = $"This one needs the {(by.gun == Gun.Hornet ? "Hornet" : GunInfo.Of(by.gun).name)}"; bool her = NyxWithHim; tip = her ? need : need + ". " + Where(by.gun); tipT = 6f; if (her) Say("Nyx", Where(by.gun) + "."); } return; } if (loanRest > 0f || has) return;
            int slot = arms.slot[0] == Gun.None ? 0 : arms.slot[1] == Gun.None ? 1 : arms.Using == 1 ? 1 : 0; loan = new Loan { s = by, slot = slot, was = arms.slot[slot], rounds = arms.ammo[slot], use = arms.Using, gun = g }; arms.slot[slot] = g; arms.ammo[slot] = GunInfo.Of(g).load; arms.Use(slot + 1); GunChanged(); fx.Play("Chime", 0.8f); fx.Burst(Me + Vector3.up, Gold, 20, 3f, 0.3f, 0.6f); by.told = true; if (!toldLoan && (toldLoan = true)) Toast($"{GunInfo.Of(g).name}, borrowed from the rack"); tip = Hint(by); tipT = 5f;
        }
        bool HasRounds(Secret s) { for (int i = 0; i < 2; i++) if (arms.slot[i] != Gun.None && Fits(s, arms.slot[i])) { if (arms.ammo[i] < 1) arms.ammo[i] = Mathf.Min(5, GunInfo.Of(arms.slot[i]).most); return true; } return false; }
        void EndLoan()
        {
            if (loan == null) return; var l = loan; loan = null; loanRest = 1.5f; if (arms.slot[l.slot] != l.gun) return; int now = arms.Using; arms.Use(0); arms.slot[l.slot] = l.was; arms.ammo[l.slot] = l.rounds; if (now != l.slot + 1) arms.Use(now); else if (l.use > 0 && arms.slot[l.use - 1] != Gun.None && arms.ammo[l.use - 1] > 0) arms.Use(l.use); GunChanged();
        }
        static string Hint(Secret s) => s.kind == Riddle.Honey ? "Honey that grows back. Hold FIRE on it" : s.kind == Riddle.Rock ? "A cracked rock. Blow it up!" : s.kind == Riddle.Sunken ? "Something is down there. Shoot a bubble at it" : s.kind == Riddle.Machine ? "A dead alien machine. Give it a jolt" : s.kind == Riddle.Eye ? "Something is watching from far away" : "Shoot a bubble at the flower";
        static string Where(Gun g) => g == Gun.Acorn ? "The owls in the Giant Tree have one" : g == Gun.Bubble ? "The big frog in the bog has one" : g == Gun.Storm ? "Make friends with the thunderbird" : g == Gun.GreyLance ? "The sniper in the tower has one" : g == Gun.Comet ? "One lies by the castle in the Jungle Canopy" : g == Gun.GreyBlaster ? "Beaten aliens drop these" : g == Gun.GreyRifle ? "The big aliens at the camps drop these" : "Nyx will bring you one";

        // For the picture tour.
        void SecretGo(int i) { var s = secrets.Find(q => q.i == i); if (s == null) return; s.state = 0; save.gunFinds &= ~(1 << i); Vector3 p = s.stone + Quaternion.Euler(0f, s.yaw, 0f) * new Vector3(0.5f, 0.6f, -5f); StandAt(p, s.yaw); if (!s.level) land.Update(p, true); Debug.Log($"[Tour] note secret {i} stone {s.stone} at {s.at} yaw {s.yaw:0}"); }
        void SecretSay(int i) { var s = secrets.Find(q => q.i == i); Debug.Log($"[Tour] note secret {i} state {s.state} hp {s.hp:0.00} gun {arms.Current} loan {loan != null} found {Count(save.gunFinds)} me {Me} side {(sideOn ? SX : 0f):0} {(sideOn ? SH : 0f):0}"); }
        void SecretKnow(int all) { for (int g = 1; g <= 9; g++) if (all != 0) Know((Gun)g); else Owned.known = 0; }
    }
}
