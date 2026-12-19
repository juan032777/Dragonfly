using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>
    /// Flex on foot, step for step the same as index8.html gUpdate() plus the gPress override
    /// (double jump) and flexPreTick (hold to double jump). HTML pixels, y down, 60 steps/s.
    /// Feet are at (X, Y); the body box is bodyWidth wide and bodyHeight tall above the feet.
    /// </summary>
    public class FlexOnFoot
    {
        const float Dt = 1f / 60f;
        readonly OnFootTuning t;
        OnFootMap map;

        public float X, Y, VX, VY, PrevY;
        public bool OnGround, Hold, Flutter, CanCut;
        public float HoldT, PressT, Lift, Carry;
        public int Face = 1;
        public Vine Climb;
        public float SafeX, SafeY;
        public bool LandedOnMover;

        public FlexOnFoot(OnFootTuning tuning) { t = tuning; }

        public void Reset(OnFootMap level)
        {
            map = level;
            X = 120f; Y = map.groundY; VX = 0f; VY = 0f; PrevY = Y;
            OnGround = true; Hold = false; Flutter = true; CanCut = false;
            HoldT = 0f; PressT = 0f; Lift = 0f; Carry = 0f; Face = 1; Climb = null;
            SafeX = X; SafeY = Y;
        }

        /// <summary>Jump pressed (gPress with the double-jump override).</summary>
        public void Press()
        {
            if (Carry > 0f) { Hold = true; return; }
            PressT = 0f;
            if (!OnGround && Climb == null)
            {
                Hold = true; CanCut = false;
                if (Flutter) { Flutter = false; VY = Mathf.Min(VY, -t.doubleJumpSpeed); Lift = 0.45f; }
                return;
            }
            Hold = true;
            if (Climb != null)
            {
                Climb = null; VY = -t.climbJumpOffUp; VX = -t.climbJumpOffBack; OnGround = false; CanCut = true;
                return;
            }
            if (OnGround)
            {
                VY = -t.jumpSpeed; OnGround = false; HoldT = 0f; Flutter = true; CanCut = true;
            }
        }

        /// <summary>Jump released (gRelease): letting go early makes a smaller hop.</summary>
        public void Release()
        {
            if (Hold && CanCut && VY < t.cutBelow) VY *= t.releaseCut;
            Hold = false; CanCut = false;
        }

        /// <summary>Returns true if Flex fell off the level this step (caller handles the life).</summary>
        public bool Step(Vector2 stick)
        {
            float ax = Mathf.Abs(stick.x) < t.stickDeadzone ? 0f : stick.x;
            float ay = stick.y; // HTML: positive = down

            // flexPreTick: holding jump near the top of a jump double-jumps by itself.
            if (Hold)
            {
                PressT += Dt;
                if (!OnGround && Flutter && Climb == null && Carry <= 0f && PressT > t.autoDoubleJumpHold && VY > t.autoDoubleJumpBelow)
                {
                    Flutter = false; CanCut = false; VY = -t.autoDoubleJumpSpeed; Lift = 0.45f;
                }
            }

            foreach (var m in map.movers) m.Step(Dt);
            LandedOnMover = false;

            if (Carry > 0f)
            {
                Carry -= Dt;
                Y += ((SafeY - t.carryHeightAboveSafe) - Y) * 0.1f;
                X += (SafeX - X) * 0.2f;
                if (Carry <= 0f) VY = 40f;
                return false;
            }

            if (Climb != null)
            {
                var v = Climb;
                VX = 0f; VY = 0f;
                int up = (ay < -0.3f || ax > 0.3f) ? 1 : (ay > 0.3f ? -1 : 0);
                Y -= up * t.climbSpeed * Dt;
                X = v.x - t.bodyWidth / 2f - 1f;
                if (Y - t.bodyHeight * 0.6f <= v.y0) { Climb = null; Y = v.y0; X = v.x + 16f; OnGround = true; VY = 0f; }
                if (Climb != null && Y >= v.y1) { Y = v.y1; Climb = null; }
                return false;
            }

            // Horizontal: run toward the stick direction.
            float target = ax * t.runSpeed;
            float acc = OnGround ? t.groundAccel : t.airAccel;
            if (VX < target) VX = Mathf.Min(target, VX + acc * Dt);
            else if (VX > target) VX = Mathf.Max(target, VX - acc * Dt);
            if (ax > 0.1f) Face = 1; else if (ax < -0.1f) Face = -1;
            X += VX * Dt;
            if (X < t.leftWallX) { X = t.leftWallX; if (VX < 0f) VX = 0f; }
            foreach (var s in map.solids)
            {
                if (!map.IsSolid(s) || !Overlaps(X, Y - 2f, s)) continue;
                if (VX >= 0f && X < s.x + s.w / 2f) X = s.x - t.bodyWidth / 2f; else X = s.x + s.w + t.bodyWidth / 2f;
                VX = 0f;
            }

            // Grab a vine wall when pushing into it.
            foreach (var vn in map.vines)
            {
                if (Mathf.Abs((X + t.bodyWidth / 2f) - vn.x) < 4f && Y > vn.y0 + 10f && Y <= vn.y1 + 1f && (ax > 0.3f || ay < -0.3f))
                {
                    Climb = vn; Flutter = true;
                }
            }

            // Vertical.
            float grav = t.gravity;
            if (Hold && VY < 0f && HoldT < t.holdLowGravityTime) { grav *= t.holdGravityMultiplier; HoldT += Dt; }
            PrevY = Y;
            VY += grav * Dt;
            if (VY > t.maxFallSpeed) VY = t.maxFallSpeed;
            Y += VY * Dt;

            bool landed = false;
            foreach (var s in map.solids)
            {
                if (!map.IsSolid(s)) continue;
                if (!(X + t.bodyWidth / 2f > s.x && X - t.bodyWidth / 2f < s.x + s.w)) continue;
                if (VY >= 0f && PrevY <= s.y + 1f && Y >= s.y) { Y = s.y; VY = 0f; landed = true; }
                else if (VY < 0f && PrevY - t.bodyHeight >= s.y + s.h - 1f && Y - t.bodyHeight < s.y + s.h)
                {
                    Y = s.y + s.h + t.bodyHeight; VY = t.headBumpSpeed;
                    if (s.kind == SolidKind.Crate) { s.broken = true; CrateBroken?.Invoke(s); }
                }
            }
            foreach (var o in map.oneWays)
            {
                if (X + t.bodyWidth / 2f > o.x && X - t.bodyWidth / 2f < o.x + o.w && VY >= 0f && PrevY <= o.y + 2f && Y >= o.y)
                { Y = o.y; VY = 0f; landed = true; }
            }
            foreach (var m in map.movers)
            {
                if (X + t.bodyWidth / 2f > m.x && X - t.bodyWidth / 2f < m.x + m.w && VY >= 0f && PrevY <= m.y + 2f + Mathf.Abs(m.y - m.prevY) && Y >= m.y)
                { Y = m.y; VY = 0f; landed = true; X += m.x - m.prevX; }
            }

            if (landed)
            {
                if (!OnGround) Flutter = true;
                OnGround = true;
                bool onMover = false;
                foreach (var m in map.movers) if (Mathf.Abs(Y - m.y) < 1f && X > m.x && X < m.x + m.w) onMover = true;
                LandedOnMover = onMover;
                if (!onMover) { SafeX = X; SafeY = Y; }
            }
            else OnGround = false;

            if (Lift > 0f) Lift -= Dt;
            return Y > map.screenHeight + t.fallDeathBelowScreen;
        }

        /// <summary>Nyx picks Flex up and drops him back at the last safe ground (gRespawn, simplified).</summary>
        public void Respawn()
        {
            Carry = t.carryTime; VY = 0f; VX = 0f; Climb = null;
            X = SafeX; Y = SafeY - t.carryHeightAboveSafe; OnGround = false;
        }

        /// <summary>Stomp bounce after landing on an enemy.</summary>
        public void Bounce() { VY = -t.stompBounce; OnGround = false; }

        public System.Action<Solid> CrateBroken;

        bool Overlaps(float x, float y, Solid s)
        {
            return x + t.bodyWidth / 2f > s.x && x - t.bodyWidth / 2f < s.x + s.w && y > s.y && y - t.bodyHeight < s.y + s.h;
        }
    }
}
