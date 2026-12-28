using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The shape of level 2's beach (claude/level-2-final-plan.md, parts 1 to 3): what you see (RealmBeachLook.cs) and what you walk on (RealmSolids.cs) both read it.
    /// Local metres: z runs from the doors (0) along the shore, the sea is on the left (-x) and behind the castle, the jungle wall on the right. y 0 = the water, 900 m up,
    /// far away from everything else. Built so far: z 0 to 279: the beach, the bay with the rocks, the far shore. Beyond that the way up to the castle and its hill (part 4) are only to look at.
    /// </summary>
    public class BeachRoute
    {
        public static readonly Vector3 O = new Vector3(0f, 900f, 1100f);
        /// <summary>Where the ground jumps up and only the umbrella (or the way round through the shallows) gets him on; where the bay begins; and the castle.</summary>
        public const float StepZ = 112f, EndZ = 272f, BayZ = 188f, CastleX = 12f, CastleZ = 372f, CastleY = 15f, Deep = -0.95f;
        /// <summary>z, x of the middle, height, half width.</summary>
        static readonly float[][] Way_ = { new[] { -20f, 0f, 3.0f, 9f }, new[] { 8f, 0f, 3.0f, 9f }, new[] { 26f, -2f, 2.3f, 11f }, new[] { 48f, -5f, 1.8f, 12f }, new[] { 70f, -3f, 1.8f, 12f }, new[] { 88f, 2f, 1.7f, 13f }, new[] { 111.6f, 4f, 1.7f, 12f }, new[] { 113.2f, 4f, 5.9f, 12f }, new[] { 132f, 1f, 6.1f, 11f }, new[] { 148f, -3f, 4.4f, 11f }, new[] { 160f, -4f, 2.4f, 12f }, new[] { 176f, -4f, 1.7f, 12f }, new[] { 184f, -4f, 1.4f, 12f }, new[] { 250f, -4f, 1.0f, 11f }, new[] { 268f, -2f, 1.7f, 11f }, new[] { 300f, 3f, 5.5f, 9f }, new[] { 330f, 9f, 12f, 8f }, new[] { 346f, 12f, 14.8f, 8f }, new[] { 356f, 8f, 1.4f, 10f }, new[] { 480f, -4f, 1.4f, 12f } };
        public static void Way(float z, out float x, out float y, out float w)
        {
            var k = Way_; if (z <= k[0][0]) { x = k[0][1]; y = k[0][2]; w = k[0][3]; return; }
            for (int i = 1; i < k.Length; i++) if (z <= k[i][0]) { float u = (z - k[i - 1][0]) / (k[i][0] - k[i - 1][0]), s = u * u * (3f - 2f * u); x = Mathf.Lerp(k[i - 1][1], k[i][1], s); y = Mathf.Lerp(k[i - 1][2], k[i][2], s); w = Mathf.Lerp(k[i - 1][3], k[i][3], s); return; }
            var e = k[k.Length - 1]; x = e[1]; y = e[2]; w = e[3];
        }
        /// <summary>A point on the ground, this far to the side of the middle (minus = towards the sea) and above it.</summary>
        public static Vector3 On(float z, float side = 0f, float up = 0f) { Way(z, out float x, out _, out _); return new Vector3(x + side, Ground(x + side, z) + up, z); }
        static float Ease(float a, float b, float v) { float u = Mathf.Clamp01((v - a) / (b - a)); return u * u * (3f - 2f * u); }
        static float Wob(float x, float z) => Mathf.Sin(x * 0.21f + z * 0.13f) * 0.5f + Mathf.Sin(x * 0.47f - z * 0.33f + 1.7f) * 0.3f + Mathf.Sin(x * 0.11f + z * 0.41f + 4f) * 0.35f;

        public static float Ground(float x, float z)
        {
            Way(z, out float cx, out float y, out float w); float d = x - cx, sea = -d, bump = Wob(x, z);
            // Left of the step the ground goes up slowly: the way round for those who miss the umbrella.
            if (z > 90f && z < 122f) y = Mathf.Lerp(y, Mathf.Lerp(1.6f, 5.9f, Mathf.Clamp01((z - 93f) / 26f)), Ease(4.2f, 6.2f, sea));
            float h = y + 0.10f * bump; if (sea > 1f) h -= (sea - 1f) * 0.08f; if (sea > 7f) h -= (sea - 7f) * (0.10f + 0.10f * Mathf.Max(0f, y - 2.4f)); if (sea > w) h -= (sea - w) * 0.08f;
            if (d > w) { float o = d - w; h += 0.34f * Mathf.Min(o, 6f) + bump * Mathf.Min(o * 0.2f, 1.2f); h += (15f + 5f * Mathf.Sin(z * 0.045f) + 2f * bump) * Ease(5.5f, 12f, o) + Mathf.Max(0f, o - 14f) * 0.25f; }
            h = Mathf.Max(h, -5.2f + 0.4f * bump);
            // The bay, and the castle's hill on the other side of it.
            if (z > BayZ - 6f) { float open = Ease(BayZ - 6f, BayZ + 14f, z) * (1f - Ease(250f, 264f, z)) + Ease(350f, 362f, z), wall = Ease(16f, 30f, d); h = Mathf.Lerp(h, Mathf.Lerp(-5.5f, h, wall), open); float hx = (x - CastleX) / 1.15f, r = Mathf.Sqrt(hx * hx + (z - CastleZ) * (z - CastleZ)); float hill = CastleY - 21f * Ease(26f, 78f, r) + 0.3f * bump * Ease(24f, 34f, r); h = Mathf.Max(h, hill); }
            h += 17f * Ease(-7.5f, -15f, z); return h;
        }

        /// <summary>How far he may walk; the level moves it as more is built.</summary>
        public float minZ = -4.2f, maxZ = 279f;
        public bool Keep(ref Vector3 world, float radius)
        {
            Vector3 p = world - O; Way(p.z, out float cx, out _, out float w); float x = Mathf.Clamp(p.x, cx - w - 24f, cx + w + 5f - radius), z = Mathf.Clamp(p.z, minZ, maxZ); if (x == p.x && z == p.z) return false; world.x = x + O.x; world.z = z + O.z; return true;
        }
    }
}
