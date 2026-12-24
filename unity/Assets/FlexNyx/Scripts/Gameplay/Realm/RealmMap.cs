using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The Map tab: Flex draws it as you go. Clouds lie over every place you haven't been; flying and walking blow them away, and a lookout clears a
    /// big piece at once. Tap a lit lantern to have Nyx take you there. The night waterfall and the Secret Grove are never on it.
    /// </summary>
    public partial class RealmLevel
    {
        const int MapN = 32; const float MapHalf = 660f; Texture2D cloud, mapInk; bool mapNew; float mapT;
        class Look { public Vector3 at; public Transform view; public string name; public bool here; }
        readonly List<Look> looks = new List<Look>();

        void SetUpMap()
        {
            while (save.explored.Count < MapN) save.explored.Add(0); cloud = new Texture2D(MapN, MapN, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; mapInk = Resources.Load<Texture2D>("Realm/Ground");
            void L(string name, Vector3 at) { var l = new Look { at = at, name = name, view = new GameObject("Lookout").transform }; l.view.SetParent(transform, false); l.view.SetPositionAndRotation(at, Quaternion.Euler(0f, Bearing(Vector3.zero, at), 0f)); Part("Lookout", l.view, Vector3.zero); looks.Add(l); }
            L("the castle's tower", new Vector3(300f, 38f, 325f)); L("the Giant Tree", new Vector3(-278f, 109.4f, 372f)); L("the hill by the caves", HighSpot(-440f, -60f, 110f)); L("the hill over the temple", HighSpot(505f, 40f, 110f)); L("the cliff by the beach", HighSpot(-300f, -400f, 110f)); L("the top of the bog", HighSpot(330f, -440f, 90f));
            ShowClouds();
        }
        /// <summary>The highest free spot around here.</summary>
        Vector3 HighSpot(float x, float z, float r)
        {
            Vector3 best = new Vector3(x, land.Height(x, z), z); float top = -9f; for (float a = -r; a <= r; a += 9f) for (float b = -r; b <= r; b += 9f) { if (a * a + b * b > r * r) continue; var p = new Vector3(x + a, 0f, z + b); p.y = land.Height(p.x, p.z); if (p.y <= top || land.Slope(p.x, p.z, out _) > 0.3f) continue; var q = p; if (solids.Push(ref q, 2.2f, 2f)) continue; if (NearNight(p, 60f)) continue; top = p.y; best = p; } return best;
        }
        bool NearNight(Vector3 p, float r) => map.night != null && new Vector2(p.x - map.night.cliff.x, p.z - map.night.cliff.z).magnitude < r;

        bool Drawn(float x, float z) { int i = (int)((x + MapHalf) / (2f * MapHalf) * MapN), j = (int)((z + MapHalf) / (2f * MapHalf) * MapN); return i >= 0 && j >= 0 && i < MapN && j < MapN && (save.explored[j] & 1 << i) != 0; }
        int Explore(Vector3 p, float reach)
        {
            int n = 0; float cell = 2f * MapHalf / MapN; for (int j = 0; j < MapN; j++) for (int i = 0; i < MapN; i++) { float x = (i + 0.5f) * cell - MapHalf - p.x, z = (j + 0.5f) * cell - MapHalf - p.z; if (x * x + z * z > reach * reach || (save.explored[j] & 1 << i) != 0) continue; save.explored[j] |= 1 << i; n++; } if (n > 0) { mapNew = true; GameState.MarkDirty(); } return n;
        }
        void ShowClouds() { var px = new Color32[MapN * MapN]; for (int i = 0; i < px.Length; i++) { bool seen = (save.explored[i / MapN] & 1 << i % MapN) != 0; byte v = (byte)(218 + (i * 7919 % 13)); px[i] = new Color32((byte)(v - 6), (byte)(v - 2), v, (byte)(seen ? 0 : 255)); } cloud.SetPixels32(px); cloud.Apply(); mapNew = false; }
        /// <summary>How much of the land has been drawn, 0 to 1 (the sea around it doesn't count).</summary>
        float MapDone { get { int all = 0, n = 0; float cell = 2f * MapHalf / MapN; for (int j = 0; j < MapN; j++) for (int i = 0; i < MapN; i++) { float x = (i + 0.5f) * cell - MapHalf, z = (j + 0.5f) * cell - MapHalf; if (x * x + z * z > 600f * 600f) continue; all++; if ((save.explored[j] & 1 << i) != 0) n++; } return n / (float)all; } }

        void StepMap(float dt)
        {
            if ((mapT -= dt) <= 0f) { mapT = 0.5f; Explore(Me, mode == Mode.Fly ? 88f : 62f); }
            for (int i = 0; i < looks.Count; i++)
            {
                var l = looks[i]; if ((save.looks & 1 << i) != 0) continue; float d = Vector3.Distance(l.at, Me); if (d > (mode == Mode.Fly ? 9f : 3.2f) || Racing || fightT > 0f || Talking || BirdFights) continue; int k = i; save.looks |= 1 << i; Explore(l.at, 270f); GameState.Save(); fx.Play("Chime", 1f); fx.Play("MothGold", 0.6f); fx.Burst(l.at + Vector3.up * 3f, Gold, 40, 5f, 0.35f, 1f); float a0 = Bearing(l.at, Vector3.zero) - 55f, t0 = Time.time;
                Glance(l.at + Vector3.up * 7f, () => l.at + Vector3.up * -4f + Quaternion.Euler(0f, a0 + (Time.time - t0) * 26f, 0f) * Vector3.forward * 60f, 4.2f, $"Flex draws the view from {l.name}", () => Toast($"Lookout {Count(save.looks)} of {looks.Count}. New on your map!"));
            }
        }

        Lantern goTo; GUIStyle mapName;
        void MapTab(float x, float y, float w, float h)
        {
            if (areaPage) { AreaPage(x, y, w, h); return; } if (mapNew) ShowClouds(); bool side = w > h * 1.25f; float m = Mathf.Min(side ? w * 0.62f : w, side ? h : h - 74f); var r = new Rect(side ? x : x + (w - m) * 0.5f, y, m, m); GUI.color = new Color(0.45f, 0.32f, 0.2f); GUI.DrawTexture(new Rect(r.x - 4f, r.y - 4f, r.width + 8f, r.height + 8f), Texture2D.whiteTexture); GUI.color = Color.white;
            float edge = MapHalf / 1430f; if (mapInk != null) GUI.DrawTextureWithTexCoords(r, mapInk, new Rect(0.5f - edge, 0.5f - edge, 2f * edge, 2f * edge)); GUI.DrawTexture(r, cloud);
            Vector2 At(float px, float pz) => new Vector2(r.x + (px / MapHalf * 0.5f + 0.5f) * m, r.yMax - (pz / MapHalf * 0.5f + 0.5f) * m);
            if (mapName == null) mapName = new GUIStyle(button) { wordWrap = true, alignment = TextAnchor.MiddleCenter }; mapName.fontSize = m > 330f ? 12 : 10; foreach (var a in map.areas) if (save.seen.Contains(a.name) || Drawn(a.x, a.z)) { var p = At(a.x, a.z); Label(new Rect(p.x - 44f, p.y - (a.minY > 0f ? 34f : 14f), 88f, 30f), a.name, mapName, new Color(1f, 0.97f, 0.85f)); }
            for (int i = 0; i < looks.Count; i++) if (Drawn(looks[i].at.x, looks[i].at.z)) { var p = At(looks[i].at.x, looks[i].at.z); bool on = (save.looks & 1 << i) != 0; TouchHud.Disc(p.x, p.y, 5f, on ? new Color(0.45f, 0.8f, 0.3f) : new Color(0.5f, 0.55f, 0.6f), Color.white); }
            foreach (var c in chests) if (c.open && Drawn(c.pos.x, c.pos.z)) { var p = At(c.pos.x, c.pos.z); GoalIcon(7, p, 17f, 0.9f); }
            foreach (var l in lanterns) if (l.lit) { var p = At(l.area.lx, l.area.lz); float s = goTo == l ? 11f + Mathf.Sin(Time.unscaledTime * 6f) : 8f; TouchHud.Disc(p.x, p.y + 12f, s, new Color(1f, 0.62f, 0.18f), Color.white); if (Tap(new Rect(p.x - 20f, p.y - 8f, 40f, 40f))) { goTo = l; fx.Play("Pop", 0.4f); } }
            int f = Following; for (int k = 0; k < TheShip; k++) if (k != f && !GoalDone(k) && GoalPlace(k, out var o) && Drawn(o.x, o.z)) QuietMark(At(o.x, o.z), 9f, k); if (DoorsOpen_ && !TrailBeaten && f >= 0 && Drawn(doorIn.at.x, doorIn.at.z)) QuietMark(At(doorIn.at.x, doorIn.at.z), 9f, -1); if (StoryPlace(out var g) && Drawn(g.x, g.z)) RedMark(At(g.x, g.z), 13f);
            { Vector3 me = place == Place.Out ? Me : comeBack; var p = At(me.x, me.z); float yaw = mode == Mode.Fly ? sim.Yaw : camYaw; var was = GUI.matrix; GUIUtility.RotateAroundPivot(yaw - 90f, p * UiScale); GUI.color = new Color(0.05f, 0.1f, 0.2f); GUI.DrawTexture(new Rect(p.x - 10f, p.y - 10f, 23f, 20f), ringTex); GUI.color = new Color(1f, 0.93f, 0.35f); GUI.DrawTexture(new Rect(p.x - 7.5f, p.y - 7f, 17f, 14f), ringTex); GUI.matrix = was; GUI.color = Color.white; }
            float tx = side ? r.xMax + 14f : x, tw = side ? w - m - 14f : w, ty = side ? y : r.yMax + 10f; words.fontSize = 14; words.alignment = TextAnchor.UpperLeft;
            bool can = place == Place.Out && ride == null && gunner == null && fightT <= 0f && !Racing && !BirdFights && drop != DropState.Fight && drop != DropState.Warn;
            if (goTo != null) { var b = new Rect(tx, ty, Mathf.Min(tw, 260f), 44f); Box(b, can ? new Color(0.55f, 0.38f, 0.88f) : new Color(0.3f, 0.33f, 0.4f), 22f); button.fontSize = 14; Label(b, can ? "Fly to " + goTo.area.name : "Not right now", button, Color.white); if (can && Tap(b)) { var l = goTo; goTo = null; paused = false; Through(() => { DropLoad(); StandAt(LanternSpot(l), Bearing(LanternSpot(l), Vector3.zero)); land.Update(walk.Position, true); }); } if (!side) return; ty += 54f; }
            Plain(new Rect(tx, ty, tw, 40f), $"{Mathf.RoundToInt(MapDone * 100f)}% drawn   ·   lookouts {Count(save.looks)}/{looks.Count}", words, new Color(1f, 0.9f, 0.6f)); { var b = side ? new Rect(tx, ty + 62f, 132f, 36f) : new Rect(tx + tw - 104f, ty - 2f, 104f, 36f); Box(b, new Color(0.85f, 0.6f, 0.18f), 18f); button.fontSize = 14; if (Time.frameCount % 30 == 0 || allCount == 0) CountAll(); Label(b, $"All: {Percent}%", button, Color.white); if (Tap(b)) { areaPage = true; fx.Play("Pop", 0.4f); } } if (goTo == null) { note.fontSize = 12; Plain(new Rect(tx, ty + 22f, tw, 40f), "Tap a lantern and Nyx takes you there.", note, new Color(0.8f, 0.9f, 1f)); }
        }
    }
}
