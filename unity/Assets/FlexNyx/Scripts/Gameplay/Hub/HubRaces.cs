using System;
using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Hub
{
    /// <summary>
    /// Ring races on a hub island. Fly through a race's first ring to start the clock, then each ring in order.
    /// Bronze / silver / gold times come from the course length; each medal step pays moths once.
    /// Landing, or 90 seconds without finishing, cancels the run.
    /// </summary>
    public class HubRaces
    {
        public const float RingRadius = 4.5f, PassRadius = 5f, TimeLimit = 90f;
        static readonly int[] MedalMoths = { 0, 15, 30, 50 };   // paid for reaching bronze, silver, gold
        static readonly string[] MedalNames = { "No medal", "Bronze", "Silver", "Gold" };

        public class Race
        {
            public string id, name;
            public List<Vector3> rings = new List<Vector3>();
            public List<Transform> views = new List<Transform>();
            public float gold, silver, bronze;
        }

        readonly string hubId;
        readonly Func<float, float, float> height;
        public readonly List<Race> Races = new List<Race>();
        Material on, off;

        public Race Active { get; private set; }
        public int NextRing { get; private set; }
        public float Elapsed { get; private set; }
        public event Action<string> Message;

        public HubRaces(string hubId, Func<float, float, float> height) { this.hubId = hubId; this.height = height; }

        float Ground(float x, float z) => Mathf.Max(height(x, z), 0f);

        public void Build(Transform parent, Material bright, Material dim)
        {
            on = bright; off = dim;
            // Shore Loop: twelve rings around the coast, bobbing between low and high.
            var shore = new Race { id = hubId + ":shore", name = "Shore Loop" };
            for (int i = 0; i < 12; i++)
            {
                float a = (20f + i * 30f) * Mathf.Deg2Rad;
                float x = Mathf.Sin(a) * 228f, z = Mathf.Cos(a) * 228f;
                shore.rings.Add(new Vector3(x, Ground(x, z) + (i % 2 == 0 ? 9f : 17f), z));
            }
            // Peak Climb: ten rings spiralling in and up to the boss gate's peak.
            var peak = new Race { id = hubId + ":peak", name = "Peak Climb" };
            float peakTop = Ground(0f, 0f) + 30f;
            for (int i = 0; i < 10; i++)
            {
                float f = i / 9f;
                float a = (110f + i * 52f) * Mathf.Deg2Rad, r = Mathf.Lerp(160f, 28f, f);
                float x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r;
                peak.rings.Add(new Vector3(x, Mathf.Max(Ground(x, z) + 10f, Mathf.Lerp(Ground(x, z) + 12f, peakTop, f)), z));
            }
            Races.Add(shore);
            Races.Add(peak);

            foreach (var race in Races)
            {
                float len = 0f;
                for (int i = 1; i < race.rings.Count; i++) len += Vector3.Distance(race.rings[i - 1], race.rings[i]);
                float fast = len / 22.5f;   // flat-out boost speed
                race.gold = Mathf.Round(fast * 1.15f); race.silver = Mathf.Round(fast * 1.35f); race.bronze = Mathf.Round(fast * 1.7f);

                var root = new GameObject("Race: " + race.name).transform;
                root.SetParent(parent, false);
                for (int i = 0; i < race.rings.Count; i++)
                {
                    Vector3 dir = (i + 1 < race.rings.Count ? race.rings[i + 1] - race.rings[i] : race.rings[i] - race.rings[i - 1]);
                    dir.y = 0f;
                    var ring = new GameObject($"Ring {i + 1}").transform;
                    ring.SetParent(root, false);
                    ring.SetPositionAndRotation(race.rings[i], Quaternion.LookRotation(dir.sqrMagnitude > 0.01f ? dir : Vector3.forward));
                    int segs = i == 0 ? 16 : 12;
                    for (int s = 0; s < segs; s++)
                    {
                        float t = s / (float)segs * Mathf.PI * 2f;
                        var seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        UnityEngine.Object.Destroy(seg.GetComponent<Collider>());
                        seg.transform.SetParent(ring, false);
                        seg.transform.localPosition = new Vector3(Mathf.Cos(t) * RingRadius, Mathf.Sin(t) * RingRadius, 0f);
                        seg.transform.localRotation = Quaternion.Euler(0f, 0f, t * Mathf.Rad2Deg);
                        seg.transform.localScale = new Vector3(0.7f, i == 0 ? 2.4f : 1.9f, 0.5f);
                        var r = seg.GetComponent<Renderer>();
                        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    }
                    HubArt.Merge(ring);
                    race.views.Add(ring);
                }
            }
            Paint();
        }

        public RaceTime Best(Race r)
        {
            foreach (var b in GameState.Data.hub.raceBest) if (b.id == r.id) return b;
            return null;
        }

        /// <summary>Idle: every start ring bright, other rings dim. Racing: the next ring bright, passed rings hidden.</summary>
        void Paint()
        {
            foreach (var race in Races)
                for (int i = 0; i < race.views.Count; i++)
                {
                    bool show = Active == null || race == Active;
                    bool bright = Active == null ? i == 0 : (race == Active && i == NextRing);
                    bool passed = race == Active && i < NextRing;
                    race.views[i].gameObject.SetActive(show && !passed);
                    foreach (var r in race.views[i].GetComponentsInChildren<Renderer>()) r.sharedMaterial = bright ? on : off;
                }
        }

        /// <summary>The race whose start ring is near, for the hint label (idle only).</summary>
        public Race StartNear(Vector3 p, float within)
        {
            if (Active != null) return null;
            foreach (var r in Races) if (Vector3.Distance(p, r.rings[0]) < within) return r;
            return null;
        }

        public void Cancel(string why)
        {
            if (Active == null) return;
            Message?.Invoke($"{Active.name} cancelled · {why}");
            Active = null;
            Paint();
        }

        /// <summary>Call every frame while flying.</summary>
        public void Step(Vector3 nyx, float dt)
        {
            if (Active == null)
            {
                foreach (var r in Races)
                    if (Vector3.Distance(nyx, r.rings[0]) < PassRadius)
                    {
                        Active = r; NextRing = 1; Elapsed = 0f;
                        Message?.Invoke($"{r.name}: GO!");
                        Paint();
                        return;
                    }
                return;
            }
            Elapsed += dt;
            if (Elapsed > TimeLimit) { Cancel("out of time"); return; }
            if (Vector3.Distance(nyx, Active.rings[NextRing]) > PassRadius) return;
            NextRing++;
            if (NextRing < Active.rings.Count) { Paint(); return; }
            Finish();
        }

        void Finish()
        {
            var r = Active;
            float t = Elapsed;
            int medal = t <= r.gold ? 3 : t <= r.silver ? 2 : t <= r.bronze ? 1 : 0;
            var best = Best(r);
            bool isNew = best == null;
            if (isNew) { best = new RaceTime { id = r.id, seconds = t, medal = 0 }; GameState.Data.hub.raceBest.Add(best); }
            bool record = isNew || t < best.seconds;
            if (t < best.seconds) best.seconds = t;
            int pay = 0;
            for (int m = best.medal + 1; m <= medal; m++) pay += MedalMoths[m];
            if (medal > best.medal) best.medal = medal;
            if (pay > 0) GameState.AddMoths(pay);
            GameState.MarkDirty();
            Message?.Invoke($"{MedalNames[medal]}! {t:0.0} s{(record ? " · new best" : "")}{(pay > 0 ? $" · +{pay} moths" : "")}");
            Active = null;
            Paint();
        }

        public static string MedalName(int m) => MedalNames[Mathf.Clamp(m, 0, 3)];
    }
}
