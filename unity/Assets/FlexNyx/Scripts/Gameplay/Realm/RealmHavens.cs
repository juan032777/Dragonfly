using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// A quiet circle round every lantern of the open world (claude/safe-houses-and-scope.md, step 1): no nests in it, creatures and aliens turn back at its edge and
    /// don't notice him in there. Whoever goes on from a save, or was beaten, can't be hurt until he has walked out of it. Also STOP, Nyx hovering in the air (step 4).
    /// </summary>
    public partial class RealmLevel
    {
        /// <summary>How far round a lantern it is quiet.</summary>
        const float HavenR = 45f;
        List<Vector2> havens; List<Vector2> Havens { get { if (havens == null) { havens = new List<Vector2>(); foreach (var a in map.areas) havens.Add(new Vector2(a.lx, a.lz)); } return havens; } }
        /// <summary>How deep inside a quiet circle this is, in metres; 0 or less = outside.</summary>
        float HavenDeep(Vector3 p) { float best = -999f; foreach (var h in Havens) best = Mathf.Max(best, HavenR - Vector2.Distance(h, new Vector2(p.x, p.z))); return best; }
        bool HavensOn => place == Place.Out && horde == 0; bool InHaven(Vector3 p) => HavensOn && HavenDeep(p) > 0f;
        /// <summary>One step deeper into a quiet circle: creatures and aliens don't take it.</summary>
        bool NoGo(Vector3 from, Vector3 to) { if (!HavensOn) return false; float d = HavenDeep(to); return d > 0f && d > HavenDeep(from); }
        /// <summary>Aliens don't notice him in there, unless he is in the middle of a fight with them.</summary>
        bool Unseen => fightT <= 0f && InHaven(Me);

        bool sheltered, shelterSoon; Vector2 shelterAt;
        void Shelter(Vector3 at) { sheltered = true; shelterSoon = false; shelterAt = new Vector2(at.x, at.z); airWait = Mathf.Max(airWait, 9f); }
        /// <summary>Nothing can hurt him: he has just come back and hasn't left the circle yet.</summary>
        bool Sheltered => sheltered && place == Place.Out;
        void StepHavens(float dt)
        {
            if (shelterSoon && mode == Mode.Walk) Shelter(walk.Position); if (!sheltered) return; Vector3 me = Me; Vector2 o = new Vector2(me.x, me.z) - shelterAt; float d = o.magnitude; if (place != Place.Out) { if (place != Place.Cave) sheltered = false; return; } if (d > HavenR) { sheltered = false; return; }
            // A few sparks along the edge when he comes near it.
            if (d < HavenR - 14f || Random.value > dt * 26f) return; float a = Mathf.Atan2(o.x, o.y) + Random.Range(-0.35f, 0.35f); Vector3 p = new Vector3(shelterAt.x + Mathf.Sin(a) * HavenR, 0f, shelterAt.y + Mathf.Cos(a) * HavenR); p.y = Mathf.Max(0f, land.Height(p.x, p.z)) + Random.Range(0.1f, 1.8f); fx.Mote(p, Vector3.up * 0.5f, Gold, 0.24f, 1.1f);
        }
        /// <summary>The longest piece of a patrol's path that stays out of the quiet circles.</summary>
        Vector3[] OutsideHavens(Vector3[] way)
        {
            var fine = new List<Vector3>(); for (int i = 0; i < way.Length - 1; i++) { int n = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(way[i], way[i + 1]) / 9f)); for (int k = 0; k < n; k++) { Vector3 p = Vector3.Lerp(way[i], way[i + 1], k / (float)n); if (k > 0) p.y = land.Height(p.x, p.z); fine.Add(p); } } fine.Add(way[way.Length - 1]);
            int best = 0, from = 0, len = 0, start = 0; bool cut = false; for (int i = 0; i < fine.Count; i++) { if (HavenDeep(fine[i]) > -2f) { cut = true; len = 0; start = i + 1; continue; } if (++len > best) { best = len; from = start; } } return !cut || best < 3 ? way : fine.GetRange(from, best).ToArray();
        }

        // ---------------------------------------------------------------- STOP: Nyx hovers

        /// <summary>Only in the open world and in free flight: not in the race, not with the thunderbird, not in the flights of the levels.</summary>
        bool CanStop => mode == Mode.Fly && place == Place.Out && ride == null && !Racing && !BirdHas && !BirdFights && bird != Bird.Bow && goldT < 0f && waveS != Wave_.Fly && !shaftOn; bool Hovering => sim.Stopped;
        Vector2 StopAt => new Vector2(W - 228f, H - 208f);
        void StepStop(float dt)
        {
            if (!CanStop) { sim.Stopped = false; return; } if (input.StopPressed) { sim.Stopped = !sim.Stopped; fx.Play(sim.Stopped ? "Flap" : "Whoosh", 0.6f); } else if (sim.Stopped && input.Main) { sim.Stopped = false; fx.Play("Whoosh", 0.6f); }
            // She turns toward what he shoots at, unless he is steering.
            if (sim.Stopped && Aiming && Target && Mathf.Abs(input.Steer.x) < 0.2f && new Vector2(aimDir.x, aimDir.z).sqrMagnitude > 0.02f) sim.Yaw = Mathf.MoveTowardsAngle(sim.Yaw, Mathf.Atan2(aimDir.x, aimDir.z) * Mathf.Rad2Deg, 170f * dt);
        }
    }
}
