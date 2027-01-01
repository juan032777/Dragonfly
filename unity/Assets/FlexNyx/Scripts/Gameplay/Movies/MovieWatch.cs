using System.Collections;
using UnityEngine;

namespace FlexNyx.Gameplay.Movies
{
    /// <summary>The story movies under "Movies" on the start screen: one after the other, with the slider. The moments the player plays go by themselves.</summary>
    public partial class MoviePlayer : IMovieScreen
    {
        public float At => t; public float Long => d != null ? d.end : 1f;
        IEnumerator Watch()
        {
            while (MovieNight.On)
            {
                black = 1f; playing = false; now = 0; list = new[] { MovieNight.Now.film }; d = null; yield return Load(list[0]); if (!MovieNight.On) yield break;
                if (d != null) { Open(list[0]); MovieNight.Screen_ = this; while (playing) yield return null; } MovieNight.Screen_ = null; if (!MovieNight.Next()) yield break;
            }
        }
        public void Seek(float to)
        {
            if (!playing || d == null) return; t = Mathf.Clamp(to, 0f, d.end - 0.1f); foreach (var v in voices) v.Stop(); SongOpen(name_); while (ringAt < rings.Count && rings[ringAt].at < t) ringAt++; while (tapAt < taps.Count && taps[tapAt].at < t) taps[tapAt++].hit = Time.time - 9f;
            if (sound.clip == null) return; if (!sound.isPlaying) sound.Play(); sound.time = Mathf.Clamp(t, 0f, sound.clip.length - 0.1f);
        }
    }
}
