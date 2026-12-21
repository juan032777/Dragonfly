using System;
using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Hub
{
    /// <summary>
    /// The secret world's 3 keys, hidden in the hub near the level each belongs to (the same keys as in the
    /// levels: finding one in either place counts). Nyx gives the HTML game's "senses something" hint nearby.
    /// Key 1 floats high above its landmark, key 2 above and to one side, key 3 sits on the ground for Flex.
    /// </summary>
    public class HubSecrets
    {
        public const float SenseRange = 45f, FlyReach = 3f, WalkReach = 1.6f;

        class Key { public SecretKey data; public Vector3 pos; public bool groundOnly; public Transform view; }

        readonly WorldData secret;
        readonly List<Key> keys = new List<Key>();
        public int Found { get; private set; }
        public int Total => secret != null ? secret.keys.Count : 0;
        public bool Unlocked => secret != null && Total > 0 && Found >= Total;
        public string SecretName => secret != null ? secret.displayName : "";
        public event Action<string> Message;
        public event Action Opened;

        public HubSecrets(WorldData secretWorld) { secret = secretWorld; }

        SecretWorldState State => GameState.Data.progress.Secret(secret.id);

        /// <summary>landmarkPos finds the hub landmark of a level id; ground gives the height there.</summary>
        public void Build(Transform parent, Func<string, Vector3?> landmarkPos, Func<float, float, float> ground, Material gold)
        {
            if (secret == null) return;
            var state = State;
            var root = new GameObject("Secret keys: " + secret.displayName).transform;
            root.SetParent(parent, false);
            for (int i = 0; i < secret.keys.Count; i++)
            {
                var k = secret.keys[i];
                if (state.keysFound.Contains(k.levelId)) { Found++; continue; }
                Vector3 at = landmarkPos(k.levelId) ?? new Vector3(60f * i - 60f, 0f, 40f);
                Vector3 outward = new Vector3(at.x, 0f, at.z).normalized;
                Vector3 pos;
                bool groundOnly = false;
                switch (i % 3)
                {
                    case 0: pos = at + Vector3.up * 34f; break;                                       // high above
                    case 1: pos = at + outward * 14f; pos.y = ground(pos.x, pos.z) + 22f; break;     // above the treetops
                    default:                                                                          // in a crate on the ground
                        pos = at + Vector3.Cross(Vector3.up, outward) * 10f;
                        pos.y = ground(pos.x, pos.z) + 0.8f; groundOnly = true; break;
                }
                var view = new GameObject("Key " + (i + 1)).transform;
                view.SetParent(root, false);
                view.position = pos;
                var bow = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                UnityEngine.Object.Destroy(bow.GetComponent<Collider>());
                bow.transform.SetParent(view, false);
                bow.transform.localScale = new Vector3(0.9f, 0.12f, 0.9f);
                bow.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                bow.transform.localPosition = new Vector3(0f, 0.6f, 0f);
                var shaft = GameObject.CreatePrimitive(PrimitiveType.Cube);
                UnityEngine.Object.Destroy(shaft.GetComponent<Collider>());
                shaft.transform.SetParent(view, false);
                shaft.transform.localScale = new Vector3(0.22f, 1.2f, 0.22f);
                shaft.transform.localPosition = new Vector3(0f, -0.2f, 0f);
                foreach (var r in view.GetComponentsInChildren<Renderer>()) r.sharedMaterial = gold;
                if (groundOnly)
                {
                    var crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    UnityEngine.Object.Destroy(crate.GetComponent<Collider>());
                    crate.name = "Crate";
                    crate.transform.SetParent(view, false);
                    crate.transform.localScale = new Vector3(1.6f, 1.6f, 1.6f);
                    crate.GetComponent<Renderer>().material.color = new Color(0.55f, 0.38f, 0.2f, 1f);
                }
                keys.Add(new Key { data = k, pos = pos, groundOnly = groundOnly, view = view });
            }
        }

        /// <summary>Nearest hidden key and whether it needs Flex on foot (testing aid).</summary>
        public (Vector3 pos, bool ground)? Nearest(Vector3 p)
        {
            (Vector3, bool)? best = null; float bd = float.MaxValue;
            foreach (var k in keys) { float d = (k.pos - p).sqrMagnitude; if (d < bd) { bd = d; best = (k.pos, k.groundOnly); } }
            return best;
        }

        /// <summary>The sense hint for the nearest hidden key in range, or null.</summary>
        public string Sense(Vector3 p)
        {
            foreach (var k in keys) if (Vector3.Distance(p, k.pos) < SenseRange) return k.data.sense;
            return null;
        }

        public void Step(Vector3 p, bool walking, float time)
        {
            for (int i = keys.Count - 1; i >= 0; i--)
            {
                var k = keys[i];
                k.view.rotation = Quaternion.Euler(0f, time * 90f, 0f);
                if (k.groundOnly && !walking) continue;   // the crate key needs Flex on foot
                if (Vector3.Distance(p, k.pos) > (walking ? WalkReach + 0.6f : FlyReach)) continue;
                UnityEngine.Object.Destroy(k.view.gameObject);
                keys.RemoveAt(i);
                var state = State;
                if (!state.keysFound.Contains(k.data.levelId)) state.keysFound.Add(k.data.levelId);
                Found++;
                GameState.MarkDirty();
                if (Unlocked) { Message?.Invoke($"All {Total} keys! The {Title(secret.displayName)} is open!"); Opened?.Invoke(); }
                else Message?.Invoke($"Key found! {Found}/{Total}");
            }
        }

        static string Title(string s) => string.IsNullOrEmpty(s) ? s : System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(s.ToLowerInvariant());

        /// <summary>The secret world's next unplayed level (in order), or the last one if all are cleared.</summary>
        public LevelData NextLevel()
        {
            if (secret == null || secret.levels.Count == 0) return null;
            foreach (var lv in secret.levels) if (GameState.Data.progress.Level(lv.id) == null) return lv;
            return secret.levels[secret.levels.Count - 1];
        }
    }
}
