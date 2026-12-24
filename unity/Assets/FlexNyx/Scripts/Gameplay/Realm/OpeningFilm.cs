#if !UNITY_WEBGL || UNITY_EDITOR
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Video;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The 4E Labs logo film in the installed app (in the browser the page plays it, see WebGLTemplates/FlexNyxPilot). Upright it fills the width,
    /// sideways its middle square fills the height. A tap after half a second skips it. If it can't play, the logo itself is shown for two seconds.
    /// </summary>
    public class OpeningFilm : MonoBehaviour
    {
        public bool Done { get; private set; } VideoPlayer v; RenderTexture pic; Texture2D logo; int drawn; bool again; float t, still = -1f, shown;
        void Start()
        {
            v = gameObject.AddComponent<VideoPlayer>(); v.playOnAwake = false; v.source = VideoSource.Url; v.url = Path.Combine(Application.streamingAssetsPath, "4e_labs_opening.mp4"); v.renderMode = VideoRenderMode.RenderTexture; pic = new RenderTexture(1080, 1920, 0); v.targetTexture = pic; v.audioOutputMode = VideoAudioOutputMode.Direct; v.errorReceived += (a, b) => Fallback(); v.prepareCompleted += a => v.Play(); v.loopPointReached += a => { if (shown > 5f || again) Finish(); else { again = true; v.frame = 0; v.Play(); } };
        }
        void Fallback() { if (still >= 0f || Done) return; still = 0f; try { logo = new Texture2D(2, 2); logo.LoadImage(File.ReadAllBytes(Path.Combine(Application.streamingAssetsPath, "logo.jpg"))); } catch (System.Exception) { Finish(); } }
        void Finish() { if (Done) return;  Done = true; if (v != null) v.Stop(); }
        void Update()
        {
            if (Done) return; float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f); if (++drawn == 6) v.Prepare(); /* after the loading hiccup, or the film jumps to its end */ t += dt; /* the first pictures after loading take long: they must not count as waiting */ if (v.isPlaying && v.frame > 0) shown += dt; else if (still < 0f && shown <= 0f && t > 4f) Fallback(); if (still >= 0f) { still += dt; if (still > 2f) Finish(); } bool tap = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame || Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame || Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame || Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame; if (tap && (shown > 0.5f || still > 0.5f) || shown > 6.8f) Finish();
        }
        public void Draw()
        {
            float w = Screen.width, h = Screen.height; GUI.color = Color.black; GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; float pw = w > h ? h : w, ph = pw * 1920f / 1080f; if (still < 0f) { if (shown > 0f) GUI.DrawTexture(new Rect((w - pw) * 0.5f, (h - ph) * 0.5f, pw, ph), pic); } else if (logo != null) { float q = Mathf.Min(w, h) * 0.8f, a = Mathf.Clamp01(Mathf.Min(still, 2f - still) * 2.5f); GUI.color = new Color(1f, 1f, 1f, a); GUI.DrawTexture(new Rect((w - q) * 0.5f, (h - q) * 0.5f, q, q), logo, ScaleMode.ScaleToFit); GUI.color = Color.white; }
        }
        void OnDestroy() { if (pic != null) pic.Release(); }
    }
}
#endif
