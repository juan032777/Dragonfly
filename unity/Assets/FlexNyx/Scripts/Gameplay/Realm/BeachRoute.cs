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
        public const float StepZ = 112f, EndZ = 351f, BayZ = 188f, CastleX = 12f, CastleZ = 372f, CastleY = 8f, Deep = -0.95f;
        /// <summary>z, x of the middle, height, half width.</summary>
        static readonly float[][] Way_ = { new[] { -20f, 0f, 3.0f, 9f }, new[] { 8f, 0f, 3.0f, 9f }, new[] { 26f, -2f, 2.3f, 11f }, new[] { 48f, -5f, 1.8f, 12f }, new[] { 70f, -3f, 1.8f, 12f }, new[] { 88f, 2f, 1.7f, 13f }, new[] { 111.6f, 4f, 1.7f, 12f }, new[] { 113.2f, 4f, 5.9f, 12f }, new[] { 132f, 1f, 6.1f, 11f }, new[] { 148f, -3f, 4.4f, 11f }, new[] { 160f, -4f, 2.4f, 12f }, new[] { 176f, -4f, 1.7f, 12f }, new[] { 184f, -4f, 1.4f, 12f }, new[] { 250f, -4f, 1.0f, 11f }, new[] { 266f, -2f, 1.7f, 11f }, new[] { 284f, 1f, 9.2f, 10f }, new[] { 352f, 8f, 8.1f, 10f }, new[] { 364f, 8f, 1.4f, 10f }, new[] { 480f, -4f, 1.4f, 12f } };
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
            if (z > 5000f) return TunnelRoute.Y; if (z > 1000f) return -7f; Way(z, out float cx, out float y, out float w); float d = x - cx, sea = -d, bump = Wob(x, z);
            // Left of the step the ground goes up slowly: the way round for those who miss the umbrella.
            if (z > 90f && z < 122f) y = Mathf.Lerp(y, Mathf.Lerp(1.6f, 5.9f, Mathf.Clamp01((z - 93f) / 26f)), Ease(4.2f, 6.2f, sea));
            float h = y + 0.10f * bump; if (sea > 1f) h -= (sea - 1f) * 0.08f; if (sea > 7f) h -= (sea - 7f) * (0.10f + 0.10f * Mathf.Max(0f, y - 2.4f)); if (sea > w) h -= (sea - w) * 0.08f;
            if (d > w) { float o = d - w; h += 0.34f * Mathf.Min(o, 6f) + bump * Mathf.Min(o * 0.2f, 1.2f); h += (15f + 5f * Mathf.Sin(z * 0.045f) + 2f * bump) * Ease(5.5f, 12f, o) + Mathf.Max(0f, o - 14f) * 0.25f; }
            h = Mathf.Max(h, -5.2f + 0.4f * bump);
            // The bay, and the castle's hill on the other side of it.
            if (z > BayZ - 6f) { float open = Ease(BayZ - 6f, BayZ + 14f, z) * (1f - Ease(250f, 264f, z)) + Ease(350f, 362f, z), past = 82f * Ease(346f, 364f, z), wall = Ease(16f + past, 30f + past, d); h = Mathf.Lerp(h, Mathf.Lerp(-5.5f, h, wall), open); float hx = (x - CastleX) / 1.15f, r = Mathf.Sqrt(hx * hx + (z - CastleZ) * (z - CastleZ)); float hill = CastleY - (CastleY + 6f) * Ease(26f, 78f, r) + 0.3f * bump * Ease(24f, 34f, r), away = Ease(27f, 46f, Mathf.Sqrt((x - CastleX) * (x - CastleX) + (z - CastleZ) * (z - CastleZ))); h = Mathf.Lerp(hill, Mathf.Max(h, hill), away); }
            h += 17f * Ease(-7.5f, -15f, z); return h;
        }

        /// <summary>How far he may walk; the level moves it as more is built.</summary>
        public float minZ = -4.2f, maxZ = 452f;
        public bool Keep(ref Vector3 world, float radius)
        {
            if (world.z - O.z > 5000f) return false; if (world.z - O.z > 338f) { Vector3 q = world - O; float qx = Mathf.Clamp(q.x, CastleX - 78f, CastleX + (runOpen ? 110f : 32f)), qz = Mathf.Clamp(q.z, minZ, maxZ); if (qx == q.x && qz == q.z) return false; world.x = qx + O.x; world.z = qz + O.z; return true; }
            Vector3 p = world - O; Way(p.z, out float cx, out _, out float w); float x = Mathf.Clamp(p.x, cx - w - 24f, cx + w + 5f - radius), z = Mathf.Clamp(p.z, minZ, maxZ); if (x == p.x && z == p.z) return false; world.x = x + O.x; world.z = z + O.z; return true;
        }

        // ---------------------------------------------------------------- the sandcastle: a court, two rings with a gap each, a wooden walk on top (props_castle.py has the same numbers)

        public const float RingIn = 13f, WallIn = 17.3f, WallOut = 18.75f, Floor1 = 6f, Floor2 = 12f, Floor3 = 18f, Gap = 0.36f, GateHalf = 0.165f, DeckFrom = -0.56f, DeckTo = 2.76f;
        /// <summary>The gate is broken; the shell's groove runs from here to the gate.</summary>
        public bool gateOpen, runOpen; public const float RunLong = 46f, RunWide = 2.0f; static bool OnRun(float x, float z) => x > CastleX + 16.9f && x < CastleX + 17.5f + RunLong && Mathf.Abs(z - CastleZ) < 2.7f; public static readonly Vector2 GrooveA = new Vector2(6.6f, 286f), GrooveB = new Vector2(CastleX, 354.4f);
        static float Turn(float a, float b) => Mathf.Repeat(a - b + Mathf.PI, 2f * Mathf.PI) - Mathf.PI;
        public static Vector3 InCastle(float angle, float r, float y) => new Vector3(CastleX + Mathf.Cos(angle) * r, CastleY + y, CastleZ + Mathf.Sin(angle) * r);
        static void Polar(float x, float z, out float r, out float a) { x -= CastleX; z -= CastleZ; r = Mathf.Sqrt(x * x + z * z); a = Mathf.Atan2(z, x); }
        static bool Ring1(float a) => Mathf.Abs(Turn(a, Mathf.PI)) > Gap; static bool Ring2(float a) => Mathf.Abs(Turn(a, 0f)) > Gap; static bool Deck(float a) => a > DeckFrom && a < DeckTo;
        /// <summary>The way in from the sticks outside: here you can step over the edge onto the walk.</summary>
        static bool StepOver(float a) => a > -0.66f && a < -0.38f;
        /// <summary>How far a spot is to the side of the groove's middle, and how far along it.</summary>
        public static float Beside(float x, float z, out float along) { Vector2 d = GrooveB - GrooveA; float n = d.magnitude; d /= n; Vector2 p = new Vector2(x, z) - GrooveA; along = Vector2.Dot(p, d); return p.x * d.y - p.y * d.x; }
        /// <summary>The highest thing the castle or the groove has to stand on here, not above fromY; far below where there is none. Local heights.</summary>
        public float Floor(float x, float z, float fromY)
        {
            if (z < 270f || z > 5000f) return -999f; Polar(x, z, out float r, out float a); float best = -999f; void Try(float y) { if (y <= fromY && y > best) best = y; }
            if (r < WallIn) { Try(CastleY + 0.08f); if (r > RingIn - 0.05f) { if (Ring1(a)) Try(CastleY + Floor1); if (Ring2(a)) Try(CastleY + Floor2); } } if (r > 13.45f && r < WallOut && Deck(a) || r > WallIn && r < WallOut) Try(CastleY + Floor3); if (OnRun(x, z)) Try(CastleY + Floor3);
            if (z > GrooveA.y - 2f && z < GrooveB.y - 1f) { float d = Mathf.Abs(Beside(x, z, out _)); if (d < 4.4f) { float up = d < 1.35f ? 0.05f : d < 2.2f ? Mathf.Lerp(0.05f, 0.80f, (d - 1.35f) / 0.85f) : Mathf.Lerp(0.80f, 0f, (d - 2.2f) / 2.2f); Try(Ground(x, z) + up); } } return best;
        }
        /// <summary>Walls, floors from below and the closed gate stop him. Local position of his feet.</summary>
        public bool Push(ref Vector3 p, float radius, float height)
        {
            if (p.z > 5000f) return TunnelRoute.Push(ref p, radius); if (p.z < 345f) return false; Polar(p.x, p.z, out float r, out float a); float was = r, turn = a, y = p.y - CastleY;
            // The foot of the wall bulges out; beside the gate he slides along it to the opening.
            if (y < 1.1f && r > 18f && r < 20.1f + radius && Mathf.Abs(Turn(a, -Mathf.PI * 0.5f)) > GateHalf - 0.02f) { float side = Turn(a, -Mathf.PI * 0.5f); if (Mathf.Abs(side) < 0.42f) turn -= Mathf.Sign(side) * 0.012f; r = 20.1f + radius; p.x = CastleX + Mathf.Cos(turn) * r; p.z = CastleZ + Mathf.Sin(turn) * r; return true; }
            // The long wall towards the cliff: open once the sea has gone; he can only leave it at its end.
            if (runOpen && y > Floor3 - 1.2f && p.x > CastleX + 16.5f && p.x < CastleX + 17.5f + RunLong && Mathf.Abs(p.z - CastleZ) < 4f) { float zz = Mathf.Clamp(p.z, CastleZ - RunWide, CastleZ + RunWide); if (zz == p.z) return false; p.z = zz; return true; }
            if (r > WallOut + radius + 0.1f || y < -3f) return false; bool gate = Mathf.Abs(Turn(a, -Mathf.PI * 0.5f)) < GateHalf - 0.02f && y < 6.4f;
            if (y < Floor3 - 0.55f) { if (r > WallIn - radius && !(gate && gateOpen)) { if (gate && !gateOpen && r > 16.4f) r = WallOut + radius; else r = r > 18f ? WallOut + radius : WallIn - radius; } else if (gate && gateOpen && r > WallIn - radius) { float side = Turn(a, -Mathf.PI * 0.5f), most = GateHalf - 0.02f - radius / Mathf.Max(8f, r); turn = -Mathf.PI * 0.5f + Mathf.Clamp(side, -most, most); } }
            else if (y < Floor3 + 1.6f && !StepOver(a) && r > 17.45f - radius && r < WallOut + 0.4f) r = 17.45f - radius;
            // The rings and the walk from below: he can only come up through the gaps.
            void Slab(float top, float thick, bool here, float edge, System.Func<float, bool> has) { if (!here || r < edge - radius || y >= top - 0.55f || y + height < top - thick) return; float free = has(turn + (radius + 0.05f) / r) ? 0f : 1f, free2 = has(turn - (radius + 0.05f) / r) ? 0f : 1f; if (free > 0f) turn += (radius + 0.05f) / r * 0.5f; else if (free2 > 0f) turn -= (radius + 0.05f) / r * 0.5f; else r = edge - radius; }
            Slab(Floor1, 0.9f, Ring1(turn), RingIn, Ring1); Slab(Floor2, 0.9f, Ring2(turn), RingIn, Ring2); Slab(Floor3, 0.4f, Deck(turn), 13.45f, Deck);
            if (r == was && turn == a) return false; p.x = CastleX + Mathf.Cos(turn) * r; p.z = CastleZ + Mathf.Sin(turn) * r; return true;
        }
        /// <summary>True inside sand or wood: for shots and the camera.</summary>
        public bool Solid(Vector3 p)
        {
            if (p.z > 5000f) return TunnelRoute.Solid(p); if (p.z < 345f) return false; Polar(p.x, p.z, out float r, out float a); float y = p.y - CastleY; if (r > WallOut + 0.2f || y < 0f || y > Floor3 + 0.1f) return false; if (r > WallIn - 0.15f) return !(y < 6.6f && Mathf.Abs(Turn(a, -Mathf.PI * 0.5f)) < GateHalf && gateOpen);
            if (r < RingIn) return false; return Ring1(a) && y > Floor1 - 0.9f && y < Floor1 || Ring2(a) && y > Floor2 - 0.9f && y < Floor2 || Deck(a) && y > Floor3 - 0.35f && r > 13.5f;
        }
    }
}
