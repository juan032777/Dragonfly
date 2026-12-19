using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Data
{
    /// <summary>Every world in order. The one asset the game loads to find all content.</summary>
    public class GameDatabase : ScriptableObject
    {
        public List<WorldData> worlds = new List<WorldData>();

        Dictionary<string, WorldData> worldById;
        Dictionary<string, LevelData> levelById;

        public WorldData FindWorld(string id)
        {
            BuildIndex();
            return id != null && worldById.TryGetValue(id, out var w) ? w : null;
        }

        public LevelData FindLevel(string id)
        {
            BuildIndex();
            return id != null && levelById.TryGetValue(id, out var l) ? l : null;
        }

        public int LevelCount
        {
            get { BuildIndex(); return levelById.Count; }
        }

        void BuildIndex()
        {
            if (worldById != null) return;
            worldById = new Dictionary<string, WorldData>();
            levelById = new Dictionary<string, LevelData>();
            foreach (var w in worlds)
            {
                if (w == null) continue;
                worldById[w.id] = w;
                foreach (var l in w.levels)
                    if (l != null) levelById[l.id] = l;
            }
        }

        void OnValidate()
        {
            worldById = null;
            levelById = null;
        }
    }
}
