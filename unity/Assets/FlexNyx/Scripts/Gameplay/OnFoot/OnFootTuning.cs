using System;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>
    /// On-foot numbers copied from index8.html (gUpdate, gPress, gRelease, flexPreTick, gRespawn,
    /// fireNow/flexFire). Units: HTML pixels and seconds, simulated at 60 steps per second.
    /// </summary>
    [Serializable]
    public class OnFootTuning
    {
        [Header("Body (GB)")]
        public float bodyWidth = 22f;
        public float bodyHeight = 58f;

        [Header("Run")]
        public float runSpeed = 230f;
        public float groundAccel = 1400f;
        public float airAccel = 900f;
        [Tooltip("Stick values smaller than this count as zero (gAxis).")]
        public float stickDeadzone = 0.18f;
        public float leftWallX = 14f;

        [Header("Jump")]
        public float gravity = 1750f;
        public float maxFallSpeed = 900f;
        public float jumpSpeed = 660f;
        [Tooltip("While holding and rising, gravity is halved for this long.")]
        public float holdLowGravityTime = 0.24f;
        public float holdGravityMultiplier = 0.5f;
        [Tooltip("Letting go early while rising faster than cutBelow multiplies speed by this (tap = small hop).")]
        public float releaseCut = 0.42f;
        public float cutBelow = -200f;
        [Tooltip("Second tap in the air.")]
        public float doubleJumpSpeed = 560f;
        [Tooltip("Holding jump past autoDoubleJumpHold near the top of a jump double-jumps by itself.")]
        public float autoDoubleJumpSpeed = 540f;
        public float autoDoubleJumpHold = 0.16f;
        public float autoDoubleJumpBelow = -150f;
        public float stompBounce = 480f;
        public float headBumpSpeed = 60f;

        [Header("Vines")]
        public float climbSpeed = 150f;
        public float climbJumpOffUp = 560f;
        public float climbJumpOffBack = 120f;

        [Header("Falling and respawn (Nyx carries Flex back)")]
        public float fallDeathBelowScreen = 80f;
        public float carryTime = 1f;
        public float carryHeightAboveSafe = 150f;

        [Header("Hits and timer")]
        public int invincibleFrames = 75; // DIFF_SET.normal.inv
        public float levelTime = 300f;    // 5:00 clock
        public int snacksPerOneUp = 8;

        [Header("FIRE (Riptide water jet as the test weapon)")]
        public float fireRate = 0.22f;
        public float jetSpeed = 780f;
        public float jetLife = 0.55f;
        public int jetBolts = 3;

        [Header("Camera (forward only, Mario style)")]
        public float camLeadFraction = 0.38f;
        public float camBackFraction = 0.28f;
        public float camLerp = 0.15f;
        public float camYLerp = 0.1f;
        public float camYTargetFraction = 0.46f;

        [Header("Touch layout (HTML px on a 932 px tall screen)")]
        public float stickRadius = 46f;
        public float stickZoneFraction = 0.45f;
        public float topDeadZone = 70f;

        [Header("World")]
        public float screenHeight = 932f;   // on-foot uses the full height (H)
        public float groundFraction = 0.78f; // gy = round(H * 0.78)
        public float levelLengthForRamp = 10500f;
        public float pixelsPerUnit = 100f;
    }
}
