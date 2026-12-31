using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Hub
{
    /// <summary>
    /// Free flight around a hub island. Pure simulation (no rendering): steer.x turns, steer.y climbs/dives,
    /// boost speeds up. Nyx slides over ground, water and landmark pillars instead of crashing,
    /// and a soft wind turns her back near the island's edge.
    /// </summary>
    public class HubFlight
    {
        public struct Pillar { public Vector2 xz; public float radius, top; }

        readonly HubTuning t;
        public System.Func<float, float, float> GroundHeight = (x, z) => 0f;
        public readonly List<Pillar> Pillars = new List<Pillar>();

        public Vector3 Position;
        public float Yaw, Pitch, Bank, Speed;
        /// <summary>She stands in the air: brakes in about half a second, then the stick turns her on the spot and lifts or lowers her.</summary>
        public bool Stopped; float lift;
        const float Brake = 36f, LiftSpeed = 6f;
        public bool Boosting { get; private set; }
        public float Wind { get; private set; }   // 0..1, how hard the edge wind is pushing

        public HubFlight(HubTuning tuning) { t = tuning; }

        public Vector3 Forward => Dir(Yaw, Pitch);

        public static Vector3 Dir(float yaw, float pitch)
        {
            float y = yaw * Mathf.Deg2Rad, p = pitch * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(y) * Mathf.Cos(p), Mathf.Sin(p), Mathf.Cos(y) * Mathf.Cos(p));
        }

        public void Reset(Vector3 at, float yaw)
        {
            Position = at; Yaw = yaw; Pitch = 0f; Bank = 0f; Speed = t.cruiseSpeed; Wind = 0f; Stopped = false; lift = 0f;
        }

        public void Step(Vector2 steer, bool boost, float dt)
        {
            steer = Vector2.ClampMagnitude(steer, 1f);
            if (Stopped) boost = false; Boosting = boost;
            float target = t.cruiseSpeed * (boost ? t.boostMultiplier : 1f); if (Stopped) target = 0f;
            Speed = Mathf.MoveTowards(Speed, target, (Stopped ? Brake : t.speedChange) * dt);
            lift = Mathf.MoveTowards(lift, Stopped ? steer.y * LiftSpeed : 0f, 22f * dt);

            Yaw = Mathf.Repeat(Yaw + steer.x * t.turnRate * dt, 360f);
            Pitch = Mathf.MoveTowards(Pitch, Stopped ? 0f : steer.y * t.maxPitch, t.pitchRate * dt);
            Bank = Mathf.MoveTowards(Bank, -steer.x * t.maxBank * (Stopped ? 0.35f : 1f), t.bankRate * dt);

            Vector3 move = Forward * Speed * dt + Vector3.up * lift * dt;

            // Edge wind: pushes toward the centre and turns Nyx inward, so there is no invisible wall.
            Vector2 flat = new Vector2(Position.x, Position.z);
            float r = flat.magnitude;
            Wind = Mathf.Clamp01((r - t.windStartRadius) / t.windBand);
            if (Wind > 0f && r > 0.01f)
            {
                Vector2 inward = -flat / r;
                move += new Vector3(inward.x, 0f, inward.y) * t.windSpeed * Wind * dt;
                float inwardYaw = Mathf.Atan2(inward.x, inward.y) * Mathf.Rad2Deg;
                Yaw = Mathf.MoveTowardsAngle(Yaw, inwardYaw, 60f * Wind * dt);
            }
            Position += move;

            // Hard edge, just in case.
            flat = new Vector2(Position.x, Position.z);
            if (flat.magnitude > t.hardRadius)
            {
                flat = flat.normalized * t.hardRadius;
                Position.x = flat.x; Position.z = flat.y;
            }

            // Pillars (landmarks): slide around them, or fly over the top.
            foreach (var p in Pillars)
            {
                if (Position.y > p.top) continue;
                Vector2 d = new Vector2(Position.x, Position.z) - p.xz;
                float min = p.radius + 1.2f;
                if (d.sqrMagnitude < min * min)
                {
                    d = d.sqrMagnitude < 1e-6f ? Vector2.right * min : d.normalized * min;
                    Position.x = p.xz.x + d.x; Position.z = p.xz.y + d.y;
                }
            }

            // Ground / water: slide along, never crash. Diving into the ground levels Nyx out.
            float floor = Mathf.Max(GroundHeight(Position.x, Position.z), 0f) + t.groundClearance;
            if (Position.y < floor)
            {
                Position.y = floor;
                if (Pitch < 0f) Pitch = Mathf.MoveTowards(Pitch, 0f, t.pitchRate * 2f * dt);
            }
            if (Position.y > t.ceiling)
            {
                Position.y = Mathf.MoveTowards(Position.y, t.ceiling, 10f * dt);
                if (Pitch > 0f) Pitch = Mathf.MoveTowards(Pitch, 0f, t.pitchRate * dt);
            }
        }
    }
}
