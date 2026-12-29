using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The TALK button (claude/fix-list-dec-28.md, number 3): next to a talking plant or one of the forest folk, every press plays what they say from the start, as often as you like.
    /// The first plant anybody ever meets gets a small moment of its own: Nyx flies over and listens. And a speech bubble floats over every plant: bright = something new, pale = heard.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- change these
        /// <summary>How near (metres) the button comes up: plants, trees, folk. From how far the bubbles are seen.</summary>
        const float TalkNear = 5f, TalkNearTree = 6.5f, TalkNearFolk = 3.4f, BubbleFar = 42f;
        /// <summary>What Flex says to Nyx's "Shh!", and what she answers; one row for each plant.</summary>
        static readonly string[,] FirstPlant =
        {
            { "It's a stump.", "It's a grumpy stump." }, { "It's a bush.", "It's a bush with news." }, { "They're mushrooms.", "They're very polite mushrooms." }, { "It's a flower.", "It's a sleepy flower." }, { "It's a bush.", "It's a nosy bush." }, { "It's a tree.", "It's a windy old tree." },
            { "It's a tree.", "It's a very slow tree." }, { "It's a bush.", "It's a shy bush." }, { "It's a flower.", "It's a proud flower." }, { "It's a tree.", "It's a very old tree." }, { "It's a flower.", "It's a funny flower." },
        };
        // ----------------------------------------------------------------

        string thingName; System.Action thingDo; Talker listenTo; Texture2D bubblePic;
        bool ThingShown => thingDo != null && place == Place.Out && mode == Mode.Walk && !paused && glance <= 0f && scene <= 0f && teach == null;
        Rect ThingBox => Wide ? new Rect(W * 0.5f + 58f, H * 0.66f - 56f, 112f, 46f) : new Rect(W - 124f, H * 0.63f - 62f, 112f, 46f);
        static float NearOf(Talker t) => t.i == 5 || t.i == 6 || t.i == OldTree ? TalkNearTree : TalkNear;

        /// <summary>Says all its lines, from the start. The first time ever Nyx has to explain it to Flex.</summary>
        void PlantTalks(Talker t)
        {
            Hush(); t.busy = true; if (t.i == OldTree && OldTreeSleeps(t, !Night)) return; bool meet = !save.plantMet; int from = 0; var lines = Clues[t.i].lines;
            if (meet) { save.plantMet = true; listenTo = t; Say("Nyx", t.i == 2 ? "Shh! They're talking." : "Shh! It's talking."); Say("Flex", FirstPlant[t.i, 0]); Say("Nyx", FirstPlant[t.i, 1]); if (lines[0].StartsWith("Nyx|Shh")) from = 1; GameState.MarkDirty(); }
            for (int i = from; i < lines.Length; i++) { int k = lines[i].IndexOf('|'); Say(lines[i].Substring(0, k), lines[i].Substring(k + 1)); }
            if (Knows(t.i)) return; save.clues |= Bit(t.i); fx.Play("Chime", 0.6f); Toast(Clues[t.i].goal >= 0 ? "New clue. See the pause screen" : "Not a clue"); GameState.MarkDirty();
        }
        /// <summary>One of the forest folk: the next of their stories, all of it; then round again.</summary>
        void PersonTalks(Person p) { Hush(); p.told = true; var lines = FolkLines[p.who]; foreach (var l in FolkTalk[lines[p.line++ % lines.Length]]) { int k = l.IndexOf('|'); Say(l.Substring(0, k), l.Substring(k + 1)); } }

        /// <summary>Close beside the plant, a little to the left of the picture, one ear on it.</summary>
        Vector3 ListenSpot() { Vector3 to = listenTo.pos - walk.Position; to.y = 0f; to = to.sqrMagnitude > 0.01f ? to.normalized : Vector3.forward; Vector3 side = Vector3.Cross(Vector3.up, to); return listenTo.pos - side * 2.5f - to * 0.4f + Vector3.up * (1.75f + 0.12f * Mathf.Sin(Time.time * 2.1f)); }
        /// <summary>Who is near enough to talk to, and the button.</summary>
        void StepThing(Vector3 me)
        {
            thingDo = null; if (listenTo != null && (!Talking || Vector3.Distance(listenTo.pos, me) > 14f || mode != Mode.Walk)) listenTo = null; if (mode != Mode.Walk || fightT > 0f || drop == DropState.Warn || drop == DropState.Fight || Racing || Seated) return;
            float best = 1f; foreach (var t in talkers) { float d = Vector3.Distance(t.pos, me) / NearOf(t); if (d < best) { best = d; var k = t; thingName = Clues[t.i].who; thingDo = () => PlantTalks(k); } }
            if (save.folkFriend && !hiding) foreach (var p in folk) if (p.root.gameObject.activeSelf) { float d = Vector3.Distance(p.pos, me) / TalkNearFolk; if (d < best) { best = d; var k = p; thingName = FolkNames[p.who]; thingDo = () => PersonTalks(k); } }
            if (thingDo != null && ThingShown && input.ThingPressed) { fx.Play("Pop", 0.5f); thingDo(); }
        }
        void ThingHud()
        {
            if (!ThingShown) return; var r = ThingBox; words.fontSize = 13; words.alignment = TextAnchor.MiddleCenter; words.wordWrap = false; float nw = words.CalcSize(new GUIContent(thingName)).x + 20f, cx = Mathf.Min(r.center.x, W - 8f - nw * 0.5f); Box(new Rect(cx - nw * 0.5f, r.y - 26f, nw, 22f), new Color(0.05f, 0.08f, 0.1f, 0.72f), 11f); Plain(new Rect(cx - nw * 0.5f, r.y - 26f, nw, 22f), thingName, words, Color.white); words.wordWrap = true;
            Box(new Rect(r.x - 2f, r.y - 2f, r.width + 4f, r.height + 4f), new Color(1f, 1f, 1f, 0.92f), 25f); Box(r, new Color(0.42f, 0.30f, 0.82f, 0.97f), 23f); GUI.color = Color.white; GUI.DrawTexture(new Rect(r.x + 11f, r.y + 11f, 26f, 26f), BubblePic()); button.fontSize = 17; Label(new Rect(r.x + 38f, r.y, r.width - 44f, r.height), "TALK", button, Color.white);
        }

        // ---------------------------------------------------------------- the bubbles over them

        Texture2D BubblePic()
        {
            if (bubblePic != null) return bubblePic; const int N = 64; bubblePic = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float u = (x - 31.5f) / 31.5f, v = (y - 31.5f) / 31.5f, w = v - 0.16f; float Body(float grow) { float e = Mathf.Sqrt(u * u / (0.90f * 0.90f) + w * w / (0.66f * 0.66f)); float body = (1f - e) * 0.7f + grow; float tail = Mathf.Min(Mathf.Min(v + 0.92f, -0.25f - v), 0.24f * (v + 0.95f) / 0.7f + 0.04f - Mathf.Abs(u + 0.22f - 0.20f * (v + 0.4f))) + grow; return Mathf.Clamp01(Mathf.Max(body, tail) * 22f); }
                float rim = Body(0f), fill = Body(-0.085f), dot = 0f; for (int i = -1; i <= 1; i++) { float dx = u - i * 0.40f, d = Mathf.Sqrt(dx * dx + w * w); dot = Mathf.Max(dot, Mathf.Clamp01((0.125f - d) * 26f)); } float g = Mathf.Lerp(0.18f, 1f, fill); g = Mathf.Lerp(g, 0.22f, dot * fill); bubblePic.SetPixel(x, y, new Color(g, g, g, rim));
            }
            bubblePic.Apply(); return bubblePic;
        }
        /// <summary>True if the bubble is on the screen, so no arrow is needed.</summary>
        bool TalkBubble(Talker t, float d, float w, float h)
        {
            if (d > BubbleFar || t.busy && Talking && !Knows(t.i)) return false; Vector3 v = cam.WorldToViewportPoint(t.pos + Vector3.up * ((NearOf(t) > TalkNear ? 9.2f : t.i == 3 || t.i == 8 || t.i == 10 ? 3.5f : 2.35f) + 0.10f * Mathf.Sin(Time.time * 2.2f + t.i))); if (v.z < 0.5f || v.x < 0.04f || v.x > 0.96f || v.y < 0.3f || v.y > 0.9f) return false;
            bool fresh = !Knows(t.i); float s = Mathf.Lerp(46f, 24f, Mathf.Clamp01((d - 4f) / 30f)) * (fresh ? 1f + 0.06f * Mathf.Sin(Time.time * 4f) : 0.85f), a = Mathf.Clamp01((BubbleFar - d) / 6f); GUI.color = fresh ? new Color(1f, 0.95f, 0.55f, a) : new Color(0.86f, 0.89f, 0.92f, a * 0.55f); GUI.DrawTexture(new Rect(v.x * w - s * 0.5f, (1f - v.y) * h - s, s, s), BubblePic()); GUI.color = Color.white; return true;
        }
    }
}
