namespace FlexNyx.Gameplay.Hub
{
    /// <summary>Hub free-flight numbers, in metres and seconds. Starting values; tune on the phone.</summary>
    [System.Serializable]
    public class HubTuning
    {
        // Flight (3D levels fly at 265 HTML units/s = 13.25 m/s).
        public float cruiseSpeed = 13.25f;
        public float boostMultiplier = 1.7f;
        public float speedChange = 8f;          // m/s per second toward the target speed
        public float turnRate = 95f;            // degrees per second at full stick
        public float maxPitch = 38f;            // climb / dive angle at full stick
        public float pitchRate = 140f;          // how fast the pitch follows the stick, degrees per second
        public float maxBank = 38f;             // visual roll while turning
        public float bankRate = 160f;
        public float groundClearance = 1.6f;    // Nyx never goes lower than this over ground or water
        public float ceiling = 140f;            // soft ceiling height above sea level

        // Island bounds: past innerRadius a soft wind pushes back toward the centre.
        public float islandRadius = 300f;
        public float windStartRadius = 260f;
        public float windSpeed = 22f;           // m/s push at windStartRadius + windBand
        public float windBand = 40f;
        public float hardRadius = 340f;

        // Camera
        public float camBack = 8.5f, camUp = 3.2f, camLookAhead = 5f;
        public float camBoostBack = 3.5f;       // extra distance while boosting
        public float camFollow = 6f;            // higher = tighter
        public float camLookSpeed = 140f;       // degrees per second from the right stick / drag
        public float camLookReturn = 2.5f;      // how fast a look offset springs back
        public float camGroundClearance = 1.2f;

        // Touch
        public float stickRadius = 60f;         // HTML px, same feel as the on-foot stick
        public float lookDragDegreesPerPx = 0.35f;
        public float referenceScreenHeight = 932f;

        // Character size in the hub
        public float nyxLength = 3.2f;
    }
}
