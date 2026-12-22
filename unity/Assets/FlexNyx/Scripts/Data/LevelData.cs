using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Data
{
    /// <summary>
    /// One level. Generated from Data/Exported/Worlds.json by Flex and Nyx > Import Exported Data;
    /// re-importing overwrites these fields, so tune in the HTML game or in code, not here.
    /// </summary>
    public class LevelData : ScriptableObject
    {
        [Tooltip("HTML level id, e.g. e1, g17. Never changes.")]
        public string id;
        public string worldId;
        public string displayName;
        [TextArea] public string description;
        public string icon;

        public PlayType playType;
        [Tooltip("HTML 'duration' in seconds (level length for flying/3D). On-foot levels use the 5:00 clock instead.")]
        public float durationSeconds;
        [Tooltip("HTML biomeIdx: which background set the level uses.")]
        public int biomeIndex;

        [Header("3D flight")]
        public string theme;
        public FlightStyle flightStyle;
        public float flightSpeedMultiplier = 1f;

        [Header("On foot")]
        public string groundTheme;
        [Tooltip("Ordered chunk names (HTML groundSeq). Each becomes a chunk prefab.")]
        public List<string> chunks = new List<string>();

        [Header("Boss")]
        public string bossType;

        [Header("Flags")]
        public bool isTutorial;
        [Tooltip("Marked hard in the HTML game (secret-world levels).")]
        public bool isHard;
        [Tooltip("Optional extra in the hub: not numbered, not on the path of lights, and the boss gate doesn't wait for it. Set by hand; the importer leaves it alone.")]
        public bool isBonus;
        [Tooltip("Skin id unlocked by finishing this level (secret worlds).")]
        public string rewardSkinId;
    }
}
