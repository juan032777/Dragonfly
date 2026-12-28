using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The Spin (claude/level-1-final-plan.md, part D): push the joystick to the same side twice quickly and Nyx rolls once, moves over, and nothing hurts her; what touches her bounces off.
    /// A plain push never sets it off. First used in level 2's wave; any flight can use it: StepSpin every frame, SpinPush for the way to the side, SpinAngle for the roll.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>The two pushes have to come within this many seconds; how far the joystick has to go out, and back in between (0 to 1).</summary>
        const float SpinWithin = 0.42f, SpinOut = 0.58f, SpinIn = 0.38f;
        /// <summary>How long the roll takes, how many metres to the side, seconds until the next one.</summary>
        const float SpinTime = 0.5f, SpinSide = 4f, SpinRest = 1f;
        /// <summary>The button that is BOOST elsewhere spins too, for those who can't do the double flick.</summary>
        const bool SpinButton = true;

        // ----------------------------------------------------------------

        float spinT = 9f, spinLast = 9f; int spinWay = 1, spinWas; bool spinBack = true; bool Spinning => spinT < SpinTime;
        float SpinAngle => Spinning ? -360f * spinWay * Mathf.SmoothStep(0f, 1f, spinT / SpinTime) : 0f;
        /// <summary>Metres per second to the right (minus = left).</summary>
        float SpinPush => Spinning ? spinWay * SpinSide / SpinTime * 0.5f * Mathf.PI * Mathf.Sin(spinT / SpinTime * Mathf.PI) : 0f;
        /// <summary>True in the moment it starts.</summary>
        bool StepSpin(float dt, float x, bool button)
        {
            spinT += dt; spinLast += dt; int way = 0; if (Mathf.Abs(x) < SpinIn || spinWas != 0 && Mathf.Sign(x) != spinWas && Mathf.Abs(x) < SpinOut) spinBack = true;
            if (Mathf.Abs(x) > SpinOut && (spinBack || (int)Mathf.Sign(x) != spinWas)) { int s = (int)Mathf.Sign(x); if (s == spinWas && spinLast < SpinWithin) { way = s; spinWas = 0; } else { spinWas = s; spinLast = 0f; } spinBack = false; }
            if (SpinButton && button) way = Mathf.Abs(x) > 0.2f ? (int)Mathf.Sign(x) : -spinWay; if (way == 0 || spinT < SpinTime + SpinRest) return false;
            spinWay = way; spinT = 0f; fx.Play("Whoosh", 1f, 0.05f); fx.Play("Flap", 0.9f); nyxRig?.Face("Happy", 0.8f); return true;
        }
    }
}
