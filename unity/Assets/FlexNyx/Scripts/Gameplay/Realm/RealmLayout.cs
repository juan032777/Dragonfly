using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>What Tools/realm/layout.py writes to Resources/Realm/EarthLayout.json. Metres: x east, z north, y up.</summary>
    [System.Serializable]
    public class RealmLayout
    {
        [System.Serializable] public class Area { public string name; public float x, z, r, lx, ly, lz, minY; }
        [System.Serializable] public class Prop { public string name; public float x, y, z, yaw, scale, pitch; }
        /// <summary>An upright post or trunk you can't walk or fly through.</summary>
        [System.Serializable] public class Solid { public float x, z, r, y0, y1; /* a bush: stops feet, not shots or the camera */ [System.NonSerialized] public bool leaf; }
        /// <summary>Something flat to stand on. a, b = half sizes; box: y at one end, y2 at the other (stairs). thick = solid that far down.</summary>
        [System.Serializable] public class Deck { public string kind; public float x, z, y, a, b, yaw, y2, bounce, thick; [System.NonSerialized] public bool soft; }
        [System.Serializable] public class Log { public float x0, y0, z0, x1, y1, z1, inner, outer; }
        [System.Serializable] public class Moss { public float a, b, top, sink, headZ, headA, headB, headTop; }
        [System.Serializable] public class Spot { public float x, z, yaw; }
        [System.Serializable] public class Fall { public float w; public float[] p; }

        /// <summary>A stretch of path a few Greys walk up and down: x, z pairs, and who (S = Scout, T = Trooper).</summary>
        [System.Serializable] public class Patrol { public string who; public float[] p; }
        [System.Serializable] public class Crate { public float x, z; public int what; }

        [System.Serializable] public class Chest { public float x, y, z, yaw; public int hidden; }

        /// <summary>Everything that is only for the night (Tools/realm/night.py): the dry waterfall, the forest folk's place, the note, sleeping flowers. stream = x, y, z along its bed.</summary>
        [System.Serializable] public class NightPlaces { public Spot cliff, folk, note, bridge; public Spot[] buds; public float rim, high, bridgeY; public float[] stream; }
        public NightPlaces night;
        public Chest[] chests; public Spot[] cages, gerald, heaps, lamps; public Prop[] talkers; public float[] rings;
        public Patrol[] patrols; public Crate[] crates; public Spot[] drops;
        public Area[] areas; public Prop[] props; public Solid[] solids; public Deck[] decks; public Log log; public Moss moss; public Spot start; public string[] breaks; public Fall[] falls;

        public static RealmLayout Load() => JsonUtility.FromJson<RealmLayout>(Resources.Load<TextAsset>("Realm/EarthLayout").text);
    }
}
