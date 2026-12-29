using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The sea rises (level 2, build part 10): water comes in from below, never faster than somebody who keeps moving. Up over caps and ledges, and between them the Nyx Sling seen from the side:
    /// jump toward her, she catches his hands, the joystick picks where he goes, JUMP lets go, and after a moment it goes by itself.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>The water: units per second when it is near, further below, and far below him.</summary>
        static float SeaSlow => Difficulty.Of(26f, 42f, 54f); const float SeaMid = 95f, SeaFast = 210f;
        /// <summary>The Sling from the side: caught from this far, seconds until she lets go by herself, seconds of flight, how high the arc goes.</summary>
        const float FlingReach = 170f, FlingAuto = 2.6f, FlingAir = 0.72f, FlingHigh = 110f;

        // ----------------------------------------------------------------

        bool seaOn; float seaH; GloomMap.Fling flingNext, fling; int flingS, flingTo; float flingT, flingRest; Vector2 flingA, flingB;
        void ResetSea(int from) { seaOn = false; seaH = from == 6 ? GloomMap.SeaTop - 260f : 250f; flingS = 0; fling = flingNext = null; flingRest = 0f; if (from == 5) seaOn = true; if (from == 5) seaH = 200f; climbPose?.Hang(0f); }
        void StartSea() { seaOn = true; seaH = 180f; fx.PlayMusic("CaveChase", 0.3f); Big("Climb!"); fx.Play("Surf", 1f); }
        void StepSea(float dt)
        {
            // Which ring is next: the lowest one that isn't far below him.
            flingNext = null; if (flingRest > 0f) flingRest -= dt; if (gloomLit >= 5 && SX > 12050f && SX < 13000f) foreach (var f in gm.flings) if (f.h > SH - 10f && f.h < SH + 420f && (flingNext == null || f.h < flingNext.h)) flingNext = f;
            if (flingS == 0 && flingNext != null && flingRest <= 0f && !sf.OnGround && sf.Carry <= 0f && new Vector2(SX - flingNext.x, SH + 56f - flingNext.h).magnitude < FlingReach) Caught(flingNext); if (!seaOn) return; if (SX > GloomMap.Sea0 && fx.MusicIs("CaveDark")) fx.PlayMusic("CaveChase", 0.4f);
            float gap = SH - seaH; if (SX > GloomMap.Sea0 && sf.Carry <= 0f && flingS == 0) seaH += dt * (gap > 620f ? SeaFast : gap > 360f ? SeaMid : SeaSlow); if (SX > GloomMap.Sea1 && SH > GloomMap.SeaTop - 20f) seaH = Mathf.MoveTowards(seaH, GloomMap.SeaTop - 170f, 260f * dt); else seaH = Mathf.Min(seaH, GloomMap.SeaTop - 120f); shake = Mathf.Max(shake, Mathf.InverseLerp(260f, 60f, gap) * 0.22f); if (Mathf.Repeat(gloomT, 1.2f) < dt && SX > GloomMap.Sea0) fx.Play("Surf", 0.25f + 0.4f * Mathf.InverseLerp(700f, 100f, gap), 0.15f);
            if (SX > GloomMap.Sea0 && gap < 6f && sf.Carry <= 0f && flingS == 0) { fx.Burst(walk.Position, new Color(0.6f, 0.9f, 1f), 40, 6f, 0.4f, 0.8f); fx.Play("Surf", 0.8f); seaH = Mathf.Min(seaH - 300f, -sf.SafeY - 230f); GloomFall(); }
        }
        void Caught(GloomMap.Fling f) { fling = f; flingS = 1; flingT = 0f; flingA = new Vector2(SX, SH); flingTo = 0; if (f.to.Length > 1) { float best = 1e9f; for (int i = 0; i < f.to.Length; i++) { float d = Mathf.Abs(Mathf.Sign(f.to[i].x - f.x) - sf.Face); if (d < best) { best = d; flingTo = i; } } } sf.VX = sf.VY = 0f; sf.Hold = false; if (climbPose == null && flexRig != null) climbPose = ClimbPose.On(flexRig); fx.Play("Flap", 0.9f); fx.Play("Star", 0.6f); fx.Burst(SW(f.x, f.h), Gold, 26, 4f, 0.3f, 0.6f); nyxRig?.Face("Happy", 1.5f); if (TellOnce(41)) { tip = f.to.Length > 1 ? "Pick a side with the joystick. JUMP: let go!" : "JUMP: let go!"; tipT = 4f; } }
        void StepFling(Vector2 stick, float dt)
        {
            flingT += dt; if (flingS == 1)
            {
                if (fling.to.Length > 1 && Mathf.Abs(stick.x) > 0.3f) for (int i = 0; i < fling.to.Length; i++) if (Mathf.Sign(fling.to[i].x - fling.x) == Mathf.Sign(stick.x)) { if (flingTo != i) fx.Play("Ting", 0.4f); flingTo = i; }
                float a = flingT * 7.5f, k = Mathf.SmoothStep(0f, 1f, flingT / 0.22f), side = Mathf.Sign(fling.to[flingTo].x - fling.x); Vector2 at = new Vector2(fling.x + 62f * Mathf.Sin(a) * side, fling.h - 96f + 22f * (1f - Mathf.Cos(a))); at = Vector2.Lerp(flingA, at, k); sf.X = at.x; sf.Y = -at.y; sf.Face = (int)side; sf.OnGround = false; if (flingT > FlingAuto) LetFly(); return;
            }
            float u = Mathf.Clamp01(flingT / FlingAir); Vector2 p = Vector2.Lerp(flingA, flingB, u) + Vector2.up * FlingHigh * 4f * u * (1f - u); sf.PrevY = sf.Y; sf.X = p.x; sf.Y = -p.y; sf.VX = 0f; if (u < 1f) return; flingS = 0; flingRest = 0.5f; sf.VY = 0f; sf.OnGround = true; sf.SafeX = sf.X; sf.SafeY = sf.Y; fx.Play("Pop", 0.7f); fx.Play("Chime", 0.5f); fx.Burst(SW(p.x, p.y + 6f), Gold, 26, 4f, 0.3f, 0.6f); fling = null;
        }
        void LetFly() { if (flingS != 1 || flingT < 0.15f) return; flingS = 2; flingT = 0f; flingA = new Vector2(SX, SH); flingB = fling.to[flingTo]; climbPose?.Hang(0f); tipT = 0f; fx.Play("Whoosh", 1f, 0.05f); fx.Play("Flap", 0.9f); fx.Burst(walk.Position + Vector3.up, Gold, 30, 5f, 0.3f, 0.5f); }
        /// <summary>His body and hers while she has him or he flies.</summary>
        void PoseFling(float dt)
        {
            Vector3 at = SW(SX, SH); if (flingS == 1) { flexRig?.Play("Fall", 0.15f); climbPose?.Hang(1f); Vector3 n = SW(fling.x, fling.h + 6f, -0.2f); float side = Mathf.Sign(fling.to[flingTo].x - fling.x), lean = (at.z - n.z) * 14f; flexView.SetPositionAndRotation(at, Quaternion.Euler(-lean, 0f, 0f) * Quaternion.Euler(0f, side > 0f ? 20f : 160f, 0f)); nyxView.position = Vector3.Lerp(nyxView.position, n, 1f - Mathf.Exp(-14f * dt)); nyxView.rotation = Quaternion.Slerp(nyxView.rotation, Quaternion.Euler(-lean * 0.5f, side > 0f ? 25f : 155f, 0f), 1f - Mathf.Exp(-10f * dt)); nyxRig?.Play("Fly", 0.1f, 1.8f); return; }
            flexRig?.Play(flingT < FlingAir * 0.8f ? "Glide" : "Fall", 0.1f); if (Mathf.Repeat(flingT, 0.03f) < dt) fx.Mote(at + Vector3.up * 0.8f, Vector3.zero, Gold, 0.4f, 0.45f); nyxView.position = Vector3.Lerp(nyxView.position, at + new Vector3(-1.2f, 3.2f, -1f), 1f - Mathf.Exp(-5f * dt)); nyxRig?.Play("Fly", 0.1f, 1.8f);
        }
    }
}
