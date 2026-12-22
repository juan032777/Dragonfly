using UnityEngine;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// The Inferno Drake's rules on top of the Owl's (index8.html bossType 'dragon'): 110 health, faster fireballs thrown
    /// from the mouth, and a fire breath. The breath is a level stream across the screen: the mouth glows and a warning
    /// line shows for a moment, then it burns. Once furious it lasts longer and creeps after Nyx.
    /// </summary>
    public partial class OwlBoss
    {
        public const int DrakeHP = 110, WarnFrames = 54, BreathHalf = 34;
        public readonly bool Drake;
        /// <summary>Frames of warning left, then frames of fire left.</summary>
        public int BreathWarn, BreathOn;
        public float BreathLength;           // px the stream has reached from the mouth
        int breathTimer;
        public float MouthX => X - 68f;
        public float MouthY => Y - 62f;
        public bool Breathing => BreathWarn > 0 || BreathOn > 0;
        public event System.Action BreathWarned, BreathStarted;

        /// <summary>Runs the breath; true while it holds the Drake in place (no lunges or fireballs then).</summary>
        bool StepBreath(float nyxY)
        {
            if (BreathWarn > 0)
            {
                // Lines the mouth up with Nyx for the first half of the warning, then holds still so she can get clear.
                if (BreathWarn > WarnFrames / 2) Y += Mathf.Clamp(nyxY + 62f - Y, -5f, 5f);
                Y = Mathf.Clamp(Y, 170f, H - 170f);
                if (--BreathWarn == 0) { BreathOn = Phase >= 2 ? 84 : 58; BreathLength = 0f; BreathStarted?.Invoke(); }
                return true;
            }
            if (BreathOn > 0)
            {
                BreathOn--;
                BreathLength = Mathf.Min(W + 200f, BreathLength + 34f);
                if (Phase >= 2) Y = Mathf.Clamp(Y + Mathf.Clamp(nyxY + 62f - Y, -0.9f, 0.9f), 170f, H - 170f);
                return true;
            }
            if (Charging || Telegraph > 0) return false;
            if (++breathTimer < (Phase >= 2 ? 250 : 380)) return false;
            breathTimer = 0; BreathWarn = WarnFrames;
            BreathWarned?.Invoke();
            return true;
        }

        bool BreathHits(float nyxX, float nyxY) =>
            BreathOn > 0 && nyxX < MouthX && nyxX > MouthX - BreathLength && Mathf.Abs(nyxY - MouthY) < BreathHalf;
    }
}
