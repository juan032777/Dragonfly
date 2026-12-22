using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>
    /// Scorched Dunes (index8.html f2): quicksand slows Flex and swallows him if he stays on it (hop to get out),
    /// sandstorm gusts shove him back unless a ruined column shields him, and columns to climb.
    /// </summary>
    public partial class OnFootTestLevel
    {
        const float StormCycle = 4.2f, StormOn = 1.6f, StormWarn = 0.8f;
        static readonly Color DustCol = new Color(1f, 0.88f, 0.62f);
        float sink, dunesT;
        bool sandHint;
        readonly List<Transform> quicksandViews = new List<Transform>();
        FlexNyx.Data.PropSet dunesSet;

        void ClearDunesViews() { sink = 0f; dunesT = 0f; sandHint = false; quicksandViews.Clear(); }

        /// <summary>A jump press while sinking pulls Flex part of the way out (HTML gPress hook).</summary>
        void DunesPress() { if (map.dunesLook && sink > 0.55f && flex.OnGround) sink -= 0.3f; }

        void StepDunes()
        {
            if (!map.dunesLook) return;
            dunesT += Dt;
            float gy = map.groundY;
            bool inSand = false;
            foreach (var z in map.sandPits) if (flex.OnGround && flex.X > z.x0 && flex.X < z.x1 && Mathf.Abs(flex.Y - gy) < 3f) inSand = true;
            if (inSand)
            {
                sink += Dt * (Mathf.Abs(flex.VX) > 40f ? 0.35f : 0.6f);
                flex.X -= flex.VX * Dt * 0.5f;   // half speed
                if (Random.value < 0.3f) fx.Mote(W(flex.X + (Random.value - 0.5f) * 20f, gy - 2f) + new Vector3(0f, 0f, -0.5f), new Vector3(Random.Range(-0.4f, 0.4f), 0.6f, 0f), DustCol, 0.06f, 0.4f);
                if (!sandHint) { sandHint = true; Toast("⏳ Quicksand! Keep hopping or it swallows you!"); }
                if (sink >= 1f)
                {
                    sink = 0f; flex.VY = -620f; flex.OnGround = false; Toast("GLUG!");
                    fx.Burst(W(flex.X, gy), DustCol, 20, 2.6f, 0.12f, 0.6f);
                    if (Hurt() && phase != Phase.Playing) return;
                }
            }
            else sink = Mathf.Max(0f, sink - Dt * 1.5f);

            foreach (var z in map.storms)
            {
                float u = ((dunesT + z.ph) % StormCycle + StormCycle) % StormCycle;
                z.blow = u >= StormCycle - StormOn;
                z.warn = u >= StormCycle - StormOn - StormWarn && u < StormCycle - StormOn;
                bool near = flex.X > z.x0 - 200f && flex.X < z.x1 + 100f;
                if (near && !z.warned) { z.warned = true; Toast("🌪️ Sandstorm! Duck behind the pillars when the sand starts swirling!"); }
                if (near && (z.blow || z.warn)) StormDust(z.blow);
                if (z.blow && flex.X > z.x0 && flex.X < z.x1 && !Shielded()) Shove(-190f * Dt);
            }
        }

        /// <summary>A column just ahead of Flex that stands taller than his head blocks the wind.</summary>
        bool Shielded()
        {
            foreach (var s in map.pillars) if (s.x > flex.X - 4f && s.x < flex.X + 90f && s.y < flex.Y - tuning.bodyHeight + 10f) return true;
            return false;
        }

        void Shove(float dx)
        {
            float nx = flex.X + dx, hw = tuning.bodyWidth / 2f;
            foreach (var s in map.solids)
                if (map.IsSolid(s) && s.x < nx + hw && s.x + s.w > nx - hw && s.y < flex.Y - 1f && s.y + s.h > flex.Y - tuning.bodyHeight) return;
            flex.X = nx;
        }

        void StormDust(bool blow)
        {
            int n = blow ? 9 : 2;
            for (int i = 0; i < n; i++)
            {
                float sx = cam + screenW + 40f, sy = map.groundY - 20f - Random.value * 380f;
                fx.Mote(W(sx, sy) + new Vector3(0f, 0f, -1.4f), new Vector3(blow ? -14f : -5f, Random.Range(-0.3f, 0.3f), 0f), DustCol * (blow ? 1f : 0.8f), Random.Range(0.08f, 0.2f), 1.4f);
            }
        }

        bool StormBlowingHere()
        {
            foreach (var z in map.storms) if (z.blow && flex.X > z.x0 - 60f && flex.X < z.x1 + 60f) return true;
            return false;
        }

        // ---------------------------------------------------------------- views

        void BuildDunesViews()
        {
            if (!map.dunesLook) return;
            float gy = map.groundY;
            // Deep sand far below the columns, seen through the gaps.
            Box(levelRoot, -400f, gy + 40f, map.length + 1200f, 420f, 1.6f, new Color(0.42f, 0.26f, 0.12f)).position += new Vector3(0f, 0f, 1.35f);
            foreach (var z in map.sandPits)
            {
                var v = Stretch("Quicksand", levelRoot, z.x0, gy - 5f, z.x1 - z.x0, 20f, 2.07f)
                        ?? Box(levelRoot, z.x0, gy - 5f, z.x1 - z.x0, 20f, 2.07f, new Color(0.6f, 0.42f, 0.2f));
                quicksandViews.Add(v);
            }
            foreach (var sx in map.sphinxes) Place("Sphinx", levelRoot, sx, gy, 1.05f, 1.1f, 180f);
        }

        void SyncDunesViews()
        {
            if (!map.dunesLook) return;
            // Flex sinks into the sand as the meter fills.
            if (sink > 0.01f) flexView.position += new Vector3(0f, -sink * 22f / Ppu, 0f);
        }

        void DunesGUI(float w)
        {
            if (!map.dunesLook) return;
            if (StormBlowingHere())
            {
                var c = GUI.color; GUI.color = new Color(0.85f, 0.62f, 0.35f, 0.35f);
                GUI.DrawTexture(new Rect(0, 0, w, 2000), Texture2D.whiteTexture); GUI.color = c;
            }
            if (sink > 0.05f)
            {
                var c = GUI.color;
                GUI.color = new Color(0f, 0f, 0f, 0.5f); GUI.DrawTexture(new Rect(w / 2f - 80f, 150f, 160f, 14f), Texture2D.whiteTexture);
                GUI.color = Color.Lerp(new Color(1f, 0.86f, 0.6f), new Color(1f, 0.35f, 0.2f), sink); GUI.DrawTexture(new Rect(w / 2f - 78f, 152f, 156f * sink, 10f), Texture2D.whiteTexture);
                GUI.color = c;
                GUI.Label(new Rect(0, 166, w, 24), "⏳ SINKING · HOP!", center);
            }
        }
    }
}
