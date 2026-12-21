using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Data
{
    /// <summary>
    /// The Blender-made props of one hub (Art/Environments/&lt;Hub&gt;/*.fbx), kept at Resources/HubProps_&lt;hub&gt;.asset.
    /// The editor refills it whenever those models are imported.
    /// </summary>
    public class PropSet : ScriptableObject
    {
        public List<GameObject> props = new List<GameObject>();

        public GameObject Get(string name)
        {
            foreach (var p in props) if (p != null && p.name == name) return p;
            return null;
        }

        public static PropSet Load(string hubId) => Resources.Load<PropSet>("HubProps_" + hubId);
    }
}
