using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The new half of the way out (fix list of December 28, number 6). After the save point the shaft opens into a round hall of crystals: big pink mushrooms shut and open across the way in time with the music,
    /// always three gaps; a touch throws Nyx aside and costs nothing. Then the roof really comes down behind them, and a swarm of small scared bats flies the same way: nothing hurts them, they part when she spins.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>The hall (metres along the way, multiples of 24), how wide she may fly in it, where the gates stand.</summary>
        const float HallFrom = 456f, HallTo = 744f, HallRoom = 8f; static readonly float[] HallGates = { 540f, 612f, 684f };
        /// <summary>The music's beats a minute, and how many beats three mushrooms stay shut before the other three take their turn. How long before that they blink, how long they take to move (seconds).</summary>
        const float GateBeats = 150f, GateHold = 4f, GateBlink = 0.45f, GateMove = 0.3f;
        /// <summary>The roof: from here on it falls, how much faster she is then, how long the look back lasts.</summary>
        const float RoofFrom = 748f, RoofFast = 1.15f, LookBack = 1.7f;
        /// <summary>Pieces that shoot past from behind (metres along). An orange glow shows the place a second before; how near one hits.</summary>
        static readonly float[] RoofAt = { 806f, 868f, 948f, 1026f, 1100f }; const float RoofWarn = 1.05f, RoofPast = 24f, RoofHits = 2.1f;

        // ----------------------------------------------------------------

        class Gate_ { public float x; public Transform root; public readonly Transform[] stem = new Transform[6], cap = new Transform[6]; public readonly Renderer[] look = new Renderer[6]; public readonly float[] shut = new float[6], wob = new float[6]; public bool bumped; } readonly List<Gate_> gates = new List<Gate_>();
        class Roof_ { public float x, now, y, z, t = -1f; public bool gone, real; public Transform view; public Renderer glow; public Vector3 turn; } readonly List<Roof_> roof = new List<Roof_>(); class Bat_ { public Transform view; public CharacterRig rig; public Vector2 at; public float ahead, a, r, now, glance; } readonly List<Bat_> swarm_ = new List<Bat_>();
        readonly List<Transform> hallViews = new List<Transform>(); readonly List<Lamp> hallLamps = new List<Lamp>(); Material hallMat, hallBlink, roofMat, batMat; float gateBeat, boingT = 9f, backT, roofSound; Vector2 bumpTo; int gateWas, shaftTold; bool lookedBack; Renderer roofGlow;
        bool ShaftOnce(int bit) { if ((shaftTold & 1 << bit) != 0) return false; shaftTold |= 1 << bit; return true; } bool InHall => shaftX > HallFrom && shaftX < HallTo; bool RoofFalls => shaftX > RoofFrom;
        float RoomNow => Mathf.Lerp(ShaftRoom, HallRoom, S(HallFrom + 4f, HallFrom + 24f, shaftX) * (1f - S(HallTo - 40f, HallTo - 16f, shaftX)));
        delegate Transform HallMake(string model, Vector3 at, Quaternion turn, float size, Material m);
        static Vector3 Out_(float a) => new Vector3(0f, Mathf.Sin(a), Mathf.Cos(a));

        void BuildHall(HallMake X)
        {
            hallMat = new Material(gloomMat); hallMat.SetTexture("_BaseMap", Raw("HallPalette", 64, 2, TextureFormat.RGBA32)); hallMat.SetFloat("_Lift", 0.16f); hallBlink = new Material(hallMat); hallBlink.SetFloat("_Flash", 0.55f); hallBlink.SetFloat("_Lift", 0.5f); roofMat = new Material(hallMat); roofMat.SetFloat("_Lift", 0.55f);
            batMat = new Material(Resources.Load<Shader>("Realm/RealmSuit")); batMat.SetTexture("_BaseMap", Raw("PodPalette", 64, 2, TextureFormat.RGBA32)); batMat.SetFloat("_Lift", 0.34f); batMat.SetFloat("_Shine", 0.1f);
            for (float x = HallFrom; x < HallTo; x += 24f) hallViews.Add(X(x == HallFrom ? "HallIn" : x > HallTo - 25f ? "HallOut" : "HallPiece", XP(x, 0f, 0f), Quaternion.identity, 1f, hallMat));
            var r = new System.Random(5); Color[] cs = { new Color(0.25f, 0.95f, 1f), new Color(1f, 0.5f, 0.95f), new Color(1f, 0.72f, 0.3f) }; for (int i = 0; i < 27; i++) { float x = HallFrom + 26f + i * 8.6f, a = i * 2.4f + 0.4f; foreach (float g in HallGates) if (Mathf.Abs(x - g) < 6f) x = g + (x < g ? -7f : 7f); Vector3 o = Out_(a); hallViews.Add(X("HallCrystal" + "ABC"[i % 3], XP(x, 0f, 0f) + o * 20.4f, Quaternion.FromToRotation(Vector3.up, (-o + Vector3.right * (0.5f * (float)r.NextDouble() - 0.35f)).normalized) * Quaternion.Euler(0f, i * 50f, 0f), 0.75f + 0.3f * (float)r.NextDouble(), hallMat)); if (i % 2 == 0) hallLamps.Add(new Lamp { pos = XP(x, 0f, 0f) + o * 11f, reach = 24f, color = cs[i % 3], power = 0f }); }
            foreach (float x in HallGates) { var g = new Gate_ { x = x, root = new GameObject("Gate").transform }; g.root.SetParent(shaftRoot, false); for (int i = 0; i < 6; i++) { Vector3 o = Out_(i * Mathf.PI / 3f); Quaternion q = Quaternion.LookRotation(Vector3.Cross(Vector3.right, -o), -o); g.stem[i] = X("GateStem", XP(x, 0f, 0f) + o * 20f, q, 1f, hallMat); g.cap[i] = X("GateCap", XP(x, 0f, 0f) + o * 10f, q, 0.9f, hallMat); g.stem[i].SetParent(g.root, true); g.cap[i].SetParent(g.root, true); g.look[i] = g.cap[i].GetComponentInChildren<Renderer>(); } gates.Add(g); }
            foreach (float x in RoofAt) roof.Add(new Roof_ { x = x, real = true, view = X("RoofChunk", XP(x, 0f, 0f), Quaternion.identity, 0.72f, roofMat), glow = fx.Glow(shaftRoot, Color.black, 7f) }); for (int i = 0; i < 7; i++) roof.Add(new Roof_ { view = X("RoofChunk", XP(0f, 0f, 0f), Quaternion.identity, 0.5f + 0.1f * (i % 4), roofMat) }); roofGlow = fx.Glow(shaftRoot, Color.black, 26f);
            for (int i = 0; i < 9; i++) { var t = new GameObject("Scared little bat").transform; t.SetParent(shaftRoot, false); var b = new Bat_ { view = t, rig = CharacterRig.SpawnBig(t, 9), ahead = 4f + 2.6f * i, a = i * 2.4f, r = 4.6f + 0.35f * (i % 4) }; Dress(b.rig, batMat); Loop_(b.rig, "Flap"); swarm_.Add(b); }
            void Row(float x0, float x1, Vector2 a, Vector2 b, int n) { n = n > 6 ? 3 : 2; for (int i = 0; i < n; i++) { float u = i / (n - 1f), k = u * u * (3f - 2f * u); AddGlint(XP(Mathf.Lerp(x0, x1, u), Mathf.Lerp(a.x, b.x, k), Mathf.Lerp(a.y, b.y, k))); } }
            Vector2 Gap(int i) { Vector3 o = Out_(i * Mathf.PI / 3f) * 5.9f; return new Vector2(o.y, o.z); } Row(478f, 528f, Vector2.zero, Gap(1), 9); Row(556f, 602f, Gap(1), Gap(3), 8); Row(626f, 674f, Gap(3), Gap(5), 8); Row(698f, 740f, Gap(5), Vector2.zero, 7); Row(776f, 800f, Vector2.zero, new Vector2(-1f, -2f), 5); Row(838f, 884f, new Vector2(-2f, 0f), new Vector2(0f, 4.6f), 8); Row(918f, 966f, new Vector2(0f, 4f), Vector2.zero, 8); Row(998f, 1044f, Vector2.zero, new Vector2(3.8f, 0f), 8); Row(1078f, 1130f, new Vector2(2f, 0f), Vector2.zero, 9);
        }
        void ResetHall()
        {
            shaftTold = 0; boingT = 9f; backT = 0f; lookedBack = false; gateWas = -1; foreach (var g in gates) { g.bumped = false; for (int i = 0; i < 6; i++) { g.shut[i] = i % 2; g.wob[i] = 0f; } } foreach (var q in roof) { q.t = -1f; q.gone = q.real && q.x < shaftX; q.view.gameObject.SetActive(false); if (q.glow != null) q.glow.enabled = false; } roofGlow.enabled = false; foreach (var b in swarm_) { b.view.gameObject.SetActive(false); b.now = -99f; } foreach (var l in hallLamps) { l.power = 0f; lamps.Add(l); }
        }

        // ---------------------------------------------------------------- the gates

        static float GateCycle => GateHold * 60f / GateBeats;
        /// <summary>How far mushroom i is shut at this moment of the music (0 open, 1 shut).</summary>
        static float GateShut(int i, float t) { float c = GateCycle, p = Mathf.Repeat(t, c * 2f); bool mine = p < c == (i % 2 == 0); float u = S(0f, GateMove, Mathf.Repeat(p, c)); return mine ? u : 1f - u; }
        /// <summary>Would she touch a mushroom here? P = height and side.</summary>
        bool GateHit(Gate_ g, Vector2 P, out int who)
        {
            for (who = 0; who < 6; who++) { Vector3 o3 = Out_(who * Mathf.PI / 3f); Vector2 o = new Vector2(o3.y, o3.z); float along = Vector2.Dot(P, o), side = (P - o * along).magnitude, h = along - (7.9f - 5.9f * g.shut[who]); if (h < -2.1f) continue; float wide = h < 0f ? 1.2f : h < 1.7f ? 1.2f + 2.8f * Mathf.Sqrt(h / 1.7f) : h < 2.9f ? 4f : 1.5f; if (h < 0f && g.shut[who] < 0.5f && h > -0.7f || h >= 0f || g.shut[who] >= 0.5f) if (side < wide) return true; } return false;
        }
        void StepGates(float dt)
        {
            gateBeat += dt; if (fx.MusicIs("CaveChase") && fx.MusicTime >= 0f) { float c = GateCycle * 2f, off = Mathf.Repeat(fx.MusicTime - gateBeat + c * 0.5f, c) - c * 0.5f; gateBeat += Mathf.Abs(off) > 0.5f && shaftX < HallGates[0] - 60f ? off : Mathf.Clamp(off, -0.25f * dt, 0.25f * dt); }
            int turn = Mathf.FloorToInt(gateBeat / GateCycle); float left = GateCycle - Mathf.Repeat(gateBeat, GateCycle); bool near = false; foreach (var g in gates)
            {
                float d = g.x - shaftX; bool here = d > -30f && d < 170f; if (g.root.gameObject.activeSelf != here) g.root.gameObject.SetActive(here); if (!here) continue; if (d > -5f && d < 90f) near = true; bool blink = left < GateBlink && Mathf.Repeat(left, 0.15f) > 0.07f;
                for (int i = 0; i < 6; i++) { g.shut[i] = GateShut(i, gateBeat); if (g.wob[i] > 0f) g.wob[i] = Mathf.Max(0f, g.wob[i] - dt * 1.6f); float w = g.wob[i] * Mathf.Sin(g.wob[i] * 26f); Vector3 o = Out_(i * Mathf.PI / 3f), at = XP(g.x, 0f, 0f); float len = 9.8f + 6f * g.shut[i]; g.stem[i].localScale = new Vector3(1f, len / 9.8f, 1f); g.cap[i].position = at + o * (20f - len + 1.1f * w); g.cap[i].localScale = 0.9f * new Vector3(1f + 0.18f * w, 1f - 0.28f * w, 1f + 0.18f * w); bool shown = !(d < -3f && (cam.transform.position - (at + o * Mathf.Clamp(Vector3.Dot(cam.transform.position - at, o), 20f - len - 1f, 20f))).magnitude < 7.5f); if (g.cap[i].gameObject.activeSelf != shown) { g.cap[i].gameObject.SetActive(shown); g.stem[i].gameObject.SetActive(shown); } var m = blink && g.shut[i] < 0.5f ? hallBlink : hallMat; if (g.look[i].sharedMaterial != m) g.look[i].sharedMaterial = m; }
                if (g.bumped || d > 5.5f || d < -2f || !GateHit(g, shaftP, out int who)) continue; g.bumped = true; g.wob[who] = 1f; if (Golden) { fx.Play("Boing", 0.8f, 0.1f); fx.Burst(XP(g.x - 2f, shaftP.x, shaftP.y), Gold, 24, 6f, 0.5f, 0.8f); continue; }
                float best = 1e9f; for (int i = 0; i < 6; i++) if (GateShut(i, gateBeat + 0.75f) < 0.5f) { Vector3 o = Out_(i * Mathf.PI / 3f) * 5.7f; Vector2 q = new Vector2(o.y, o.z); if ((q - shaftP).sqrMagnitude < best) { best = (q - shaftP).sqrMagnitude; bumpTo = q; } } boingT = 0f; spinT = 0f; spinWay = bumpTo.y < shaftP.y ? 1 : -1; fx.Play("Boing", 1f, 0.05f); shake = 0.35f; fx.Burst(XP(g.x - 2f, shaftP.x, shaftP.y), new Color(1f, 0.6f, 0.85f), 34, 7f, 0.5f, 0.8f); nyxRig?.Face("Happy", 1f); if (ShaftOnce(1)) Say("Flex", "Boing!");
            }
            if (turn != gateWas) { if (near && gateWas >= 0) fx.Sing("Bloom", 0.35f, turn % 2 == 0 ? 0.75f : 1f); gateWas = turn; }
        }
        /// <summary>Thrown aside by a mushroom: a moment back, then on through the nearest gap. True while it lasts.</summary>
        bool Bumped(float dt, ref float fast) { if (boingT > 0.75f) return false; boingT += dt; fast = boingT < 0.22f ? -0.5f : 0.8f; shaftV = Vector2.zero; shaftP = Vector2.Lerp(shaftP, bumpTo, 1f - Mathf.Exp(-9f * dt)); return true; }

        // ---------------------------------------------------------------- the roof and the bats

        void StepRoof(float dt, Vector3 me)
        {
            if (!RoofFalls) return; float T = Time.time; if (!lookedBack) { lookedBack = true; backT = LookBack; safeT = Mathf.Max(safeT, LookBack + 1.2f); shake = 1.2f; fx.Play("Boom", 1f); fx.Play("Thunder", 0.8f); fx.Play("Crack", 1f); int n = 0; foreach (var b in swarm_) { b.view.gameObject.SetActive(true); b.now = -9f - 1.6f * n; b.at = new Vector2(Mathf.Sin(b.a), Mathf.Cos(b.a)) * b.r * 0.8f; b.glance = 1.5f + 1.3f * n; b.rig?.Play("Flap", 0.05f, 1.7f + 0.12f * (n++ % 4)); } }
            if (ShaftOnce(2)) { Hush(); Say("Nyx", "The roof! Hold on!"); } if (shaftX > RoofFrom + 90f && ShaftOnce(3)) Say("Flex", "Fly, little bats! Fly!"); roofSound -= dt; if (roofSound <= 0f) { roofSound = 0.75f; fx.Play("Boom", 0.4f, 0.25f); shake = Mathf.Max(shake, 0.35f); if (Random.value < 0.4f) fx.Play("Crack", 0.4f, 0.2f); }
            roofGlow.enabled = true; roofGlow.transform.SetPositionAndRotation(XP(shaftX - 44f, 0f, 0f), cam.transform.rotation); LevelFx.SetGlow(roofGlow, new Color(1f, 0.5f, 0.22f) * (0.8f + 0.2f * Mathf.Sin(T * 9f))); if (Mathf.Repeat(shaftT, 0.03f) < dt) { Vector3 o = Out_(Random.value * 6.28f); fx.Mote(XP(shaftX - (backT > 0f ? 22f : 9f), 0f, 0f) + o * Random.Range(2f, 6.5f), Vector3.right * Random.Range(26f, 46f), Color.Lerp(new Color(1f, 0.6f, 0.3f), new Color(0.72f, 0.66f, 0.95f), Random.value) * 0.8f, 0.5f, 1.1f); }
            for (int i = 0; i < roof.Count; i++)
            {
                var q = roof[i]; if (!q.real)
                {   // Only to look at: they tumble along near the wall, from behind to in front.
                    if (q.t < 0f) { q.t = 0f; q.turn = Random.onUnitSphere * Random.Range(60f, 160f); float a = Random.value * 6.28f; bool look = backT > 0f; q.y = Mathf.Sin(a) * (look ? Random.Range(1f, 6f) : 7.2f); q.z = Mathf.Cos(a) * (look ? Random.Range(1f, 6f) : 7.2f); q.now = shaftX - Random.Range(look ? 14f : 16f, look ? 40f : 70f); q.view.gameObject.SetActive(true); }
                    q.now += (ShaftSpeed * RoofFast + (backT > 0f ? 3f : 15f)) * dt; q.view.position = XP(q.now, q.y, q.z); q.view.Rotate(q.turn * dt, Space.World); if (q.now > shaftX + 80f || backT > 0f && q.now > shaftX - 4f) { q.t = -1f; q.view.gameObject.SetActive(false); } continue;
                }
                if (q.gone || shaftX < q.x - ShaftSpeed * RoofFast * RoofWarn) continue; if (Difficulty.Level == 0 && i % 2 == 1) { q.gone = true; continue; } if (q.t < 0f) { q.t = 0f; q.y = shaftP.x; q.z = shaftP.y; q.now = shaftX - RoofPast * RoofWarn; q.turn = Random.onUnitSphere * 170f; fx.Play("Crack", 0.8f, 0.1f); fx.Play("Whoosh", 0.6f); }
                q.t += dt; q.now += (ShaftSpeed * RoofFast + RoofPast) * dt; float d = q.now - shaftX; q.glow.enabled = d < 0f; if (d < 0f) { q.glow.transform.SetPositionAndRotation(XP(shaftX + 7f, q.y, q.z), cam.transform.rotation); LevelFx.SetGlow(q.glow, new Color(1f, 0.5f, 0.2f) * (0.7f + 0.3f * Mathf.Sin(T * 26f))); } bool seen = d > -5.5f; if (q.view.gameObject.activeSelf != seen) q.view.gameObject.SetActive(seen); q.view.position = XP(q.now, q.y, q.z); q.view.Rotate(q.turn * dt, Space.World); if (seen && Mathf.Repeat(q.t, 0.05f) < dt) fx.Mote(q.view.position + Random.insideUnitSphere * 1.5f, Vector3.right * 8f, new Color(1f, 0.7f, 0.4f), 0.45f, 0.7f); if (d > 90f) { q.gone = true; q.view.gameObject.SetActive(false); continue; }
                if (Mathf.Abs(d) > 2.4f) continue; float near = new Vector2(q.y - shaftP.x, q.z - shaftP.y).magnitude; bool broke = (Spinning || Golden) && near < SpinHits; if (broke || Mathf.Abs(d) < 1.8f && near < RoofHits && safeT <= 0f && !noHurt) { q.gone = true; q.view.gameObject.SetActive(false); q.glow.enabled = false; Vector3 p = q.view.position; fx.Play("Shatter", 0.8f, 0.1f); fx.Burst(p, new Color(1f, 0.7f, 0.45f), 34, 8f, 0.55f, 0.8f); if (broke) { Moths(3, p); Fill(Charge.Soul, null, p); } else { shake = 0.7f; Hurt("Get away from the orange glow!"); if (inBlack != null) return; } }
            }
            foreach (var b in swarm_)
            {   // The same way as she flies, near the wall, never in front of her; a Spin makes them part.
                b.now = Mathf.Lerp(b.now, backT > 0f ? Mathf.Min(b.ahead * 0.35f - 9f, -3f) : b.ahead, 1f - Mathf.Exp(-(backT > 0f ? 0.8f : 1.5f) * dt)); float a = b.a + 0.5f * Mathf.Sin(T * 0.7f + b.a); Vector2 to = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (b.r + 0.6f * Mathf.Sin(T * 2.3f + b.a * 3f)) + shaftP * 0.12f, off = to - shaftP; float keep = Spinning ? 6.5f : 3.1f; if (off.magnitude < keep) to = shaftP + (off.sqrMagnitude < 0.01f ? Vector2.up : off.normalized) * keep; to = Vector2.ClampMagnitude(to, 7f); Vector2 was = b.at; b.at = Vector2.Lerp(b.at, to, 1f - Mathf.Exp(-(Spinning ? 11f : 4f) * dt)); Vector2 v = dt > 0f ? (b.at - was) / dt : Vector2.zero; b.view.SetPositionAndRotation(XP(shaftX + b.now, b.at.x + 0.15f * Mathf.Sin(T * 13f + b.a), b.at.y), Quaternion.Euler(Mathf.Clamp(-v.x * 4f, -35f, 35f), 90f - Mathf.Clamp(v.y * 4f, -40f, 40f), Mathf.Clamp(v.y * 5f, -40f, 40f)));
                b.glance -= dt; if (b.glance < 0f) { b.glance = Random.Range(5f, 11f); b.rig?.Hold("Glance"); } else if (b.glance < 3f && b.glance + dt >= 3f) b.rig?.Play("Flap", 0.15f, 1.7f);
            }
        }
        void StepHall(float dt, Vector3 me)
        {
            for (int i = 0; i < hallViews.Count; i++) { float d = XP(shaftX, 0f, 0f).x - hallViews[i].position.x; bool here = d < 60f && d > -190f; if (hallViews[i].gameObject.activeSelf != here) hallViews[i].gameObject.SetActive(here); } foreach (var l in hallLamps) l.power = Mathf.Abs(l.pos.x - me.x) < 60f ? 0.8f : 0f; if (shaftX > HallFrom + 6f && shaftX < HallTo && ShaftOnce(0)) Say("Flex", "Whoa... it's all crystals!"); if (shaftX > HallGates[0] - 62f && shaftX < HallGates[0] && ShaftOnce(4)) { tip = "The mushrooms shut to the beat. Fly through a gap!"; tipT = 4.5f; }
            DrawBits(me, dt); if (shaftX > HallFrom - 160f && shaftX < HallTo + 30f) StepGates(dt); StepRoof(dt, me);
        }
        /// <summary>For a moment the camera is in front of them and looks back: the roof comes down.</summary>
        bool ShaftLooksBack(float dt)
        {
            if (backT <= 0f) return false; backT -= dt; shaftP = Vector2.Lerp(shaftP, Vector2.zero, 1f - Mathf.Exp(-3f * dt)); shaftV = Vector2.zero; float u = 1f - backT / LookBack; Vector3 eye = XP(shaftX + 9f - 1.5f * u, shaftP.x + 1.3f, shaftP.y - 1.6f), look = XP(shaftX - 14f, shaftP.x - 0.6f, shaftP.y + 1.4f); cam.fieldOfView = Fov + 6f; cam.transform.SetPositionAndRotation(eye + Random.insideUnitSphere * 0.10f, Quaternion.LookRotation(look - eye)); if (backT <= 0f) { camPos = XP(shaftX - 9f, shaftP.x + 1.9f, shaftP.y); foreach (var q in roof) if (!q.real) { q.t = -1f; q.view.gameObject.SetActive(false); } } return true;
        }
    }
}
