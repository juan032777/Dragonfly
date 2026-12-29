using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Found guns: lying in the world, in Flex's hand, and changing them (tap = next, hold = ring of all of them, SWAP when both places are full).
    /// Also ammo cells and hearts on the ground.
    /// </summary>
    public partial class RealmLevel
    {
        enum PickKind { Gun, Ammo, Heart, Stick }
        class Pick { public PickKind kind; public Gun gun; public int ammo; public Vector3 pos; public Transform view; public Renderer post; public float t, back; public bool spot, carried, gone, rack, keep; public Vector3 home; }
        readonly List<Pick> picks = new List<Pick>(); readonly RealmArms arms = new RealmArms(); PropSet guns; Material postMat; Mesh postMesh; Pick swapFor;
        /// <summary>Places a gun is always waiting while you don't have one like it.</summary>
        static readonly (Gun gun, float x, float z)[] GunSpots = { (Gun.Spark, -94f, -480f), (Gun.GreyBlaster, -40f, -408f), (Gun.Comet, 321f, 308f), (Gun.GreyRifle, -238f, -262f), (Gun.Spark, 320f, -180f) };

        void SetUpGuns()
        {
            guns = PropSet.Load("guns");
            var own = Owned; if (own.gun0 >= 0) arms.Take((Gun)own.gun0, own.ammo0, false); if (own.gun1 >= 0) arms.Take((Gun)own.gun1, own.ammo1, false); arms.Refilled = false;
            foreach (var s in GunSpots) { var p = Drop(PickKind.Gun, s.gun, GunInfo.Of(s.gun).load * 2, new Vector3(s.x, land.Height(s.x, s.z) + 1f, s.z)); p.spot = true; p.home = p.pos; }     // tall lights you can see from the air
            armWalk = new Arms(flexRig, tuning.flexHeight / CharacterRig.FlexBlenderHeight); armRide = new Arms(rider, tuning.nyxLength / CharacterRig.NyxBlenderLength * CharacterRig.FlexScaleOnNyx); GunChanged(false);
        }
        void SaveGuns() { var o = Owned; o.gun0 = (int)arms.slot[0]; o.gun1 = (int)arms.slot[1]; o.ammo0 = arms.ammo[0]; o.ammo1 = arms.ammo[1]; if (loan != null) { if (loan.slot == 0) { o.gun0 = (int)loan.was; o.ammo0 = loan.rounds; } else { o.gun1 = (int)loan.was; o.ammo1 = loan.rounds; } } GameState.MarkDirty(); }

        /// <summary>An open tube, 1 high, for beams of light.</summary>
        static Mesh Tube(float r, int n)
        {
            var v = new Vector3[2 * n + 2]; var nr = new Vector3[v.Length]; var uv = new Vector2[v.Length]; var t = new int[n * 6];
            for (int i = 0; i <= n; i++) { float a = i * Mathf.PI * 2f / n; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); v[2 * i] = d * r; v[2 * i + 1] = d * r + Vector3.up; nr[2 * i] = nr[2 * i + 1] = d; uv[2 * i] = new Vector2(i / (float)n, 0f); uv[2 * i + 1] = new Vector2(i / (float)n, 1f); if (i < n) { int k = i * 6, q = 2 * i; t[k] = q; t[k + 1] = q + 1; t[k + 2] = q + 2; t[k + 3] = q + 1; t[k + 4] = q + 3; t[k + 5] = q + 2; } }
            var m = new Mesh { name = "Tube", vertices = v, normals = nr, uv = uv, triangles = t }; m.RecalculateBounds(); return m;
        }
        Transform Beam(string name, float radius, float height, Color c, out Renderer r) { var t = Piece(name, postMesh, new Material(postMat)); t.localScale = new Vector3(radius, height, radius); r = t.GetComponent<Renderer>(); r.sharedMaterial.SetColor("_Color", c); return t; }

        GameObject GunModel(Gun g, Transform parent, float scale)
        {
            var p = guns != null ? guns.Get(GunInfo.Of(g).model) : null; bool own = p == null; if (own) p = props.Get(GunInfo.Of(g).model); if (p == null) return null; var go = Instantiate(p, parent); go.name = GunInfo.Of(g).model; go.transform.localPosition = Vector3.zero; go.transform.localScale = p.transform.localScale * scale;
            foreach (var r in go.GetComponentsInChildren<Renderer>()) { if (own) r.sharedMaterial = g == Gun.Hornet ? HornetLook(parent.name.StartsWith("Gun in")) : still; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; } if (g == Gun.Hornet) foreach (int s in new[] { 1, -1 }) { var wp = props.Get(s > 0 ? "HornetWingL" : "HornetWingR"); if (wp == null) continue; var hinge = new GameObject(s > 0 ? "Wing L" : "Wing R").transform; hinge.SetParent(go.transform, false); hinge.localPosition = new Vector3(0.034f * s, 0.205f, -0.030f); var wing = Instantiate(wp, hinge); wing.transform.localPosition = Vector3.zero; foreach (var r in wing.GetComponentsInChildren<Renderer>()) { r.sharedMaterial = HornetLook(false); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; } }
            return go;
        }
        Material hornetMat, hornetHeld; Texture2D hornetPal; int hornetLit = 5; static readonly Color32[] Stripe = new Color32[2];
        /// <summary>The Hornets in his hands have their own colours: the five stripes on the tail are the ammo.</summary>
        Material HornetLook(bool held)
        {
            if (hornetMat == null) { Material M() { var m = new Material(Resources.Load<Shader>("Realm/RealmSuit")); m.SetFloat("_Lift", 0.22f); m.SetFloat("_Shine", 0.9f); return m; } hornetMat = M(); hornetMat.SetTexture("_BaseMap", Raw("HornetPalette", 64, 2, TextureFormat.RGBA32)); hornetHeld = M(); hornetHeld.SetTexture("_BaseMap", hornetPal = Raw("HornetPalette", 64, 2, TextureFormat.RGBA32)); hornetLit = 5; Stripe[0] = hornetPal.GetPixel(0, 0); Stripe[1] = hornetPal.GetPixel(0, 1); LightLoad(); }
            return held ? hornetHeld : hornetMat;
        }
        /// <summary>One stripe for each fifth of a load; the tip goes dark first.</summary>
        void LightLoad()
        {
            if (hornetPal == null) return; int i = arms.slot[0] == Gun.Hornet ? 0 : 1, lit = arms.slot[i] == Gun.Hornet ? Mathf.Min(5, Mathf.CeilToInt(arms.ammo[i] * 5f / GunInfo.Of(Gun.Hornet).load)) : 5; if (lit == hornetLit) return; hornetLit = lit; for (int k = 0; k < 5; k++) { bool on = k < lit; hornetPal.SetPixel(k, 0, on ? (Color)Stripe[0] : new Color(0.20f, 0.14f, 0.08f)); hornetPal.SetPixel(k, 1, on ? (Color)Stripe[1] : Color.black); } hornetPal.Apply(false);
        }

        Pick Drop(PickKind kind, Gun gun, int ammo, Vector3 at)
        {
            var p = new Pick { kind = kind, gun = gun, ammo = ammo, pos = at, view = new GameObject("Find " + kind).transform }; p.view.SetParent(transform, false);
            if (kind == PickKind.Gun) { var m = GunModel(gun, p.view, 1.25f); if (m != null && GunInfo.Of(gun).pair) { m.transform.localPosition = Vector3.right * 0.24f; GunModel(gun, p.view, 1.25f).transform.localPosition = Vector3.left * 0.24f; } } else { var m = Spawn(kind == PickKind.Ammo ? "AmmoCell" : kind == PickKind.Heart ? "HeartGem" : "RottenLog", Vector3.zero, Quaternion.identity, kind == PickKind.Stick ? 0.28f : 1.25f, glowMat); if (m != null) m.transform.SetParent(p.view, false); }
            Color c = kind == PickKind.Gun ? gun == Gun.Hornet ? new Color(0.75f, 0.45f, 0.06f) : GunInfo.Of(gun).orange ? new Color(1f, 0.5f, 0.15f) : new Color(0.2f, 0.75f, 1f) : kind == PickKind.Heart ? new Color(1f, 0.25f, 0.4f) : new Color(0.3f, 0.8f, 0.9f); var b = Beam("Light", kind == PickKind.Gun ? 0.75f : 0.45f, kind == PickKind.Gun ? 16f : 3.2f, c * 0.75f, out p.post); b.SetParent(p.view, false); b.localPosition = Vector3.down * 0.7f;
            picks.Add(p); p.view.position = at; return p;
        }
        void Remove(Pick p) { if (swapFor == p) swapFor = null; if (p.spot) { p.gone = true; p.carried = false; p.back = p.rack ? 1e9f : 60f; p.pos = p.home; p.view.gameObject.SetActive(false); return; } p.gone = true; Destroy(p.view.gameObject); picks.Remove(p); }

        void StepGuns(float dt)
        {
            bool foot = mode == Mode.Walk, can = foot || mode == Mode.Fly; Vector3 me = foot ? walk.Position + Vector3.up * 0.9f : sim.Position; swapFor = null; float reach = foot ? 1.5f : 3.2f, near = reach * 1.4f;
            for (int i = picks.Count - 1; i >= 0; i--)
            {
                var p = picks[i]; if (p.gone) { p.back -= dt; if (p.back <= 0f && !arms.Holds(p.gun) && !p.rack && (p.home - Me).sqrMagnitude > 25f * 25f) { p.gone = false; p.ammo = GunInfo.Of(p.gun).load * 2; p.view.gameObject.SetActive(true); } continue; }
                p.t += dt; if (p.carried) continue; if ((p.kind == PickKind.Gun || p.kind == PickKind.Ammo && !sideOn) && !p.spot && !p.keep && p.t > 70f && (p.pos - me).sqrMagnitude > 900f) { Remove(p); continue; } float floor = Mathf.Max(solids.Floor(p.pos.x, p.pos.z, p.pos.y), 0f) + 0.95f; p.pos.y = Mathf.MoveTowards(p.pos.y, floor, 7f * dt); p.view.SetPositionAndRotation(p.pos + Vector3.up * Mathf.Sin(p.t * 2.2f) * 0.1f, Quaternion.Euler(0f, p.t * 70f, 0f)); float eye = Vector3.Distance(p.pos, cam.transform.position); p.post.enabled = !p.rack && eye < (p.spot ? 420f : 170f); if (p.spot) { float wide = Mathf.Max(0.42f, eye * 0.011f); p.post.sharedMaterial.SetFloat("_Power", Mathf.Lerp(0.35f, 1f, eye / 70f)); p.post.transform.localScale = new Vector3(wide, 60f, wide); }
                if (!can || p.t < 0.35f) continue; if (foot && !sideOn && p.kind == PickKind.Ammo && p.t > 0.6f && (p.pos - me).sqrMagnitude < 5.5f * 5.5f && arms.NeedsAmmo) p.pos = Vector3.MoveTowards(p.pos, me, 11f * dt);      // ammo comes to him
                float d = Vector3.Distance(p.pos, me); if (d > near) continue;
                if (d < reach) { if (Collect(p)) continue; } if (p.kind == PickKind.Gun && arms.Full && !arms.Holds(p.gun)) { if (swapFor == null || d < Vector3.Distance(swapFor.pos, me)) swapFor = p; }
            }
            if (input.SwapPressed && swapFor != null)
            {
                EndLoan(); var p = swapFor; var old = arms.Swap(p.gun, p.ammo); Vector3 at = p.pos; Remove(p); var q = Drop(PickKind.Gun, old.gun, old.ammo, at); q.t = -0.6f; Toast(GunInfo.Of(arms.Current).name); fx.Play("Reload", 0.8f); GunChanged();
            }
            StepRing(dt); if (kick > 0f) kick = Mathf.Max(0f, kick - dt * 9f); if (flipT > 0f) flipT -= dt;
        }

        /// <summary>Takes something off the ground (or from Nyx). False = no use for it now.</summary>
        bool Collect(Pick p)
        {
            switch (p.kind)
            {
                case PickKind.Gun: EndLoan();
                    bool first = p.gun == Gun.Hornet && !Knows_(p.gun); Know(p.gun); bool had = arms.Holds(p.gun); if (!arms.Take(p.gun, p.ammo, true)) return false; Toast(had ? "More ammo: " + GunInfo.Of(p.gun).name : GunInfo.Of(p.gun).name + "!"); fx.Play("Reload", 0.9f); if (!had) { fx.Play("Chime", 0.6f); GunChanged(); if (first) { Big("The Hornet!"); tip = "One for each hand. Hold FIRE!"; tipT = 5f; } else if (!toldRing && Taught(4)) { toldRing = true; tip = "Tap the gun button for the next gun, hold it to pick"; tipT = 5f; } } break;
                case PickKind.Ammo: if (!arms.Reload()) return false; fx.Play("Reload", 0.8f); Toast("Ammo"); break;
                case PickKind.Heart: if (hearts >= maxHearts) return false; Heal(null); break;
            }
            fx.Burst(p.pos, new Color(0.7f, 1f, 1f), 12, 2.4f, 0.28f, 0.45f); LightLoad(); SaveGuns(); Remove(p); return true;
        }
        bool toldRing;

        // ---------------------------------------------------------------- the gun button and its ring

        bool ringOpen; int ringPick = -1; float flipT; const float RingAfter = 0.24f;
        void StepRing(float dt)
        {
            bool can = (mode == Mode.Walk || mode == Mode.Fly) && !paused && arms.HasGun;
            if (input.GunReleased)
            {
                if (ringOpen) { if (ringPick >= 0 && ringPick != arms.Using && arms.Use(ringPick)) GunChanged(); }
                else if (can && input.GunHeld < RingAfter + 0.1f) { int was = arms.Using; arms.Next(); if (arms.Using != was) GunChanged(); }
                CloseRing(); return;
            }
            if (!can || input.GunHeld <= 0f) { if (ringOpen) CloseRing(); return; }
            if (input.GunHeld > RingAfter && !ringOpen) { ringOpen = true; ringPick = arms.Using; Time.timeScale = 0.25f; fx.Play("GunFlip", 0.4f); }
            if (!ringOpen) return; int pick = ringPick;
            if (input.GunAt.x >= 0f) { var g = new Vector2(input.GunAt.x / UiScale, H - input.GunAt.y / UiScale); float best = 52f; for (int i = 0; i < 3; i++) { if (i > 0 && arms.slot[i - 1] == Gun.None) continue; float d = Vector2.Distance(g, RingAt(i)); if (d < best) { best = d; pick = i; } } }
            else if (input.GunStick.sqrMagnitude > 0.2f) { float best = 60f; for (int i = 0; i < 3; i++) { if (i > 0 && arms.slot[i - 1] == Gun.None) continue; var o = RingAt(i) - GunAt; float a = Vector2.Angle(new Vector2(o.x, -o.y), input.GunStick); if (a < best) { best = a; pick = i; } } }
            if (pick != ringPick) { ringPick = pick; fx.Play("GunFlip", 0.35f, 0.1f); }
        }
        void CloseRing() { ringOpen = false; ringPick = -1; Time.timeScale = 1f; }
        Vector2 RingAt(int i) { float a = (88f + i * 47f) * Mathf.Deg2Rad; return GunAt + new Vector2(Mathf.Cos(a), -Mathf.Sin(a)) * 92f; }

        void GunChanged(bool loud = true) { if (loud) { fx.Play("GunFlip", 0.7f); flipT = 0.25f; } LightLoad(); armWalk?.Show(this, arms.Current, arms.Second); armRide?.Show(this, arms.Current, arms.Second); SaveGuns(); }

        // ---------------------------------------------------------------- holding and aiming

        /// <summary>
        /// Flex's two hands: turns his upper body and arms toward what he aims at, after his normal animation has moved him.
        /// Glove blaster = the right arm. One small gun = right hand, two small ones = one in each, a big gun = both hands on it.
        /// </summary>
        class Arms
        {
            readonly CharacterRig rig; readonly float scale; readonly Transform spine, chest; readonly Transform[] up = new Transform[2], fore = new Transform[2], hand = new Transform[2], hold = new Transform[2]; readonly Gun[] held = { Gun.None, Gun.None }; readonly GameObject[] model = new GameObject[2]; readonly float[] pull = new float[2]; readonly Transform[] wings = new Transform[4];
            public Arms(CharacterRig rig, float scale)
            {
                this.rig = rig; this.scale = scale; if (rig == null) return; spine = rig.Bone("spine"); chest = rig.Bone("chest");
                // Bones made in Blender point along their own Y. 0 = right, 1 = left.
                for (int i = 0; i < 2; i++) { string s = i == 0 ? "_p" : "_n"; up[i] = rig.Bone("upper" + s); fore[i] = rig.Bone("fore" + s); hand[i] = rig.Bone("hand" + s); hold[i] = new GameObject(i == 0 ? "Gun in right hand" : "Gun in left hand").transform; hold[i].SetParent(rig.transform.parent != null ? rig.transform.parent : rig.transform, false); }
            }
            public void Show(RealmLevel l, Gun g, Gun second)
            {
                if (rig == null) return; for (int i = 0; i < 2; i++) { var w = i == 0 ? g : second; if (w == held[i]) continue; held[i] = w; if (model[i] != null) Destroy(model[i]); model[i] = w == Gun.Cannon || w == Gun.None ? null : l.GunModel(w, hold[i], 1f); if (model[i] != null) model[i].transform.localRotation = (l.guns.Get(GunInfo.Of(w).model) ?? l.props.Get(GunInfo.Of(w).model)).transform.localRotation; for (int k = 0; k < 2; k++) wings[i * 2 + k] = model[i] == null ? null : model[i].transform.Find(k == 0 ? "Wing L" : "Wing R"); }
            }
            public void Visible(bool on) { foreach (var h in hold) if (h != null) h.gameObject.SetActive(on); }
            public void Kick(int i, float hard = 1f) => pull[i] = hard;
            /// <summary>The Hornets' wings: a blur while he shoots, still when not.</summary>
            public void Buzz(bool on) { foreach (var q in wings) if (q != null) q.localRotation = on ? Quaternion.Euler(0f, 0f, Random.Range(-28f, 28f)) : Quaternion.identity; }
            /// <summary>Where a shot leaves: past the glove, or the end of the gun.</summary>
            public Vector3 Muzzle(int i, Vector3 aim, Vector3 or) => rig == null || hand[i] == null ? or : hand[i].position + aim * (scale * (held[i] == Gun.Cannon || held[i] == Gun.None ? 0.15f : GunInfo.Of(held[i]).big ? 0.95f : 0.55f));

            static void Point(Transform b, Vector3 to, float w) { if (b == null) return; b.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(b.up, to), w) * b.rotation; }
            /// <summary>Bends an arm so the hand reaches a place; the elbow goes down and out.</summary>
            void Reach(int i, Vector3 to, Vector3 pole, float w)
            {
                if (up[i] == null || fore[i] == null || hand[i] == null) return; Vector3 s = up[i].position; float a = Vector3.Distance(s, fore[i].position), b = Vector3.Distance(fore[i].position, hand[i].position); Vector3 d = to - s; float l = Mathf.Clamp(d.magnitude, Mathf.Abs(a - b) + 0.001f, a + b - 0.001f); d.Normalize();
                float cos = Mathf.Clamp((a * a + l * l - b * b) / (2f * a * l), -1f, 1f), sin = Mathf.Sqrt(1f - cos * cos); Vector3 p = Vector3.ProjectOnPlane(pole, d).normalized, elbow = s + d * (a * cos) + p * (a * sin); Point(up[i], (elbow - s).normalized, w); Point(fore[i], (s + d * l - fore[i].position).normalized, w);
            }
            void Place(int i, Vector3 body, Vector3 aim, float w, float flip)
            {
                if (model[i] == null || hand[i] == null) return; Vector3 along = hand[i].up, at = hand[i].position + along * 0.05f * scale; var low = Quaternion.LookRotation(along, Mathf.Abs(Vector3.Dot(along, body)) < 0.96f ? body : Vector3.up); var r = Quaternion.Slerp(low, Quaternion.LookRotation(aim, Vector3.up), w); if (flip > 0f) r *= Quaternion.Euler(-360f * flip, 0f, 0f); hold[i].SetPositionAndRotation(at, r); var ls = hold[i].parent != null ? hold[i].parent.lossyScale.x : 1f; hold[i].localScale = Vector3.one * (scale * GunInfo.Of(held[i]).scale * 1.12f / Mathf.Max(1e-4f, ls));
            }
            public void Pose(Vector3 body, Vector3 aim, float w, float twist, float kick, float flip)
            {
                if (rig == null) return; if (Mathf.Abs(twist) > 0.1f) { var q = Quaternion.AngleAxis(twist * 0.5f, Vector3.up); if (spine != null) spine.rotation = q * spine.rotation; if (chest != null) chest.rotation = q * chest.rotation; }
                Vector3 u = Vector3.up, side = Vector3.Cross(u, aim).normalized; for (int i = 0; i < 2; i++) pull[i] = Mathf.Max(0f, pull[i] - Time.deltaTime * 9f * Mathf.Max(1f, pull[i])); bool big = held[0] != Gun.None && GunInfo.Of(held[0]).big;
                if (big)
                {
                    // Both hands on it, always: across his chest while he moves, at the shoulder when he shoots.
                    float s = scale; Vector3 right = Vector3.Cross(u, body).normalized, carry = (body * 0.42f - right * 0.8f + u * 0.36f).normalized, dir = Vector3.Slerp(carry, (aim + u * 0.1f * pull[0]).normalized, w), mid = up[0] != null && up[1] != null ? (up[0].position + up[1].position) * 0.5f : rig.transform.position;
                    Vector3 grip = mid + Vector3.Slerp(body * 0.27f + right * 0.2f - u * 0.46f, aim * (0.34f - 0.05f * pull[0]) + side * 0.17f - u * 0.17f, w) * s; Reach(0, grip, -u + right * 0.5f, 1f); Point(hand[0], dir, 1f); Place(0, body, dir, 1f, flip); Reach(1, hold[0].position + dir * (0.4f * s) - u * (0.04f * s), -u - right * 0.4f, 1f); Point(hand[1], (dir + right * 0.5f).normalized, 1f); return;
                }
                bool two = model[1] != null; for (int i = 0; i < (two ? 2 : 1); i++)
                {
                    float o = i == 0 ? 1f : -1f; Vector3 back = u * 0.16f * pull[i]; Point(up[i], (aim * 0.75f - u * 0.55f + side * 0.1f * o).normalized, w); Point(fore[i], (aim * 0.92f + u * 0.2f + back - side * 0.03f * o).normalized, w); Point(hand[i], (aim + back).normalized, w); Place(i, body, (aim + back).normalized, w, flip);
                }
            }
        }
        Arms armWalk, armRide; float bodyYaw, twistNow;

        void LateUpdate()
        {
            if (paused || sim == null || scene > 0f || glance > 0f) return; float flip = Mathf.Clamp01(flipT / 0.25f), dt = Time.deltaTime;
            bool foot = mode != Mode.Fly && mode != Mode.Landing; float yaw = foot ? bodyYaw : sim.Yaw, want = Aiming ? Mathf.Clamp(Mathf.DeltaAngle(yaw, Mathf.Atan2(aimDir.x, aimDir.z) * Mathf.Rad2Deg), -85f, 85f) : 0f; twistNow = Mathf.MoveTowards(twistNow, want, 700f * dt);
            Vector3 body = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward, aim = Vector3.Slerp(body, aimDir, 0.999f); float w = Mathf.SmoothStep(0f, 1f, aimBlend); armWalk.Visible(foot && flexShown && flexView.gameObject.activeSelf); armRide.Visible(!foot);
            (foot ? armWalk : armRide).Pose(body, aim, w, twistNow, kick, flip); if (arms.Pair) (foot ? armWalk : armRide).Buzz(Aiming && sinceShot < 0.15f);
            LineUpCamera();
        }
    }
}
