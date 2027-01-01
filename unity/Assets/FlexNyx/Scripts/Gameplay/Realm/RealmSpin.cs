using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The Spin (claude/level-1-final-plan.md, part D): push the joystick to the same side twice quickly and Nyx rolls once, moves over, and nothing hurts her; what touches her bounces off.
    /// A plain push never sets it off. First used in level 2's wave; finishing level 2 gives it to her for good, in every flight. Any ride can use it: StepSpin every frame, SpinPush for the way to the side, SpinAngle for the roll.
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
        /// <summary>In free flight he steers all the time, so there the double flick has to be quicker, further out and nearly back to the middle.</summary>
        const float FreeWithin = 0.32f, FreeOut = 0.75f, FreeIn = 0.25f;
        /// <summary>How near an alien shot has to come to bounce off her while she spins.</summary>
        const float SpinBounces = 3.4f;

        // ----------------------------------------------------------------

        float spinT = 9f, spinLast = 9f; int spinWay = 1, spinWas; bool spinBack = true; bool Spinning => spinT < SpinTime;
        float SpinAngle => Spinning ? -360f * spinWay * Mathf.SmoothStep(0f, 1f, spinT / SpinTime) : 0f;
        /// <summary>Metres per second to the right (minus = left).</summary>
        float SpinPush => Spinning ? spinWay * SpinSide / SpinTime * 0.5f * Mathf.PI * Mathf.Sin(spinT / SpinTime * Mathf.PI) : 0f;
        /// <summary>True in the moment it starts.</summary>
        bool StepSpin(float dt, float x, bool button, bool free = false)
        {
            float SpinOut = free ? FreeOut : RealmLevel.SpinOut, SpinIn = free ? FreeIn : RealmLevel.SpinIn, SpinWithin = free ? FreeWithin : RealmLevel.SpinWithin;
            spinT += dt; spinLast += dt; int way = 0; if (Mathf.Abs(x) < SpinIn || spinWas != 0 && Mathf.Sign(x) != spinWas && Mathf.Abs(x) < SpinOut) spinBack = true;
            if (Mathf.Abs(x) > SpinOut && (spinBack || (int)Mathf.Sign(x) != spinWas)) { int s = (int)Mathf.Sign(x); if (s == spinWas && spinLast < SpinWithin) { way = s; spinWas = 0; } else { spinWas = s; spinLast = 0f; } spinBack = false; }
            if (input.SpinDir != 0) way = input.SpinDir; if (SpinButton && button) way = Mathf.Abs(x) > 0.2f ? (int)Mathf.Sign(x) : -spinWay; if (way == 0 || spinT < SpinTime + SpinRest) return false;
            spinWay = way; spinT = 0f; fx.Play("Whoosh", 1f, 0.05f); fx.Play("Flap", 0.9f); nyxRig?.Face("Happy", 0.8f); return true;
        }

        // ---------------------------------------------------------------- hers for good

        const int SpinMove = 1, SpinTold = 2; float spinShow; bool HasSpin => (GameState.Data.moves & SpinMove) != 0; bool FreeSpins => HasSpin && waveS != Wave_.Fly && !shaftOn && !riverOn && !ceFly && ride == null && !BirdHas && goldT < 0f;
        /// <summary>Every frame. Ends the roll when he is off her back, sends shots back, and tells him once that she has learned it.</summary>
        void StepSpinMove(float dt)
        {
            if ((save.beach & BeachWon) != 0 && !HasSpin) { GameState.Data.moves |= SpinMove; GameState.MarkDirty(); } if (mode != Mode.Fly) spinT = 9f; if (!HasSpin) return;
            if (Spinning && mode == Mode.Fly) { safeT = Mathf.Max(safeT, 0.15f); foreach (var s in greys.shots) { if (!s.on || s.back) continue; Vector3 o = s.pos - sim.Position; if (o.sqrMagnitude > SpinBounces * SpinBounces) continue; s.back = true; s.dir = (o.normalized + Random.insideUnitSphere * 0.25f).normalized * s.dir.magnitude; s.left = Mathf.Min(s.left, 0.8f); fx.Play("Ting", 0.6f, 0.15f, 0.04f); fx.Burst(s.pos, Gold, 10, 4f, 0.3f, 0.35f); } }
            if ((GameState.Data.moves & SpinTold) == 0) { if (place != Place.Out || !introDone || Talking || fightT > 0f || Racing || BirdFights || Seated || job != Job.None || teach != null || film != null || glance > 0f || scene > 0f || results || mode != Mode.Walk && mode != Mode.Fly || mode == Mode.Walk && !walk.OnGround || modeT < 1.5f || toastT > 0f || bigT > 0f) return; GameState.Data.moves |= SpinTold; GameState.MarkDirty(); spinShow = SpinShowLong; Big("Nyx learned the Spin!"); fx.Play("LevelClear", 0.8f); fx.Play("Whoosh", 1f); nyxRig?.Face("Happy", 2.5f); }
            if (spinShow <= 0f) return; float was = spinShow; spinShow -= dt; float u = Mathf.Clamp01((SpinShowLong - spinShow) / 1.1f); nyxView.rotation *= Quaternion.Euler(0f, 0f, -720f * Mathf.SmoothStep(0f, 1f, u)); if (u < 1f && Random.value < dt * 40f) fx.Mote(nyxView.position + Random.insideUnitSphere * 1.6f, Vector3.up * 0.8f, Gold, 0.35f, 0.7f);
        }
        const float SpinShowLong = 2.4f;
    }
}
