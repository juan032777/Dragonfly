using System;
using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Hub
{
    /// <summary>
    /// Moths on a hub island: 100 placed ones that stay taken once found (a completion % per hub), plus 20 that
    /// come back every day. About 60% float in the air for Nyx to fly through; the rest sit on the ground
    /// for Flex to walk to. Placement is fixed per hub (seeded), the daily ones change with the date.
    /// </summary>
    public class HubMoths
    {
        public const int PlacedCount = 100, DailyCount = 20;
        public const float FlyReach = 2.6f, WalkReach = 1.5f;

        class Moth { public int index; public bool daily; public Vector3 pos; public Transform view; }

        readonly string hubId;
        readonly Func<float, float, float> height;
        readonly List<Moth> moths = new List<Moth>();

        public int PlacedFound { get; private set; }
        public int DailyFound { get; private set; }
        public event Action<bool> Collected;   // true = daily moth

        public HubMoths(string hubId, Func<float, float, float> height) { this.hubId = hubId; this.height = height; }

        static string Today => DateTime.Now.ToString("yyyy-MM-dd");

        /// <summary>Places the moths (skipping those already taken) under parent, using the given material.</summary>
        public void Build(Transform parent, Material material, float islandRadius)
        {
            var save = GameState.Data.hub;
            if (save.dailyDay != Today) { save.dailyDay = Today; save.dailyFound.Clear(); GameState.MarkDirty(); }

            var placedRng = new System.Random(StableHash(hubId) ^ 0x5eed);
            for (int i = 0; i < PlacedCount; i++)
            {
                var pos = Spot(placedRng, islandRadius, i % 5 < 3);
                bool taken = save.mothsFound.Contains(Key(i));
                if (taken) { PlacedFound++; continue; }
                moths.Add(new Moth { index = i, pos = pos });
            }
            var dailyRng = new System.Random(StableHash(hubId + Today));
            for (int i = 0; i < DailyCount; i++)
            {
                var pos = Spot(dailyRng, islandRadius, true);
                if (save.dailyFound.Contains(Key(i))) { DailyFound++; continue; }
                moths.Add(new Moth { index = i, daily = true, pos = pos });
            }

            var root = new GameObject("Hub moths").transform;
            root.SetParent(parent, false);
            var ball = HubArt.LowSphere();
            foreach (var m in moths)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                UnityEngine.Object.Destroy(go.GetComponent<Collider>());
                go.GetComponent<MeshFilter>().sharedMesh = ball;
                go.name = m.daily ? "Daily moth" : "Moth";
                go.transform.SetParent(root, false);
                go.transform.position = m.pos;
                go.transform.localScale = Vector3.one * (m.daily ? 0.75f : 0.6f);
                var r = go.GetComponent<Renderer>();
                r.sharedMaterial = material;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                m.view = go.transform;
            }
        }

        string Key(int i) => hubId + ":" + i;

        /// <summary>FNV-1a: the same on every device and run (string.GetHashCode is not guaranteed to be).</summary>
        static int StableHash(string s)
        {
            unchecked
            {
                uint h = 2166136261;
                foreach (char ch in s) { h ^= ch; h *= 16777619; }
                return (int)(h & 0x7fffffff);
            }
        }

        Vector3 Spot(System.Random rng, float islandRadius, bool inAir)
        {
            // Keep to dry land, away from the very peak.
            for (int tries = 0; tries < 40; tries++)
            {
                float a = (float)(rng.NextDouble() * Math.PI * 2.0);
                float r = Mathf.Lerp(25f, islandRadius * 0.82f, Mathf.Sqrt((float)rng.NextDouble()));
                float x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r;
                float g = height(x, z);
                if (g < 1f) continue;
                float y = g + (inAir ? 4f + (float)rng.NextDouble() * 12f : 0.9f);
                return new Vector3(x, y, z);
            }
            return new Vector3(0f, height(0f, -150f) + 6f, -150f);
        }

        /// <summary>Position of the nearest moth not yet taken (testing aid), or null.</summary>
        public Vector3? Nearest(Vector3 point)
        {
            Vector3? best = null; float bd = float.MaxValue;
            foreach (var m in moths) { float d = (m.pos - point).sqrMagnitude; if (d < bd) { bd = d; best = m.pos; } }
            return best;
        }

        /// <summary>Takes any moth within reach of the point. Call every frame.</summary>
        public void Check(Vector3 point, float reach, float time)
        {
            var save = GameState.Data.hub;
            for (int i = moths.Count - 1; i >= 0; i--)
            {
                var m = moths[i];
                // Gentle bob and spin, only near the player to keep it cheap.
                Vector3 d = m.pos - point;
                if (d.sqrMagnitude < 90f * 90f)
                    m.view.position = m.pos + Vector3.up * Mathf.Sin(time * 2.2f + m.index) * 0.25f;
                if (d.sqrMagnitude > reach * reach) continue;
                UnityEngine.Object.Destroy(m.view.gameObject);
                moths.RemoveAt(i);
                if (m.daily) { save.dailyFound.Add(Key(m.index)); DailyFound++; }
                else { save.mothsFound.Add(Key(m.index)); PlacedFound++; }
                GameState.AddMoths(1);
                Collected?.Invoke(m.daily);
            }
        }
    }
}
