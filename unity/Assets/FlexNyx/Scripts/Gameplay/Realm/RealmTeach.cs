using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The tutorial (claude/fix-list-dec-27.md, E2): a box with one short sentence and an arrow to the button it means. The game stands still while a box is open, the rest of
    /// the picture is darker, a tap goes on. At most three in a row, each lesson once for a save; all of them can be read again under Pause, "How to play".
    /// </summary>
    public partial class RealmLevel
    {
        class Lesson { public string name; public (string touch, string pad, System.Func<Vector2> at, System.Func<float> r)[] steps; public System.Func<bool> when; }
        List<Lesson> lessons; Lesson teach; int teachStep; float teachT, teachRest = 1.2f; bool howOpen; int howPage;
        void SetUpTeach()
        {
            // People who already know the game (saves from before) only hear about what is new: the gold form.
            if (save.taught == 0 && (save.welcomed || save.awake || save.trail != 0 || save.runTime > 240f)) save.taught = 255; System.Func<float> R(float r) => () => r; bool Foot() => mode == Mode.Walk && ride == null && gunner == null && !sideOn && (place == Place.Out || place == Place.Trail || place == Place.Beach);
            lessons = new List<Lesson>
            {
                new Lesson { name = "First steps", when = () => Foot() && playT > 1.6f && walk.OnGround, steps = new (string, string, System.Func<Vector2>, System.Func<float>)[] { ("Move with your left thumb.", "Move with the left stick.", () => StickHome, R(60f)), ("Drag here to look around.", "Look around with the right stick.", () => new Vector2(W * 0.72f, H * 0.44f), R(52f)), ("Tap JUMP. Tap it again in the air to jump higher.", "Press A to jump. Press it again in the air to jump higher.", () => MainAt, R(SmallR)) } },
                new Lesson { name = "Flying", when = () => mode == Mode.Fly && modeT > 0.9f && ride == null && !BirdHas && calmT <= 0f && !JarOn, steps = new (string, string, System.Func<Vector2>, System.Func<float>)[] { ("The same joystick steers Nyx: left, right, up and down.", "The left stick steers Nyx: left, right, up and down.", () => StickHome, R(60f)), ("Hold BOOST to go faster.", "Hold A to go faster.", () => MainAt, R(SmallR)), ("Fly low, then tap LAND to get off.", "Fly low, then press Y to get off.", () => ActionAt, R(SmallR)) } },
                new Lesson { name = "Calling Nyx", when = () => Foot() && place == Place.Out && walk.OnGround && playT > 24f && Taught(0) && ActionShown, steps = new (string, string, System.Func<Vector2>, System.Func<float>)[] { ("Tap FLY and Nyx comes to get you, any time.", "Press Y and Nyx comes to get you, any time.", () => ActionAt, R(SmallR)) } },
                new Lesson { name = "Fighting", when = () => (mode == Mode.Walk || mode == Mode.Fly) && !Seated && !sideOn && NearGrey(mode == Mode.Fly ? 60f : 40f) != null, steps = new (string, string, System.Func<Vector2>, System.Func<float>)[] { ("Hold FIRE to shoot.", "Hold the right trigger to shoot.", () => FireAt, R(FireR)), ("Turn toward an alien. Flex aims by himself.", "Turn toward an alien. Flex aims by himself.", () => GreySpot(), R(44f)), ("These are your hearts. Aliens glow before they shoot: step aside!", "These are your hearts. Aliens glow before they shoot: step aside!", () => new Vector2(14f + maxHearts * 16.5f, HeartsY + 17f), () => Mathf.Max(34f, maxHearts * 17f)) } },
                new Lesson { name = "Guns", when = () => arms.HasGun && !Seated && !sideOn, steps = new (string, string, System.Func<Vector2>, System.Func<float>)[] { ("Tap here for the next gun. Hold it to pick one.", "Press RB for the next gun. Hold it to pick one.", () => GunAt, R(GunR)) } },
                new Lesson { name = "Swapping", when = () => swapFor != null && !Seated, steps = new (string, string, System.Func<Vector2>, System.Func<float>)[] { ("Both your hands are full. SWAP takes this gun and leaves the other.", "Both your hands are full. D-pad up takes this gun and leaves the other.", () => SwapAt, R(33f)) } },
                new Lesson { name = "Tractor Beam", when = () => save.beam && BeamShown && !Seated, steps = new (string, string, System.Func<Vector2>, System.Func<float>)[] { ("BEAM lifts heavy things. Tap it again to throw them.", "The left trigger lifts heavy things. Press it again to throw them.", () => BeamAt, R(34f)) } },
                new Lesson { name = "Your bag", when = () => Foot() && Taught(4) && Taught(3) && walk.OnGround && teachRest < -25f, steps = new (string, string, System.Func<Vector2>, System.Func<float>)[] { ("Everything you find is in your bag.", "Everything you find is in your bag. Press Start, then Bag.", () => BagAt, R(24f)) } },
                new Lesson { name = "Nyx's gold form", when = () => Soul_.Full && ItemShown && !Golden, steps = new (string, string, System.Func<Vector2>, System.Func<float>)[] { ("The bar is full! Tap here and Nyx turns gold.", "The bar is full! Tap the gold button and Nyx turns gold.", () => ItemAt, R(30f)), ("Then hold it, and she breathes fire.", "Then hold it, and she breathes fire.", () => ItemAt, R(30f)) } },
                new Lesson { name = "The Spin", when = () => place == Place.Out && (GameState.Data.moves & SpinTold) != 0 && spinShow <= 0f && !Seated, steps = new (string, string, System.Func<Vector2>, System.Func<float>)[] { ("On Nyx, flick the joystick twice to the same side, fast. She spins!", "On Nyx, press D-pad left or right. Or flick the left stick twice to one side. She spins!", () => StickHome, R(60f)), ("Nothing hurts her while she spins, and alien shots bounce off.", "Nothing hurts her while she spins, and alien shots bounce off.", () => StickHome, R(60f)) } },
                new Lesson { name = "", when = () => false, steps = new (string, string, System.Func<Vector2>, System.Func<float>)[0] },      // was the gun stones; its place stays, so older saves keep the lessons after it
                new Lesson { name = "Stopping in the air", when = () => CanStop && modeT > 1.2f && Taught(1) && !JarOn, steps = new (string, string, System.Func<Vector2>, System.Func<float>)[] { ("Tap STOP and Nyx hovers. Look around, or shoot. GO flies on.", "Press B and Nyx hovers. Look around, or shoot. B again flies on.", () => StopAt, R(SmallR)) } },
                new Lesson { name = "Turbo", when = () => CanTurbo && Foot() && playT > 14f && walk.OnGround && walk.Velocity.magnitude > 4f && Taught(0) && fightT <= 0f, steps = new (string, string, System.Func<Vector2>, System.Func<float>)[] { ("Hold TURBO and Flex sprints. Slide your thumb onto JUMP for a long jump.", "Click the left stick and Flex sprints. JUMP out of it goes farther.", () => TurboAt, R(TurboR)) } },
                new Lesson { name = "The scope", when = () => ScopeShown && !scopeOn && Foot() && fightT <= 0f && Taught(4), steps = new (string, string, System.Func<Vector2>, System.Func<float>)[] { ("SCOPE looks far away. Drag to look around. FIRE shoots one exact shot.", "Click the right stick to look far away. RT shoots one exact shot.", () => ScopeAt, R(29f)) } },
            };
        }
        bool Taught(int i) => (save.taught & 1 << i) != 0;
        Grey NearGrey(float far) { Grey best = null; foreach (var g in greys.all) if (g.Alive) { float d = Vector3.Distance(g.pos, Me); if (d < far) { far = d; best = g; } } return best; }
        Vector2 GreySpot() { var g = NearGrey(90f); if (g == null) return new Vector2(W * 0.5f, H * 0.42f); Vector3 v = cam.WorldToViewportPoint(g.Chest); return v.z > 0f && v.x > 0.08f && v.x < 0.92f && v.y > 0.35f && v.y < 0.8f ? new Vector2(v.x * W, (1f - v.y) * H) : new Vector2(W * 0.5f, H * 0.42f); }

        /// <summary>Looks whether something new is worth a word right now.</summary>
        void StepTeach(float dt)
        {
            teachRest -= dt; if (teachRest > 0f || lessons == null || save.taught == (1 << lessons.Count) - 1) return; bool quiet = waveS == Wave_.No && !Talking && glance <= 0f && scene <= 0f && film == null && !Racing && !BirdFights && toastT < 2f; for (int i = 0; i < lessons.Count; i++)
            {
                if (Taught(i) || i > 0 && !Taught(0) && mode == Mode.Walk || !quiet || i != 3 && i != 5 && fightT > 0f || !lessons[i].when()) continue; save.taught |= 1 << i; GameState.MarkDirty(); teach = lessons[i]; teachStep = 0; teachT = 0f; tipT = 0f; fx.Play("Chime", 0.4f); return;
            }
        }
        /// <summary>Runs while a box is open, everything else stands still.</summary>
        void StepLesson() { if (teach == null) return; teachT += Time.unscaledDeltaTime; if (teachT > 0.5f && input.MainPressed && input.OnPad || (bot || trailAuto) && teachT > 0.4f) NextLesson(); }
        void NextLesson() { if (teach == null || teachT < 0.5f && !bot && !trailAuto) return; fx.Play("Pop", 0.35f); teachT = 0f; if (++teachStep >= teach.steps.Length) { teach = null; teachRest = 1.5f; safeT = Mathf.Max(safeT, 0.8f); } }

        Texture2D holeTex, arrowTex;
        void TeachHud(float w, float h)
        {
            if (teach == null) return; var s = teach.steps[teachStep]; Vector2 at = s.at(); float r = s.r(), a = Mathf.Clamp01(teachT * 5f), beat = 3f * Mathf.Sin(Time.unscaledTime * 5f), big_ = r + 9f; if (holeTex == null) { holeTex = new Texture2D(96, 96, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; for (int y = 0; y < 96; y++) for (int x = 0; x < 96; x++) holeTex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Sqrt((x - 47.5f) * (x - 47.5f) + (y - 47.5f) * (y - 47.5f)) - 45.5f))); holeTex.Apply(); }
            // Darker everywhere but round the thing itself.
            var hole = new Rect(at.x - big_, at.y - big_, big_ * 2f, big_ * 2f); GUI.color = new Color(0.01f, 0.03f, 0.07f, 0.68f * a); void Dark(float x0, float y0, float x1, float y1) { if (x1 > x0 && y1 > y0) GUI.DrawTexture(new Rect(x0, y0, x1 - x0, y1 - y0), Texture2D.whiteTexture); } Dark(0f, 0f, w, hole.y); Dark(0f, hole.yMax, w, h); Dark(0f, hole.y, hole.x, hole.yMax); Dark(hole.xMax, hole.y, w, hole.yMax); GUI.DrawTexture(hole, holeTex); GUI.color = Color.white;
            TouchHud.Disc(at.x, at.y, big_ + 1f + beat, new Color(1f, 0.86f, 0.35f, 0.16f), new Color(1f, 0.86f, 0.35f, 1f)); TouchHud.Disc(at.x, at.y, big_ + 7f + beat * 2f, Color.clear, new Color(1f, 0.86f, 0.35f, 0.4f));
            // The box, toward the middle of the screen, and the arrow from it to the button.
            string text = input.OnPad ? s.pad : s.touch; note.fontSize = 19; float bw = Mathf.Min(w - 40f, 330f), th = note.CalcHeight(new GUIContent(text), bw - 36f), bh = th + 58f; bool up = at.y > h * 0.5f; float bx = Mathf.Clamp(at.x - bw * 0.5f, 20f, w - bw - 20f), by = up ? Mathf.Max(Top + 70f, at.y - big_ - 74f - bh) : at.y + big_ + 74f; if (by + bh > h - 20f) by = h - 20f - bh;
            Vector2 a0 = new Vector2(Mathf.Clamp(at.x, bx + 40f, bx + bw - 40f), up ? by + bh : by), a1 = at + (a0 - at).normalized * (big_ + 8f + Mathf.Abs(beat)), d = a1 - a0; float len = d.magnitude; if (len > 20f)
            {
                if (arrowTex == null) { arrowTex = new Texture2D(64, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) { float half = 30f * (1f - x / 63f), q = half - Mathf.Abs(y - 31.5f); arrowTex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(q))); } arrowTex.Apply(); }
                var m = GUI.matrix; GUIUtility.RotateAroundPivot(Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg, a0 * UiScale); GUI.color = new Color(1f, 0.86f, 0.35f, a); GUI.DrawTexture(new Rect(a0.x - 4f, a0.y - 3.5f, len - 18f, 7f), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(a0.x + len - 26f, a0.y - 14f, 28f, 28f), arrowTex); GUI.matrix = m; GUI.color = Color.white;
            }
            Box(new Rect(bx - 3f, by - 3f, bw + 6f, bh + 6f), new Color(1f, 0.86f, 0.35f, a), 19f); Box(new Rect(bx, by, bw, bh), new Color(0.07f, 0.13f, 0.21f, a), 16f); Plain(new Rect(bx + 18f, by + 15f, bw - 34f, th + 4f), text, note, new Color(1f, 1f, 1f, a)); words.fontSize = 13; words.alignment = TextAnchor.LowerRight; Plain(new Rect(bx + 18f, by + bh - 30f, bw - 34f, 20f), input.OnPad ? "Press A" : "Tap", words, new Color(1f, 0.86f, 0.35f, a * (0.65f + 0.35f * Mathf.Sin(Time.unscaledTime * 4f)))); if (teach.steps.Length > 1) { words.alignment = TextAnchor.LowerLeft; Plain(new Rect(bx + 18f, by + bh - 30f, 80f, 20f), $"{teachStep + 1} of {teach.steps.Length}", words, new Color(0.7f, 0.8f, 0.9f, a)); } words.alignment = TextAnchor.UpperLeft;
            if (Tap(new Rect(0f, 0f, w, h))) NextLesson();
        }

        /// <summary>Pause, "How to play": every sentence again.</summary>
        void HowPage(float x, float y, float w, float h)
        {
            var all = new List<(string head, string text)>(); foreach (var l in lessons) { if (l.name == "" || l.name == "The Spin" && !HasSpin) continue; string t = ""; foreach (var s in l.steps) t += (t == "" ? "" : "\n") + (input.OnPad ? s.pad : s.touch).Replace("Drag here", "Drag on the right side").Replace("Tap here for", "Tap the gun button for").Replace("Tap here and", "Tap the gold button and"); all.Add((l.name, t)); } note.fontSize = 14; float top = y; int i = howPage, shown = 0; for (; i < all.Count; i++)
            {
                float th = note.CalcHeight(new GUIContent(all[i].text), w - 32f), bh = th + 36f; if (top + bh > y + h - 46f && shown > 0) break; var r = new Rect(x, top, w, bh); Box(r, new Color(0.12f, 0.2f, 0.3f)); words.fontSize = 15; words.alignment = TextAnchor.UpperLeft; Plain(new Rect(r.x + 16f, r.y + 8f, w - 32f, 22f), all[i].head, words, new Color(1f, 0.86f, 0.5f)); Plain(new Rect(r.x + 16f, r.y + 28f, w - 32f, th + 4f), all[i].text, note, Color.white); top += bh + 7f; shown++;
            }
            if (howPage > 0 || i < all.Count) { var r = new Rect(x + w * 0.5f - 80f, y + h - 38f, 160f, 36f); Box(r, new Color(0.3f, 0.38f, 0.5f), 18f); button.fontSize = 14; Label(r, i < all.Count ? "More" : "Back to the top", button, Color.white); if (Tap(r)) howPage = i < all.Count ? i : 0; }
        }
    }
}
