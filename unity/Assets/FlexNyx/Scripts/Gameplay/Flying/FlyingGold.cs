using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// Infinite Dragonfly in the side-view flying levels: the same bar and the same gold button as in the open world. The level keeps its
    /// speed; what she gets here is the flame beam, straight ahead, through everything small and wearing a boss down.
    /// </summary>
    public partial class FlyingTestLevel
    {
        static readonly Color InfCol = new Color(1f, 0.85f, 0.25f);
        readonly List<Vector2> burning = new List<Vector2>(); float goldBeam; int goldFrames; static Boosts Jar_ => GameState.Data.boosts;
        bool GoldShown => rules != null && (phase == Phase.Playing || phase == Phase.Ready) && (rules.Infinite || Jar_.sawInfinite || Jar_.Full); static Vector2 GoldAt(float w) => new Vector2(w - TouchHud.FireRight, RefScreenHeight - TouchHud.FireBottom - 92f);
        bool OnGoldButton(Vector2 p) => GoldShown && Vector2.Distance(new Vector2(p.x / UiScale, (Screen.height - p.y) / UiScale), GoldAt(Screen.width / UiScale)) < 42f;
        bool GoldFlying => rules.Infinite && rules.InfiniteFrame > 138; bool goldFilm;

        void UseInfinite() { if (phase != Phase.Playing || rules.Infinite || !Jar_.Full) return; Jar_.Bar = 0; Jar_.sawInfinite = true; GameState.Save(); if (GameState.Data.settings.skipChange) { rules.StartInfinite(false, true); return; } goldFilm = true; fx.StopMusic(0.3f); Movies.MoviePlayer.Over("10_infinite", () => { goldFilm = false; accumulator = 0f; rules.StartInfinite(true); }); }
        /// <summary>Before the rules step: the beam is a row of shots that are only there for this one frame.</summary>
        void GoldStep()
        {
            if (goldPress) { goldPress = false; if (!rules.Infinite) UseInfinite(); else goldBeam = Mathf.Max(goldBeam, 17f); } if (!GoldFlying) { goldBeam = 0f; return; } if (input.GoldHeld) goldBeam = Mathf.Max(goldBeam, 2f); if (goldBeam <= 0f) { goldFrames = 0; return; }
            goldBeam--; if (goldFrames == 0) { fx.Play("Boom", 0.5f, 0.1f); fx.Play("Whoosh", 0.7f); nyxRig?.Face("Shout", 0.5f); } else if (goldFrames % 24 == 0) { nyxRig?.Face("Shout", 0.5f); fx.Play("FireRoar", 0.6f, 0.05f); } goldFrames++; if (goldFrames % 6 != 1) return;
            for (float x = NyxX + 26f; x < gameW + 10f; x += 18f) { var p = new Vector2(x, nyx.Y + 0.123f); burning.Add(p); fire.Shots.Add(p); }
            if (boss != null && boss.Entry == 0 && !boss.Defeated && goldFrames % 36 == 1 && Mathf.Abs(boss.Y - nyx.Y) < 70f) { boss.Hit(); form.Bang(ToWorld(boss.X, boss.Y, -0.5f), 0.7f); }
        }
        void GoldStepped() { if (burning.Count == 0) return; for (int i = fire.Shots.Count - 1; i >= 0; i--) if (burning.Contains(fire.Shots[i])) fire.Shots.RemoveAt(i); burning.Clear(); }
        bool goldPress;

        void SyncGold() { if (goldBeam > 0f && GoldFlying) { float len = (gameW - NyxX) / tuning.pixelsPerUnit; bool touch = boss != null && boss.Entry == 0 && !boss.Defeated && Mathf.Abs(boss.Y - nyx.Y) < 70f; if (touch) len = Mathf.Max(0.5f, (boss.X - NyxX - 40f) / tuning.pixelsPerUnit); form.Breathe(Vector3.right, len, touch); } }

        void GoldButton(float w)
        {
            if (!GoldShown) return; var at = GoldAt(w); bool gold = rules.Infinite; float k = gold ? rules.InfiniteLeft : Jar_.Bar / 100f; TouchHud.Jar(at, 30f, k, gold, gold && input.GoldHeld, rules.Lives <= 1);
        }
    }
}
