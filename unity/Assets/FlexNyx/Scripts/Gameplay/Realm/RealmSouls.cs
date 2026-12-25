using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Beaten enemies leave a glowing bug-shaped soul (aliens a pink one). On foot Nyx swoops down and eats them by herself; in the air she
    /// gets them by flying through. Eight make an extra life: a golden heart. When Flex runs out of hearts, a golden one is used up and he
    /// gets back up on the spot with full hearts.
    /// </summary>
    public partial class RealmLevel
    {
        class Soul { public Vector3 pos, vel; public float t; public bool pink; public Transform view; }
        readonly List<Soul> souls = new List<Soul>(); Mesh soulMesh; Material soulMat, soulPink, soulEye; Soul meal; Vector3 mealFrom; float mealT, soulFlash; const int SoulsPerLife = 8, MostSouls = 14; static readonly Color SoulGreen = new Color(0.8f, 0.96f, 0.4f);

        void AddSoul(Vector3 at, bool pink, bool inAir)
        {
            if (soulMesh == null)
            {
                Material Glow(Color c, Color e) { var m = new Material(Resources.Load<Material>("ShaderKeep/LitGlow")); m.color = c; m.SetColor("_BaseColor", c); m.SetColor("_EmissionColor", e); return m; }
                soulMat = Glow(new Color(0.75f, 0.95f, 0.35f), new Color(0.55f, 0.85f, 0.2f)); soulPink = Glow(new Color(0.64f, 1f, 0.37f), new Color(0.45f, 1.1f, 0.2f)); soulEye = new Material(Resources.Load<Material>("ShaderKeep/Lit")); soulEye.color = new Color(0.1f, 0.06f, 0.05f); soulEye.SetColor("_BaseColor", soulEye.color);
                // Four plump segments, the head in front, and two little feelers.
                var ball = Hub.HubArt.LowSphere(9, 6); var parts = new CombineInstance[6]; for (int i = 0; i < 4; i++) parts[i] = new CombineInstance { mesh = ball, transform = Matrix4x4.TRS(new Vector3(0f, i == 0 ? 0.04f : 0f, 0.24f - i * 0.17f), Quaternion.identity, Vector3.one * (0.34f - i * 0.045f)) }; for (int s = 0; s < 2; s++) parts[4 + s] = new CombineInstance { mesh = ball, transform = Matrix4x4.TRS(new Vector3(s == 0 ? -0.08f : 0.08f, 0.24f, 0.30f), Quaternion.Euler(24f, 0f, s == 0 ? 18f : -18f), new Vector3(0.035f, 0.2f, 0.035f)) };
                soulMesh = new Mesh { name = "Soul" }; soulMesh.CombineMeshes(parts, true, true);
            }
            if (souls.Count >= MostSouls) RemoveSoul(souls[0]); var v = Piece("Soul", soulMesh, pink ? soulPink : soulMat); v.localScale = Vector3.one * (pink ? 1.6f : 1.25f); for (int s = 0; s < 2; s++) { var e = Piece("eye", Hub.HubArt.LowSphere(), soulEye); e.SetParent(v, false); e.localPosition = new Vector3(s == 0 ? -0.09f : 0.09f, 0.09f, 0.385f); e.localScale = Vector3.one * 0.075f; }
            fx.Glow(v, (pink ? new Color(1f, 0.4f, 0.7f) : SoulGreen) * 0.5f, 1.5f); souls.Add(new Soul { pos = at, vel = inAir ? sim.Forward * sim.Speed * 0.7f : Vector3.up * 2.2f, pink = pink, view = v });
        }
        void RemoveSoul(Soul s) { souls.Remove(s); if (meal == s) meal = null; Destroy(s.view.gameObject); }

        void StepSouls(float dt)
        {
            if (soulFlash > 0f) soulFlash -= dt; bool fly = mode == Mode.Fly;
            for (int i = souls.Count - 1; i >= 0; i--)
            {
                var s = souls[i]; s.t += dt; float d = Vector3.Distance(s.pos, nyxView.position);
                if (sideOn) { Vector3 to = walk.Position + Vector3.up; s.pos = s.t < 0.35f ? s.pos + s.vel * dt : Vector3.MoveTowards(s.pos, to, (5f + 14f * s.t) * dt); if (s.t > 0.35f && (s.pos - to).sqrMagnitude < 0.5f) { EatSoul(s); continue; } }
                else if (fly && s.t > 0.25f && d < 15f) s.pos = Vector3.MoveTowards(s.pos, nyxView.position, (sim.Speed + 6f + 14f * s.t) * dt);     // close by, it is drawn to her
                else { s.vel *= Mathf.Exp(-1.6f * dt); s.pos += s.vel * dt; float low = (place != Place.Out ? checkpoint.y : Mathf.Max(solids.Ground(s.pos.x, s.pos.z), 0f)) + 1.5f; if (s.pos.y < low) s.pos.y = Mathf.MoveTowards(s.pos.y, low, 3f * dt); }
                s.view.SetPositionAndRotation(s.pos + Vector3.up * Mathf.Sin(s.t * 3f) * 0.12f, Quaternion.Euler(Mathf.Sin(s.t * 6f) * 14f, s.t * 70f, Mathf.Sin(s.t * 9f) * 12f)); s.view.localScale = new Vector3(1.25f, 1.25f, 1.25f + 0.14f * Mathf.Sin(s.t * 11f)) * Mathf.Clamp01(s.t * 5f);
                if (fly && s.t > 0.25f && d < 2.2f) { EatSoul(s); continue; } if (s.t > 45f || (s.pos - Me).sqrMagnitude > 130f * 130f) RemoveSoul(s);
            }
        }

        /// <summary>On foot: she hangs a moment, drops in a curve, and eats it. Pressing her button calls her away at once.</summary>
        bool NyxEats(float dt)
        {
            if (sideOn) return false; if (job != Job.Eat)
            {
                if (job != Job.None && job != Job.Home || nyxDizzy > 0f) return false; Soul near = null; float best = 26f; foreach (var s in souls) { if (s.t < 0.7f) continue; float d = Vector3.Distance(s.pos, walk.Position); if (d < best) { best = d; near = s; } } if (near == null) return false;
                meal = near; mealFrom = nyxView.position; mealT = 0f; job = Job.Eat; jobPick = null; fx.Play("Whoosh", 0.3f, 0.1f);
            }
            if (meal == null) { job = Job.Home; jobT = 0f; return true; }
            float time = Mathf.Clamp(Vector3.Distance(mealFrom, meal.pos) / 22f, 0.42f, 1f); mealT += dt; float u = Mathf.Clamp01(mealT / time), e = u < 0.2f ? u * 0.5f : 0.1f + (u - 0.2f) / 0.8f * 0.9f, k = 1f - e; Vector3 mid = (mealFrom + meal.pos) * 0.5f + Vector3.up * 1.6f, was = nyxView.position, p = k * k * mealFrom + 2f * k * e * mid + e * e * (meal.pos + Vector3.up * 0.15f), go = p - was;
            nyxView.position = p; if (go.sqrMagnitude > 1e-5f) nyxView.rotation = Quaternion.Slerp(nyxView.rotation, Quaternion.LookRotation(go), 1f - Mathf.Exp(-14f * dt)); nyxRig?.Play("Dive", 0.1f, 1.4f); if (u >= 1f) { EatSoul(meal); meal = null; job = Job.Home; jobT = 0f; } return true;
        }

        void EatSoul(Soul s)
        {
            Charge(0.014f, s.pos); fx.Burst(s.pos, s.pink ? Pink : SoulGreen, 14, 2.6f, 0.24f, 0.5f); fx.Play("Pop", 0.55f, 0.12f); RemoveSoul(s); save.soulsEaten++; save.souls++; soulFlash = 0.5f; nyxRig?.Face("Happy"); if (save.souls < SoulsPerLife) { FlexNyx.Save.GameState.MarkDirty(); return; }
            save.souls = 0; save.golden++; soulFlash = 1.6f; FlexNyx.Save.GameState.Save(); Big("Extra life!"); Toast("Nyx is full: a golden heart for Flex"); fx.Play("Chime", 1f); fx.Play("Star", 0.8f); nyxRig?.Face("Happy", 1.5f); fx.Burst(Me + Vector3.up * 1.4f, new Color(1f, 0.8f, 0.25f), 40, 4f, 0.35f, 1f);
        }

        /// <summary>Out of hearts with a golden one left: he gets back up right here.</summary>
        bool UseGolden()
        {
            if (save.golden <= 0) return false; save.golden--; halfGone = false; hearts = maxHearts; safeT = 3.2f; heartShake = 0.6f; FlexNyx.Save.GameState.Save(); Big("Golden heart!"); Toast("Flex gets back up"); fx.Play("LevelClear", 0.8f); fx.Burst(Me + Vector3.up, new Color(1f, 0.8f, 0.25f), 70, 6f, 0.5f, 1.2f); foreach (var s in greys.shots) s.on = false; return true;
        }

        void SoulHud()
        {
            float x = 14f + maxHearts * 33f + 5f; int n = Mathf.Min(save.golden, 3); for (int i = 0; i < n; i++) { float big_ = soulFlash > 0.6f && i == n - 1 ? 1f + 0.25f * Mathf.Sin(soulFlash * 12f) : 1f, s = 34f * big_; GUI.color = new Color(1f, 0.78f, 0.16f); GUI.DrawTexture(new Rect(x + i * 33f + 17f - s * 0.5f, HeartsY + 17f - s * 0.5f, s, s), heart); }
            GUI.color = Color.white; if (save.golden > 3) Label(new Rect(x + 101f, HeartsY + 6f, 50f, 22f), "x" + save.golden, small, new Color(1f, 0.88f, 0.5f));
            float y = HeartsY + 36f, pop = soulFlash > 0f ? 1.25f : 1f; var c = new Color(0.72f, 0.94f, 0.36f); for (int i = 3; i >= 0; i--) TouchHud.Disc(33f - i * 4.6f, y + 10f - (i == 0 ? 1f : 0f), (5.4f - i * 0.7f) * pop, Color.Lerp(c, new Color(0.45f, 0.66f, 0.2f), i / 3f), Color.clear); TouchHud.Disc(35.2f, y + 7.6f, 1.5f, new Color(0.1f, 0.06f, 0.05f), Color.clear); GUI.color = Color.white; Label(new Rect(43f, y, 120f, 20f), $"Souls {save.souls}/{SoulsPerLife}", new GUIStyle(small) { fontSize = 12 }, soulFlash > 0f ? Color.white : new Color(0.88f, 1f, 0.7f));
        }
    }
}
