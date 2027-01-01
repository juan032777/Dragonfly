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
                var l = looks[i]; if ((save.looks & 1 << i) != 0) continue; float d = Vector3.Distance(l.at, Me); if (d > (mode == Mode.Fly ? 9f : 3.2f) || Racing || fightT > 0f || Talking || BirdFights) continue; int k = i; save.looks |= 1 << i; Fill(Charge.Hidden, "Found!", l.at); Explore(l.at, 270f); GameState.Save(); fx.Play("Chime", 1f); fx.Play("MothGold", 0.6f); fx.Burst(l.at + Vector3.up * 3f, Gold, 40, 5f, 0.35f, 1f); float a0 = Bearing(l.at, Vector3.zero) - 55f, t0 = Time.time;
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
            foreach (var c in chests) if (!c.open && (save.spyChests & 1 << c.i) != 0) { var p = At(c.pos.x, c.pos.z); TouchHud.Disc(p.x, p.y, 8f, new Color(0.75f, 0.5f, 0.15f, 0.95f), Gold); GoalIcon(7, p, 15f); }      // seen through the scope
            for (int i = 0; i < posts.Count; i++) if ((save.spyCamps & 1 << i) != 0 && posts[i].away <= 0f) { var p = At(posts[i].at.x, posts[i].at.z); TouchHud.Disc(p.x, p.y, 9f, new Color(0.35f, 0.75f, 0.35f, 0.95f), Color.white); GoalIcon(0, p, 15f); }
            foreach (var s in secrets) if (!s.level && s.state < 2 && (save.gunSeen & 1 << s.i) != 0) { var p = At(s.stone.x, s.stone.z); TouchHud.Disc(p.x, p.y, 10f, new Color(0.2f, 0.24f, 0.32f, 0.9f), Gold); Icon(GI(s.gun), p, 21f); }
            foreach (var l in lanterns) if (l.lit) { var p = At(l.area.lx, l.area.lz); float s = goTo == l ? 11f + Mathf.Sin(Time.unscaledTime * 6f) : 8f; TouchHud.Disc(p.x, p.y + 12f, s, new Color(1f, 0.62f, 0.18f), Color.white); if (mapLevel == null && Tap(new Rect(p.x - 15f, p.y - 3f, 30f, 30f))) { goTo = l; Guide(new Vector3(l.area.lx, l.area.ly, l.area.lz), l.area.name, -1); } }
            int f = Following; for (int k = 0; k < TheShip; k++) if (k != f && !GoalDone(k) && GoalPlace(k, out var o) && Drawn(o.x, o.z)) QuietMark(At(o.x, o.z), 9f, k); if (StoryPlace(out var g) && StoryGoal != 101 && Drawn(g.x, g.z)) StoryMark(At(g.x, g.z), 13f); foreach (var l in levels) { if (l.shown != null && !l.shown()) continue; var p = At(l.at.x, l.at.z); if (StoryIsDoors && l == StoryLevel) StoryMark(p, 16f); else LevelIcon(p, 15f, l); } if (guideOn) { var p = At(guideAt.x, guideAt.z); if (guideLevel == null) GuideMark(p + Vector2.down * 0f, 10f + 1.5f * Mathf.Sin(Time.unscaledTime * 5f)); else TouchHud.Disc(p.x, p.y, 21f + 2f * Mathf.Sin(Time.unscaledTime * 5f), Color.clear, new Color(0.75f, 0.55f, 1f)); }
            { Vector3 me = place == Place.Out ? Me : comeBack; var p = At(me.x, me.z); float yaw = mode == Mode.Fly ? sim.Yaw : camYaw; var was = GUI.matrix; GUIUtility.RotateAroundPivot(yaw - 90f, p * UiScale); GUI.color = new Color(0.05f, 0.1f, 0.2f); GUI.DrawTexture(new Rect(p.x - 10f, p.y - 10f, 23f, 20f), ringTex); GUI.color = new Color(1f, 0.93f, 0.35f); GUI.DrawTexture(new Rect(p.x - 7.5f, p.y - 7f, 17f, 14f), ringTex); GUI.matrix = was; GUI.color = Color.white; }
            if (RackKnown && mapLevel == null) { var p = RackDot(At); TouchHud.Disc(p.x, p.y, 11f, new Color(0.55f, 0.36f, 0.14f), Color.white); Icon(GI(Gun.Hornet), p, 20f); }
            if (MapTaps(r, At, m)) return;
            float tx = side ? r.xMax + 14f : x, tw = side ? w - m - 14f : w, ty = side ? y : r.yMax + 10f; words.fontSize = 14; words.alignment = TextAnchor.UpperLeft;
            bool can = place == Place.Out && ride == null && gunner == null && fightT <= 0f && !Racing && !BirdFights && drop != DropState.Fight && drop != DropState.Warn;
            if (goTo != null) { var b = new Rect(tx, ty, Mathf.Min(tw, 260f), 44f); Box(b, can ? new Color(0.55f, 0.38f, 0.88f) : new Color(0.3f, 0.33f, 0.4f), 22f); button.fontSize = 14; Label(b, can ? "Fly to " + goTo.area.name : "Not right now", button, Color.white); if (can && Tap(b)) { var l = goTo; goTo = null; paused = false; Through(() => { DropLoad(); shelterSoon = true; StandAt(LanternSpot(l), Bearing(LanternSpot(l), Vector3.zero)); land.Update(walk.Position, true); }); } if (!side) return; ty += 54f; }
            Plain(new Rect(tx, ty, tw, 40f), $"{Mathf.RoundToInt(MapDone * 100f)}% drawn   ·   lookouts {Count(save.looks)}/{looks.Count}", words, new Color(1f, 0.9f, 0.6f)); { var b = side ? new Rect(tx, ty + 62f, 132f, 36f) : new Rect(tx + tw - 104f, ty - 2f, 104f, 36f); Box(b, new Color(0.85f, 0.6f, 0.18f), 18f); button.fontSize = 14; if (Time.frameCount % 30 == 0 || allCount == 0) CountAll(); Label(b, $"All: {Percent}%", button, Color.white); if (Tap(b)) { areaPage = true; fx.Play("Pop", 0.4f); } } if (goTo == null) { note.fontSize = 12; Plain(new Rect(tx, ty + 22f, side ? tw : tw - 112f, 40f), guideOn ? "On your compass: " + guideName : "Tap a place to see it on your compass, or a lantern to go there.", note, new Color(0.8f, 0.9f, 1f)); }
        }

        /// <summary>The rack on the map, a little beside its place: the door of level 1 is close by.</summary>
        Vector2 RackDot(System.Func<float, float, Vector2> at) { Vector2 p = at(rackAt.x, rackAt.z), home = p; Vector3 me = place == Place.Out ? Me : comeBack; void Off(Vector2 from, float r) { Vector2 o = p - from; if (o.magnitude < r) p += (o.sqrMagnitude > 1f ? o.normalized : Vector2.left) * (r - o.magnitude); } for (int k = 0; k < 2; k++) { Off(at(me.x, me.z), 23f); foreach (var l in levels) Off(at(l.at.x, l.at.z), 27f); } return Vector2.Distance(p, home) < 60f ? p : home; }
        LevelSpot mapLevel;
        /// <summary>A tap on the map: a level opens its card, any other place goes on the compass. True while a card covers the map.</summary>
        bool MapTaps(Rect r, System.Func<float, float, Vector2> at, float m)
        {
            if (mapLevel != null)
            {
                var l = mapLevel; bool closed = l.state() == LevelIs.Closed; float cw = Mathf.Min(r.width - 16f, 330f), ch = 196f; var c = new Rect(r.center.x - cw * 0.5f, r.center.y - ch * 0.5f, cw, ch); GUI.color = new Color(0f, 0.03f, 0.07f, 0.45f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white; Box(new Rect(c.x - 3f, c.y - 3f, c.width + 6f, c.height + 6f), l.state() == LevelIs.Beaten ? new Color(1f, 0.79f, 0.27f) : closed ? new Color(0.6f, 0.63f, 0.66f) : new Color(0.3f, 0.86f, 0.44f), 19f); Box(c, new Color(0.09f, 0.16f, 0.25f), 16f); LevelIcon(new Vector2(c.x + 34f, c.y + 34f), 23f, l);
                words.fontSize = 18; words.alignment = TextAnchor.UpperLeft; Plain(new Rect(c.x + 68f, c.y + 12f, cw - 110f, 24f), l == bossSpot ? l.name : $"Level {l.n}: {l.name}", words, Color.white); note.fontSize = 13; string best = l.best(); Plain(new Rect(c.x + 68f, c.y + 36f, cw - 80f, 20f), closed ? l.shut : best != "" ? l.n == 2 ? best : "Best time: " + best : "Open. Not played yet", note, new Color(0.8f, 0.9f, 1f));
                for (int i = 0; i < l.goals.Length; i++) { bool won = l.goals[i].won(); GoalMark(new Vector2(c.x + 34f, c.y + 78f + i * 23f), won, 9f); words.fontSize = 14; Plain(new Rect(c.x + 54f, c.y + 69f + i * 23f, cw - 64f, 20f), l.goals[i].words, words, won ? new Color(1f, 0.86f, 0.5f) : Color.white); }
                var x = new Rect(c.xMax - 36f, c.y + 4f, 32f, 32f); button.fontSize = 18; Label(x, "X", button, Color.white); if (l == bossSpot) { if (BossCard(c, cw)) return true; if (Tap(x) || Tap(r)) { mapLevel = null; fx.Play("Pop", 0.3f); } return true; } var go = new Rect(c.x + 16f, c.yMax - 50f, cw - 32f, 40f); Box(go, new Color(0.55f, 0.38f, 0.88f), 20f); button.fontSize = 16; Label(go, "Guide me there", button, Color.white); if (Tap(go)) { Guide(l.doors.at, $"level {l.n}", -1, l); mapLevel = null; return true; } if (Tap(x) || Tap(r)) { mapLevel = null; fx.Play("Pop", 0.3f); } return true;
            }
            foreach (var l in levels) { if (l.shown != null && !l.shown()) continue; var p = at(l.at.x, l.at.z); if (Tap(new Rect(p.x - 21f, p.y - 21f, 42f, 42f))) { mapLevel = l; goTo = null; fx.Play("Pop", 0.4f); return true; } }
            if (RackKnown) { var p = RackDot(at); if (Tap(new Rect(p.x - 15f, p.y - 15f, 30f, 30f))) { ShowRack(); goTo = null; return false; } }
            for (int k = 0; k < TheShip; k++) if (!GoalDone(k) && GoalPlace(k, out var o) && Drawn(o.x, o.z)) { var p = at(o.x, o.z); if (Tap(new Rect(p.x - 16f, p.y - 16f, 32f, 32f))) { Guide(o, GoalShort[k], k); goTo = null; return false; } }
            if (Event.current.type != EventType.MouseUp && Event.current.type != EventType.MouseDown && Event.current.type != EventType.Repaint && Event.current.type != EventType.Layout) return false; Vector2 click = Event.current.mousePosition; if (Tap(r)) { float px = ((click.x - r.x) / m - 0.5f) * 2f * MapHalf, pz = ((r.yMax - click.y) / m - 0.5f) * 2f * MapHalf; if (guideOn && guideLevel == null && Vector2.Distance(click, at(guideAt.x, guideAt.z)) < 16f) { guideOn = false; fx.Play("Pop", 0.3f); return false; } string name = "the place you picked"; float bd = 70f; foreach (var a in map.areas) { float d = Vector2.Distance(new Vector2(a.x, a.z), new Vector2(px, pz)); if (d < bd && (save.seen.Contains(a.name) || Drawn(a.x, a.z))) { bd = d; name = a.name; } } goTo = null; Guide(new Vector3(px, land.Height(px, pz), pz), name, -1); } return false;
        }
    }
}
