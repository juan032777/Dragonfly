using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>Flex and Nyx change as they come through a level's doors, with a flash of light, and change back outside (LevelLooks has the looks).</summary>
    public partial class RealmLevel
    {
        const float ChangeFlash = 0.75f; float lookFlash; bool byDoor, changeBack; int glowLook;      // level 2: 1 = Flex wears the Glowshroom look, 2 = both
        /// <summary>The change you can see: a flash, light round both of them, and they wear it. "" = their own skins again.</summary>
        void ChangeInto(string look)
        {
            if (LevelLooks.Wears(look)) return; LevelLooks.Wear(look); if (GameState.Data.settings.ownLooks) return; lookFlash = save.softFlash ? ChangeFlash * 0.3f : ChangeFlash; fx.Play("Star", 0.9f); fx.Play("Chime", 0.6f); foreach (var p in new[] { walk.Position + Vector3.up * 0.9f, nyxView.position }) { fx.Burst(p, new Color(0.75f, 1f, 0.45f), 34, 4.5f, 0.28f, 0.9f); fx.Burst(p, Gold, 18, 3f, 0.22f, 1.1f); } nyxRig?.Face("Happy", 1.6f);
        }
        void StepLook(float dt)
        {
            lookFlash = Mathf.MoveTowards(lookFlash, 0f, dt * 1.5f); if (place == Place.Beach && glowLook > 0) { changeBack = false; string n = glowLook > 1 || gloomOn && nyxBack ? GloomLook : ""; if (film == null && inBlack == null) LevelLooks.Wear(GloomLook, n); return; } if (place == Place.Trail) { changeBack = false; if (film == null && inBlack == null && !LevelLooks.Wears(TrailLook)) LevelLooks.Wear(TrailLook); return; }
            if (changeBack) { if (trailPage != 3 && trailPage != 5 && inBlack == null && black <= 0.05f) { changeBack = false; ChangeInto(""); } } else if (!LevelLooks.Wears("")) LevelLooks.Wear("");
        }
        void LookFlash(float w, float h) { if (lookFlash <= 0f) return; GUI.color = new Color(1f, 1f, 0.86f, Mathf.Clamp01(lookFlash)); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; }
    }
}
