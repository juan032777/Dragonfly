using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace FlexNyx.Gameplay
{
    /// <summary>
    /// Sound and sparkles for a level: plays the game's sound effects (Resources/Sfx, rendered from the HTML game's
    /// synth recipes by Tools/audio/sfx.py) and emits little particle bursts. Add it once per level.
    /// </summary>
    public class LevelFx : MonoBehaviour
    {
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        readonly List<AudioSource> voices = new List<AudioSource>();
        readonly Dictionary<string, float> lastPlayed = new Dictionary<string, float>();
        ParticleSystem sparks;
        int next;

        /// <summary>Master volume for effects (0..1). Settings can set this.</summary>
        public float volume = 0.9f;

        void Awake()
        {
            for (int i = 0; i < 10; i++)
            {
                var src = gameObject.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.spatialBlend = 0f;
                voices.Add(src);
            }
            if (FindAnyObjectByType<AudioListener>() == null && Camera.main != null) Camera.main.gameObject.AddComponent<AudioListener>();
            BuildSparks();
        }

        AudioClip Clip(string name)
        {
            if (!clips.TryGetValue(name, out var c)) clips[name] = c = Resources.Load<AudioClip>("Sfx/" + name);
            return c;
        }

        /// <summary>Plays a sound. Repeats of the same sound closer than <paramref name="minGap"/> seconds are skipped.</summary>
        AudioSource singer;
        /// <summary>One note at this pitch (1 = as recorded).</summary>
        /// <summary>While a scene is skipped: no sounds and no sparks.</summary>
        public bool Quiet;
        public void Sing(string name, float vol, float pitch) { if (Quiet) return; var clip = Clip(name); if (clip == null || !FlexNyx.Save.GameState.Data.settings.sfx) return; if (singer == null) { singer = gameObject.AddComponent<AudioSource>(); singer.playOnAwake = false; singer.spatialBlend = 0f; } singer.pitch = pitch; singer.PlayOneShot(clip, vol); }
        public void Play(string name, float vol = 1f, float pitchJitter = 0.04f, float minGap = 0.03f)
        { if (Quiet) return;
            var clip = Clip(name);
            if (clip == null || !FlexNyx.Save.GameState.Data.settings.sfx) return;
            float now = Time.unscaledTime;
            if (lastPlayed.TryGetValue(name, out var t) && now - t < minGap) return;
            lastPlayed[name] = now;
            var src = voices[next]; next = (next + 1) % voices.Count;
            src.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
            src.PlayOneShot(clip, vol * volume);
        }

        // ---------------------------------------------------------------- music

        AudioSource music;
        float musicTarget, musicFade = 1f;
        // A track that was playing when its scene closed carries on where it was if the next scene asks for it
        // (the Drake's three phases are three scenes, but one piece of music).
        const float CarrySeconds = 12f;

        /// <summary>Music volume (0..1). The HTML game's default was 45%.</summary>
        public float musicVolume = 0.45f;

        /// <summary>Starts a looping track from Resources/Music (fades in). Null or empty stops the music.</summary>
        public void PlayMusic(string track, float fadeSeconds = 1.5f)
        {
            if (music == null)
            {
                music = gameObject.AddComponent<AudioSource>();
                music.loop = true; music.playOnAwake = false; music.spatialBlend = 0f;
            }
            var clip = string.IsNullOrEmpty(track) ? null : Resources.Load<AudioClip>("Music/" + track);
            if (clip == null) { StopMusic(fadeSeconds); return; }
            if (music.clip != clip)
            {
                music.clip = clip; own = music.volume = 0f; held = false; music.Play();
                if (MusicCarry.Track == track && Time.realtimeSinceStartup - MusicCarry.At < CarrySeconds && MusicCarry.Seconds < clip.length) music.time = MusicCarry.Seconds;
                MusicCarry.Track = null;
            }
            else if (!music.isPlaying && !held) { own = music.volume = 0f; music.Play(); }
            musicTarget = 1f; musicFade = Mathf.Max(0.01f, fadeSeconds);
        }

        /// <summary>Seconds into the piece that is playing, or -1 when nothing plays. For levels that move with the music.</summary>
        public float MusicTime => music != null && music.isPlaying && musicTarget > 0f ? music.time : -1f; public bool MusicIs(string track) => music != null && music.clip != null && musicTarget > 0f && music.clip.name == track;
        public void StopMusic(float fadeSeconds = 1f) { MusicCarry.Track = null; musicTarget = 0f; musicFade = Mathf.Max(0.01f, fadeSeconds); }

        /// <summary>Pause keeps the place in the song.</summary>
        public void PauseMusic(bool paused)
        {
            if (music == null) return;
            if (paused) music.Pause(); else music.UnPause();
        }

        // The pause menu's own song: the game's music fades down, waits, and goes on where it was.
        AudioSource pauseSong; float own, duck = 1f; bool held, songOn;
        /// <summary>A track from Resources/Music while the menu is open, null when it closes.</summary>
        public void PauseSong(string track)
        {
            songOn = track != null; if (!songOn) { if (held && music != null) music.UnPause(); held = false; return; } var clip = Resources.Load<AudioClip>("Music/" + track); if (clip == null) { songOn = false; return; } if (pauseSong == null) { pauseSong = gameObject.AddComponent<AudioSource>(); pauseSong.playOnAwake = false; pauseSong.loop = true; pauseSong.spatialBlend = 0f; pauseSong.volume = 0f; }
            if (!pauseSong.isPlaying) { pauseSong.clip = clip; pauseSong.volume = 0f; pauseSong.Play(); }
        }
        void StepPauseSong(float full)
        {
            float dt = Time.unscaledDeltaTime; duck = Mathf.MoveTowards(duck, songOn ? 0f : 1f, dt / 0.5f); if (songOn && duck <= 0f && !held && music != null && music.isPlaying) { held = true; music.Pause(); }
            if (pauseSong == null) return; pauseSong.volume = Mathf.MoveTowards(pauseSong.volume, songOn ? full * 0.9f : 0f, dt / (songOn ? 1.2f : 0.4f) * Mathf.Max(0.1f, full)); if (!songOn && pauseSong.isPlaying && pauseSong.volume <= 0.001f) pauseSong.Stop();
        }

        void Update()
        {
            if (music == null || music.clip == null) { StepPauseSong(FlexNyx.Save.GameState.Data.settings.music ? musicVolume : 0f); return; }
            float full = FlexNyx.Save.GameState.Data.settings.music ? musicVolume : 0f;
            float step = full / musicFade * Time.unscaledDeltaTime;
            StepPauseSong(full); own = Mathf.MoveTowards(own, musicTarget * full, step); music.volume = own * duck; if (held) return;
            if (musicTarget > 0f && music.isPlaying) { MusicCarry.Track = music.clip.name; MusicCarry.Seconds = music.time; MusicCarry.At = Time.realtimeSinceStartup; }
            if (musicTarget == 0f && own <= 0.001f && music.isPlaying) music.Stop();
        }

        /// <summary>Plays several sounds one after another (star jingles).</summary>
        public void PlaySequence(string name, int count, float gap, float vol = 1f)
        { if (Quiet) return;
            for (int i = 0; i < count; i++) StartCoroutine(Later(name, i * gap, vol, 1f + i * 0.08f));
        }

        System.Collections.IEnumerator Later(string name, float delay, float vol, float pitch)
        {
            yield return new WaitForSecondsRealtime(delay);
            var clip = Clip(name);
            if (clip == null) yield break;
            var src = voices[next]; next = (next + 1) % voices.Count;
            src.pitch = pitch;
            src.PlayOneShot(clip, vol * volume);
        }

        void BuildSparks()
        {
            var go = new GameObject("Sparks");
            go.transform.SetParent(transform, false);
            sparks = go.AddComponent<ParticleSystem>();
            sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = sparks.main;
            main.playOnAwake = false;
            main.loop = true;   // keeps simulating; emission is off, so only Burst() makes sparks
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 600;
            main.gravityModifier = 0.35f;
            var emission = sparks.emission; emission.enabled = false;
            var shape = sparks.shape; shape.enabled = false;
            var size = sparks.sizeOverLifetime; size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));
            var col = sparks.colorOverLifetime; col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                         new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
            col.color = grad;
            var r = go.GetComponent<ParticleSystemRenderer>();
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Sprites/Default");
            var mat = new Material(shader);
            if (mat.HasProperty("_Surface")) { mat.SetFloat("_Surface", 1f); mat.SetFloat("_Blend", 2f); } // transparent, additive
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = 3100;
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.EnableKeyword("_BLENDMODE_ADD");
            mat.mainTexture = SoftDot();
            r.sharedMaterial = mat;
            r.renderMode = ParticleSystemRenderMode.Billboard;
            sparks.Play();
        }

        static Texture2D SoftDot()
        {
            const int n = 32;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                    a = a * a;
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px); tex.Apply();
            return tex;
        }

        /// <summary>A soft additive glow (a camera-facing quad) under <paramref name="parent"/>; tint it with SetGlow.</summary>
        public Renderer Glow(Transform parent, Color color, float size)
        {
            var q = BuildSafe.Primitive(PrimitiveType.Quad);
            q.name = "Glow";
            Destroy(q.GetComponent<Collider>());
            q.transform.SetParent(parent, false);
            q.transform.localScale = Vector3.one * size;
            var r = q.GetComponent<MeshRenderer>();
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.sharedMaterial = new Material(sparks.GetComponent<ParticleSystemRenderer>().sharedMaterial);
            SetGlow(r, color);
            return r;
        }

        public static void SetGlow(Renderer r, Color color)
        {
            if (r == null) return;
            var m = r.sharedMaterial;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            m.color = color;
        }

        /// <summary>Music speed and pitch (Slow-Mo drops it a little).</summary>
        public void SetMusicPitch(float pitch) { if (music != null) music.pitch = pitch; }

        /// <summary>Sparks that drift without spreading much (auras and trails).</summary>
        public void Mote(Vector3 pos, Vector3 velocity, Color color, float size, float life)
        { if (Quiet) return;
            var p = new ParticleSystem.EmitParams { applyShapeToPosition = false, position = pos, velocity = velocity,
                startColor = color, startSize = size, startLifetime = life };
            sparks.Emit(p, 1);
        }

        /// <summary>A burst of glowing sparks flying out from <paramref name="pos"/>.</summary>
        public void Burst(Vector3 pos, Color color, int count, float speed = 2f, float size = 0.12f, float life = 0.5f)
        { if (Quiet) return;
            var p = new ParticleSystem.EmitParams { applyShapeToPosition = false };
            for (int i = 0; i < count; i++)
            {
                float a = (i + Random.value * 0.6f) / count * Mathf.PI * 2f;
                var dir = new Vector3(Mathf.Cos(a), Mathf.Sin(a), Random.Range(-0.3f, 0.3f));
                p.position = pos;
                p.velocity = dir * speed * Random.Range(0.6f, 1.2f);
                p.startColor = Color.Lerp(color, Color.white, Random.value * 0.35f);
                p.startSize = size * Random.Range(0.7f, 1.3f);
                p.startLifetime = life * Random.Range(0.7f, 1.2f);
                sparks.Emit(p, 1);
            }
        }
    }

    /// <summary>Where the last scene's music had got to, so the next scene can pick it up.</summary>
    [NoAutoStaticsCleanup] // it has to survive the scene load
    static partial class MusicCarry
    {
        public static string Track;
        public static float Seconds, At;
    }
}
