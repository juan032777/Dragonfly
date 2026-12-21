using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// Flex's FIRE button with heat and overheat, the same as index8.html (ffTryFire, ffCommon).
    /// Tap fires once; holding keeps firing every cooldown. Pixels and 60 fps frames.
    /// </summary>
    public class FlexFire
    {
        readonly FlyingTuning t;
        int cooldown;

        public float Heat { get; private set; }
        public bool Overheated { get; private set; }
        public bool Held { get; set; }
        /// <summary>Live shots, HTML pixels (x right, y down).</summary>
        public readonly List<Vector2> Shots = new List<Vector2>();

        /// <summary>A shot left the blaster (for sound and muzzle sparks).</summary>
        public event System.Action Fired;

        public FlexFire(FlyingTuning tuning) { t = tuning; }

        public void Reset()
        {
            cooldown = 0;
            Heat = 0f;
            Overheated = false;
            Held = false;
            Shots.Clear();
        }

        public bool TryFire(float x, float y)
        {
            if (Overheated || cooldown > 0) return false;
            cooldown = t.fireCooldownFrames;
            Heat = Mathf.Min(1f, Heat + t.heatPerShot);
            if (Heat >= 1f) Overheated = true;
            Shots.Add(new Vector2(x + t.shotOffset.x, y + t.shotOffset.y));
            Fired?.Invoke();
            return true;
        }

        public void Step(float x, float y, float despawnX)
        {
            if (cooldown > 0) cooldown--;
            float cool = Overheated ? t.coolOverheated : (Held ? t.coolHolding : t.coolIdle);
            Heat = Mathf.Max(0f, Heat - cool);
            if (Overheated && Heat < t.overheatRecoverBelow) Overheated = false;
            if (Held && !Overheated && cooldown <= 0) TryFire(x, y);

            for (int i = Shots.Count - 1; i >= 0; i--)
            {
                var s = Shots[i];
                s.x += t.shotSpeed;
                if (s.x > despawnX) Shots.RemoveAt(i);
                else Shots[i] = s;
            }
        }
    }
}
