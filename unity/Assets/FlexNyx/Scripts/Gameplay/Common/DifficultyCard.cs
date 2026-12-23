using UnityEngine;

namespace FlexNyx.Gameplay
{
    /// <summary>The three difficulty buttons and the kind offer of Easy after three game overs, for any level's OnGUI. The numbers are in Core/Difficulty.cs.</summary>
    public static class DifficultyCard
    {
        static readonly Color[] tints = { new Color(0.27f, 0.68f, 0.42f), new Color(0.25f, 0.5f, 0.86f), new Color(0.85f, 0.4f, 0.24f) };
        static GUIStyle word, line;
        static void Styles() { if (word != null) return; word = new GUIStyle(GUI.skin.label) { fontSize = 17, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }; word.normal.textColor = Color.white; line = new GUIStyle(word) { fontSize = 13, fontStyle = FontStyle.Normal, wordWrap = true }; }
        static bool Box(Rect r, Color c, string s) { var was = GUI.color; GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, c, 0f, 12f); GUI.color = was; GUI.Label(r, s, word); return GUI.Button(r, GUIContent.none, GUIStyle.none); }

        /// <summary>Easy, Normal, Hard side by side; the one in use is bright. Returns true when one was tapped.</summary>
        public static bool Row(Rect r)
        {
            Styles(); float g = 8f, bw = (r.width - 2f * g) / 3f; bool hit = false; for (int i = 0; i < 3; i++) { bool on = Difficulty.Picked && Difficulty.Level == i; var b = new Rect(r.x + i * (bw + g), r.y, bw, r.height); if (on) GUI.DrawTexture(new Rect(b.x - 3f, b.y - 3f, b.width + 6f, b.height + 6f), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(1f, 0.86f, 0.45f), 0f, 14f); var c = tints[i]; if (!on) c = Color.Lerp(c, new Color(0.1f, 0.14f, 0.2f), 0.45f); if (Box(b, c, Difficulty.Names[i])) { Difficulty.Level = i; hit = true; } } return hit;
        }
        public static void Line(Rect r) { Styles(); GUI.Label(r, Difficulty.Lines[Difficulty.Level], line); }

        /// <summary>After three game overs in the same place.</summary>
        public static void Offer(float w, float y)
        {
            if (!Difficulty.OfferEasy) return; Styles(); GUI.Label(new Rect(20f, y, w - 40f, 40f), "This one's tricky. Want to try it on Easy? You can change back any time.", line); if (Box(new Rect(w * 0.5f - 100f, y + 44f, 200f, 46f), tints[0], "Try it on Easy")) { Difficulty.Offered(); Difficulty.Level = 0; }
        }
    }
}
