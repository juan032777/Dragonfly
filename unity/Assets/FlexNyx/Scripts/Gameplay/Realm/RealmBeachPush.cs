using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 2: the big shell gets pushed into the cracked castle door (P, Dec 31, 3:23 and 3:34 am). It lies at the foot of a small slope and is far too heavy, until a wave runs up the beach and lifts it. Push while the
    /// water is under it; when the water goes it is heavy again and rolls back a little, unless he holds it. Crabs come while he pushes. About three waves to the top, one last push, and it rolls down the road and smashes the door.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>One wave after the other: seconds from one to the next, how long the water comes in, how long it stays, how long it goes out. Metres a second he pushes in the water; how fast and how far at most it rolls back while nobody holds it.</summary>
        const float WaveEvery = 6.8f, WaveIn = 0.8f, WaveStays = 2.5f, WaveOut = 1.0f, PushPace = 2.35f, BackPace = 0.9f, BackMost = 3f, WaveDeep = 0.8f;
        /// <summary>Crabs that come while he pushes: z, metres to the side, after which wave, 1 = only on Normal and Hard.</summary>
        static readonly float[][] PushCrabs = { new[] { 277f, -7f, 1f, 0f }, new[] { 281f, 7.5f, 2f, 0f }, new[] { 284f, -7.5f, 3f, 1f } };

        // ----------------------------------------------------------------

        static readonly Vector3 PushA = BeachRoute.On(270.5f, 1.2f), ShoreSpot = BeachRoute.On(263.5f, -4.5f); static float PushLong => (new Vector2(BeachRoute.GrooveA.x - PushA.x, BeachRoute.GrooveA.y - PushA.z)).magnitude; static float PushYaw => Mathf.Atan2(BeachRoute.GrooveA.x - PushA.x, BeachRoute.GrooveA.y - PushA.z) * Mathf.Rad2Deg;
        /// <summary>On the slope: s runs from -PushLong (the foot) to 0 (the top, where the road begins).</summary>
        static Vector3 Slope(float s) { float u = 1f + s / PushLong; float x = Mathf.Lerp(PushA.x, BeachRoute.GrooveA.x, u), z = Mathf.Lerp(PushA.z, BeachRoute.GrooveA.y, u); return new Vector3(x, BeachRoute.Ground(x, z) + 0.03f, z); }
        float pushT, pushMark, pushKeep = -999f, pushWet, pushTry, pushLift; int pushWaves; bool pushing, pushHeld, pushSaid; Mesh swash; Transform swashView; Material swashMat; Vector3[] swashV; Vector2[] swashU; Transform gateCracks; const int SwN = 34, SwM = 12; const float SwA = 246f, SwB = 291f;

        void BuildPush()
        {
            foreach (var q in PushCrabs) { var c = new BeachCrab { home = BP(BeachRoute.On(q[0], q[1])), push = (int)q[2], extra = q[3] > 0f, v = MakeCrab() }; c.v.root.gameObject.SetActive(false); shoreCrabs.Add(c); }
            swashMat = new Material(seaMat); swashMat.SetFloat("_Tide", 0f); swashMat.SetFloat("_Swell", 0f); swash = new Mesh { name = "The wave on the slope" }; swash.MarkDynamic(); swashV = new Vector3[(SwN + 1) * (SwM + 1)]; swashU = new Vector2[swashV.Length]; var t = new int[SwN * SwM * 6]; int k = 0; for (int j = 0; j < SwN; j++) for (int i = 0; i < SwM; i++) { int a = j * (SwM + 1) + i; t[k++] = a; t[k++] = a + SwM + 1; t[k++] = a + 1; t[k++] = a + 1; t[k++] = a + SwM + 1; t[k++] = a + SwM + 2; }
            swash.vertices = swashV; swash.uv = swashU; swash.triangles = t; swash.bounds = new Bounds(new Vector3(0f, 4f, 268f), new Vector3(60f, 30f, 70f)); swashView = Piece("Swash", swash, swashMat); swashView.SetParent(beachRoot.transform, false); swashView.position = BeachRoute.O; swashView.gameObject.SetActive(false);
            // The cracks in the door: the same dark zigzag as in everything that can be broken.
            var s = new Soup(); void Line(params float[] p) { for (int i = 0; i + 3 < p.Length; i += 2) { Vector3 a = new Vector3(p[i], p[i + 1], 0f), b = new Vector3(p[i + 2], p[i + 3], 0f), side = new Vector3(-(b - a).y, (b - a).x, 0f).normalized * (0.085f - 0.012f * (i / 2)); s.Tri(a - side, a + side, b + side * 0.8f, 242, 0f); s.Tri(a - side, b + side * 0.8f, b - side * 0.8f, 242, 0f); } }
            Line(0.1f, 2.9f, -0.35f, 3.5f, -0.2f, 4.1f, -0.75f, 4.8f, -0.6f, 5.5f); Line(0.1f, 2.9f, 0.6f, 3.3f, 0.8f, 3.9f, 1.4f, 4.2f, 1.6f, 4.9f); Line(0.1f, 2.9f, 0.45f, 2.2f, 0.25f, 1.6f, 0.75f, 0.9f, 0.6f, 0.3f); Line(0.1f, 2.9f, -0.6f, 2.6f, -1.1f, 2.0f, -1.6f, 1.8f, -2.0f, 1.1f); Line(-0.35f, 3.5f, -1.0f, 3.6f, -1.6f, 3.3f); Line(0.8f, 3.9f, 0.6f, 4.7f, 0.9f, 5.3f);
            gateCracks = Piece("Cracks in the door", s.Bake("Cracks"), new Material(still) { renderQueue = 2001 }); gateCracks.GetComponent<Renderer>().sharedMaterial.SetColor("_Tint", new Color(0.16f, 0.12f, 0.12f)); gateCracks.SetParent(castleGate, true); gateCracks.SetPositionAndRotation(BP(new Vector3(BeachRoute.CastleX, BeachRoute.CastleY, BeachRoute.CastleZ - 17.6f - 0.62f)), Quaternion.identity);
        }
        void ResetPush() { pushT = WaveEvery - 2.4f; pushWaves = 0; pushing = pushHeld = false; pushWet = pushTry = pushLift = 0f; shellAt = Mathf.Max(-PushLong, pushKeep); pushMark = shellAt; pushKeep = -999f; if (swashView != null) swashView.gameObject.SetActive(false); ClimbArms(0f); }
        void ClimbArms(float k) { if (flexRig != null) ClimbPose.On(flexRig).Push(k); }
        /// <summary>How much of the wave is on the slope: 0 dry, 1 all the way up.</summary>
        static float Wash(float t) => t < WaveIn ? Mathf.SmoothStep(0f, 1f, t / WaveIn) : t < WaveIn + WaveStays ? 1f : t < WaveIn + WaveStays + WaveOut ? 1f - Mathf.SmoothStep(0f, 1f, (t - WaveIn - WaveStays) / WaveOut) : 0f;

        /// <summary>The whole push, once a frame while the shell is on the slope.</summary>
        void StepPush(float dt, Vector3 l, bool foot)
        {
            pushT += dt; if (pushT >= WaveEvery) { pushT -= WaveEvery; pushWaves++; float near = Mathf.Clamp01(1.3f - Mathf.Abs(l.z - 272f) / 40f); fx.Play("Surf", 0.9f * near, 0.05f, 0f); fx.Play("Whoosh", 0.45f * near); }
            pushWet = Wash(pushT); ShowSwash(pushWet); bool wet = pushWet > 0.55f; Vector3 at = BP(ShellPlace(out float yaw)); Quaternion turn = Quaternion.Euler(0f, yaw, 0f); Vector3 dir = turn * Vector3.forward, q = Quaternion.Inverse(turn) * (walk.Position - at);
            // Behind it, close, and the stick towards it.
            var s = input.Steer; Vector3 want = Quaternion.Euler(0f, camYaw, 0f) * new Vector3(s.x, 0f, s.y); bool behind = foot && mode == Mode.Walk && walk.OnGround && Mathf.Abs(q.x) < 2.0f && q.z < -1.6f && q.z > -4.1f && Mathf.Abs(q.y + ShellR) < 1.6f; bool was = pushing; pushHeld = behind && Vector3.Dot(want, dir) > 0.35f && !(Aiming && input.Fire); pushing = pushHeld && wet;
            float before = shellAt; if (pushing) shellV = Mathf.MoveTowards(shellV, PushPace, 7f * dt); else if (pushHeld) shellV = Mathf.MoveTowards(shellV, 0f, 12f * dt); else if (!wet && shellAt > -PushLong + 0.05f && shellAt > pushMark - BackMost) shellV = Mathf.MoveTowards(shellV, -BackPace, 1.1f * dt); else shellV = Mathf.MoveTowards(shellV, 0f, 5f * dt);
            shellAt = Mathf.Max(-PushLong, shellAt + shellV * dt); if (shellAt > pushMark || pushing) pushMark = Mathf.Max(pushMark, shellAt); if (!wet && shellV == 0f && !pushHeld && shellAt <= pushMark - BackMost + 0.02f) pushMark = shellAt; if (wet) pushMark = shellAt; pushLift = Mathf.MoveTowards(pushLift, wet ? 0.22f + 0.07f * Mathf.Sin(Time.time * 3.4f) : 0f, dt * 0.9f);
            // He leans into it and goes along.
            ClimbArms(pushHeld ? 1f : 0f); if (pushHeld) { Vector3 spot = BP(ShellPlace(out _)) - dir * 3.05f + turn * Vector3.right * Mathf.Clamp(q.x, -1.1f, 1.1f); spot.y = solids.Floor(spot.x, spot.z, walk.Position.y + 1.2f); if (q.z > -3.2f) { walk.Position = spot; walk.Velocity = Vector2.zero; } else walk.Position = Vector3.MoveTowards(walk.Position, spot, 2f * dt); walk.Yaw = bodyYaw = Mathf.MoveTowardsAngle(bodyYaw, yaw, 500f * dt); SyncFlex(); flexRig?.Play(shellV > 0.3f ? "Walk" : "Idle", 0.15f, 1.15f); }
            if (pushHeld && !wet) { pushTry += dt; if (pushTry > 0.7f && !pushSaid) { pushSaid = true; Say("Flex", "It's too heavy to push!"); Say("Nyx", "Wait for a wave. The water lifts it!"); } if (Mathf.Repeat(pushTry, 1.3f) < dt) fx.Play("Crack", 0.25f, 0.1f); } else pushTry = 0f;
            if (wet && !was && pushing) { fx.Play("Roll", 0.7f, 0.08f); if (TellOnce(71)) Say("Nyx", "Now! Push!"); } if (pushing && Mathf.Repeat(Time.time, 0.14f) < dt) fx.Mote(at - Vector3.up * 2.2f + Random.insideUnitSphere * 1.6f, Vector3.up * 2f - dir, new Color(0.85f, 1f, 1f), 0.35f, 0.5f);
            if (foot && !pushSaid && l.z > 262f && Mathf.Abs(shellAt + PushLong) < 0.1f && tipT <= 0f && (walk.Position - at).magnitude < 6f && TellOnce(72)) { tip = "Push the shell from behind"; tipT = 4f; }
            if (shellAt > -0.25f && pushing) { shellS = Big_Shell.Dash; shellT = 0f; shellV = 2.6f; shellAt = 0f; pushing = pushHeld = false; ClimbArms(0f); fx.Play("Boom", 0.5f); fx.Play("Roll", 1f); shake = 0.3f; Say("Flex", "And off it goes!"); }
        }

        void ShowSwash(float k)
        {
            bool on = k > 0.01f; if (swashView.gameObject.activeSelf != on) swashView.gameObject.SetActive(on); if (!on) return; float front = Mathf.Lerp(256f, 290f, k), thick = WaveDeep * Mathf.Clamp01(k * 1.6f); int n = 0;
            for (int j = 0; j <= SwN; j++) { float z = Mathf.Lerp(SwA, SwB, j / (float)SwN); BeachRoute.Way(z, out float cx, out _, out float w); for (int i = 0; i <= SwM; i++) { float x = cx + Mathf.Lerp(-w - 8f, w + 4f, i / (float)SwM), g = BeachRoute.Ground(x, z), edge = front + 1.6f * Mathf.Sin(x * 0.7f + Time.time * 1.3f) - 0.10f * Mathf.Abs(x - cx) * Mathf.Abs(x - cx) * 0.12f, d = thick * Mathf.Clamp01((edge - z) / 6f) - 0.05f, y = Mathf.Max(g + Mathf.Max(d, -0.05f) + 0.02f, d > 0f ? 0.05f : -9f); swashV[n] = new Vector3(x, y, z); swashU[n] = new Vector2(Mathf.Min(g - y, -Mathf.Clamp((edge - z - 1.8f) * 0.4f, 0f, 1.3f)), 0f); n++; } }
            swash.vertices = swashV; swash.uv = swashU; if (Mathf.Repeat(Time.time, 0.05f) < Time.deltaTime && k > 0.1f && k < 0.98f) { float x = Random.Range(-9f, 9f); BeachRoute.Way(front, out float cx, out _, out _); fx.Mote(BP(new Vector3(cx + x, BeachRoute.Ground(cx + x, front) + 0.3f, front)), new Vector3(0f, 2.2f, pushT < WaveIn ? 5f : -3f), Color.white, 0.4f, 0.5f); }
        }
    }
}
