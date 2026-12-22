using UnityEngine;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// Nyx's side-scroll flight, based step for step on index8.html; flap and dive are tuned for the remake (see FlyingTuning).
    /// Coordinates are HTML pixels with y pointing down from the top of the playfield.
    /// Call Step() 60 times per second.
    /// </summary>
    public class NyxFlight
    {
        readonly FlyingTuning t;
        int cooldown, holdFrames, age;

        public float Y { get; private set; }
        public float VY { get; private set; }
        public bool Holding { get; private set; }

        public NyxFlight(FlyingTuning tuning) { t = tuning; }

        public void Reset(float gameHeight)
        {
            Y = gameHeight * t.startHeightFraction;
            VY = 0f;
            cooldown = 0;
            holdFrames = 0;
            age = 0;
            Holding = false;
        }

        /// <summary>A finger or button went down: start the hold timer and flap (HTML touchstart + doTap).</summary>
        public bool Press()
        {
            Holding = true;
            holdFrames = 0;
            if (cooldown > 0 || age < t.startIgnoreFrames) return false;
            VY = Mathf.Max(-t.maxRiseSpeed, VY - t.flapImpulse);
            cooldown = t.flapCooldownFrames;
            return true;
        }

        /// <summary>Finger lifted (HTML touchend): stop diving.</summary>
        public void Release()
        {
            Holding = false;
            holdFrames = 0;
        }

        /// <summary>Wind: added to her vertical speed before the next step (up is negative).</summary>
        public void Push(float force) { VY += force; }

        public void Step()
        {
            age++;
            if (cooldown > 0) cooldown--;
            VY += t.gravity;
            VY *= VY < 0f ? t.riseDamping : t.fallDamping;
            if (Holding)
            {
                holdFrames++;
                if (holdFrames > t.holdDiveThresholdFrames) VY = Mathf.Max(VY + t.holdDivePush, t.diveSpeed); // straight down, fast
            }
            VY = Mathf.Clamp(VY, -t.maxRiseSpeed, t.maxFallSpeed);
            Y += VY;
        }

        /// <summary>True when the hitbox leaves the top or touches the floor (HTML 'boundary').</summary>
        public bool OutOfBounds(float gameHeight)
        {
            float top = Y - t.hitbox.y / 2f;
            return top < 0f || top + t.hitbox.y > gameHeight - t.floorMargin;
        }

        /// <summary>After a boundary hit, put Nyx back inside and stop her.</summary>
        public void ClampInside(float gameHeight)
        {
            float half = t.hitbox.y / 2f;
            Y = Mathf.Clamp(Y, half + 1f, gameHeight - t.floorMargin - half - 1f);
            VY = 0f;
        }
    }
}
