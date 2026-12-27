using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace FlexNyx.Gameplay
{
    /// <summary>On-screen controls drawn the same way in every flying level: the round FIRE button and the 3D joystick.</summary>
    [NoAutoStaticsCleanup] // only cached textures and a style are static
    public static class TouchHud
    {
        /// <summary>FIRE sits here in every flying level: this far from the right and bottom edges (HTML ffBtn).</summary>
        public const float FireRight = 66f, FireBottom = 150f, FireRadius = 34f;

        static Texture2D disc, ring;
        static GUIStyle text;

        /// <summary>A soft-edged disc, or just its rim.</summary>
        static Texture2D Make(bool rim)
        {
            const int N = 128; var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), Vector2.one * N / 2f), a = Mathf.Clamp01(N / 2f - 1f - d);
                    if (rim) a *= Mathf.Clamp01(d - (N / 2f - 8f));
                    px[y * N + x] = new Color(1f, 1f, 1f, a);
                }
            var t = new Texture2D(N, N, TextureFormat.RGBA32, true) { hideFlags = HideFlags.HideAndDontSave };
            t.SetPixels32(px); t.Apply(true); return t;
        }

        /// <summary>Everything drawn here gets this much fainter (buttons that come up slowly).</summary>
        public static float Fade = 1f;
        public static void Disc(float x, float y, float r, Color fill, Color rim)
        {
            fill.a *= Fade; rim.a *= Fade;
            if (disc == null) disc = Make(false);
            if (ring == null) ring = Make(true);
            var c = GUI.color; var rect = new Rect(x - r, y - r, r * 2f, r * 2f);
            GUI.color = fill; GUI.DrawTexture(rect, disc);
            GUI.color = rim; GUI.DrawTexture(rect, ring);
            GUI.color = c;
        }

        static Texture2D boltPic;
        /// <summary>A lightning bolt for the button.</summary>
        public static Texture2D BoltPic()
        {
            if (boltPic != null) return boltPic; const int N = 96; var v = new[] { new Vector2(0.60f, 0.98f), new Vector2(0.22f, 0.46f), new Vector2(0.46f, 0.46f), new Vector2(0.36f, 0.02f), new Vector2(0.80f, 0.60f), new Vector2(0.54f, 0.60f) }; boltPic = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var px = new Color32[N * N];
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { int on = 0; for (int s = 0; s < 9; s++) { float a = (x + (s % 3 + 0.5f) / 3f) / N, b = (y + (s / 3 + 0.5f) / 3f) / N; bool inn = false; for (int i = 0, j = v.Length - 1; i < v.Length; j = i++) if (v[i].y > b != v[j].y > b && a < (v[j].x - v[i].x) * (b - v[i].y) / (v[j].y - v[i].y) + v[i].x) inn = !inn; if (inn) on++; } px[y * N + x] = new Color32(255, 255, 255, (byte)(on * 28)); } boltPic.SetPixels32(px); boltPic.Apply(); return boltPic;
        }
        /// <summary>Nyx's gold button: it fills up from below with every soul; full, it glows and beats (faster on the last heart); gold, it is her flame beam.</summary>
        public static void Jar(Vector2 at, float R, float k, bool gold, bool held, bool lastHeart, float flash = 0f)
        {
            float T = Time.unscaledTime; bool full = k >= 1f && !gold, last = full && lastHeart; float beat = gold ? 2f * Mathf.Sin(T * 9f) : full ? (last ? 6f : 2.5f) * (0.5f + 0.5f * Mathf.Sin(T * (last ? 9f : 4f))) : 0f; if (full || gold || flash > 0f) Disc(at.x, at.y, R + 7f + beat, new Color(1f, 0.78f, 0.2f, 0.30f + 0.25f * Mathf.Clamp01(flash)), new Color(1f, 0.92f, 0.5f, last ? 1f : 0.7f));
            Disc(at.x, at.y, R, new Color(0.15f, 0.12f, 0.30f, 0.9f), Color.clear); float top = R * 2f * (1f - Mathf.Clamp01(k)); GUI.BeginClip(new Rect(at.x - R, at.y - R + top, R * 2f, R * 2f - top)); Disc(R, R - top, R, gold ? new Color(1f, 0.50f, 0.10f, 1f) : new Color(0.95f, 0.72f, 0.15f), Color.clear); GUI.EndClip(); Disc(at.x, at.y, R, Color.clear, Color.white); if (held) Disc(at.x, at.y, R + 3f, Color.clear, new Color(1f, 0.9f, 0.4f));
            GUI.color = full || gold ? Color.white : new Color(1f, 1f, 1f, 0.75f); GUI.DrawTexture(new Rect(at.x - 17f, at.y - 24f, 34f, 34f), BoltPic()); GUI.color = Color.white;
        }

        public static void Fire(float screenW, float screenH, bool held, bool overheated, float heat)
        {
            var hot = Color.Lerp(new Color(0.95f, 0.5f, 0.12f), new Color(0.95f, 0.15f, 0.08f), heat);
            Button(screenW - FireRight, screenH - FireBottom, FireRadius, overheated ? "COOL" : "FIRE", held, overheated ? new Color(0.35f, 0.1f, 0.1f, 0.75f) : hot);
        }

        public static void Button(float x, float y, float r, string words, bool held, Color? fill = null)
        {
            text ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 17, fontStyle = FontStyle.Bold };
            text.normal.textColor = Color.white;
            var c = fill ?? new Color(0.95f, 0.5f, 0.12f);
            if (c.a > 0.99f) c.a = held ? 0.9f : 0.62f;
            Disc(x, y, r * (held ? 0.94f : 1f), c, new Color(1f, 1f, 1f, 0.9f));
            GUI.Label(new Rect(x - 40f, y - 14f, 80f, 28f), words, text);
        }

        /// <summary>origin and knob in the same units as the screen size.</summary>
        public static void Stick(Vector2 origin, Vector2 knob, float r, bool active)
        {
            Disc(origin.x, origin.y, r, new Color(0.05f, 0.08f, 0.12f, active ? 0.45f : 0.32f), new Color(1f, 1f, 1f, active ? 0.9f : 0.6f));
            Disc(knob.x, knob.y, r * 0.44f, new Color(0.75f, 0.92f, 1f, active ? 0.95f : 0.65f), new Color(1f, 1f, 1f, 0.95f));
        }
    }
}
