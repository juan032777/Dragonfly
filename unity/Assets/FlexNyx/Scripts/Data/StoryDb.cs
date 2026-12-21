using System;
using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Data
{
    /// <summary>
    /// The game's story text, imported from the HTML game's STORY table (Data/Exported/Story.json) so wording changes
    /// reach both versions. Lives at Resources/StoryDb. Cutscenes stage these panels; they never hold their own text.
    /// </summary>
    public class StoryDb : ScriptableObject
    {
        [Serializable]
        public class Panel
        {
            public string art;      // the HTML picture name (crash, meet, ride...) - a hint for staging
            public string world;    // palette / realm the panel belongs to
            public string speaker;  // FLEX, NYX... or empty for narration
            [TextArea] public string text;
            public bool bond;       // one of the backstory/bonding panels
        }

        [Serializable]
        public class Story
        {
            public string id;
            public string title;
            public List<Panel> panels = new List<Panel>();
        }

        public List<Story> stories = new List<Story>();

        public Story Get(string id) => stories.Find(s => s != null && s.id == id);

        public static StoryDb Load() => Resources.Load<StoryDb>("StoryDb");
    }
}
