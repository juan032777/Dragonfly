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
        /// <summary>Nyx's gold button: light rises in it from below and a slim bar curves round it. Nearly full, lightning crackles on it; full, it beats (faster on the last heart); gold, it is her flame beam and the bar runs down.</summary>
        public static void Jar(Vector2 at, float R, float k, bool gold, bool held, bool lastHeart, float flash = 0f)
        {
            float T = Time.unscaledTime; k = Mathf.Clamp01(k); bool full = k >= 0.995f && !gold, last = full && lastHeart; float beat = gold ? 2f * Mathf.Sin(T * 9f) : full ? (last ? 6f : 3f) * (0.5f + 0.5f * Mathf.Sin(T * (last ? 9f : 4f))) : 0f; if (full || gold || flash > 0f) Disc(at.x, at.y, R + 9f + beat, new Color(1f, 0.78f, 0.2f, 0.30f + 0.25f * Mathf.Clamp01(flash)), full || gold ? new Color(1f, 0.92f, 0.5f, last ? 1f : 0.7f) : Color.clear);
            Disc(at.x, at.y, R, new Color(0.15f, 0.12f, 0.30f, 0.9f), Color.clear); float r = R - 5f, top = r * 2f * (1f - k), wave = full || gold || k < 0.03f ? 0f : 1.2f * Mathf.Sin(T * 3f); if (k > 0.005f) { GUI.BeginClip(new Rect(at.x - r, at.y - r + top + wave, r * 2f, r * 2f - top - wave)); Disc(r, r - top - wave, r, gold ? new Color(1f, 0.50f, 0.10f, 1f) : Color.Lerp(new Color(0.80f, 0.52f, 0.10f), new Color(1f, 0.80f, 0.22f), k), Color.clear); if (!gold) Disc(r, r * 1.35f - top - wave, r * 0.75f, new Color(1f, 0.95f, 0.65f, 0.35f), Color.clear); GUI.EndClip(); }
            const int N = 30; for (int i = 0; i < N; i++) { float u = (i + 0.5f) / N, a = (225f - 270f * u) * Mathf.Deg2Rad; bool on = u <= k; Vector2 p = at + new Vector2(Mathf.Cos(a), -Mathf.Sin(a)) * (R - 0.5f); Disc(p.x, p.y, on ? 3f : 2.3f, on ? gold ? new Color(1f, 0.62f, 0.2f) : new Color(1f, 0.88f, 0.36f) : new Color(1f, 1f, 1f, 0.24f), Color.clear); }
            if (held) Disc(at.x, at.y, R + 3f, Color.clear, new Color(1f, 0.9f, 0.4f)); GUI.color = new Color(1f, 1f, 1f, (full || gold ? 1f : 0.55f + 0.3f * k) * Fade); GUI.DrawTexture(new Rect(at.x - 16f, at.y - (gold ? 24f : 17f), 32f, 32f), BoltPic()); GUI.color = Color.white;
            if (!gold && k > 0.8f) for (int i = 0; i < 3; i++) { int beatN = (int)(T * 11f) + i * 7; float q = Mathf.Repeat(beatN * 0.6180f, 1f); if (Mathf.Repeat(beatN * 0.317f + i * 0.4f, 1f) > (full ? 0.75f : 0.45f)) continue; var m = GUI.matrix; Vector2 p = at + new Vector2(Mathf.Cos(q * 6.283f), Mathf.Sin(q * 6.283f)) * (R + 3f); GUIUtility.RotateAroundPivot(q * 360f + 40f, new Vector2(p.x * m.m00, p.y * m.m11)); GUI.color = new Color(0.8f, 0.92f, 1f, 0.95f * Fade); GUI.DrawTexture(new Rect(p.x - 7f, p.y - 9f, 14f, 18f), BoltPic()); GUI.matrix = m; GUI.color = Color.white; }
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
