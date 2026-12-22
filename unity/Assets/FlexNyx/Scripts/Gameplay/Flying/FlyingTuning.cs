using System;
using UnityEngine;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// Side-scroll flying numbers, copied from index8.html. Units are the HTML game's:
    /// pixels and frames at 60 steps per second. The level converts pixels to Unity units.
    /// </summary>
    [Serializable]
    public class FlyingTuning
    {
        [Header("Nyx flight (index8.html update() and doTap())")]
        public float gravity = 0.38f;
        [Tooltip("Speed multiplier each frame while rising.")]
        public float riseDamping = 0.94f;
        [Tooltip("Speed multiplier each frame while falling.")]
        public float fallDamping = 0.88f;
        [Tooltip("Tuned for the remake (HTML: 5.2). Rapid taps stack up to maxRiseSpeed.")]
        public float flapImpulse = 5.6f;
        [Tooltip("Tuned for the remake (HTML: 8) so rapid tapping climbs faster.")]
        public float maxRiseSpeed = 10.5f;
        public float maxFallSpeed = 13f;
        [Tooltip("Tuned for the remake (HTML: 3).")]
        public int flapCooldownFrames = 2;
        [Tooltip("Taps in the first 300 ms of a level are ignored.")]
        public int startIgnoreFrames = 18;
        [Tooltip("Frames a press must be held before the dive kicks in (~0.23 s; HTML waited ~0.3 s). A thumb tap on a phone often lasts 0.1-0.2 s: shorter than that and Nyx drops out of nowhere.")]
        public int holdDiveThresholdFrames = 14;
        public float holdDivePush = 1.4f;
        [Tooltip("While diving, Nyx drops straight down at least this fast (px per frame).")]
        public float diveSpeed = 11f;
        public float startHeightFraction = 0.42f;
        public float nyxScreenXFraction = 0.22f;
        [Tooltip("Touching within this many pixels of the floor counts as a hit.")]
        public float floorMargin = 4f;

        [Header("Difficulty: Normal (DIFF_SET.normal)")]
        public Vector2 hitbox = new Vector2(22f, 12f);
        public int invincibleFrames = 75;
        public float speedMultiplier = 0.95f;

        [Header("Scrolling")]
        public float scrollSpeed = 2.0f;
        public int obstacleIntervalStart = 180;
        public int obstacleIntervalMin = 70;
        [Tooltip("Enemy spawn gap: max(70, round(150 / 0.95)) on Normal.")]
        public int enemyInterval = 158;

        [Header("Flex FIRE (ffTryFire() and ffCommon())")]
        public int fireCooldownFrames = 8;
        public float heatPerShot = 0.085f;
        public float coolIdle = 0.012f;
        public float coolHolding = 0.006f;
        public float coolOverheated = 0.008f;
        [Tooltip("After overheating, FIRE unlocks when heat drops below this.")]
        public float overheatRecoverBelow = 0.4f;
        public Vector2 shotOffset = new Vector2(20f, -11f);
        public float shotSpeed = 15f;

        [Header("World scale")]
        [Tooltip("Playfield height in HTML pixels (H - 20 on a typical phone).")]
        public float referenceGameHeight = 900f;
        public float pixelsPerUnit = 100f;
    }
}
