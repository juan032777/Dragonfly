using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The Guns page in the Bag: a card for every gun, the picked one turning in 3D, four bars read from the table in RealmArms.cs, its job and a word from Nyx.
    /// Also what makes the weapon rack easy to find: the sign over it, its place on the map and the compass, and one line from Nyx.
    /// </summary>
    public partial class RealmLevel
    {
        const int GunsPage = 3; Gun gunSel = Gun.None; int gunsFrame = -9;
        static Gun PageGun(int i) => i == 0 ? Gun.Cannon : RackOrder[i - 1]; static int PageGuns => RackOrder.Length + 1;
        bool Has_(Gun g) => g == Gun.Cannon || Knows_(g);
        void OpenGuns(Gun g) { bagPage = GunsPage; gunSel = g; fx.Play("Pop", 0.4f); }

        void GunPage(float x, float y, float w, float h)
        {
            gunsFrame = Time.frameCount; if (gunSel == Gun.None) gunSel = arms.Current;
            if (Owned.known != 0) { var b = new Rect(x, y - 2f, 172f, 32f); Box(b, new Color(0.55f, 0.38f, 0.88f), 16f); button.fontSize = 13; Label(b, "Show me the rack", button, Color.white); if (Tap(b)) { ShowRack(); paused = false; Toast(place == Place.Out ? "The rack is on your compass" : "The rack is on your compass, outside"); return; } }
            y += 40f; h -= 40f; int many = PageGuns, cols = 5, rows = (many + cols - 1) / cols; float gap = 7f, gw = Wide ? w * 0.54f : w, cw = (gw - gap * (cols - 1)) / cols, ch = Mathf.Min(Wide ? (h - gap * (rows - 1)) / rows : 118f, 122f), pic = Mathf.Min(46f, ch - 54f);
            for (int i = 0; i < many; i++)
            {
                Gun g = PageGun(i); bool have = Has_(g), hand = g == Gun.Cannon || arms.Holds(g) && (loan == null || loan.gun != g), on = g == gunSel; var r = new Rect(x + i % cols * (cw + gap), y + i / cols * (ch + gap), cw, ch); if (on) Box(new Rect(r.x - 2.5f, r.y - 2.5f, r.width + 5f, r.height + 5f), new Color(1f, 0.82f, 0.35f), 13f); Box(r, !have ? new Color(0.24f, 0.30f, 0.38f) : hand ? new Color(0.13f, 0.31f, 0.27f) : new Color(0.12f, 0.2f, 0.3f), 11f);
                GunPic(g, new Vector2(r.center.x, r.y + 5f + pic * 0.5f), pic, have); note.fontSize = 11; note.wordWrap = true; note.alignment = TextAnchor.UpperCenter; float ty = r.y + pic + 7f; string name = have ? Short(g) : "?"; Plain(new Rect(r.x + 2f, ty, cw - 4f, 28f), name, note, Color.white); note.alignment = TextAnchor.LowerCenter; Plain(new Rect(r.x, r.yMax - 32f, cw, 29f), !have ? "Not found" : hand ? cw < 74f ? "In hand" : "In your hands" : "On the rack", note, !have ? new Color(0.72f, 0.78f, 0.86f) : hand ? new Color(0.55f, 1f, 0.65f) : new Color(0.7f, 0.82f, 0.95f)); note.alignment = TextAnchor.UpperLeft;
                if (Tap(r) && !on) { gunSel = g; fx.Play("Pop", 0.35f); }
            }
            var p = Wide ? new Rect(x + gw + 12f, y, w - gw - 12f, h) : new Rect(x, y + rows * (ch + gap) + 4f, w, Mathf.Min(h - rows * (ch + gap) - 4f, 330f)); GunCard(p);
        }
        static string Short(Gun g) => GunInfo.Of(g).name.Replace("The ", "");
        /// <summary>The little picture; a dark shape while he hasn't found it.</summary>
        void GunPic(Gun g, Vector2 at, float size, bool have)
        {
            if (have) { Icon(GI(g), at, size); return; } int i = GI(g); if (icons2 == null) icons2 = Resources.Load<Texture2D>("Realm/GunIcons2"); if (icons3 == null) icons3 = Resources.Load<Texture2D>("Realm/GunIcons3"); if (icons == null) return; GUI.color = new Color(0.02f, 0.04f, 0.07f, 0.9f); GUI.DrawTextureWithTexCoords(new Rect(at.x - size / 2f, at.y - size / 2f, size, size), i >= 104 ? icons3 : i >= 100 ? icons2 : icons, IconUv(i)); GUI.color = Color.white;
        }
        static Rect IconUv(int i) => i >= 104 ? new Rect(0f, 0f, 1f, 1f) : i >= 100 ? new Rect((i - 100) * 0.25f, 0f, 0.25f, 1f) : new Rect(i % 4 * 0.25f, i < 4 ? 0.5f : 0f, 0.25f, 0.5f);

        void GunCard(Rect p)
        {
            Gun g = gunSel; var gun = GunInfo.Of(g); bool have = Has_(g); Box(p, PageBack, 14f); float pad = Wide ? 9f : 14f, x = p.x + pad, y = p.y + pad - 2f, w = p.width - 2f * pad; words.fontSize = Wide ? 16 : 19; words.alignment = TextAnchor.UpperLeft; words.wordWrap = true; Plain(new Rect(x, y, w, 26f), have ? gun.name : "Not found yet", words, new Color(1f, 0.86f, 0.5f)); y += Wide ? 22f : 28f;
            float side = Wide ? Mathf.Min(104f, w * 0.38f) : Mathf.Min(190f, w * 0.44f); var pic = new Rect(x, y, side, side);
            if (!have) { Box(new Rect(x, y, side, side), new Color(0.24f, 0.30f, 0.38f), 14f); GunPic(g, new Vector2(x + side * 0.5f, y + side * 0.5f), side * 0.8f, false); note.fontSize = Wide ? 13 : 15; Plain(new Rect(x + side + 12f, y + 6f, w - side - 12f, side), Where(g) + ".", note, new Color(0.9f, 0.95f, 1f)); return; }
            if (turnSlow || turnTex == null || turnGun != g) Icon(GI(g), pic.center, side * 0.85f); else GUI.DrawTexture(pic, turnTex);
            // Four bars. The white line is the gun he is using now.
            Gun now = arms.Current; bool other = now != g; float bx = x + side + 12f, bw = w - side - 12f, step = (side - (other ? 16f : 0f)) / 4f, lab = 48f; string[] names = { "Power", "Speed", "Range", "Ammo" }; Color[] cols = { new Color(1f, 0.45f, 0.35f), new Color(1f, 0.8f, 0.3f), new Color(0.4f, 0.8f, 1f), new Color(0.5f, 0.92f, 0.5f) };
            for (int i = 0; i < 4; i++) { float by = y + i * step + step * 0.5f, v = gun.Bar(i); note.fontSize = Wide ? 12 : 14; note.wordWrap = false; Plain(new Rect(bx, by - 11f, lab, 22f), names[i], note, new Color(0.82f, 0.9f, 1f)); note.wordWrap = true; var r = new Rect(bx + lab + 4f, by - 5.5f, bw - lab - 4f, 11f); Box(r, new Color(0.04f, 0.08f, 0.13f), 5.5f); Box(new Rect(r.x, r.y, Mathf.Max(11f, r.width * v), r.height), cols[i], 5.5f); if (other) { float mx = r.x + r.width * GunInfo.Of(now).Bar(i); GUI.color = Color.white; GUI.DrawTexture(new Rect(Mathf.Clamp(mx - 1.5f, r.x + 2f, r.xMax - 4f), r.y - 3f, 3f, r.height + 6f), Texture2D.whiteTexture); } }
            if (other) { note.fontSize = 11; note.wordWrap = false; Plain(new Rect(bx, y + side - 16f, bw, 16f), $"White line: {Short(now)}", note, new Color(0.7f, 0.78f, 0.88f)); note.wordWrap = true; }
            y += side + (Wide ? 5f : 12f); note.fontSize = Wide ? 13 : 16; string ammo = g == Gun.Cannon ? "Never empty. " : arms.Holds(g) ? $"{arms.ammo[arms.slot[0] == g ? 0 : 1]} of {gun.most}. " : ""; string job = gun.job + "."; float th = note.CalcHeight(new GUIContent(ammo + job), w); Plain(new Rect(x, y, w, th + 2f), ammo + job, note, Color.white); y += th + (Wide ? 3f : 8f);
            string say = "Nyx: \"" + gun.nyx + "\""; th = note.CalcHeight(new GUIContent(say), w); Plain(new Rect(x, y, w, th + 2f), say, note, new Color(0.84f, 0.72f, 1f));
        }

        // ---------------------------------------------------------------- the gun that turns

        static readonly Color PageBack = new Color(0.10f, 0.17f, 0.26f); const int TurnLayer = 31; Camera turnCam; RenderTexture turnTex; Transform turnHold; Gun turnGun = Gun.None; float pageTurn, turnBad; bool turnSlow;
        /// <summary>A small camera far above the world that only sees this one gun, and only while the page is open.</summary>
        void StepGunPage()
        {
            bool open = paused && !settings && !howOpen && tab == 3 && bagPage == GunsPage && Time.frameCount - gunsFrame < 4 && gunSel != Gun.Cannon && Has_(gunSel) && !turnSlow; if (turnCam != null && turnCam.enabled != open) turnCam.enabled = open; if (!open) { if (turnHold != null && turnHold.gameObject.activeSelf) turnHold.gameObject.SetActive(false); return; }
            float real = Mathf.Min(0.1f, Time.unscaledDeltaTime); if (turnCam == null)
            {
                turnTex = new RenderTexture(384, 384, 16) { name = "Turning gun", antiAliasing = 2 }; turnCam = new GameObject("Gun page camera").AddComponent<Camera>(); turnCam.transform.SetParent(transform, false); turnCam.clearFlags = CameraClearFlags.SolidColor; turnCam.backgroundColor = PageBack; turnCam.cullingMask = 1 << TurnLayer; cam.cullingMask &= ~(1 << TurnLayer); turnCam.targetTexture = turnTex; turnCam.fieldOfView = 26f; turnCam.nearClipPlane = 0.1f; turnCam.farClipPlane = 12f; turnCam.depth = -20f; turnHold = new GameObject("Turning gun").transform; turnHold.SetParent(transform, false);
            }
            turnHold.gameObject.SetActive(true); if (turnGun != gunSel) { turnGun = gunSel; pageTurn = 0f; ShowTurning(gunSel); }
            // Too slow on this phone: the picture instead, for good.
            pageTurn += real; turnBad = pageTurn > 1f && Time.unscaledDeltaTime > 0.075f ? turnBad + real : Mathf.Max(0f, turnBad - real); if (turnBad > 2.5f && !Application.isEditor) turnSlow = true;
            Vector3 at = cam.transform.position + Vector3.up * 1500f; turnHold.SetPositionAndRotation(at, Quaternion.Euler(0f, 62f + pageTurn * 30f, 0f)); turnCam.transform.SetPositionAndRotation(at + new Vector3(0f, 0.75f, -3.1f), Quaternion.LookRotation(new Vector3(0f, -0.75f, 3.1f)));
            // Lit the same by day, by night and in a cave.
            lampAt[0] = new Vector4(at.x + 1.6f, at.y + 2.2f, at.z - 2.6f, 1f / 9f); lampColor[0] = new Vector4(1f, 0.95f, 0.88f, 1f) * (place == Place.Out ? 1.1f * RealmLight.Dark : 0.9f); Shader.SetGlobalFloat("_RealmLamps", 1f); Shader.SetGlobalVectorArray("_RealmLamp", lampAt); Shader.SetGlobalVectorArray("_RealmLampColor", lampColor);
        }
        void ShowTurning(Gun g)
        {
            for (int i = turnHold.childCount - 1; i >= 0; i--) { var old = turnHold.GetChild(i).gameObject; old.SetActive(false); Destroy(old); } turnHold.SetPositionAndRotation(Vector3.zero, Quaternion.identity); var fit = new GameObject("Fit").transform; fit.SetParent(turnHold, false);
            { var a = GunModel(g, fit, 1f); if (a != null && GunInfo.Of(g).pair) { a.transform.localPosition = Vector3.right * 0.19f; GunModel(g, fit, 1f).transform.localPosition = Vector3.left * 0.19f; } }
            var all = fit.GetComponentsInChildren<Renderer>(); if (all.Length == 0) return; var box = all[0].bounds; foreach (var r in all) { box.Encapsulate(r.bounds); r.gameObject.layer = TurnLayer; } float big_ = Mathf.Max(0.05f, Mathf.Max(new Vector2(box.size.x, box.size.z).magnitude, box.size.y * 1.15f)), k = 1.46f / big_; fit.localScale = Vector3.one * k; fit.localPosition = -box.center * k;
        }

        // ---------------------------------------------------------------- the rack

        /// <summary>A gun's picture on a board or a stone. With yaw 0 it is seen from -z.</summary>
        Transform Picture(Gun gun, Transform parent, Vector3 at, float yaw, float size, out Material mat)
        {
            int g = GI(gun); Rect uv = IconUv(g); var m = new Mesh { name = "Picture", vertices = new[] { new Vector3(-0.5f, -0.5f, 0f), new Vector3(0.5f, -0.5f, 0f), new Vector3(0.5f, 0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f) }, uv = new[] { new Vector2(uv.xMin, uv.yMin), new Vector2(uv.xMax, uv.yMin), new Vector2(uv.xMax, uv.yMax), new Vector2(uv.xMin, uv.yMax) }, colors = new[] { Color.white, Color.white, Color.white, Color.white }, triangles = new[] { 0, 2, 1, 0, 3, 2 } }; m.RecalculateBounds();
            mat = new Material(Shader.Find("Sprites/Default")) { mainTexture = Resources.Load<Texture2D>(g >= 104 ? "Realm/GunIcons3" : g >= 100 ? "Realm/GunIcons2" : "Realm/FightIcons") }; var p = Piece("Picture", m, mat); p.SetParent(parent, false); p.localPosition = at; p.localRotation = Quaternion.Euler(0f, yaw, 0f); p.localScale = Vector3.one * size; return p;
        }
        Lamp rackLamp; readonly Renderer[] rackGlow = new Renderer[2]; static readonly Color RackLight = new Color(1f, 0.62f, 0.22f); bool RackKnown => Owned.known != 0; const int RackIcon = 200;
        void SetUpRackSign() { outLamps.Add(rackLamp = new Lamp { pos = rack.TransformPoint(new Vector3(0f, 3f, 1.6f)), reach = 14f, color = new Color(1f, 0.74f, 0.4f) }); Part("RackSign", rack, Vector3.zero); Picture(Gun.Hornet, rack, new Vector3(0f, 4.0f, 0.21f), 180f, 1.28f, out _); for (int i = 0; i < 2; i++) { rackGlow[i] = fx.Glow(rack, RackLight, 2.4f); rackGlow[i].transform.localPosition = new Vector3(i == 0 ? -2.75f : 2.75f, 3.15f, 0.3f); } }
        void ShowRack() => Guide(rackAt, "the weapon rack", RackIcon);
        void StepRack(float dt, float d)
        {
            bool near = d < 260f; rackLamp.power = 0.6f * RealmLight.Dark; for (int i = 0; i < 2; i++) { rackGlow[i].enabled = near; if (near) { rackGlow[i].transform.rotation = cam.transform.rotation; LevelFx.SetGlow(rackGlow[i], RackLight * (0.28f + 0.5f * RealmLight.Dark + 0.04f * Mathf.Sin(Time.time * 3f + i * 2f))); } }
            // Once: a gun of his isn't in his hands, and he hasn't been to the rack.
            if (save.rackTold || !near && place != Place.Out) return; if (d < 6f && RackKnown) { save.rackTold = true; GameState.MarkDirty(); return; }
            if (guideOn || !introDone || Talking || fightT > 0f || Racing || BirdFights || Seated || job != Job.None || teach != null || loan != null || mode != Mode.Walk && mode != Mode.Fly) return; bool left = false; foreach (var g in RackOrder) left |= Knows_(g) && !arms.Holds(g); if (!left) return;
            save.rackTold = true; GameState.MarkDirty(); Say("Nyx", "Your other guns are on the rack in the village. I hung them up. With my teeth."); ShowRack();
        }
    }
}
