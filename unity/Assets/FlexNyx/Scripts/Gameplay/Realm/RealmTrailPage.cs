using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>The page after level 1, and the page at a beaten door: play again, or take the shortcut. Fits upright and sideways.</summary>
    public partial class RealmLevel
    {
        void MothIcon(Vector2 at, float r) { Color c = new Color(0.9f, 0.86f, 1f); for (int s = -1; s <= 1; s += 2) { TouchHud.Disc(at.x + s * r * 0.52f, at.y - r * 0.28f, r * 0.56f, c, Color.clear); TouchHud.Disc(at.x + s * r * 0.42f, at.y + r * 0.42f, r * 0.40f, new Color(0.72f, 0.66f, 0.95f), Color.clear); } TouchHud.Disc(at.x, at.y, r * 0.24f, new Color(0.35f, 0.28f, 0.5f), Color.clear); }
        /// <summary>One line of the page: an icon, words, and a smaller line under them if there is one.</summary>
        void PageRow(Rect r, Color back, System.Action<Vector2> icon, string words_, string under, Color underColor) { Box(r, back); icon(new Vector2(r.x + 30f, r.center.y)); words.wordWrap = false; words.fontSize = 16; words.alignment = TextAnchor.MiddleLeft; bool two = under != null; Plain(new Rect(r.x + 60f, two ? r.y + r.height * 0.5f - 23f : r.y, r.width - 66f, two ? 24f : r.height), words_, words, Color.white); if (two) { note.fontSize = 13; note.alignment = TextAnchor.UpperLeft; Plain(new Rect(r.x + 60f, r.center.y + 1f, r.width - 66f, 20f), under, note, underColor); } }
        void GoalMark(Vector2 at, bool won, float r = 18f) { TouchHud.Disc(at.x, at.y, r, won ? new Color(0.95f, 0.7f, 0.15f) : new Color(0.2f, 0.28f, 0.38f), new Color(1f, 1f, 1f, 0.9f)); if (won) GoalIcon(3, at, r * 1.7f); }
        bool PageButton(Rect r, string words_, Color c, int size = 17) { Box(r, c, 25f); button.fontSize = size; Label(r, words_, button, Color.white); return Tap(r); }
        string GoalName(int i) => i == 0 ? "Find all 3 carvings" : i == 1 ? $"Finish under {Clock_(TrailTarget)}" : "No falls";

        /// <summary>1 and 2: a beaten door asks where you want to go. 3: level 1 is done.</summary>
        void TrailPage(float w, float h)
        {
            if (trailPage == 4) { BeachPage(w, h); return; }
            GUI.color = new Color(0.01f, 0.06f, 0.05f, 0.84f); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; bool done = trailPage == 3, wide = Wide; float cw = Mathf.Min(w - 28f, 360f), gap = 7f; Color dark = new Color(0.12f, 0.2f, 0.3f), green = new Color(0.13f, 0.36f, 0.24f), gold = new Color(1f, 0.85f, 0.4f), soft = new Color(0.75f, 0.87f, 0.97f); float lx = wide ? w * 0.5f - cw - 8f : (w - cw) * 0.5f, rx = wide ? w * 0.5f + 8f : lx; pageT += Time.unscaledDeltaTime * 0.5f;
            if (done)
            {
                float rowH = wide ? 50f : 58f, all_ = wide ? 0f : 82f + 4f * (rowH + gap) + 2f * (42f + gap) + 50f + 2f * 56f, y = wide ? Mathf.Max(6f, Top - 6f) : Mathf.Max(Top, (h - all_) * 0.5f); big.fontSize = wide ? 28 : 32; Label(new Rect(0f, y, w, 42f), "Level 1 complete!", big, new Color(0.75f, 1f, 0.8f)); y += wide ? 34f : 42f; Label(new Rect(20f, y, w - 40f, 24f), "Mossy Trail to Hollow Tree Run", mid, new Color(1f, 0.93f, 0.75f)); y += wide ? 32f : 40f; float top = y;
                for (int i = 0; i < 3; i++) { bool had = (save.trail & GoalBit << i) != 0, show = pageT > 0.5f + i * 0.45f; string name = i == 0 ? $"All 3 carvings:  {Count(save.trail / CarvingBit & 7)} of 3" : i == 1 ? $"Under {Clock_(TrailTarget)}:  {Clock_(pageTime)}" : trailFalls == 0 ? "No falls:  clean!" : $"No falls:  fell {trailFalls} time" + (trailFalls == 1 ? "" : "s"); PageRow(new Rect(lx, y, cw, rowH), goalNow[i] && show ? green : dark, p => GoalMark(p, had && show), name, goalNew[i] ? "You won: " + GoalPrize[i] : had ? "Prize already won" : "Prize: " + GoalPrize[i], goalNew[i] ? gold : soft); y += rowH + gap; }
                bool all = (save.trail & GoalBit << 3) != 0; PageRow(new Rect(lx, y, cw, rowH), all ? new Color(0.45f, 0.32f, 0.08f) : dark, p => TouchHud.Disc(p.x, p.y, 18f, all ? new Color(1f, 0.78f, 0.2f) : new Color(0.2f, 0.28f, 0.38f), Color.white), "All three marks", all ? goalAll ? "New outfit: Sunbeam! Look in your Bag" : "You have the Sunbeam outfit" : "Prize: a new outfit for Flex", all ? gold : soft); y += rowH + gap + (wide ? 0f : 3f); if (wide) y = top;
                PageRow(new Rect(rx, y, cw, 42f), dark, p => MothIcon(p, 14f), $"You got {pageMoths} moths", null, soft); y += 42f + gap; PageRow(new Rect(rx, y, cw, 42f), dark, p => { if (pageFirst) { GUI.color = new Color(1f, 0.78f, 0.16f); GUI.DrawTexture(new Rect(p.x - 14f, p.y - 14f, 28f, 28f), heart); GUI.color = Color.white; } else GoalMark(p, true, 14f); }, pageFirst ? "First win: a golden heart!" : $"Best time: {Clock_(save.trailBest)}", null, soft); y += 42f + gap;
                Label(new Rect(rx, y, cw, 42f), "Come back to these doors any time to play again or take the shortcut.", mid, new Color(0.85f, 0.95f, 0.85f)); y += 50f; if (PageButton(new Rect(rx, y, cw, 48f), "Back to the forest", new Color(0.27f, 0.7f, 0.4f))) { trailPage = 0; trailAsk = 4f; } y += 55f; if (PageButton(new Rect(rx, y, cw, 48f), "Play again", new Color(0.85f, 0.6f, 0.18f))) { trailPage = 0; Through(() => EnterTrail(true)); } return;
            }
            {
                var go = trailPage == 1 ? doorOut : doorIn; bool saved = (save.trail & (TrailSaved | SideBit * 3)) != 0; float all_ = wide ? 0f : 82f + 3f * (50f + gap) + 40f + 66f + (saved ? 56f : 0f) + 112f, y = wide ? Mathf.Max(6f, Top - 6f) : Mathf.Max(Top, (h - all_) * 0.5f); big.fontSize = wide ? 28 : 32; Label(new Rect(0f, y, w, 42f), "Level 1: Mossy Trail", big, new Color(0.75f, 1f, 0.8f)); y += wide ? 40f : 50f; float top = y;
                for (int i = 0; i < 3; i++) { bool had = (save.trail & GoalBit << i) != 0; PageRow(new Rect(lx, y, cw, 50f), had ? green : dark, p => GoalMark(p, had), i == 0 ? $"Carvings:  {Count(save.trail / CarvingBit & 7)} of 3" : GoalName(i), had ? "Prize won" : "Prize: " + GoalPrize[i], had ? new Color(0.6f, 1f, 0.7f) : gold); y += 50f + gap; } Label(new Rect(lx, y, cw, 24f), $"Best time: {Clock_(save.trailBest)}", mid, new Color(1f, 0.93f, 0.75f)); y += 38f; if (wide) y = top;
                if (PageButton(new Rect(rx, y, cw, 60f), "Play again", new Color(0.27f, 0.7f, 0.4f), 23)) { trailPage = 0; Through(() => EnterTrail(true)); return; } y += 67f; if (saved) { if (PageButton(new Rect(rx, y, cw, 48f), "Go on where you were", new Color(0.85f, 0.6f, 0.18f))) { trailPage = 0; Through(() => EnterTrail(false)); return; } y += 55f; }
                if (PageButton(new Rect(rx, y, cw, 48f), trailPage == 1 ? "Shortcut: Hollow Tree Run" : "Shortcut: Mossy Trail", new Color(0.55f, 0.38f, 0.88f))) { trailPage = 0; Through(() => { Vector3 at = go.Spot(0f, 0f, -6.5f); at.y = land.Height(at.x, at.z); go.open = 1f; StandAt(at, go.yaw + 180f); land.Update(at, true); trailAsk = 4f; }); return; } y += 55f; if (PageButton(new Rect(rx, y, cw, 48f), "Stay here", new Color(0.3f, 0.38f, 0.5f))) { trailPage = 0; trailAsk = 5f; }
            }
        }

        /// <summary>The three goal marks glow on both pairs of doors.</summary>
        readonly System.Collections.Generic.List<Renderer> doorMarks = new System.Collections.Generic.List<Renderer>(); int doorMarkBits = -1; Material markOn, markOff;
        void StepDoorMarks()
        {
            int bits = save.trail / GoalBit & 7 | (TrailBeaten ? 8 : 0); if (bits == doorMarkBits || doorIn == null || doorOut == null) return; doorMarkBits = bits; if (markOn == null) { markOn = new Material(Resources.Load<Material>("ShaderKeep/LitGlow")); markOn.color = Gold; markOn.SetColor("_BaseColor", Gold); markOn.SetColor("_EmissionColor", new Color(1.5f, 1f, 0.25f)); markOff = new Material(Resources.Load<Material>("ShaderKeep/Lit")); markOff.color = new Color(0.33f, 0.36f, 0.33f); markOff.SetColor("_BaseColor", markOff.color); foreach (var d in new[] { doorIn, doorOut }) for (int i = 0; i < 3; i++) { var t = Piece("Goal mark", Hub.HubArt.LowSphere(), markOff); t.position = d.Spot((i - 1) * 1.5f, i == 1 ? 12.0f : 11.5f, -0.9f); t.localScale = new Vector3(0.95f, 0.95f, 0.5f); t.rotation = Quaternion.Euler(0f, d.yaw, 0f); doorMarks.Add(t.GetComponent<Renderer>()); var g = fx.Glow(transform, Color.black, 2.6f); g.transform.SetPositionAndRotation(t.position - Quaternion.Euler(0f, d.yaw, 0f) * Vector3.forward * 0.6f, Quaternion.Euler(0f, d.yaw, 0f)); doorMarks.Add(g); } }
            for (int i = 0; i < doorMarks.Count; i += 2) { bool on = (bits & 1 << i / 2 % 3) != 0; doorMarks[i].sharedMaterial = on ? markOn : markOff; doorMarks[i].enabled = on || TrailBeaten; LevelFx.SetGlow(doorMarks[i + 1], on ? new Color(1f, 0.72f, 0.22f) * 0.8f : Color.black); }
        }
    }
}
