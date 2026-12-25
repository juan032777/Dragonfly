using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>Draws the Greys, their guns and pink shots, and decides what a hit does to Flex or to them. The rules are in RealmGreys.cs.</summary>
    public partial class RealmLevel
    {
        class GreyView
        {
            public GreyKind kind; public Transform root, gun, shield; public CharacterRig rig; public Renderer glow, beam; public Renderer[] body; public float lift, fired;
        }
        /// <summary>A few soldiers who always live somewhere: centre, how far they roam, who.</summary>
        class Post { public Vector3 at; public float roam, away; public GreyKind[] who; public int group; public bool here, beaten; public Transform ship, beam; public float up; }

        RealmGreys greys; readonly List<Post> posts = new List<Post>(); readonly Dictionary<GreyKind, Stack<GreyView>> spare = new Dictionary<GreyKind, Stack<GreyView>>(); readonly List<GreyView> shown = new List<GreyView>(); readonly Dictionary<Grey, GreyView> views = new Dictionary<Grey, GreyView>();
        Material suit, glass, boltPink; MaterialPropertyBlock flash; readonly List<Transform> pinks = new List<Transform>(); static readonly Color Pink = new Color(1f, 0.29f, 0.24f), Lime = new Color(0.55f, 1f, 0.3f), BeamGreen = new Color(0.42f, 1f, 0.6f); const float GreyTall = 1.12f;
        float fightT;

        void SetUpGreys()
        {
            postMat = new Material(Resources.Load<Shader>("Realm/RealmBeam")); postMat.SetTexture("_Noise", noise); postMesh = Tube(1f, 18); greys = new RealmGreys(solids, 11); flash = new MaterialPropertyBlock(); var pal = Raw("GreyPalette", 16, 2, TextureFormat.RGBA32); suit = new Material(Resources.Load<Shader>("Realm/RealmSuit")); suit.SetTexture("_BaseMap", pal); glass = new Material(Resources.Load<Shader>("Realm/RealmGlass"));
            foreach (var s in map.solids) { float top = s.y1 - land.Height(s.x, s.z); if (s.r > 0.9f && s.r < 3.4f && top > 1.1f && top < 3.6f) greys.cover.Add(new Vector3(s.x, s.r, s.z)); }
            greys.Woke = g => { fx.Play("Alarm", 0.35f); Toast("Greys!"); };
            greys.Aiming = g => { if ((g.pos - Me).sqrMagnitude < 40f * 40f) fx.Play("Charge", 0.45f, 0.06f, 0.1f); };
            greys.Shot = g => { fx.Play("Zap", 0.5f, 0.08f, 0.04f); if (views.TryGetValue(g, out var v)) { v.rig?.Restart("Fire"); v.fired = 0.3f; fx.Burst(Muzzle(g), Pink, 4, 1.5f, 0.2f, 0.18f); } };
            Post P(float x, float z, float roam, params GreyKind[] who) { var p = new Post { at = new Vector3(x, land.Height(x, z), z), roam = roam, who = who, group = 100 + posts.Count }; posts.Add(p); return p; }
            P(-2f, -388f, 18f, GreyKind.Scout, GreyKind.Scout, GreyKind.Scout); P(330f, 303f, 19f, GreyKind.Scout, GreyKind.Trooper, GreyKind.Scout, GreyKind.Trooper, GreyKind.Shield); P(-430f, -350f, 20f, GreyKind.Scout, GreyKind.Scout); P(-22f, 398f, 20f, GreyKind.Scout, GreyKind.Trooper);
            foreach (var p in posts) { var s = Spawn("GreyShip", p.at, Quaternion.identity, 0.42f); p.ship = s != null ? s.transform : new GameObject("Ship").transform; p.beam = Beam("Camp light", 2f, 95f, BeamGreen, out var look); look.sharedMaterial.SetFloat("_Power", 0.5f); p.beam.position = p.at - Vector3.up; }
        }
        static Texture2D Raw(string name, int w, int h, TextureFormat f) { var t = new Texture2D(w, h, f, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = name }; t.LoadRawTextureData(Resources.Load<TextAsset>("Realm/" + name).bytes); t.Apply(false); return t; }

        Vector3 Muzzle(Grey g) => g.pos + Quaternion.Euler(0f, g.yaw, 0f) * new Vector3(0.1f, 1.18f, 0.95f);

        GreyView NewView(GreyKind kind)
        {
            if (spare.TryGetValue(kind, out var s) && s.Count > 0) { var o = s.Pop(); o.root.gameObject.SetActive(true); return o; }
            var v = new GreyView { kind = kind, root = new GameObject("Grey " + kind).transform }; v.root.SetParent(transform, false); v.rig = CharacterRig.SpawnGrey(v.root, (int)kind, (kind == GreyKind.Scout ? 1.57f : kind == GreyKind.Trooper ? 1.6f : 1.64f) * GreyTall);
            if (v.rig != null)
            {
                v.body = v.rig.Renderers; foreach (var r in v.body) { r.sharedMaterials = new[] { suit, glass }; r.receiveShadows = false; }
                v.rig.Hold("Aim"); Transform Hold(string bone, string model) { var b = v.rig.Bone(bone); var p = guns != null ? guns.Get(model) : null; if (b == null || p == null) return null; var h = new GameObject(model).transform; var m = Instantiate(p, h); m.transform.localPosition = Vector3.zero; foreach (var r in m.GetComponentsInChildren<Renderer>()) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; } h.SetPositionAndRotation(b.position, v.root.rotation); h.localScale = Vector3.one * 0.92f * GreyTall; h.SetParent(b, true); return h; }
                v.gun = Hold("hand_n", kind == GreyKind.Trooper ? "GreyRifle" : "GreyBlaster"); if (kind == GreyKind.Shield) v.shield = Hold("hand_p", "GreyShield");
            }
            v.glow = fx.Glow(v.root, Pink, 0.2f); Beam("Up", 0.8f, 14f, BeamGreen, out v.beam); v.beam.transform.SetParent(v.root, false); return v;
        }
        // Test key Y: the three soldiers side by side, close up. Again = the next pose: standing, aiming, hit, beamed away, a pair of close-ups, gone.
        readonly List<GreyView> line = new List<GreyView>(); int pose; Vector3 lineAt; float lineYaw;
        void LineUp()
        {
            if (line.Count == 0) { pose = 0; lineYaw = camYaw; lineAt = Me + Quaternion.Euler(0f, camYaw, 0f) * Vector3.forward * 4f; foreach (var k in new[] { GreyKind.Scout, GreyKind.Shield, GreyKind.Trooper }) { var v = NewView(k); v.glow.enabled = v.beam.enabled = false; line.Add(v); } } else pose++;
            if (pose > 5) { foreach (var v in line) Destroy(v.root.gameObject); line.Clear(); if (mode == Mode.Walk) flexView.gameObject.SetActive(true); return; }
            string clip = new[] { "Idle", "Aim", "Hit", "Beamed", "Aim", "Hit" }[pose]; float at = clip == "Hit" ? 0.12f : clip == "Beamed" ? 0.3f : 0.02f; var turn = Quaternion.Euler(0f, lineYaw, 0f);
            for (int i = 0; i < line.Count; i++) { var v = line[i]; Vector3 p = lineAt + turn * new Vector3((i - 1) * 1.25f, 0f, i == 1 ? 0.3f : 0f); p.y = solids.Floor(p.x, p.z, p.y + 2f); v.root.SetPositionAndRotation(p, Quaternion.Euler(0f, lineYaw + 180f + (i - 1) * 12f, 0f)); v.rig.Pose(clip, at); }
        }
        void LineUpCamera()
        {
            if (line.Count == 0) return; bool near = pose > 3; var turn = Quaternion.Euler(0f, lineYaw + (near ? 28f : 0f), 0f); Vector3 at = line[1].root.position + Vector3.up * (near ? 1.35f : 1.0f); if (near) at = Vector3.Lerp(at, line[2].root.position + Vector3.up * 1.35f, 0.9f);
            cam.transform.position = at - turn * Vector3.forward * (near ? 2.3f : 5.6f) + Vector3.up * 0.25f; cam.transform.LookAt(at); if (flexView != null) flexView.gameObject.SetActive(false);
        }

        void Dress(Grey g) { var v = NewView(g.kind); views[g] = v; g.view = v; v.lift = 0f; v.fired = 0f; v.beam.enabled = false; if (v.gun != null) v.gun.gameObject.SetActive(true); if (v.shield != null) v.shield.gameObject.SetActive(true); v.root.localScale = Vector3.one; }
        void Undress(Grey g) { if (!views.TryGetValue(g, out var v)) return; views.Remove(g); v.root.gameObject.SetActive(false); if (!spare.TryGetValue(v.kind, out var s)) spare[v.kind] = s = new Stack<GreyView>(); s.Push(v); }
        Grey AddGrey(GreyKind k, Vector3 at, int group, float leash, bool sky) { var g = greys.Add(k, at, group, leash, sky); Dress(g); return g; }

        readonly List<Grey> left = new List<Grey>();
        void StepFight(float dt)
        {
            bool foot = mode == Mode.Walk, there = (foot || mode == Mode.Fly) && !Ghosted; Vector3 me = foot ? walk.Position + Vector3.up * 0.9f : Me;
            if (place == Place.Out) Welcome(dt, me, there);
            if (place == Place.Out) foreach (var p in posts)
            {
                StepCamp(p, dt);
                float d = Vector3.Distance(p.at, me); if (p.away > 0f) p.away -= dt;
                if (!p.here && d < 140f && p.away <= 0f) { p.here = true; for (int i = 0; i < p.who.Length; i++) { float a = i * 2.4f, r = i == 0 ? 0f : 4f + i; Vector3 at = p.at + new Vector3(Mathf.Sin(a) * r, 1f, Mathf.Cos(a) * r); AddGrey(p.who[i], at, p.group, p.roam, false).asleep = Night && posts.IndexOf(p) == 1; } }
                else if (p.here && greys.Alive(p.group) == 0 && !CampBusy(posts.IndexOf(p), dt)) { p.here = false; p.away = 240f; CampBeaten(posts.IndexOf(p)); if (there && d < 90f) { fx.Play("Star", 0.6f); Drop(PickKind.Ammo, Gun.None, 0, p.at + Vector3.up); if (p.who.Length > 2) Drop(PickKind.Heart, Gun.None, 0, p.at + new Vector3(1.5f, 1f, 0.5f)); } }
                else if (p.here && d > 185f) { p.here = false; for (int i = greys.all.Count - 1; i >= 0; i--) if (greys.all[i].group == p.group) { Undress(greys.all[i]); greys.all.RemoveAt(i); } }
            }
            if (place == Place.Out) StepLife(dt); else StepSmoke(dt);
            bool hit = greys.Step(dt, me, foot ? 0.5f : 1.25f, there && safeT <= 0f && !noHurt, there);
            if (hit) { fx.Burst(me, Pink, 18, 3.5f, 0.3f, 0.4f); fightT = 6f; if (!foot) { sim.Speed *= 0.6f; } Hurt(null); }
            // Shots.
            for (int i = 0; i < greys.shots.Count; i++)
            {
                if (i >= pinks.Count) { var t = Piece("Pink shot", Hub.HubArt.LowSphere(), boltPink); t.localScale = new Vector3(0.3f, 0.3f, 0.95f); pinks.Add(t); } var s = greys.shots[i]; var v = pinks[i]; bool was = v.gameObject.activeSelf; if (was != s.on) { v.gameObject.SetActive(s.on); if (!s.on) fx.Burst(s.pos, Pink, 5, 2f, 0.2f, 0.25f); } if (s.on) v.SetPositionAndRotation(s.pos, Quaternion.LookRotation(s.dir));
            }
            left.Clear(); foreach (var g in views.Keys) if (g.state == Grey.State.Gone || !greys.all.Contains(g)) left.Add(g); foreach (var g in left) Undress(g);
            foreach (var kv in views) Show(kv.Key, kv.Value, dt);
        }

        // ---- the first fight: three Scouts float down across the pond a few seconds after you start, in plain view of the village
        const int WelcomeGroup = 90; bool welcomeHere;
        void Welcome(float dt, Vector3 me, bool there)
        {
            if (save.welcomed) return; float d = Vector3.Distance(me, new Vector3(-97f, 9f, -468f));
            if (!welcomeHere) { if (there && introDone && playT > 2.2f && !Talking && d < 60f) { welcomeHere = true; fx.Play("Beam", 0.7f); Big("Greys in the village!"); foreach (var x in new[] { -105f, -97f, -89f }) { AddGrey(GreyKind.Scout, new Vector3(x, land.Height(x, -455f) + 13f + Mathf.Abs(x + 97f) * 0.3f, -455f), WelcomeGroup, 60f, true).late = 1.6f; fx.Burst(new Vector3(x, 14f, -455f), BeamGreen, 26, 4f, 0.45f, 0.9f); } } return; }
            if (greys.Alive(WelcomeGroup) == 0) { save.welcomed = true; GameState.MarkDirty(); Toast("The village is safe for now"); fx.Play("Star", 0.7f); Drop(PickKind.Heart, Gun.None, 0, new Vector3(-97f, 10f, -455f)); }
            else if (d > 170f) { welcomeHere = false; for (int i = greys.all.Count - 1; i >= 0; i--) if (greys.all[i].group == WelcomeGroup) { Undress(greys.all[i]); greys.all.RemoveAt(i); } }
        }

        /// <summary>A camp has a small ship hanging over it and a tall green light. When the camp is beaten the ship flees.</summary>
        void StepCamp(Post p, float dt)
        {
            bool busy = p.away <= 0f; p.up = Mathf.MoveTowards(p.up, busy && !(gunner != null && posts.IndexOf(p) == 2) ? 0f : 1f, dt * 0.3f); float eye = Vector3.Distance(p.at, cam.transform.position); bool on = p.up < 1f; if (p.ship.gameObject.activeSelf != on) p.ship.gameObject.SetActive(on);
            if (on) { p.ship.position = p.at + Vector3.up * (11f + Mathf.Sin(Time.time * 0.8f + p.at.x) * 0.5f + 160f * p.up * p.up); p.ship.Rotate(0f, 22f * dt, 0f); } bool lit = p.up < 0.05f && eye < 700f; if (p.beam.gameObject.activeSelf != lit) p.beam.gameObject.SetActive(lit); if (lit) { float wide = Mathf.Max(1.6f, eye * 0.010f); p.beam.localScale = new Vector3(wide, 95f, wide); }
        }

        void Show(Grey g, GreyView v, float dt)
        {
            v.root.SetPositionAndRotation(g.pos, Quaternion.Euler(0f, g.yaw, 0f)); if (v.fired > 0f) v.fired -= dt; bool gone = g.state == Grey.State.Beamed; v.beam.enabled = gone; if (gone) { float k = Mathf.Clamp01(1f - g.t / 1.1f); v.beam.sharedMaterial.SetFloat("_Power", 1.4f * k); v.beam.transform.position = new Vector3(g.pos.x, solids.Ground(g.pos.x, g.pos.z), g.pos.z); v.root.localScale = Vector3.one * Mathf.Lerp(0.35f, 1f, k); }
            if (v.rig != null)
            {
                string clip = gone ? "Beamed" : g.state == Grey.State.Hover ? "Hover" : g.state == Grey.State.Stun ? "Hit" : g.state == Grey.State.Aim || g.state == Grey.State.Fire ? "Aim" : g.moving ? "Run" : g.state == Grey.State.Patrol ? "Idle" : g.armed ? "Aim" : "Idle";
                if (!(v.fired > 0f && g.state == Grey.State.Fire)) v.rig.Play(clip, 0.12f, clip == "Run" ? Mathf.Clamp(RealmGreys.Of(g).speed / 3.6f * (g.state == Grey.State.Patrol ? 0.55f : 1f), 0.5f, 1.6f) : 1f);
                flash.SetFloat("_Flash", g.hurtT > 0f ? 0.75f : 0f); foreach (var r in v.body) r.SetPropertyBlock(flash, 0);
            }
            if (g.asleep) { v.root.rotation = Quaternion.Euler(9f + 3f * Mathf.Sin(Time.time * 1.1f + g.home.x), g.yaw, 4f * Mathf.Sin(Time.time * 0.55f + g.home.z)); Zzz(g.pos + Vector3.up * 2f, dt, g.home.x); }
            bool see = !InTheWay(g.pos, 0.7f); if (v.body != null) foreach (var r in v.body) r.enabled = see;
            if (v.gun != null) v.gun.gameObject.SetActive(g.armed && see); if (v.shield != null) v.shield.gameObject.SetActive(g.HasShield && see);
            // The warning: the muzzle glows, bigger and bigger.
            bool aim = g.state == Grey.State.Aim; v.glow.enabled = aim; if (aim) { float k = Mathf.Clamp01(g.t / RealmGreys.Of(g).aim); v.glow.transform.position = Muzzle(g); v.glow.transform.rotation = cam.transform.rotation; v.glow.transform.localScale = Vector3.one * Mathf.Lerp(0.25f, 1.5f, k * k); LevelFx.SetGlow(v.glow, Pink * Mathf.Lerp(0.4f, 1.3f, k)); }
        }

        /// <summary>Something of ours hits a soldier.</summary>
        void HitGrey(Grey g, float power, Vector3 dir, Vector3 at, bool pierce)
        {
            fightT = 6f; var r = greys.Hit(g, power, dir, pierce);
            switch (r)
            {
                case RealmGreys.Result.Blocked: fx.Play("Ting", 0.6f, 0.08f, 0.06f); fx.Burst(at, new Color(1f, 0.6f, 0.9f), 6, 2.5f, 0.2f, 0.25f); if (!toldShield) { toldShield = true; tip = "His shield stops shots. Go round him, or send Nyx"; tipT = 4.5f; } break;
                case RealmGreys.Result.ShieldBroken: fx.Play("Shatter", 0.9f); fx.Burst(at, new Color(1f, 0.5f, 0.85f), 30, 4f, 0.35f, 0.7f); break;
                case RealmGreys.Result.Hurt: fx.Play("Armor", 0.45f, 0.1f, 0.05f); fx.Burst(at, new Color(0.8f, 1f, 1f), 6, 2.4f, 0.22f, 0.25f); break;
                case RealmGreys.Result.Beaten: save.aliens++; Charge(0.022f, g.Chest); AddSoul(g.Chest + Vector3.up * 0.3f, true, false); fx.Play("Beamed", 0.8f, 0.06f); fx.Burst(g.Chest, BeamGreen, 26, 3f, 0.35f, 0.8f); Loot(g); break;
            }
        }
        bool toldShield; int sinceAmmo, sinceHeart;
        void Loot(Grey g)
        {
            Moths(3, g.Chest); sinceAmmo++; sinceHeart++; bool ammo = arms.NeedsAmmo && (sinceAmmo >= 3 || Random.value < 0.35f), heart = hearts < maxHearts && (sinceHeart >= 4 || Random.value < 0.15f);
            if (heart) { sinceHeart = 0; Drop(PickKind.Heart, Gun.None, 0, g.Chest); } else if (ammo) { sinceAmmo = 0; Drop(PickKind.Ammo, Gun.None, 0, g.Chest); }
            if (g.armed && place != Place.Cave) LeaveGun(g.kind == GreyKind.Trooper ? Gun.GreyRifle : Gun.GreyBlaster, g.Chest);
        }
    }
}
