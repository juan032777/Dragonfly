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
        public float flexHeight = 1.6f;         // Nyx is drawn 1.25x Flex, as in the concept art

        // Landing and walking as Flex
        public float landMaxAltitude = 14f;     // LAND shows when this low over flat ground
        public float landMaxSlope = 3f;         // metres of rise across 4 m, both ways added
        public float landTime = 0.8f;           // seconds for Nyx to settle
        public float mountTime = 0.6f;          // seconds for Nyx to swoop in and pick Flex up
        public float walkSpeed = 4.6f;
        public float walkAccel = 30f;
        public float turnSpeed = 720f;          // degrees per second Flex turns to face where he walks
        public float jumpSpeed = 6.2f;
        public float gravity = 18f;
        public float shoreHeight = 0.3f;        // Flex can't walk into water below this ground height
        public float nyxParkHover = 1.3f;       // Nyx hovers this high next to the landing spot
        public float walkCamBack = 4.8f, walkCamUp = 2.1f, walkCamLookUp = 1.1f;
        public float walkCamFollowYaw = 1.4f;   // how fast the camera swings behind Flex while he walks
    }
}
