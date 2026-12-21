using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Hub
{
    /// <summary>
    /// Flex walking around the hub island after landing. Pure simulation: move is a world-space
    /// direction (x, z) with length 0..1, already turned to match the camera. Flex can't walk into the sea.
    /// </summary>
    public class HubWalk
    {
        readonly HubTuning t;
        public System.Func<float, float, float> GroundHeight = (x, z) => 0f;
        public List<HubFlight.Pillar> Pillars = new List<HubFlight.Pillar>();

        public Vector3 Position;
        public Vector2 Velocity;    // horizontal, x and z
        public float VY, Yaw;
        public bool OnGround { get; private set; }
        public bool JustJumped { get; private set; }

        public HubWalk(HubTuning tuning) { t = tuning; }

        public float Floor(float x, float z) => GroundHeight(x, z);
        public float HorizontalSpeed => Velocity.magnitude;

        public void Reset(Vector3 at, float yaw)
        {
            Position = new Vector3(at.x, Floor(at.x, at.z), at.z);
            Velocity = Vector2.zero; VY = 0f; Yaw = yaw; OnGround = true;
        }

        public void Step(Vector2 move, bool jump, float dt)
        {
            move = Vector2.ClampMagnitude(move, 1f);
            JustJumped = false;
            Velocity = Vector2.MoveTowards(Velocity, move * t.walkSpeed, t.walkAccel * dt);
            if (move.sqrMagnitude > 0.01f)
            {
                float want = Mathf.Atan2(move.x, move.y) * Mathf.Rad2Deg;
                Yaw = Mathf.MoveTowardsAngle(Yaw, want, t.turnSpeed * dt);
            }
            if (jump && OnGround) { VY = t.jumpSpeed; OnGround = false; JustJumped = true; }

            // Horizontal move; the shore stops Flex rather than letting him walk into the sea.
            float nx = Position.x + Velocity.x * dt, nz = Position.z + Velocity.y * dt;
            if (Floor(nx, nz) < t.shoreHeight)
            {
                if (Floor(nx, Position.z) >= t.shoreHeight) nz = Position.z;
                else if (Floor(Position.x, nz) >= t.shoreHeight) nx = Position.x;
                else { nx = Position.x; nz = Position.z; }
            }
            Position.x = nx; Position.z = nz;

            foreach (var p in Pillars)
            {
                if (Position.y > p.top) continue;
                Vector2 d = new Vector2(Position.x, Position.z) - p.xz;
                float min = p.radius + 0.4f;
                if (d.sqrMagnitude < min * min)
                {
                    d = d.sqrMagnitude < 1e-6f ? Vector2.right * min : d.normalized * min;
                    Position.x = p.xz.x + d.x; Position.z = p.xz.y + d.y;
                }
            }

            // Vertical: gravity, then stand on the ground (snaps down small steps so he doesn't bounce downhill).
            VY -= t.gravity * dt;
            Position.y += VY * dt;
            float floor = Floor(Position.x, Position.z);
            if (Position.y <= floor || (OnGround && VY <= 0f && Position.y - floor < 0.45f))
            {
                Position.y = floor; VY = 0f; OnGround = true;
            }
            else OnGround = false;
        }
    }
}
