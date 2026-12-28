using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 1, part 2: Nyx doesn't fit into the Hollow Tree, so she flies along outside (claude/fix-list-dec-27.md, part B). Holes in the back wall show the sky, and there
    /// she waits, looks in and waves; she also puts her nose into every plug he shoots open. The two of them talk in short bubbles, only while he has nothing to do.
    /// Nothing depends on her being there.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- the holes in the back wall

        /// <summary>x, height of the middle.</summary>
        static readonly Vector2[] Holes = { new Vector2(800f, 340f), new Vector2(2570f, 215f), new Vector2(3700f, 820f), new Vector2(4310f, 140f), new Vector2(6170f, 215f), new Vector2(7810f, 270f), new Vector2(9500f, 270f), new Vector2(10700f, 285f), new Vector2(13290f, 1150f), new Vector2(13660f, 2130f), new Vector2(14110f, 3270f) };
        const float HoleW = 1.75f, HoleH = 2.05f; readonly List<GameObject> holeSkies = new List<GameObject>(); Texture2D outsideTex;
        static float WallDeep(float z, float y) => -6.2f + Mathf.Sin(z * 1.31f) * 0.55f + Mathf.Sin(z * 0.43f + 1f) * 0.9f + 0.35f * Mathf.Sin(y * 0.5f + z);
        /// <summary>Is this piece of the back wall (metres) where a hole is?</summary>
        static bool AtHole(float z0, float z1, float y0, float y1) { foreach (var h in Holes) { float z = h.x / 30f, y = h.y / 30f; if (z1 > z - HoleW - 0.6f && z0 < z + HoleW + 0.6f && y1 > y - HoleH - 0.3f && y0 < y + HoleH + 0.3f) return true; } return false; }
        static bool NearHole(float x, float h, float far) { foreach (var o in Holes) if (Mathf.Abs(o.x - x) < far && Mathf.Abs(o.y - h) < far) return true; return false; }

        void BuildHoles()
        {
            outsideTex = OutsidePicture(); holeSkies.Clear(); for (int k = 0; k < Holes.Length; k++)
            {
                var w = new Wood_(300 + k); float z = Holes[k].x / 30f, y = Holes[k].y / 30f, d0 = WallDeep(z, y); const int N = 22; float Wob(int i) => 1f + 0.10f * Mathf.Sin(i * 2.4f + k) + 0.07f * Mathf.Sin(i * 5.1f + k * 2f);
                Vector3 On(int i, float r, float deep) { i %= N; float a = i * Mathf.PI * 2f / N, q = Wob(i) * r; return new Vector3(deep, y + Mathf.Sin(a) * HoleH * q, z + Mathf.Cos(a) * HoleW * q); }
                Vector3 Far(int i) { i %= N; float a = i * Mathf.PI * 2f / N, c = Mathf.Cos(a), s = Mathf.Sin(a), bz = HoleW + 2.9f, by = HoleH + 4.1f, m = Mathf.Min(bz / Mathf.Max(0.001f, Mathf.Abs(c)), by / Mathf.Max(0.001f, Mathf.Abs(s))); Vector3 p = new Vector3(0f, y + s * m, z + c * m); p.x = WallDeep(p.z, p.y) - 0.12f; return p; }
                for (int i = 0; i < N; i++)
                {
                    Vector3 a = On(i, 1.32f, d0 + 0.1f), b = On(i + 1, 1.32f, d0 + 0.1f), fa = Far(i), fb = Far(i + 1), ma = Vector3.Lerp(a, fa, 0.45f), mb = Vector3.Lerp(b, fb, 0.45f); ma.x = WallDeep(ma.z, ma.y) - 0.05f; mb.x = WallDeep(mb.z, mb.y) - 0.05f;
                    w.Quad(ma, mb, fb, fa, Vector3.right, () => w.R() < 0.5f ? cIn3 : cBark, 0.8f); w.Quad(a, b, mb, ma, Vector3.right, () => w.R() < 0.5f ? cIn3 : cBark, 0.95f);
                    Vector3 ra = On(i, 1.02f, d0 + 0.8f), rb = On(i + 1, 1.02f, d0 + 0.8f); w.Quad(a, b, rb, ra, Vector3.right, () => i % 3 == 0 ? cRing : w.R() < 0.5f ? cRing2 : cIn, 1.9f); Vector3 ia = On(i, 0.98f, d0 - 1.5f), ib = On(i + 1, 0.98f, d0 - 1.5f); Vector3 mid = new Vector3(d0, y, z); w.Quad(ra, rb, ib, ia, mid - (ra + ib) * 0.5f, () => w.R() < 0.5f ? cRing : cRing2, 2.6f);
                }
                WoodPiece("Hole", w); var g = new GameObject("Outside").transform; g.SetParent(sideRoot, false); g.position = SideO + new Vector3(d0 - 6.5f, y, z); var sky = fx.Glow(g, Color.white, 1f); sky.sharedMaterial.mainTexture = outsideTex; if (sky.sharedMaterial.HasProperty("_BaseMap")) sky.sharedMaterial.SetTexture("_BaseMap", outsideTex); sky.transform.localPosition = Vector3.zero; sky.transform.rotation = ToEye; sky.transform.localScale = new Vector3(9f, 10f, 1f); LevelFx.SetGlow(sky, Color.white * 0.95f);
                var shine = fx.Glow(g, new Color(0.75f, 0.85f, 0.9f) * 0.35f, 1f); shine.transform.SetPositionAndRotation(SideO + new Vector3(d0 + 1.2f, y, z), ToEye); shine.transform.localScale = new Vector3(6.4f, 7.2f, 1f); holeSkies.Add(g.gameObject); sideLamps.Add(new Lamp { pos = SideO + new Vector3(d0 + 3.2f, y, z), reach = 8f, color = new Color(0.8f, 0.9f, 1f), power = 0.8f });
            }
        }
        /// <summary>Sky, two clouds and treetops, small and soft.</summary>
        static Texture2D OutsidePicture()
        {
            const int N = 128; var t = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; var px = new Color[N * N];
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float u = x / (N - 1f), v = y / (N - 1f); Color c = Color.Lerp(new Color(0.80f, 0.90f, 0.86f), new Color(0.32f, 0.66f, 0.92f), Mathf.SmoothStep(0f, 1f, (v - 0.25f) * 1.5f)); float Puff(float cx, float cy, float r) => Mathf.Clamp01((r - Mathf.Sqrt((u - cx) * (u - cx) + (v - cy) * (v - cy) * 3.2f)) * 40f); float cloud = Mathf.Max(Puff(0.30f, 0.66f, 0.10f), Mathf.Max(Puff(0.40f, 0.68f, 0.13f), Mathf.Max(Puff(0.50f, 0.66f, 0.09f), Mathf.Max(Puff(0.72f, 0.80f, 0.08f), Puff(0.80f, 0.81f, 0.10f))))); c = Color.Lerp(c, new Color(0.97f, 0.98f, 1f), cloud * 0.9f);
                float far = 0.30f + 0.030f * Mathf.Abs(Mathf.Sin(u * 21f)) + 0.03f * Mathf.Sin(u * 7f), near = 0.20f + 0.05f * Mathf.Abs(Mathf.Sin(u * 13f + 1f)) + 0.03f * Mathf.Sin(u * 5f + 2f); if (v < far) c = new Color(0.36f, 0.62f, 0.45f); if (v < near) c = new Color(0.20f, 0.47f, 0.22f); c.a = 1f; px[y * N + x] = c;
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // ---------------------------------------------------------------- Nyx out there

        Vector3 outNyx; float outBank, outWave, peerT = -1f; int outHole = -1; bool outThere; TrailSideMap.Light lookIn; readonly HashSet<TrailSideMap.Light> looked = new HashSet<TrailSideMap.Light>(); static readonly Vector3 HoleDir = new Vector3(0.62f, -0.78f, 0f);
        void ResetOutside() { outHole = -1; outThere = false; lookIn = null; peerT = -1f; looked.Clear(); foreach (var l in sm.lights) if (l.open) looked.Add(l); chat = null; chatRest = 0f; }
        bool InPicture(int i) { Vector3 v = cam.WorldToViewportPoint(SW(Holes[i].x, Holes[i].y)); return v.x > 0.14f && v.x < 0.86f && v.y > 0.1f && v.y < 0.88f; }
        /// <summary>Where she looks in right now (for her bubble), or null.</summary>
        Vector3? NyxSeen => gloomOn ? nyxBack ? nyxView.position + Vector3.up * 1.2f : (Vector3?)null : lookIn != null && peerT > 0.5f && peerT < 5f ? SW(lookIn.x, lookIn.h - 30f) : outThere && outHole >= 0 && InPicture(outHole) ? SW(Holes[outHole].x, Holes[outHole].y - 82f) : (Vector3?)null;

        void StepOutside(float dt)
        {
            for (int i = 0; i < holeSkies.Count; i++) { bool on = Mathf.Abs(Holes[i].x - SX) < 900f && Mathf.Abs(Holes[i].y - SH) < 800f; if (holeSkies[i].activeSelf != on) holeSkies[i].SetActive(on); }
            // Near a hole there is more light in the air, so the outside can be seen.
            float near = 0f; foreach (var h in Holes) near = Mathf.Max(near, 1f - Mathf.InverseLerp(260f, 620f, Mathf.Max(Mathf.Abs(h.x - SX), Mathf.Abs(h.y - SH)))); RealmLight.Fog(Mathf.Lerp(31.5f, 36.5f, near), Mathf.Lerp(43f, 56f, near)); if (film != null) return; if (queen != Queen_.None) { nyxView.gameObject.SetActive(false); return; }
            // A plug that was just shot open: her nose comes in.
            if (lookIn == null) foreach (var l in sm.lights) if (l.open && !l.always && !l.boss && !looked.Contains(l)) { looked.Add(l); if (Mathf.Abs(l.x - SX) < 700f) { lookIn = l; peerT = 0f; outThere = false; } break; }
            nyxView.localScale = Vector3.one; nyxView.gameObject.SetActive(true); if (lookIn != null)
            {
                peerT += dt; float k = S(0.7f, 1.3f, peerT) * (1f - S(4.3f, 5f, peerT)); Vector3 hole = SW(lookIn.x, lookIn.h - 6f, 0.5f); nyxView.SetPositionAndRotation(hole - HoleDir * Mathf.Lerp(4.2f, 0.3f, k), Quaternion.LookRotation(HoleDir, new Vector3(0.78f, 0.62f, 0f)) * Quaternion.Euler(0f, 9f * Mathf.Sin(peerT * 2.2f) * k, 5f * Mathf.Sin(peerT * 3.1f))); nyxRig?.Play("Hover", 0.2f, 0.6f); if (peerT > 1.2f && peerT - dt <= 1.2f) { nyxRig?.Face("Happy", 2f); fx.Play("Moth", 0.3f, 0.1f); fx.Burst(hole, new Color(0.8f, 0.55f, 0.3f), 8, 2f, 0.2f, 0.5f); } if (peerT > 5f) { lookIn = null; outHole = -1; } return;
            }
            int want = -1; float best = 430f; for (int i = 0; i < Holes.Length; i++) { float d = Mathf.Max(Mathf.Abs(Holes[i].x - SX - (sf.Face > 0 ? 60f : -60f)), Mathf.Abs(Holes[i].y - SH) * 0.8f); if (d < best) { best = d; want = i; } }
            Vector3 At(int i) { float z = Holes[i].x / 30f, y = Holes[i].y / 30f; return SideO + new Vector3(WallDeep(z, y) - 2.0f, y - 0.1f, z); }
            if (want != outHole) { if (want >= 0) { Vector3 to = At(want); if (outHole < 0 || (outNyx - to).sqrMagnitude > 900f) outNyx = to + new Vector3(-0.6f, 0.6f, SX < Holes[want].x ? -9f : 9f); } outHole = want; outThere = false; outWave = -1f; }
            Vector3 goal = outHole >= 0 ? At(outHole) : outNyx + Vector3.forward * 12f * dt * 20f; float gap = goal.z - outNyx.z, step = 8.5f * dt; bool there = outHole >= 0 && Mathf.Abs(gap) < 0.12f; outNyx = new Vector3(goal.x, Mathf.Lerp(outNyx.y, goal.y, 1f - Mathf.Exp(-3f * dt)), Mathf.MoveTowards(outNyx.z, goal.z, outHole >= 0 ? Mathf.Min(step, Mathf.Max(0.6f * dt, Mathf.Abs(gap) * 4f * dt)) : step));
            if (outHole < 0 && outNyx.z > SX / 30f + 40f) outNyx.z = SX / 30f + 40f; if (there && !outThere) { outThere = true; outWave = 0f; nyxRig?.Face("Happy", 1.6f); } if (outWave >= 0f) outWave += dt; if (outWave > 7f) { outWave = 0f; nyxRig?.Face("Happy", 1.2f); }
            // Coming along she is seen from the side; there she turns to the hole, comes close, and waves with her whole body.
            float turn = outHole < 0 ? 0f : Mathf.Clamp01(1f - Mathf.Abs(gap) / 1.6f), wave = outWave >= 0.5f && outWave < 2.3f ? Mathf.Sin((outWave - 0.5f) * 10.5f) * 17f : 0f; outBank = Mathf.Lerp(outBank, wave, 1f - Mathf.Exp(-14f * dt)); float t = Time.time; Vector3 at = outNyx + new Vector3(0.75f * turn, 0.12f * Mathf.Sin(t * 2.2f), 0f), eye = cam.transform.position; Quaternion side = Quaternion.LookRotation(gap >= 0f ? Vector3.forward : Vector3.back), inward = Quaternion.LookRotation(new Vector3(1f, -0.10f, Mathf.Clamp((SX / 30f - (at.z - SideO.z)) * 0.10f, -0.5f, 0.5f)));
            nyxView.localScale = Vector3.one * 1.7f; nyxView.SetPositionAndRotation(at, Quaternion.Slerp(side, inward, turn) * Quaternion.Euler(0f, 0f, outBank)); nyxRig?.Play(turn > 0.5f ? "Hover" : "Fly", 0.2f, 1.2f);
        }

        // ---------------------------------------------------------------- what they say

        class Chat_ { public int bit; public string[] lines; public System.Func<bool> when; } List<Chat_> chats; Chat_ chat; int chatLine; float chatT, chatLong, chatRest, chatWait;
        /// <summary>Nothing to jump, nothing to fight.</summary>
        bool SideCalm { get { if (gloomOn) return GloomCalm; if (!sf.OnGround || sf.Carry > 0f || sf.SwingOn != null || sideDark > 0.05f || film != null || inBlack != null || peekT > 0f || queen != Queen_.None || rush.Count > 0 || swarmGo && lanternLit < 3 && SH - swarmH < 280f) return false; foreach (var s in sideFoes) if (!s.fled && beasts.Contains(s.b) && s.stun <= 0f && Mathf.Abs(s.x - SX) < 320f && Mathf.Abs(s.h - SH) < 240f) return false; return true; } }
        void SetUpChats()
        {
            bool In(float a, float b, float low = -100f, float high = 9999f) => SX > a && SX < b && SH > low && SH < high; bool Soldier() { foreach (var f in sm.foes) if (f.kind == TrailSideMap.Kind.Soldier && f.x - SX > 325f && f.x - SX < 640f && Mathf.Abs(f.h - SH) < 70f) return true; return false; }
            chats = new List<Chat_>
            {
                new Chat_ { bit = 40, when = () => In(230f, 1000f), lines = new[] { "FIt's dark. It smells like old soup.", "NIt's sunny out here. I'm getting a tan." } },
                new Chat_ { bit = 41, when = () => In(1560f, 2230f, -10f, 60f), lines = new[] { "FTermites. They're eating the whole tree!", "NTell them to chew with their mouths closed. I can hear it from here." } },
                new Chat_ { bit = 42, when = () => outThere && outHole >= 1 && InPicture(outHole), lines = new[] { "NHi!", "FHow are you keeping up?", "NI have wings. How are YOU keeping up?" } },
                new Chat_ { bit = 43, when = () => In(3000f, 9000f) && Soldier(), lines = new[] { "FThis one's huge.", "NHuge like a frog or huge like RUN?", "F...Yes." } },
                new Chat_ { bit = 44, when = () => In(8725f, 9420f), lines = new[] { "FI just swung on spider silk.", "NYou know where that comes out of a spider, right?", "FDon't." } },
                new Chat_ { bit = 45, when = () => In(9180f, 10100f), lines = new[] { "FThere's a giant acorn.", "NThere's a squirrel out here crying. I think it's his." } },
                new Chat_ { bit = 46, when = () => peckT > 3.2f && peckT < 40f && In(10600f, 11060f) && PeckSeen, lines = new[] { "NSome bird just put his whole head in the tree.", "F...He looks so proud of that hole." } },
                new Chat_ { bit = 47, when = () => In(11150f, 11400f), lines = new[] { "FA lot of eyes in here.", "NNice eyes or bad eyes?", "FHungry eyes.", "NStay in the light. I'm serious." } },
                new Chat_ { bit = 48, when = () => lanternLit < 3 && (In(13400f, 13560f, 1000f, 1030f) || In(13400f, 13560f, 1940f, 1970f) || In(13480f, 13640f, 2840f, 2870f)), lines = new[] { "NThe whole tree is shaking. Is that you?", "FI wish it was me!" } },
                new Chat_ { bit = 49, when = () => In(13970f, 14230f, 3040f), lines = new[] { "FI think this is somebody's bedroom.", "NThen knock." } },
            };
        }
        void StepChat(float dt)
        {
            if (chats == null) { if (gloomOn) GloomChats(); else SetUpChats(); } if (chat != null)
            {
                chatT += dt; if (chatT < chatLong) return; if (chatLine + 1 >= chat.lines.Length) { chat = null; chatRest = 20f; return; } if (!SideCalm) { chatWait += dt; if (chatWait > 3f) { chat = null; chatRest = 20f; } return; } chatLine++; SayLine(); return;
            }
            if (chatRest > 0f) { chatRest -= dt; return; } if (!SideCalm || Talking) return; foreach (var c in chats) if ((toldBits & 1L << c.bit) == 0 && c.when()) { TellOnce(c.bit); chat = c; chatLine = 0; SayLine(); return; }
        }
        void SayLine() { string s = chat.lines[chatLine]; bool her = s[0] == 'N'; chatT = chatWait = 0f; chatLong = Mathf.Max(1.9f, 1.2f + s.Length * 0.05f); fx.Play(her ? "Moth" : "Pop", 0.35f, 0.15f); if (her) nyxRig?.Face("Happy", 1.2f); }

        /// <summary>A small bubble with a tail: his over his head, hers at the hole she looks through, or at the top of the picture when she can't be seen.</summary>
        void ChatHud(float w, float h)
        {
            if (chat == null || chatT >= chatLong) return; string s = chat.lines[chatLine]; bool her = s[0] == 'N'; s = s.Substring(1); note.fontSize = 15; float most = Mathf.Min(230f, w * 0.62f), tw = Mathf.Min(most, note.CalcSize(new GUIContent(s)).x + 2f); if (tw >= most - 1f) tw = most; float th = note.CalcHeight(new GUIContent(s), tw), a = Mathf.Clamp01(Mathf.Min(chatT, chatLong - chatT) * 7f);
            Vector2 Screen_(Vector3 p) { Vector3 v = cam.WorldToScreenPoint(p); return new Vector2(v.x / UiScale, h - v.y / UiScale); } bool seen = NyxSeen.HasValue; Vector2 tail = her ? seen ? Screen_(NyxSeen.Value) : new Vector2(w * 0.5f, Top + 96f) : Screen_(SW(SX, SH + 78f)); float bw = tw + 24f, bh = th + 18f, top = Top + 104f; bool below = her; if (her && seen && tail.y + bh + 16f > Screen_(SW(SX, SH + 62f)).y) { below = false; tail = Screen_(NyxSeen.Value + Vector3.up * 5.4f); if (lookIn != null) { below = true; tail.y = top; } } float x = Mathf.Clamp(tail.x - bw * 0.5f, 10f, w - bw - 10f), y = below ? Mathf.Max(top, tail.y + 12f) : Mathf.Max(top, tail.y - bh - 12f), tx = Mathf.Clamp(tail.x, x + 18f, x + bw - 18f);
            Color c = her ? new Color(0.62f, 0.42f, 0.95f, a) : new Color(0.2f, 0.62f, 0.36f, a), paper = new Color(0.98f, 0.98f, 0.94f, 0.97f * a); for (int i = 0; i < 6; i++) { float q = 12f - i * 2f; GUI.DrawTexture(new Rect(tx - q * 0.5f, below ? y - i * 2f - 2f : y + bh + i * 2f, q, 2.4f), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f); }
            Box(new Rect(x - 2f, y - 2f, bw + 4f, bh + 4f), c, 15f); Box(new Rect(x, y, bw, bh), paper, 13f); Plain(new Rect(x + 12f, y + 9f, tw + 2f, th + 2f), s, note, new Color(0.08f, 0.12f, 0.16f, a));
            if (her && !seen) { words.fontSize = 12; words.alignment = TextAnchor.MiddleCenter; words.wordWrap = false; Box(new Rect(x + 8f, y - 15f, 92f, 19f), c, 9f); Plain(new Rect(x + 8f, y - 15f, 92f, 19f), gloomOn ? "Nyx, far off" : "Nyx, outside", words, new Color(1f, 1f, 1f, a)); words.wordWrap = true; }
        }
    }
}
