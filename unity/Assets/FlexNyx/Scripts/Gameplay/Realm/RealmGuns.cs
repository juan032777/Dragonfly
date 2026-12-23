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
        class Pick { public PickKind kind; public Gun gun; public int ammo; public Vector3 pos; public Transform view; public Renderer post; public float t, back; public bool spot, carried, gone, rack; public Vector3 home; }
        readonly List<Pick> picks = new List<Pick>(); readonly RealmArms arms = new RealmArms(); PropSet guns; Material postMat; Mesh postMesh; Pick swapFor;
        /// <summary>Places a gun is always waiting while you don't have one like it.</summary>
        static readonly (Gun gun, float x, float z)[] GunSpots = { (Gun.Spark, -94f, -480f), (Gun.GreyBlaster, -40f, -408f), (Gun.Comet, 321f, 308f), (Gun.GreyRifle, -238f, -262f), (Gun.Spark, 320f, -180f) };

        void SetUpGuns()
        {
            guns = PropSet.Load("guns");
            if (save.gun0 >= 0) arms.Take((Gun)save.gun0, save.ammo0, false); if (save.gun1 >= 0) arms.Take((Gun)save.gun1, save.ammo1, false); arms.Refilled = false;
            foreach (var s in GunSpots) { var p = Drop(PickKind.Gun, s.gun, GunInfo.Of(s.gun).load * 2, new Vector3(s.x, land.Height(s.x, s.z) + 1f, s.z)); p.spot = true; p.home = p.pos; }     // tall lights you can see from the air
            armWalk = new Arms(flexRig, tuning.flexHeight / CharacterRig.FlexBlenderHeight); armRide = new Arms(rider, tuning.nyxLength / CharacterRig.NyxBlenderLength * CharacterRig.FlexScaleOnNyx); GunChanged(false);
        }
        void SaveGuns() { save.gun0 = (int)arms.slot[0]; save.gun1 = (int)arms.slot[1]; save.ammo0 = arms.ammo[0]; save.ammo1 = arms.ammo[1]; GameState.MarkDirty(); }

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
            foreach (var r in go.GetComponentsInChildren<Renderer>()) { if (own) r.sharedMaterial = still; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; } return go;
        }

        Pick Drop(PickKind kind, Gun gun, int ammo, Vector3 at)
        {
            var p = new Pick { kind = kind, gun = gun, ammo = ammo, pos = at, view = new GameObject("Find " + kind).transform }; p.view.SetParent(transform, false);
            if (kind == PickKind.Gun) GunModel(gun, p.view, 1.25f); else { var m = Spawn(kind == PickKind.Ammo ? "AmmoCell" : kind == PickKind.Heart ? "HeartGem" : "RottenLog", Vector3.zero, Quaternion.identity, kind == PickKind.Stick ? 0.28f : 1.25f, glowMat); if (m != null) m.transform.SetParent(p.view, false); }
            Color c = kind == PickKind.Gun ? GunInfo.Of(gun).orange ? new Color(1f, 0.5f, 0.15f) : new Color(0.2f, 0.75f, 1f) : kind == PickKind.Heart ? new Color(1f, 0.25f, 0.4f) : new Color(0.3f, 0.8f, 0.9f); var b = Beam("Light", kind == PickKind.Gun ? 0.75f : 0.45f, kind == PickKind.Gun ? 16f : 3.2f, c * 0.75f, out p.post); b.SetParent(p.view, false); b.localPosition = Vector3.down * 0.7f;
            picks.Add(p); p.view.position = at; return p;
        }
        void Remove(Pick p) { if (swapFor == p) swapFor = null; if (p.spot) { p.gone = true; p.carried = false; p.back = p.rack ? 1e9f : 60f; p.pos = p.home; p.view.gameObject.SetActive(false); return; } p.gone = true; Destroy(p.view.gameObject); picks.Remove(p); }

        void StepGuns(float dt)
        {
            bool foot = mode == Mode.Walk, can = foot || mode == Mode.Fly; Vector3 me = foot ? walk.Position + Vector3.up * 0.9f : sim.Position; swapFor = null; float reach = foot ? 1.5f : 3.2f, near = reach * 1.4f;
            for (int i = picks.Count - 1; i >= 0; i--)
            {
                var p = picks[i]; if (p.gone) { p.back -= dt; if (p.back <= 0f && !arms.Holds(p.gun) && !p.rack && (p.home - Me).sqrMagnitude > 25f * 25f) { p.gone = false; p.ammo = GunInfo.Of(p.gun).load * 2; p.view.gameObject.SetActive(true); } continue; }
                p.t += dt; if (p.carried) continue; if (p.kind == PickKind.Gun && !p.spot && p.t > 70f && (p.pos - me).sqrMagnitude > 900f) { Remove(p); continue; } float floor = Mathf.Max(solids.Floor(p.pos.x, p.pos.z, p.pos.y), 0f) + 0.95f; p.pos.y = Mathf.MoveTowards(p.pos.y, floor, 7f * dt); p.view.SetPositionAndRotation(p.pos + Vector3.up * Mathf.Sin(p.t * 2.2f) * 0.1f, Quaternion.Euler(0f, p.t * 70f, 0f)); float eye = Vector3.Distance(p.pos, cam.transform.position); p.post.enabled = !p.rack && eye < (p.spot ? 420f : 170f); if (p.spot) { float wide = Mathf.Max(0.42f, eye * 0.011f); p.post.sharedMaterial.SetFloat("_Power", Mathf.Lerp(0.35f, 1f, eye / 70f)); p.post.transform.localScale = new Vector3(wide, 60f, wide); }
                if (!can || p.t < 0.35f) continue; float d = Vector3.Distance(p.pos, me); if (d > near) continue;
                if (d < reach) { if (Collect(p)) continue; } if (p.kind == PickKind.Gun && arms.Full && !arms.Holds(p.gun)) { if (swapFor == null || d < Vector3.Distance(swapFor.pos, me)) swapFor = p; }
            }
            if (input.SwapPressed && swapFor != null)
            {
                var p = swapFor; var old = arms.Swap(p.gun, p.ammo); Vector3 at = p.pos; Remove(p); var q = Drop(PickKind.Gun, old.gun, old.ammo, at); q.t = -0.6f; Toast(GunInfo.Of(arms.Current).name); fx.Play("Reload", 0.8f); GunChanged();
            }
            StepRing(dt); if (kick > 0f) kick = Mathf.Max(0f, kick - dt * 9f); if (flipT > 0f) flipT -= dt;
        }

        /// <summary>Takes something off the ground (or from Nyx). False = no use for it now.</summary>
        bool Collect(Pick p)
        {
            switch (p.kind)
            {
                case PickKind.Gun:
                    Know(p.gun); bool had = arms.Holds(p.gun); if (!arms.Take(p.gun, p.ammo, true)) return false; Toast(had ? "More ammo: " + GunInfo.Of(p.gun).name : GunInfo.Of(p.gun).name + "!"); fx.Play("Reload", 0.9f); if (!had) { fx.Play("Chime", 0.6f); GunChanged(); if (!toldRing) { toldRing = true; tip = "Tap the gun button for the next gun, hold it to pick"; tipT = 5f; } } break;
                case PickKind.Ammo: if (!arms.Reload()) return false; fx.Play("Reload", 0.8f); Toast("Ammo"); break;
                case PickKind.Heart: if (hearts >= maxHearts) return false; Heal(null); break;
            }
            fx.Burst(p.pos, new Color(0.7f, 1f, 1f), 12, 2.4f, 0.28f, 0.45f); SaveGuns(); Remove(p); return true;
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

        void GunChanged(bool loud = true) { if (loud) { fx.Play("GunFlip", 0.7f); flipT = 0.25f; } armWalk?.Show(this, arms.Current); armRide?.Show(this, arms.Current); SaveGuns(); }

        // ---------------------------------------------------------------- holding and aiming

        /// <summary>Turns Flex's upper body and arm toward what he aims at, after his normal animation has moved him.</summary>
        class Arms
        {
            readonly CharacterRig rig; readonly float scale; readonly Transform spine, chest, upN, foreN, handN, foreP, upP; readonly Vector3 cannonAxis, handAxis; readonly Transform hold; Gun held = Gun.None; GameObject model;
            public Arms(CharacterRig rig, float scale)
            {
                this.rig = rig; this.scale = scale; if (rig == null) return; spine = rig.Bone("spine"); chest = rig.Bone("chest"); upN = rig.Bone("upper_n"); foreN = rig.Bone("fore_n"); handN = rig.Bone("hand_n"); foreP = rig.Bone("fore_p"); upP = rig.Bone("upper_p");
                // Bones made in Blender point along their own Y.
                cannonAxis = handAxis = Vector3.up; hold = new GameObject("Gun in hand").transform; hold.SetParent(rig.transform.parent != null ? rig.transform.parent : rig.transform, false);
            }
            public void Show(RealmLevel l, Gun g) { if (rig == null || g == held) return; held = g; if (model != null) Destroy(model); model = g == Gun.Cannon ? null : l.GunModel(g, hold, 1f); if (model != null) model.transform.localRotation = (l.guns.Get(GunInfo.Of(g).model) ?? l.props.Get(GunInfo.Of(g).model)).transform.localRotation; }
            public void Visible(bool on) { if (hold != null) hold.gameObject.SetActive(on); }

            static void Point(Transform b, Vector3 axis, Vector3 to, float w) { if (b == null) return; b.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(b.rotation * axis, to), w) * b.rotation; }

            public void Pose(Vector3 body, Vector3 aim, float w, float twist, float kick, float flip)
            {
                if (rig == null) return; if (Mathf.Abs(twist) > 0.1f) { var q = Quaternion.AngleAxis(twist * 0.5f, Vector3.up); if (spine != null) spine.rotation = q * spine.rotation; if (chest != null) chest.rotation = q * chest.rotation; }
                Vector3 side = Vector3.Cross(Vector3.up, aim).normalized, up = Vector3.up;
                if (held == Gun.Cannon) { Point(upP, Vector3.up, (aim * 0.55f - up * 0.8f + side * 0.12f).normalized, w * 0.7f); Point(foreP, cannonAxis, (aim + up * 0.10f * kick).normalized, w); return; }
                if (handN == null || model == null) return;
                Vector3 back = up * 0.16f * kick; Point(upN, Vector3.up, (aim * 0.75f - up * 0.55f - side * 0.05f).normalized, w); Point(foreN, Vector3.up, (aim * 0.92f + up * 0.22f + back - side * 0.06f).normalized, w); Point(handN, handAxis, (aim + back).normalized, w);
                Vector3 along = handN.up, at = handN.position + along * 0.05f * scale; var low = Quaternion.LookRotation(along, Mathf.Abs(Vector3.Dot(along, body)) < 0.96f ? body : up); var high = Quaternion.LookRotation((aim + back).normalized, up); var r = Quaternion.Slerp(low, high, w);
                if (flip > 0f) r *= Quaternion.Euler(-360f * flip, 0f, 0f); hold.SetPositionAndRotation(at, r); var ls = hold.parent != null ? hold.parent.lossyScale.x : 1f; hold.localScale = Vector3.one * (scale * GunInfo.Of(held).scale * 1.12f / Mathf.Max(1e-4f, ls));
            }
        }
        Arms armWalk, armRide; float bodyYaw, twistNow;

        void LateUpdate()
        {
            if (paused || sim == null || scene > 0f || glance > 0f) return; float flip = Mathf.Clamp01(flipT / 0.25f), dt = Time.deltaTime;
            bool foot = mode != Mode.Fly && mode != Mode.Landing; float yaw = foot ? bodyYaw : sim.Yaw, want = Aiming ? Mathf.Clamp(Mathf.DeltaAngle(yaw, Mathf.Atan2(aimDir.x, aimDir.z) * Mathf.Rad2Deg), -85f, 85f) : 0f; twistNow = Mathf.MoveTowards(twistNow, want, 700f * dt);
            Vector3 body = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward, aim = Vector3.Slerp(body, aimDir, 0.999f); float w = Mathf.SmoothStep(0f, 1f, aimBlend); armWalk.Visible(foot && flexShown && flexView.gameObject.activeSelf); armRide.Visible(!foot);
            (foot ? armWalk : armRide).Pose(body, aim, w, twistNow, kick, flip);
            LineUpCamera();
        }
    }
}
