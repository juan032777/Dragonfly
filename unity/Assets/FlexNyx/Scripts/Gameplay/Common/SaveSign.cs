using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay
{
    /// <summary>A tiny glowing dragonfly in the corner for about a second when the game saves, at most once every 20 seconds. The very first time it says so.</summary>
    public class SaveSign : MonoBehaviour
    {
        float show = -1f, last = -99f, lineT; Texture2D fly; GUIStyle line;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Create() { var g = new GameObject("Save sign") { hideFlags = HideFlags.HideInHierarchy }; DontDestroyOnLoad(g); g.AddComponent<SaveSign>(); }
        void OnEnable() => GameState.Saved += Saved; void OnDisable() => GameState.Saved -= Saved;
        void Saved() { if (SaveOnPause.InMenu || Time.unscaledTime - last < 20f) return; last = Time.unscaledTime; show = 0f; if (!GameState.ToldAutosave) { GameState.ToldAutosave = true; lineT = 4f; } }
        void Update() { if (show < 0f) return; show += Time.unscaledDeltaTime; if (lineT > 0f) lineT -= Time.unscaledDeltaTime; if (show > 1.3f && lineT <= 0f) show = -1f; }
        void OnGUI()
        {
            if (show < 0f || SaveOnPause.InMenu) return; GUI.depth = -50; if (fly == null) Make(); bool words = lineT > 0f || show < 4f && lineT > 0f; float a = words ? Mathf.Clamp01(Mathf.Min(show * 4f, lineT * 2f)) : Mathf.Clamp01(Mathf.Min(show * 5f, (1.3f - show) * 4f)); if (a <= 0f) return; float s = Mathf.Min(Screen.width, Screen.height) / 400f, q = 34f * s, x = 14f * s, y = Screen.height - q - 12f * s; GUI.matrix = Matrix4x4.identity; GUI.color = new Color(1f, 1f, 1f, a * (0.85f + 0.15f * Mathf.Sin(show * 9f))); GUI.DrawTexture(new Rect(x, y - 3f * s * Mathf.Sin(show * 5f), q, q), fly); GUI.color = Color.white;
            if (words) { line ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft }; line.fontSize = Mathf.RoundToInt(14f * s); var r = new Rect(x + q + 6f * s, y, 300f * s, q); line.normal.textColor = new Color(0f, 0f, 0f, 0.7f * a); GUI.Label(new Rect(r.x + s, r.y + 1.4f * s, r.width, r.height), "The game saves by itself.", line); line.normal.textColor = new Color(1f, 0.95f, 0.8f, a); GUI.Label(r, "The game saves by itself.", line); }
        }
        /// <summary>Body and four wings, drawn with soft glowing edges.</summary>
        void Make()
        {
            const int N = 96; fly = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; float Oval(Vector2 p, Vector2 at, float turn, float a, float b) { Vector2 d = p - at; float c = Mathf.Cos(turn), s = Mathf.Sin(turn); float u = (d.x * c + d.y * s) / a, v = (-d.x * s + d.y * c) / b; return (1f - Mathf.Sqrt(u * u + v * v)) * Mathf.Min(a, b); }
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { var p = new Vector2((x + 0.5f) / N * 2f - 1f, (y + 0.5f) / N * 2f - 1f); var m = new Vector2(Mathf.Abs(p.x), p.y); float wing = Mathf.Max(Oval(m, new Vector2(0.44f, 0.30f), 0.42f, 0.42f, 0.12f), Oval(m, new Vector2(0.38f, 0.06f), -0.12f, 0.36f, 0.10f)), body = Mathf.Max(Oval(p, new Vector2(0f, 0.36f), 0f, 0.12f, 0.12f), Mathf.Max(Oval(p, new Vector2(0f, 0.12f), 0f, 0.09f, 0.20f), Oval(p, new Vector2(0f, -0.38f), 0f, 0.05f, 0.42f))); float near = Mathf.Max(wing, body), glow = Mathf.Clamp01(1f + near * 4.5f) * 0.45f; glow *= glow * 2.2f; Color c = body > wing ? new Color(0.80f, 0.62f, 1f) : Color.Lerp(new Color(0.55f, 0.85f, 1f), new Color(1f, 0.72f, 0.95f), m.x); float a = Mathf.Clamp01(near * 30f + 0.5f) * (body > -0.01f && body > wing ? 1f : 0.85f); c = Color.Lerp(new Color(0.75f, 0.65f, 1f), c, a); c.a = Mathf.Max(a, glow); fly.SetPixel(x, y, c); } fly.Apply();
        }
    }
}
