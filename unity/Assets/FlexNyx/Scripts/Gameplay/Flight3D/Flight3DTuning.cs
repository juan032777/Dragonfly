using System;
using UnityEngine;

namespace FlexNyx.Gameplay.Flight3D
{
    /// <summary>
    /// 3D flight numbers from index8.html (F3_* constants, F3_THEMES.hollow, f3Update, f3Build,
    /// f3PtrMove). Units: the HTML game's 3D units and seconds, 60 steps per second.
    /// </summary>
    [Serializable]
    public class Flight3DTuning
    {
        [Header("Tunnel (F3_SEG, F3_SIDES, F3_RAD, F3_DIST, F3_FAR)")]
        public float segment = 32f;
        public int sides = 26;
        public float radius = 60f;
        [Tooltip("How far ahead of the camera Nyx flies.")]
        public float nyxDistance = 90f;
        public float buildAhead = 1450f;
        public float firstObjectZ = 380f;

        [Header("Hollow theme")]
        public float speed = 265f;
        [Tooltip("Speed rises by this fraction over the level.")]
        public float speedRamp = 0.22f;
        public float gap = 540f;
        public float ringOffset = 26f;
        public float rootHalfWidth = 9f;

        [Header("Steering (f3PtrMove): drag anywhere")]
        [Tooltip("Offset per screen pixel = dragGain / (screen width * 0.85).")]
        public float dragGain = 96f;
        public float dragYScale = 1.15f;
        public float maxOffset = 42f;
        public float followRate = 7f;
        public float cameraFollowRate = 4f;
        public float cameraNyxWeight = 0.55f;
        public float cameraLift = 12f;
        [Tooltip("Controller/keyboard only (not in the HTML game): offset units per second at full stick.")]
        public float stickSteerSpeed = 120f;

        [Header("Flex FIRE in 3D (ffTryFire + shoot mode)")]
        [Tooltip("Shots fly forward this fast (units per second).")]
        public float shotSpeed = 1100f;
        public float shotHitRadius = 12f;
        public float shotHitDepth = 40f;
        [Tooltip("Chance of a target bug after each ring.")]
        public float targetChance = 0.6f;
        public float targetSpread = 28f;

        [Header("Hits and pickups")]
        public float ringRadius = 15f;
        public float mothRadius = 12f;
        public float rootHitPadding = 2.5f;
        public int invincibleFrames = 75;
        public float levelSeconds = 70f;

        [Header("Screen (HTML f3P projection)")]
        public float focalWidthMultiplier = 1.15f;
        public float horizonFraction = 0.44f;
        public float referenceScreenHeight = 932f;
        [Tooltip("HTML 3D units per Unity unit.")]
        public float unitsPerUnity = 20f;
    }

    /// <summary>The tunnel's centre line (f3cx, f3cy). y points down, like the HTML game.</summary>
    public static class TunnelPath
    {
        public static float X(float z) => Mathf.Sin(z * 0.0021f) * 70f + Mathf.Sin(z * 0.0007f) * 60f;
        public static float Y(float z) => Mathf.Cos(z * 0.0017f) * 35f;
    }
}
