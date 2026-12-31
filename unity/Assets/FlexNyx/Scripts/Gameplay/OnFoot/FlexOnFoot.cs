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
        /// <summary>Nyx's carry ride (seconds left, and how long it has run). Hold jump to fly up, let go to glide.</summary>
        public float Ride, RideAge;
        /// <summary>Spider silk left (seconds): tap jump in the air near an anchor to swing from it.</summary>
        public float Silk;
        public class Swing { public Anchor a; public float L, th, w, age; }
        public Swing SwingOn;
        /// <summary>He catches a rope by himself when his hands come near it (level 1). The player only picks when to let go.</summary>
        public bool AutoCatch;
        /// <summary>How far a rope hangs down from its anchor when nobody is on it.</summary>
        public const float RopeLong = 210f;
        Anchor left; float leftT;
        public System.Action RideEnded, SwingStarted;
        public float SafeX, SafeY;
        /// <summary>Rolling (level 2's cave): how low he is (0 = standing), and a speed that comes from the roll or from a cap that throws him sideways (0 = none).</summary>
        public float Low, Push; float BH => Low > 0f ? Low : t.bodyHeight;
        /// <summary>Is there room to stand up here?</summary>
        public bool CanStand { get { foreach (var s in map.solids) if (map.IsSolid(s) && X + t.bodyWidth / 2f > s.x && X - t.bodyWidth / 2f < s.x + s.w && Y - 2f > s.y && Y - t.bodyHeight < s.y + s.h) return false; return true; } }
        public bool LandedOnMover;

        public FlexOnFoot(OnFootTuning tuning) { t = tuning; }

        public void Reset(OnFootMap level)
        {
            map = level;
            X = 120f; Y = map.groundY; VX = 0f; VY = 0f; PrevY = Y;
            OnGround = true; Hold = false; Flutter = true; CanCut = false;
            HoldT = 0f; PressT = 0f; Lift = 0f; Carry = 0f; Face = 1; Climb = null;
            Ride = 0f; RideAge = 0f; Silk = 0f; SwingOn = null; left = null; leftT = 0f;
            SafeX = X; SafeY = Y; Low = Push = 0f;
        }

        /// <summary>Jump pressed (gPress with the double-jump override).</summary>
        public void Press()
        {
            if (Carry > 0f) { Hold = true; return; }
            if (SwingOn != null) { LetGo(); return; }   // tap while swinging lets go
            PressT = 0f;
            if (!OnGround && Climb == null)
            {
                Hold = true; CanCut = false;
                var a = Silk > 0f ? AutoCatch ? RopeAt(X, Y, 1.5f) : NearAnchor() : null;
                if (a != null) { Attach(a); return; }
                if (AutoCatch && Silk > 0f && SoonCaught(0.25f)) { Hold = false; return; }      // a little early: the rope is coming, keep the second jump
                if (Flutter && Ride <= 0f) { Flutter = false; VY = Mathf.Min(VY, -t.doubleJumpSpeed); Lift = 0.45f; }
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
            foreach (var f in map.bigFrogs) f.Step(Dt);
            LandedOnMover = false;

            if (Silk > 0f) Silk -= Dt;
            if (leftT > 0f && (leftT -= Dt) <= 0f) left = null;
            if (AutoCatch && Silk > 0f && SwingOn == null && !OnGround && Climb == null && Carry <= 0f && Ride <= 0f) { var r = RopeAt(X, Y, 1f); if (r != null) Attach(r); }
            if (SwingOn != null) { StepSwing(ax); return false; }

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
                if (Y - BH * 0.6f <= v.y0) { Climb = null; Y = v.y0; X = v.x + 16f; OnGround = true; VY = 0f; }
                if (Climb != null && Y >= v.y1) { Y = v.y1; Climb = null; }
                return false;
            }

            // Horizontal: run toward the stick direction.
            float target = ax * t.runSpeed;
            float acc = OnGround ? t.groundAccel : t.airAccel;
            if (Push != 0f) { target = Push; VX = Push; }
            if (VX < target) VX = Mathf.Min(target, VX + acc * Dt);
            else if (VX > target) VX = Mathf.Max(target, VX - acc * Dt);
            if (Push != 0f) Face = Push > 0f ? 1 : -1; else if (ax > 0.1f) Face = 1; else if (ax < -0.1f) Face = -1;
            X += VX * Dt;
            if (X < t.leftWallX) { X = t.leftWallX; if (VX < 0f) VX = 0f; }
            foreach (var s in map.solids)
            {
                if (!map.IsSolid(s) || !Overlaps(X, Y - 2f, s)) continue;
                // Out on the side he came in by: the nearer one (moving left off a long ledge used to throw him to its far end). Deep inside a big block: up or down instead.
                float inLeft = X + t.bodyWidth / 2f - s.x, inRight = s.x + s.w - (X - t.bodyWidth / 2f);
                if (Mathf.Min(inLeft, inRight) > 40f && s.w > 90f) { if (Y - BH * 0.5f > s.y + s.h * 0.5f) { Y = s.y + s.h + BH + 1f; if (VY < 0f) VY = 0f; } else { Y = s.y; VY = 0f; } continue; }
                if (inLeft <= inRight) X = s.x - t.bodyWidth / 2f; else X = s.x + s.w + t.bodyWidth / 2f;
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
            if (Ride > 0f) grav = Hold ? -1500f : 520f;   // riding Nyx: hold to climb, let go to glide down
            PrevY = Y;
            VY += grav * Dt;
            if (VY > t.maxFallSpeed) VY = t.maxFallSpeed;
            if (Ride > 0f) VY = Mathf.Clamp(VY, -340f, 230f);
            Y += VY * Dt;

            bool landed = false;
            foreach (var s in map.solids)
            {
                if (!map.IsSolid(s)) continue;
                if (!(X + t.bodyWidth / 2f > s.x && X - t.bodyWidth / 2f < s.x + s.w)) continue;
                if (VY >= 0f && PrevY <= s.y + 1f && Y >= s.y) { Y = s.y; VY = 0f; landed = true; }
                else if (VY < 0f && PrevY - BH >= s.y + s.h - 1f && Y - BH < s.y + s.h)
                {
                    Y = s.y + s.h + BH; VY = t.headBumpSpeed;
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
                bool over = X + t.bodyWidth / 2f > m.x && X - t.bodyWidth / 2f < m.x + m.w && VY >= 0f;
                // A leaping frog keeps hold of whoever is on his back, going up and coming down.
                if (m.rider && VY >= 0f) over = X + (m.x - m.prevX) + t.bodyWidth / 2f > m.x && X + (m.x - m.prevX) - t.bodyWidth / 2f < m.x + m.w;
                if (over && (m.rider || (PrevY <= m.y + 2f + Mathf.Abs(m.y - m.prevY) && Y >= m.y)))
                { Y = m.y; VY = 0f; landed = true; X += m.x - m.prevX; m.stood = true; m.rider = m.kind == MoverKind.Frog; }
                else m.rider = false;
            }

            if (landed)
            {
                if (!OnGround) Flutter = true;
                OnGround = true;
                bool onMover = false;
                foreach (var m in map.movers) if (Mathf.Abs(Y - m.y) < 1f && X > m.x && X < m.x + m.w) onMover = true;
                LandedOnMover = onMover;
                // A crumbling bridge stone isn't a safe place to be dropped back on: it may be gone by then.
                bool onCrumble = false;
                foreach (var cs in map.solids) if (cs.kind == SolidKind.Crumble && Mathf.Abs(Y - cs.y) < 1f && X > cs.x - 8f && X < cs.x + cs.w + 8f) onCrumble = true;
                if (!onMover && !onCrumble) { SafeX = X; SafeY = Y; }
            }
            else OnGround = false;

            if (Lift > 0f) Lift -= Dt;
            StepRide();
            return Y > map.screenHeight + t.fallDeathBelowScreen;
        }

        // ---------------------------------------------------------------- Nyx's carry ride (index8.html w1Tick)

        public void StartRide()
        {
            Ride = 7f; RideAge = 0f; SwingOn = null; Climb = null; VY = -200f; OnGround = false; Flutter = false;
        }

        void StepRide()
        {
            if (Ride <= 0f) return;
            Ride -= Dt; RideAge += Dt; Lift = 0.2f; Flutter = false;
            VY = Mathf.Clamp(VY, -340f, 230f);
            if ((OnGround && RideAge > 0.8f) || Ride <= 0f || Carry > 0f)
            {
                bool thanked = RideAge > 0.8f;
                Ride = 0f; Flutter = true; Lift = 0f;
                if (thanked) RideEnded?.Invoke();
            }
        }

        // ---------------------------------------------------------------- spider silk swing (gNearAnchor, gAttach, gLetGo)

        Anchor NearAnchor()
        {
            Anchor best = null; float bd = 1e9f;
            foreach (var a in map.anchors)
            {
                float dx = a.x - X, dy = (Y - 40f) - a.y, d = Mathf.Sqrt(dx * dx + dy * dy);
                if (dx > -60f && dx < 240f && dy > 40f && d < 300f && d < bd) { bd = d; best = a; }
            }
            return best;
        }

        /// <summary>The rope his hands are near right now, or null. wide = 1.5: a press on JUMP reaches a bit further.</summary>
        public Anchor RopeAt(float x, float y, float wide)
        {
            Anchor best = null; float bd = 62f * wide, hx = x + Face * 6f, hy = y - 54f;
            foreach (var a in map.anchors)
            {
                if (a == left) continue; float down = Mathf.Clamp(hy - a.y, 60f, RopeLong), dx = hx - a.x, dy = hy - (a.y + down), d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d < bd) { bd = d; best = a; }
            }
            return best;
        }
        /// <summary>Would he catch a rope within this time if nothing is pressed?</summary>
        bool SoonCaught(float time) { float x = X, y = Y, vy = VY; for (float s = 0f; s < time; s += Dt) { vy = Mathf.Min(vy + t.gravity * Dt, t.maxFallSpeed); x += VX * Dt; y += vy * Dt; if (RopeAt(x, y, 1f) != null) return true; } return false; }

        void Attach(Anchor a)
        {
            float hx = X, hy = Y - 40f;
            float L = Mathf.Sqrt((hx - a.x) * (hx - a.x) + (hy - a.y) * (hy - a.y)), th = Mathf.Atan2(hx - a.x, hy - a.y);
            float tx = Mathf.Cos(th), ty = -Mathf.Sin(th), w = (VX * tx + VY * ty) / L;
            SwingOn = new Swing { a = a, L = Mathf.Clamp(L, 110f, 230f), th = th, w = Mathf.Max(w, 1.2f) };
            Flutter = true; CanCut = false; Ride = 0f;
            SwingStarted?.Invoke();
        }

        void LetGo()
        {
            var sw = SwingOn; if (sw == null) return;
            VX = sw.L * sw.w * Mathf.Cos(sw.th); VY = -sw.L * sw.w * Mathf.Sin(sw.th) - 120f;
            if (AutoCatch && sw.w > 0f && sw.th > 0.2f) { VX = Mathf.Max(VX, 300f); VY = Mathf.Min(VY, -430f); }      // let go on the way forward: always a good jump
            SwingOn = null; OnGround = false; left = sw.a; leftT = 0.6f;
        }

        void StepSwing(float pu)
        {
            var sw = SwingOn; sw.age += Dt;
            // Push the stick the way you're swinging to go higher, against it to slow down.
            sw.w += (-(1750f / sw.L) * Mathf.Sin(sw.th) + (pu * sw.w > 0f ? pu * 3.6f : pu * 1.4f) - sw.w * 0.1f) * Dt;
            sw.th += sw.w * Dt;
            if (sw.th > 1.35f) { sw.th = 1.35f; sw.w = -Mathf.Abs(sw.w) * 0.3f; }
            else if (sw.th < -1.35f) { sw.th = -1.35f; sw.w = Mathf.Abs(sw.w) * 0.3f; }
            PrevY = Y;
            X = sw.a.x + Mathf.Sin(sw.th) * sw.L; Y = sw.a.y + Mathf.Cos(sw.th) * sw.L + 40f;
            VX = sw.L * sw.w * Mathf.Cos(sw.th); VY = -sw.L * sw.w * Mathf.Sin(sw.th);
            if (VX > 1f) Face = 1; else if (VX < -1f) Face = -1;
            OnGround = false;
            if (sw.age > 9f || Silk <= 0f) LetGo();
        }

        /// <summary>Nyx picks Flex up and drops him back at the last safe ground (gRespawn, simplified).</summary>
        public void Respawn()
        {
            Carry = t.carryTime; VY = 0f; VX = 0f; Climb = null; Ride = 0f; SwingOn = null;
            X = SafeX; Y = SafeY - t.carryHeightAboveSafe; OnGround = false;
        }

        /// <summary>Stomp bounce after landing on an enemy.</summary>
        public void Bounce() { VY = -t.stompBounce; OnGround = false; }

        public System.Action<Solid> CrateBroken;

        bool Overlaps(float x, float y, Solid s)
        {
            return x + t.bodyWidth / 2f > s.x && x - t.bodyWidth / 2f < s.x + s.w && y > s.y && y - BH < s.y + s.h;
        }
    }
}
