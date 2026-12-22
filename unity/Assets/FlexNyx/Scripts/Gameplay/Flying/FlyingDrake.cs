using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// The Inferno Drake's side of the boss level (f6): fought in the volcano's lair (the cavern look) until 30%, then again
    /// outside above the crater after the 3D chase. Fire breath views. Editor: L cycles the test scene to f6.
    /// </summary>
    public partial class FlyingTestLevel
    {
        /// <summary>True when the fight resumed above the crater, after the chase up the throat.</summary>
        bool drakeOutside;
        bool Drake => LevelId == "f6";
        bool DrakeLair => Drake && !drakeOutside;
        string BossName => Drake ? "The Inferno Drake" : "The Great Owl";
        readonly List<Renderer> breathGlows = new List<Renderer>();
        Renderer mawGlow, breathLine, breathCore;

        /// <summary>Starting over from outside the crater goes back to the lair (a different backdrop, so the scene reloads).</summary>
        bool DrakeRestartInLair()
        {
            if (!drakeOutside || BossChase.Returning) return false;
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            return true;
        }

        void FitDrake()
        {
            wingR.localPosition = new Vector3(0.3f, 0.35f, 0.2f) * OwlScale; wingL.localPosition = new Vector3(-0.3f, 0.35f, 0.2f) * OwlScale;
            mawGlow = fx.Glow(transform, new Color(1f, 0.5f, 0.1f), 1f);
            breathLine = fx.Glow(transform, new Color(1f, 0.25f, 0.05f), 1f); breathLine.enabled = false;
            breathCore = fx.Glow(transform, Color.black, 1f); breathCore.enabled = false;
            for (int i = 0; i < 34; i++) { var g = fx.Glow(transform, Color.black, 1f); g.enabled = false; breathGlows.Add(g); }
        }

        void SyncBreath()
        {
            if (mawGlow == null) return;
            float t = Time.time;
            bool warn = boss.BreathWarn > 0, on = boss.BreathOn > 0 && !boss.Defeated;
            float k = warn ? 1f - boss.BreathWarn / (float)OwlBoss.WarnFrames : 0f;
            mawGlow.enabled = !boss.Defeated;
            mawGlow.transform.position = ToWorld(boss.MouthX, boss.MouthY, -0.5f);
            mawGlow.transform.localScale = Vector3.one * (on ? 2.2f + 0.3f * Mathf.Sin(t * 40f) : 0.7f + k * 1.8f);
            FlexNyx.Gameplay.LevelFx.SetGlow(mawGlow, new Color(1f, 0.5f, 0.12f) * (on ? 1.2f : 0.35f + k));
            // The warning: a thin red line where the fire is about to go, blinking faster as it gets close.
            breathLine.enabled = warn;
            if (warn)
            {
                breathLine.transform.position = ToWorld(boss.MouthX / 2f - 60f, boss.MouthY, -0.45f);
                breathLine.transform.localScale = new Vector3((boss.MouthX + 120f) / tuning.pixelsPerUnit * 1.6f, 0.75f, 1f);
                FlexNyx.Gameplay.LevelFx.SetGlow(breathLine, new Color(1f, 0.22f, 0.05f) * (0.55f + 0.45f * Mathf.Sin(t * (14f + k * 26f))));
            }
            // The white-hot middle of the stream, right out of the mouth.
            breathCore.enabled = on;
            if (on)
            {
                float len = Mathf.Min(boss.BreathLength, boss.MouthX + 160f);
                breathCore.transform.position = ToWorld(boss.MouthX - len * 0.42f, boss.MouthY, -0.48f);
                breathCore.transform.localScale = new Vector3(len / tuning.pixelsPerUnit * 1.25f, 0.62f + 0.12f * Mathf.Sin(t * 47f), 1f);
                FlexNyx.Gameplay.LevelFx.SetGlow(breathCore, new Color(1f, 0.86f, 0.5f) * 1.5f * Mathf.Clamp01(boss.BreathOn / 8f));
            }
            for (int i = 0; i < breathGlows.Count; i++)
            {
                var g = breathGlows[i];
                float d = Mathf.Repeat(i * 41f + t * 1500f, breathGlows.Count * 41f);
                g.enabled = on && d < boss.BreathLength;
                if (!g.enabled) continue;
                float f = d / (breathGlows.Count * 41f), fade = Mathf.Clamp01(boss.BreathOn / 8f);
                g.transform.position = ToWorld(boss.MouthX - d, boss.MouthY + Mathf.Sin(i * 2.4f + t * 22f) * (4f + 14f * f), -0.4f - i * 0.002f);
                g.transform.localScale = Vector3.one * (1f + Mathf.Min(1f, f * 4f) * 0.6f) * (0.9f + 0.2f * Mathf.Sin(t * 31f + i * 1.7f));
                FlexNyx.Gameplay.LevelFx.SetGlow(g, Color.Lerp(new Color(1f, 0.85f, 0.45f), new Color(1f, 0.32f, 0.06f), Mathf.Clamp01(f * 1.6f)) * 1.5f * fade);
            }
            if (on) shake = Mathf.Max(shake, 0.06f);
        }
    }
}
