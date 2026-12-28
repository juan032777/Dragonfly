using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The Nyx Sling (claude/level-1-final-plan.md, part B): Nyx hovers with a ring of light round her; he jumps toward her and is caught by himself; she swings him round while dots show
    /// where he will land; the joystick moves them and they lean to the good spot; JUMP flings him, and after a while it goes by itself.
    /// Made to be used anywhere: add a Sling to the list with where she waits, where he may land and when it counts. Used by level 2: the rocks (build part 3), later the wave and the rising sea.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Caught from this far (metres, from his chest to the middle of the ring). Seconds until she flings him by herself; how much longer she waits if something is in the way.</summary>
        const float SlingReach = 5f, SlingAuto = 3f, SlingWait = 4f;
        /// <summary>The circle: how wide, turns per second at first and after that; how fast he is pulled in (seconds).</summary>
        const float SlingWide = 1.8f, SlingFast = 1.25f, SlingSlow = 0.42f, SlingPull = 0.26f;
        /// <summary>Aiming: metres per second with the joystick, and by itself back to the good spot; how close to a good spot still counts as aimed at it.</summary>
        const float SlingAim = 15f, SlingLean = 20f, SlingNear = 3f;
        /// <summary>The flight: seconds = first + second for each metre; height = third + fourth for each metre; how far the picture opens (degrees).</summary>
        const float SlingT0 = 0.60f, SlingT1 = 0.015f, SlingH0 = 2.4f, SlingH1 = 0.10f, SlingOpen = 11f;
        /// <summary>The view while he hangs: metres behind and above her.</summary>
        const float SlingBack = 11.5f, SlingUp = 4.6f;

        // ----------------------------------------------------------------

        class SlingSpot { public Vector3 at; public float r = 3f; }
        class Sling
        {
            /// <summary>The middle of the ring; the place he comes back to after a miss.</summary>
            public Vector3 at, home; public SlingSpot[] spots; public System.Func<bool> ready;
            /// <summary>Something that crosses the line: where it is, this many seconds from now. hit = he flew into it.</summary>
            public System.Func<float, Vector3> crosses; public System.Action hit; public System.Action<SlingSpot> landed; public System.Action miss;
        }
        readonly List<Sling> slings = new List<Sling>(); Sling slingNext, sling; int slingS; float slingT, slingA, slingClear; Vector3 slingFrom, slingNyx, slingTo, slingAim, slingP0; float slingLong, slingHigh, slingBonk, slingCam; SlingSpot slingSpot; Renderer slingRing, slingMark; readonly List<Renderer> slingDots = new List<Renderer>(); Texture2D ringSoft; Material inkRing, inkDot;
        bool Slinging => slingS > 0;
        void ClearSling() { sling = slingNext = null; slingS = 0; climbPose?.Hang(0f); if (slingRing != null) { slingRing.enabled = slingMark.enabled = false; foreach (var d in slingDots) d.enabled = false; } }

        Renderer RingGlow() { var r = fx.Glow(transform, Color.black, 1f); r.sharedMaterial.mainTexture = ringSoft; if (r.sharedMaterial.HasProperty("_BaseMap")) r.sharedMaterial.SetTexture("_BaseMap", ringSoft); r.enabled = false; return r; }
        void MakeSling()
        {
            if (slingRing != null) return; const int N = 128; ringSoft = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float d = Mathf.Sqrt((x - 63.5f) * (x - 63.5f) + (y - 63.5f) * (y - 63.5f)) / 64f, e = Mathf.Exp(-(d - 0.80f) * (d - 0.80f) * 900f) + 0.35f * Mathf.Exp(-(d - 0.80f) * (d - 0.80f) * 70f); if (d > 0.98f) e = 0f; ringSoft.SetPixel(x, y, new Color(e, e, e, e)); } ringSoft.Apply();
            slingRing = RingGlow();
            // Ink, not light: green or red can be read on white sand too.
            var ring = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float d = Mathf.Sqrt((x - 63.5f) * (x - 63.5f) + (y - 63.5f) * (y - 63.5f)) / 64f, e = Mathf.Clamp01((0.115f - Mathf.Abs(d - 0.80f)) * 22f) + 0.9f * Mathf.Clamp01((0.24f - d) * 20f) + 0.20f * (d < 0.8f ? 1f : 0f); ring.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(e))); } ring.Apply(); inkRing = new Material(Shader.Find("Sprites/Default")) { mainTexture = ring, renderQueue = 3050 }; inkDot = new Material(Shader.Find("Sprites/Default")) { mainTexture = SoftDisc(), renderQueue = 3060 };
            Renderer Ink(Material m) { var r = fx.Glow(transform, Color.black, 0.6f); r.sharedMaterial = new Material(m); r.enabled = false; return r; } slingMark = Ink(inkRing); for (int i = 0; i < 14; i++) slingDots.Add(Ink(inkDot));
        }

        /// <summary>Every frame in a level that has slings: which one is next, and the ring round her.</summary>
        void StepSlings(float dt)
        {
            if (slings.Count == 0) return; MakeSling(); if (slingS == 0) { slingNext = null; if (mode == Mode.Walk && film == null && inBlack == null) foreach (var s in slings) if (s.ready()) { slingNext = s; break; } }
            var on = sling ?? slingNext; float T = Time.time; bool show = on != null && slingS < 3; slingRing.enabled = show; if (show) { float near = (nyxView.position - on.at).magnitude, k = slingS > 0 ? 1.15f : Mathf.Clamp01(1.4f - near / 5f); slingRing.transform.SetPositionAndRotation(on.at, cam.transform.rotation); slingRing.transform.localScale = Vector3.one * ((slingS > 0 ? 6.6f : 5.6f) + 0.35f * Mathf.Sin(T * 3.4f)); LevelFx.SetGlow(slingRing, new Color(1f, 0.80f, 0.34f) * (0.55f + 0.15f * Mathf.Sin(T * 3.4f)) * k); if (k > 0.5f && Mathf.Repeat(T, 0.12f) < dt) fx.Mote(on.at + Random.onUnitSphere * 2.3f, Vector3.up * 0.4f, Gold, 0.32f, 0.9f); }
            if (slingS != 0 || slingNext == null || mode != Mode.Walk) return;
            // Caught by himself: in the air (or in over his knees) and near enough.
            bool wet = place == Place.Beach && walk.Position.y - BeachRoute.O.y < -0.45f; Vector3 me = walk.Position + Vector3.up * 0.9f; if ((!walk.OnGround && !walk.JustJumped || wet) && (me - slingNext.at).magnitude < SlingReach) CatchSling(slingNext);
        }
        void CatchSling(Sling s)
        {
            sling = s; slingS = 1; slingT = 0f; slingClear = 0f; slingFrom = walk.Position; slingNyx = nyxView.position; DropIt(); job = Job.None; meal = null; DropLoad(); walk.VY = 0f; walk.Velocity = Vector2.zero; if (climbPose == null && flexRig != null) climbPose = ClimbPose.On(flexRig); slingA = Bearing(s.at, walk.Position);
            // She starts out aiming at the place that lies straight ahead.
            Vector3 mid = Vector3.zero; foreach (var q in s.spots) mid += q.at / s.spots.Length; slingCam = Bearing(s.at, mid); slingSpot = s.spots[0]; float best = 1e9f; foreach (var q in s.spots) { float a = Mathf.Abs(Mathf.DeltaAngle(camYaw, Bearing(s.at, q.at))); if (a < best - 4f) { best = a; slingSpot = q; } } slingAim = slingSpot.at; fx.Play("Flap", 0.9f); fx.Play("Star", 0.6f); fx.Burst(s.at, Gold, 26, 4f, 0.3f, 0.6f); nyxRig?.Face("Happy", 1.5f);
        }
        Vector3 SlingHang(float a, float swing) { Vector3 o = Dir_(a); return sling.at + o * (SlingWide + 0.45f * swing) - Vector3.up * (2.25f - 0.30f * swing); }
        Vector3 SlingPath(Vector3 a, Vector3 b, float high, float u) => Vector3.Lerp(a, b, u) + Vector3.up * high * 4f * u * (1f - u);
        float SlingTime(Vector3 a, Vector3 b) => SlingT0 + SlingT1 * (b - a).magnitude; float SlingArc(Vector3 a, Vector3 b) => SlingH0 + SlingH1 * (b - a).magnitude;
        /// <summary>How far along the line something will be in the way if he goes now: 0 to 1, or 2 when it's clear.</summary>
        float SlingBlocked(Vector3 a, Vector3 b) { if (sling.crosses == null) return 2f; float time = SlingTime(a, b), high = SlingArc(a, b); for (int i = 3; i <= 17; i++) { float u = i / 20f; if ((SlingPath(a, b, high, u) + Vector3.up * 0.8f - sling.crosses(u * time)).magnitude < 2.0f) return u; } return 2f; }

        /// <summary>True while she has him or he is flying: nothing else moves him then.</summary>
        bool SlingMoves(float dt)
        {
            if (slingS == 0) return false; var s = sling; slingT += dt; Vector3 aimFrom = s.at - Vector3.up * 1.9f;
            if (slingS < 3)
            {
                float swing = slingS == 1 ? 0f : Mathf.Clamp01(slingT / 0.35f), turns = slingS == 1 ? SlingFast * 0.8f : Mathf.Lerp(SlingFast, SlingSlow, Mathf.Clamp01((slingT - 0.55f) / 0.5f)); slingA += 360f * turns * dt; Vector3 n = s.at + Dir_(slingA) * SlingWide * 0.55f, f = SlingHang(slingA, swing); if (slingS == 1) { float k = Mathf.SmoothStep(0f, 1f, slingT / SlingPull); n = Vector3.Lerp(slingNyx, n, k); f = Vector3.Lerp(slingFrom, f, k); if (slingT >= SlingPull) { slingS = 2; slingT = 0f; if (TellOnce(41)) { tip = "Aim with the joystick. JUMP: let go!"; tipT = 5f; } } }
                walk.Position = f; bodyYaw = walk.Yaw = slingA + 90f; SyncFlex(); Vector3 up = (n + Vector3.up * -0.35f - f).normalized; flexView.rotation = Quaternion.FromToRotation(Vector3.up, Vector3.Slerp(Vector3.up, up, 0.9f * swing + 0.1f)) * Quaternion.Euler(0f, bodyYaw, 0f); flexRig?.Play("Fall", 0.15f); climbPose?.Hang(1f); nyxView.SetPositionAndRotation(n, Quaternion.Slerp(nyxView.rotation, Quaternion.Euler(6f, slingA + 90f, -24f * swing), 1f - Mathf.Exp(-14f * dt))); nyxRig?.Play("Fly", 0.1f, 1.7f); shadow.gameObject.SetActive(false);
                // The joystick moves the place; let go, and it goes back to the nearest good one.
                Vector2 st = input.Steer; Vector3 fwd = Dir_(slingCam), side = Vector3.Cross(Vector3.up, fwd); SlingSpot near = null; float best = 1e9f; foreach (var q in s.spots) { Vector3 d = q.at - slingAim; d.y = 0f; if (d.magnitude < best) { best = d.magnitude; near = q; } } slingSpot = near;
                if (st.magnitude > 0.25f) { slingAim += (side * st.x + fwd * st.y) * SlingAim * dt; if (s.spots.Length == 1) { Vector3 d = slingAim - near.at; d.y = 0f; slingAim = near.at + Vector3.ClampMagnitude(d, near.r * 0.75f); } else { Vector3 d = slingAim - s.at; d.y = 0f; d = d.normalized * Mathf.Clamp(d.magnitude, 6f, 26f); float a = Mathf.DeltaAngle(slingCam, Bearing(Vector3.zero, d)); d = Dir_(slingCam + Mathf.Clamp(a, -50f, 50f)) * d.magnitude; slingAim = s.at + d; } }
                else if (best > near.r * 0.75f || s.spots.Length > 1) { Vector3 d = near.at - slingAim; d.y = 0f; slingAim += Vector3.ClampMagnitude(d, SlingLean * dt); }
                bool good = best < near.r + SlingNear; Vector3 to = good ? near.at + Vector3.ClampMagnitude(new Vector3(slingAim.x - near.at.x, 0f, slingAim.z - near.at.z), near.r * 0.7f) : slingAim; to.y = good ? near.at.y : SlingWater(to); float bad = SlingBlocked(aimFrom, to); if (bad < 1.5f) slingClear += dt; DrawSling(aimFrom, to, good, bad);
                // The view: behind her, looking where he can go.
                Vector3 eye = s.at - fwd * SlingBack + Vector3.up * SlingUp, look = s.at + fwd * 9f - Vector3.up * 1.6f; float go_ = 1f - Mathf.Exp(-5.5f * dt); camPos = Vector3.Lerp(camPos, eye, go_); camYaw = Mathf.MoveTowardsAngle(camYaw, slingCam, 260f * dt); camPitch = 0f; cam.transform.SetPositionAndRotation(camPos, Quaternion.Slerp(cam.transform.rotation, Quaternion.LookRotation(look - camPos), go_)); cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Fov + 3f, 4f * dt);
                bool auto = slingT > SlingAuto && (bad > 1.5f || slingT > SlingAuto + SlingWait); if (slingS == 2 && slingT > 0.12f && (input.MainPressed || auto)) FlingSling(to, good); return true;
            }
            // On the way.
            float v = Mathf.Clamp01(slingT / slingLong); Vector3 p = SlingPath(slingP0, slingTo, slingHigh, v), was = walk.Position; walk.Position = p; bodyYaw = walk.Yaw = Bearing(slingP0, slingTo); SyncFlex(); flexView.rotation = Quaternion.Euler(Mathf.Lerp(-14f, 26f, v), bodyYaw, 0f); if (v < 0.86f) flexRig?.Play("Glide", 0.08f); else flexRig?.Play("Fall", 0.12f); if (Mathf.Repeat(slingT, 0.03f) < dt) fx.Mote(p + Vector3.up * 0.8f, Vector3.zero, Gold, 0.4f, 0.45f);
            // Nyx comes after him, on her own line a little higher.
            Vector3 her = Vector3.Lerp(slingNyx, slingTo + Vector3.up * 3.4f + Vector3.Cross(Vector3.up, Dir_(bodyYaw)) * 1.8f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(v * 0.92f - 0.05f))) + Vector3.Cross(Vector3.up, Dir_(bodyYaw)) * 4.2f * Mathf.Sin(Mathf.Clamp01(v * 1.05f) * Mathf.PI) + Vector3.up * 1.2f * Mathf.Sin(v * Mathf.PI); Vector3 hd = her - nyxView.position; nyxView.position = her; if (hd.sqrMagnitude > 1e-5f) nyxView.rotation = Quaternion.Slerp(nyxView.rotation, Quaternion.LookRotation(hd), 1f - Mathf.Exp(-9f * dt)); nyxRig?.Play("Fly", 0.1f, 1.9f); camYaw = Mathf.MoveTowardsAngle(camYaw, bodyYaw, 200f * dt); WalkCamera(dt); cam.fieldOfView = Fov + SlingOpen * Mathf.Sin(Mathf.Clamp01(v * 1.15f) * Mathf.PI); PutShadow(p + Vector3.up * 0.4f, 1.3f); shadow.gameObject.SetActive(slingSpot != null || shadow.gameObject.activeSelf);
            if (slingBonk < 1.5f && v >= slingBonk) { var q = s; fx.Play("Pop", 1f); fx.Play("Hurt", 0.6f); fx.Burst(p + Vector3.up, Color.white, 34, 5f, 0.35f, 0.9f); shake = 0.5f; EndSling(); q.hit?.Invoke(); q.miss?.Invoke(); return true; }
            if (v < 1f) return true; { var q = s; var spot = slingSpot; EndSling(); if (spot != null) { walk.Reset(slingTo, bodyYaw); flexView.rotation = Quaternion.Euler(0f, bodyYaw, 0f); fx.Play("Pop", 0.7f); fx.Play("Chime", 0.5f); fx.Burst(slingTo + Vector3.up * 0.2f, Gold, 26, 4f, 0.3f, 0.6f); q.landed?.Invoke(spot); } else q.miss?.Invoke(); } return true;
        }
        void FlingSling(Vector3 to, bool good) { slingS = 3; slingT = 0f; slingP0 = walk.Position; slingNyx = nyxView.position; slingTo = to; if (!good) slingSpot = null; slingLong = SlingTime(slingP0, to); slingHigh = SlingArc(slingP0, to); slingBonk = SlingBlocked(slingP0, to); climbPose?.Hang(0f); foreach (var d in slingDots) d.enabled = false; slingMark.enabled = false; tipT = 0f; shadow.gameObject.SetActive(true); fx.Play("Whoosh", 1f, 0.05f); fx.Play("Flap", 0.9f); fx.Burst(walk.Position + Vector3.up, Gold, 30, 5f, 0.3f, 0.5f); }
        void EndSling() { slingS = 0; sling = null; climbPose?.Hang(0f); shadow.gameObject.SetActive(true); }
        /// <summary>Where a throw that hits no good spot comes down.</summary>
        float SlingWater(Vector3 p) => place == Place.Beach ? BeachRoute.O.y - 0.3f : solids.Floor(p.x, p.z, sling.at.y);
        void DrawSling(Vector3 a, Vector3 b, bool good, float bad)
        {
            float high = SlingArc(a, b), run = Mathf.Repeat(Time.time * 0.9f, 1f), beat = 0.85f + 0.15f * Mathf.Sin(Time.time * 7f); Color fine = new Color(0.16f, 0.95f, 0.42f), no = new Color(0.98f, 0.20f, 0.12f); int n = slingDots.Count; for (int i = 0; i < n; i++) { var d = slingDots[i]; float u = (i + run) / n; d.enabled = slingS == 2; d.transform.SetPositionAndRotation(SlingPath(a, b, high, u) + Vector3.up * 0.4f, cam.transform.rotation); d.transform.localScale = Vector3.one * Mathf.Lerp(0.55f, 0.95f, u); Color c = good && u < bad ? fine : no; c.a = Mathf.Clamp01(u * 6f) * Mathf.Clamp01((1f - u) * 8f) * 0.95f; d.sharedMaterial.color = c; }
            slingMark.enabled = slingS == 2; slingMark.transform.SetPositionAndRotation(b + Vector3.up * 0.16f, Quaternion.LookRotation(Vector3.down, Vector3.forward)); slingMark.transform.localScale = Vector3.one * (4.4f + 0.4f * Mathf.Sin(Time.time * 6f)); { Color c = good && bad > 1.5f ? fine : no; c.a = beat; slingMark.sharedMaterial.color = c; }
        }
    }
}
