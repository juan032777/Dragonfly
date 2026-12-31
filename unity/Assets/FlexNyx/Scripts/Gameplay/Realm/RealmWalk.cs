using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Flex on foot in the realm: run, jump, second jump in the air, bounce on mushrooms and umbrellas, wade in the shallows. Hills too
    /// steep to climb turn him back and he slides down them. Pure simulation; move is a world direction (x, z), length 0..1.
    /// </summary>
    public class RealmWalk
    {
        public const float Radius = 0.38f, Height = 1.6f, Deep = -0.95f;
        public float runSpeed = 8.5f, accel = 38f, airAccel = 22f, jump = 8.2f, doubleJump = 7.6f, gravity = 21f, turn = 720f, tooSteep = 1.15f, hardLanding = 24f;
        readonly RealmSolids world; readonly RealmLand land;

        /// <summary>TURBO: how many times faster he runs just now. Gliding stays as it is.</summary>
        public float turbo = 1f;
        public Vector3 Position; public Vector2 Velocity; public float VY, Yaw;
        public bool OnGround { get; private set; }
        public bool JustJumped, JustDoubled, JustBounced, JustLanded, LandedHard, InDeepWater;
        /// <summary>He can glide: hold JUMP while falling. force = the first time, whatever he holds.</summary>
        public bool glide, force; public bool Gliding { get; private set; }
        bool canDouble; float airTime, pressed = 9f;
        /// <summary>The last dry, flat place he stood: where Nyx puts him back.</summary>
        public Vector3 Safe { get; private set; }

        public RealmWalk(RealmSolids world, RealmLand land) { this.world = world; this.land = land; }

        public void Reset(Vector3 at, float yaw) { Position = at; Position.y = world.Floor(at.x, at.z, at.y + 1.5f); Velocity = Vector2.zero; VY = 0f; Yaw = yaw; OnGround = true; canDouble = true; Safe = Position; InDeepWater = false; airTime = 0f; }
        /// <summary>The side view of level 1 moves him; this only says where he is.</summary>
        public void Puppet(Vector3 at, bool ground, float vy) { Position = at; OnGround = ground; VY = vy; Velocity = Vector2.zero; Safe = at; JustJumped = JustDoubled = JustBounced = JustLanded = LandedHard = InDeepWater = false; }
        public void Launch(float up) { VY = up; OnGround = false; canDouble = true; JustBounced = true; }

        public void Step(Vector2 move, bool press, bool held, float dt)
        {
            JustJumped = JustDoubled = JustBounced = JustLanded = LandedHard = false; move = Vector2.ClampMagnitude(move, 1f);
            Gliding = glide && (held || force) && !OnGround && VY < 0.5f && airTime > 0.22f && !canDouble || force && !OnGround && VY < 0f; Velocity = Vector2.MoveTowards(Velocity, Gliding && move.sqrMagnitude < 0.04f ? new Vector2(Mathf.Sin(Yaw * Mathf.Deg2Rad), Mathf.Cos(Yaw * Mathf.Deg2Rad)) * 8f : move * runSpeed * (Gliding ? 1.45f : turbo), (OnGround ? accel : airAccel) * dt);
            if (move.sqrMagnitude > 0.02f) Yaw = Mathf.MoveTowardsAngle(Yaw, Mathf.Atan2(move.x, move.y) * Mathf.Rad2Deg, turn * dt);
            pressed = press ? 0f : pressed + dt; airTime = OnGround ? 0f : airTime + dt;
            if (pressed < 0.12f && (OnGround || (airTime < 0.1f && VY <= 0f))) { VY = jump; OnGround = false; airTime = 1f; canDouble = true; pressed = 9f; JustJumped = true; }
            else if (press && !OnGround && canDouble) { VY = doubleJump; canDouble = false; pressed = 9f; JustDoubled = true; }

            // Sideways. A bank steeper than he can climb stops him; he slides along it instead.
            Vector2 go = Velocity * dt; float y0 = Position.y;
            if (OnGround && !Free(Position.x + go.x, Position.z + go.y, y0, go.magnitude))
            {
                if (Free(Position.x + go.x, Position.z, y0, Mathf.Abs(go.x))) go.y = 0f; else if (Free(Position.x, Position.z + go.y, y0, Mathf.Abs(go.y))) go.x = 0f; else go = Vector2.zero;
            }
            if (go != Vector2.zero && !world.RimWall(Position.x, Position.z, y0)) { bool Wall(Vector2 d) => d != Vector2.zero && world.RimWall(Position.x + d.x + d.normalized.x * 0.75f, Position.z + d.y + d.normalized.y * 0.75f, y0); if (Wall(go)) { if (!Wall(new Vector2(go.x, 0f))) go.y = 0f; else if (!Wall(new Vector2(0f, go.y))) go.x = 0f; else go = Vector2.zero; } }
            Position.x += go.x; Position.z += go.y; world.Push(ref Position, Radius, Height);

            VY -= gravity * (held && VY > 0f ? 0.78f : 1f) * dt; VY = Mathf.Max(VY, Gliding ? Mathf.Min(VY + 60f * dt, -2.4f) : -42f); Position.y += VY * dt;
            float floor = world.Floor(Position.x, Position.z, Mathf.Max(y0, Position.y), out float bounce);
            if (Position.y <= floor || (OnGround && VY <= 0f && Position.y - floor < 0.7f))
            {
                bool was = OnGround; float fall = -VY; Position.y = floor;
                if (bounce > 0f && !was) { Launch(bounce); return; }
                VY = 0f; OnGround = true; canDouble = true; Gliding = force = false; if (!was) { JustLanded = true; LandedHard = fall > hardLanding && floor > 0f; }
                bool earth = floor <= land.Height(Position.x, Position.z) + 0.02f; float s = earth ? land.Slope(Position.x, Position.z, out var up) : Zero(out up);
                if (s > tooSteep) { var d = -up * (6f + 5f * s) * dt; Position.x += d.x; Position.z += d.y; Velocity *= 0.9f; }
                else if (floor > 0.15f && s < 0.6f) Safe = Position;
            }
            else OnGround = false;
            InDeepWater = Position.y < Deep;
        }
        static float Zero(out Vector2 up) { up = Vector2.zero; return 0f; }
        bool Free(float x, float z, float y, float dist) { float f = world.Floor(x, z, y); return f - y < Mathf.Max(0.12f, dist * tooSteep) || f - y < 0.5f && f > land.Height(x, z) + 0.05f; }
    }
}
