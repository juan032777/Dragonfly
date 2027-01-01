using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The flights of level 5 on Nyx (claude/level-5-plan.md, 3 and 7): round and round Ceibah's trunk, always higher. First in the moonlight, later in the storm, up through the gray crown.
    /// s = metres along the way, a = to the right (away from the trunk), b = up. What is in the way is written as a line of letters.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>One letter = CfSlot metres up.   . nothing   L a branch from the left: round its right end   H one from the right   K a branch in the middle   F a branch falls where he is   O an owlet with acorns   G a gust   X her shadow crosses the moon   m moths</summary>
        const string CfRound = "..m.L.H.mK.X.F.L.F.O.H.m.G.K.F.L.G.H.X.F.F.O.m.L.G.H.F.K..";
        const string CfStormWay = "..L.F.G.H.F.L.m.G.O.F.F.H.G.L.K.F.m.G.H.F.L.F.G.O.H.F.L.G.F.m...";
        const float CfSlot = 13f, CfSide = 11f, CfUp = 9f, CfAnswer = 55f; static float CfSpeed => (course == Course.Round ? 11f : 12.5f) * Difficulty.Of(0.9f, 1f, 1.08f);
        /// <summary>How far he can go to the sides, back and ahead. How far from the bark he flies. How quickly the way goes round the tree (degrees for a metre up).</summary>
        const float CfWide = 7.5f, CfBack = -3.5f, CfOn = 6f, CfOff = 3.6f, CfTurn = 1.15f;
        /// <summary>Branches: how far past the middle one from the side reaches, half as wide as the one in the middle hits, how near they hit going up; a falling branch: seconds from the crack until it is there, how near it hits.</summary>
        const float LimbPast = 1.6f, LimbMid = 2.1f, LimbHits = 1.5f, FallSoon = 1.9f, FallHits = 2.3f, FallPace = 15f;
        /// <summary>A gust in the flight: warning, how long, how strong to the side. An owlet's acorn: from how far, its speed.</summary>
        const float CfWarn = 1.0f, CfBlows = 1.5f, CfGust = 9f, CfAcornFrom = 40f;

        // ----------------------------------------------------------------

        enum Course { None, Round, Storm, Sky, Dive, Catch } static Course course; bool ceFly => course != Course.None; static readonly Vector3 TrunkO = CeO + new Vector3(1500f, 0f, 0f); const float Girth = 1.25f, Storey = 12.5f, BarkR = 5.3f * Girth;
        class CfThing { public readonly List<Transform> parts = new List<Transform>(); public char kind; public float s, a, b, t = -1f; public bool done, off; public Transform v; public CharacterRig rig; public Mark mark; public VTarget aim; } class CfShot { public Vector3 p, v; public float t; public Transform view; public Mark mark; }
        readonly List<CfThing> cfThings = new List<CfThing>(); readonly List<CfShot> cfShots = new List<CfShot>(); Transform trunkRoot, courseRoot, moonOwl; CharacterRig moonOwlRig; float cfS, cfLen, cfT, cfGustT = 9f, cfGustWay = 1f, owlT = 99f, heartT, heartScare; Vector2 cfP, cfV;

        static float CfAngle(float s) => -s * CfTurn * Mathf.Deg2Rad; static float CfBase(float s) => s + 9f;
        static Vector3 CfRad(float s, float a = 0f) { float q = CfAngle(s) - a / (BarkR + CfOff); return new Vector3(Mathf.Sin(q), 0f, Mathf.Cos(q)); }
        /// <summary>s = up along the way, a = to his right round the tree, off = metres away from where he flies, outward.</summary>
        static Vector3 CF(float s, float a, float off = 0f) => TrunkO + CfRad(s, a) * (BarkR + CfOff + off) + Vector3.up * CfBase(s); static Vector3 CfRight(float s, float a) => Vector3.Cross(Vector3.up, -CfRad(s, a));
        /// <summary>Where the middle of a model lies from its 0 when nothing is turned: tells which way it points.</summary>
        Vector3 Mid(string model) { if (mids.TryGetValue(model, out var m)) return m; var g = InCe(model, Vector3.zero, 0f, 1f, ceMat); var b = new Bounds(); bool first = true; foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (first) b = r.bounds; else b.Encapsulate(r.bounds); first = false; } mids[model] = b.center; sizes[model] = b.size; Debug.Log($"[Tour] {model} middle {b.center} size {b.size}"); Destroy(g.gameObject); return b.center; } readonly Dictionary<string, Vector3> sizes = new Dictionary<string, Vector3>(); readonly Dictionary<string, Vector3> mids = new Dictionary<string, Vector3>();

        void BuildTrunk()
        {
            if (trunkRoot != null) return; trunkRoot = new GameObject("Ceibah").transform; trunkRoot.SetParent(ceRoot, false); void T(string m, Vector3 at, float yaw, float size) => InCe(m, at, yaw, size, ceMat).SetParent(trunkRoot, true);
            T("CeibahFoot", TrunkO, 0f, Girth); for (int i = 0; i < 72; i++) { Vector3 at = TrunkO + Vector3.up * (7f * Girth - 0.3f + i * Storey); var o = InCe("CeibahTrunk", at, i * 70f, Girth, ceMat); o.SetParent(trunkRoot, true); storeys.Add(o); if (i % 2 == 0) InCe("CeibahRed", at, i * 70f, Girth, ceMat).SetParent(o, true); }
            var w = new Stone_(501); const int N = 40; float[] rs = { 0f, 26f, 60f, 130f, 340f }; for (int k = 0; k < 4; k++) for (int i = 0; i < N; i++) { float q0 = i * 6.28318f / N, q1 = (i + 1) * 6.28318f / N; Vector3 P(float q, float r) => new Vector3(Mathf.Sin(q) * r, -0.2f - r * 0.01f + 0.6f * Mathf.Sin(q * 7f + r) * (r > 1f ? 1f : 0f), Mathf.Cos(q) * r); int c = k == 0 ? cPath : k == 1 ? cSoil : cSoilDark; if (k == 0) Out_Tri(w, P(0f, 0f), P(q0, rs[1]), P(q1, rs[1]), Vector3.down * 50f, c); else w.Quad(P(q0, rs[k]), P(q1, rs[k]), P(q1, rs[k + 1]), P(q0, rs[k + 1]), Vector3.up, () => c); }
            for (int i = 0; i < 90; i++) { float q = w.R() * 6.28318f, r = 52f + 130f * w.R(), h = 16f + 26f * w.R(), g = 0.9f + 1.4f * w.R(); var b = new Vector3(Mathf.Sin(q) * r, -2f, Mathf.Cos(q) * r); int c = r < 90f ? cSoil : cSoilDark; var lean = new Vector3(w.R() - 0.5f, 0f, w.R() - 0.5f) * 5f; Tube(w, b, b + Vector3.up * h + lean, g * 1.3f, g * 0.5f, c, c, 6); for (int k = 0; k < 3; k++) { float u = 0.45f + 0.18f * k, d = w.R() * 6.28f; var m = b + (Vector3.up * h + lean) * u; Tube(w, m, m + new Vector3(Mathf.Sin(d) * 4f, 3f, Mathf.Cos(d) * 4f), 0.4f, 0.05f, c, c, 4); } } CePiece("Jungle forest below", w, TrunkO, trunkRoot);
            moonOwl = new GameObject("Her shadow").transform; moonOwl.SetParent(ceRoot, false); var dark = Suit("OwlPalette", 0f, 0f); dark.SetVector("_Dim", new Vector4(0.02f, 0.02f, 0.05f, 0f)); moonOwlRig = WoodBody(moonOwl, 26, dark); moonOwl.gameObject.SetActive(false); InkNew(trunkRoot);
        }
        readonly List<Transform> storeys = new List<Transform>();
        /// <summary>A branch out of the trunk at the place a. way: -1 it grows to his left, 1 to his right, 0 straight out.</summary>
        Transform Limb(float s, float a, float way, float wide, float thick, bool leaves)
        {
            Vector3 rad = CfRad(s, a), right = CfRight(s, a), to = (rad * (way == 0f ? 1f : 0.55f) + right * way + Vector3.up * 0.10f).normalized, from = TrunkO + rad * (BarkR - 1.2f) + Vector3.up * CfBase(s); float x = Mid("CeibahBranch").x > 0f ? 1f : -1f; var g = InCe("CeibahBranch", from + to * 1.8f * wide, 0f, 1f, ceMat); g.SetParent(courseRoot, true); Vector3 up = Vector3.ProjectOnPlane(way == 0f ? Vector3.up : Vector3.up, to).normalized, r = to * x; g.rotation = Quaternion.LookRotation(Vector3.Cross(r, up), up); g.localScale = Vector3.Scale(g.localScale, new Vector3(wide, thick, thick)); g.name = "Branch"; if (leaves) for (int i = 0; i < 2; i++) { var c = InCe(i == 0 ? "CeibahCrown" : "CeibahCrownB", from + to * (8.6f * wide - 2.5f * i) + Vector3.up * 0.4f, s * 50f + 90f * i, 1.8f, ceMat); c.SetParent(g, true); } return g;
        }
        void BuildCourse(Course c)
        {
            if (courseRoot != null) Destroy(courseRoot.gameObject); foreach (var q in cfThings) if (q.mark != null) marks.Remove(q.mark); cfThings.Clear(); foreach (var x in cfShots) { if (x.mark != null) marks.Remove(x.mark); Destroy(x.view.gameObject); } cfShots.Clear(); foreach (var b in cfBits) bits.Remove(b); cfBits.Clear(); course = c; if (c == Course.None) return; BuildTrunk(); courseRoot = new GameObject("The way up").transform; courseRoot.SetParent(ceRoot, false); Mid("CeibahBranch"); string plan = c == Course.Storm ? CfStormWay : CfRound; cfLen = plan.Length * CfSlot; bool storm = c == Course.Storm; int n = 0; float a = 0f;
            for (int i = 0; i < plan.Length; i++)
            {
                float s = i * CfSlot; char k = plan[i]; if (k == '.') continue; var q = new CfThing { kind = k, s = s }; n++; bool leaves = storm && i > plan.Length / 3; float side = n % 2 == 0 ? 1f : -1f;
                if (k == 'L') { q.a = -CfWide - 1f; q.v = Limb(s, 0.6f, -1f, 1.25f, 1.1f, leaves); Moths(s, 4.8f); } else if (k == 'H') { q.a = CfWide + 1f; q.v = Limb(s, -0.6f, 1f, 1.25f, 1.1f, leaves); Moths(s, -4.8f); } else if (k == 'K') { q.a = 2f * Mathf.Sin(s); q.v = Limb(s, q.a, 0f, 1.5f, 1.25f, leaves); Moths(s, q.a + 5f * side); } else if (k == 'm') for (int j = 0; j < 4; j++) CfBit(s + j * 3f, 4f * Mathf.Sin(s + j * 0.5f));
                else if (k == 'O') { q.a = 4.5f * side; Limb(s - 0.8f, q.a, 0f, 0.8f, 1f, false); var t = new GameObject("Owlet").transform; t.SetParent(courseRoot, false); t.position = CF(s, q.a, 0.4f); t.rotation = Quaternion.LookRotation(CfRad(s, q.a)); t.localScale = Vector3.one * 1.9f; q.rig = WoodBody(t, 22, woodsMat_); q.v = t; var k_ = q; q.mark = new Mark { pos = t.position + Vector3.up * 1.2f, r = 2.1f, inside = true, foe = true, live = () => ceFly && !k_.off, hit = (p, d) => CfOwletOff(k_) }; marks.Add(q.mark); q.aim = Target_(() => CfOwletOff(k_)); }
                else if (k == 'F') { q.v = InCe("GrayLog", CF(s, 0f), 0f, 1.35f, woodMat); q.v.SetParent(courseRoot, true); q.v.gameObject.SetActive(false); } cfThings.Add(q);
            }
            InkNew(courseRoot); void Moths(float s, float a_) { if (n % 2 == 0) for (int j = -1; j < 2; j++) CfBit(s + j * 3f, a_); }
        }
        readonly List<Glint> cfBits = new List<Glint>(); void CfBit(float s, float a) { int was = bits.Count; AddGlint(CF(s, a)); for (int i = was; i < bits.Count; i++) cfBits.Add(bits[i]); }
        void CfOwletOff(CfThing q) { if (q.off) return; q.off = true; q.t = 0f; fx.Play("Fid5", 0.9f, 0.1f); fx.Burst(q.v.position + Vector3.up, new Color(0.8f, 0.7f, 0.95f), 26, 6f, 0.45f, 0.8f); q.rig?.Play("Flail", 0.05f); Fill(Charge.Soul, null, q.v.position); }

        void StartCourse(Course c)
        {
            BuildCourse(c); barkOn = sideOn = false; cfS = 0f; cfT = 0f; cfP = new Vector2(0f, 0f); cfV = Vector2.zero; spinT = 9f; cfGustT = 9f; owlT = 99f; heartScare = 0f; flexView.gameObject.SetActive(false); nyxView.gameObject.SetActive(true); nyxView.localScale = Vector3.one; rider?.SetVisible(true); sim.Reset(CF(0f, 0f), 0f); flyLook = 0f; Set(Mode.Fly); point = new Point_ { at = sim.Position, fly = true }; checkpoint = point.at; Calm(false); shadow.gameObject.SetActive(false); lamps.Clear(); CfCamera(0f, true); CeibahSky(1f);
        }

        /// <summary>The flight. Called instead of the free flying while a course is on.</summary>
        bool CfMoves(float dt)
        {
            if (course >= Course.Sky) return OwlMoves(dt); ceT += dt; ceClock += dt; cfT += dt; if (calmT > 0f) calmT -= dt; if (shake > 0f) shake -= dt; Vector2 st = ceAuto ? CfPilot() : input.Steer; bool spun = StepSpin(dt, st.x, input.MainPressed); float v = CfSpeed * Mathf.Lerp(0.6f, 1f, cfT); cfS += v * dt; cfV = Vector2.MoveTowards(cfV, new Vector2(st.x * CfSide, st.y * CfUp), CfAnswer * dt); cfP += cfV * dt; cfP.x += SpinPush * dt; StepCfGust(dt); cfP.x = Mathf.Clamp(cfP.x, -CfWide, CfWide); cfP.y = Mathf.Clamp(cfP.y, CfBack, CfOn);
            float at = cfS + cfP.y; Vector3 me = CF(at, cfP.x), rad = CfRad(at, cfP.x), right = CfRight(at, cfP.x), f = (Vector3.up * v + right * (cfV.x * 0.6f - 2f) + rad * 1.6f).normalized; sim.Position = me; sim.Yaw = Mathf.Atan2(-rad.x, -rad.z) * Mathf.Rad2Deg; sim.Pitch = 62f; sim.Bank = -cfV.x * 2.6f; sim.Speed = v; nyxView.SetPositionAndRotation(me, Quaternion.LookRotation(f, rad) * Quaternion.Euler(0f, 0f, -cfV.x * 2.6f + SpinAngle)); nyxRig?.Play("Fly", 0.2f, Spinning ? 2f : 1.1f); rider?.Play("Ride", 0.12f); if (Spinning) { safeT = Mathf.Max(safeT, 0.05f); fx.Mote(me + Random.insideUnitSphere * 1.6f, -f * 5f, spun ? Color.white : Gold, 0.4f, 0.5f); }
            StepHeart(dt, 0.30f); DrawBits(me, dt); StepCfThings(dt, me); if (!ceFly || inBlack != null) return true; StepCfShots(dt, me); if (!ceFly || inBlack != null) return true; CfCamera(dt, false); CeibahSky(1f); StepMoonOwl(dt); if (course == Course.Storm) StepCfStorm(dt); for (int i = 0; i < storeys.Count; i++) { float h = storeys[i].position.y - TrunkO.y - CfBase(cfS); bool on = h > -40f && h < 170f; if (storeys[i].gameObject.activeSelf != on) storeys[i].gameObject.SetActive(on); } if (cfS > cfLen - 6f) CfEnd(); return true;
        }
        void CfEnd() { var was = course; if (inBlack != null) return; Through(() => NextPart(was == Course.Round ? Ce.Branch : Ce.Steps)); }
        void CfCamera(float dt, bool now)
        {
            float a = cfP.x * 0.86f, h = CfBase(cfS) + cfP.y * 0.35f; Vector3 rad = CfRad(cfS, a), axis = new Vector3(TrunkO.x, TrunkO.y + h, TrunkO.z), eye = axis + rad * (BarkR + CfOff + 8.6f) + Vector3.down * 8.6f, look = axis + rad * (BarkR - 1f) + Vector3.up * 8f; camPos = now ? eye : Vector3.Lerp(camPos + Vector3.up * CfSpeed * dt, eye, 1f - Mathf.Exp(-9f * dt)); camYaw = sim.Yaw; cam.fieldOfView = now ? Fov + 6f : Mathf.Lerp(cam.fieldOfView, Fov + 6f, 4f * dt); cam.transform.SetPositionAndRotation(camPos + (shake > 0f ? new Vector3(Mathf.Sin(Time.time * 61f), Mathf.Sin(Time.time * 53f), 0f) * 0.12f * shake : Vector3.zero), Quaternion.LookRotation(look - camPos));
        }
        void CfHurt(Vector3 me, string words) { if (safeT > 0f || noHurt || Spinning) return; if (ceAuto) Debug.Log($"[Tour] ceibah flight hit at {cfS:0}: {words}"); ceLost++; shake = 0.7f; heartScare = 4f; fx.Burst(me, Color.white, 30, 6f, 0.5f, 0.7f); fx.Play("Pop", 0.9f); if (words != null && toastT <= 0f) Toast(words); SideNip(); }
        /// <summary>Flex's own heart: once a second, twice as quick when he is in danger.</summary>
        void StepHeart(float dt, float loud, float every = 1f) { if (heartScare > 0f) heartScare -= dt; heartT -= dt; heartGlow = Mathf.MoveTowards(heartGlow, 0f, dt * 1.6f); if (heartT <= 0f) { heartT = heartScare > 0f ? 0.55f : every; heartGlow = 1f; fx.Play("FlexHeart", loud); } } float heartGlow;

        void StepCfThings(float dt, Vector3 me)
        {
            foreach (var q in cfThings)
            {
                float d = q.s - cfS - cfP.y; if (q.v != null && q.kind != 'F' && !(q.kind == 'O' && q.off)) { bool on = d < 120f && d > -25f; if (q.v.gameObject.activeSelf != on) q.v.gameObject.SetActive(on); } if (q.kind == 'O' && q.off) { q.t += dt; if (q.t < 1.5f) q.v.SetPositionAndRotation(CF(q.s, q.a, 6f * q.t) + Vector3.up * (7f * q.t - 16f * q.t * q.t), Quaternion.Euler(q.t * 400f, 0f, 0f)); else q.v.gameObject.SetActive(false); continue; } if (q.done && q.kind != 'F') continue;
                switch (q.kind)
                {
                    case 'L': case 'H': case 'K': if (Mathf.Abs(d) < LimbHits) { bool hit = q.kind == 'L' ? cfP.x < LimbPast : q.kind == 'H' ? cfP.x > -LimbPast : Mathf.Abs(cfP.x - q.a) < LimbMid; if (hit) { q.done = true; CfHurt(me, null); } } else if (d < -LimbHits) { q.done = true; fx.Play("Whoosh", 0.35f, 0.1f); } break;
                    case 'F':
                        if (q.off) break; if (q.t < 0f) { if (d > 0f && d < FallSoon * CfSpeed + 0.5f) { q.t = 0f; q.a = Mathf.Clamp(cfP.x, -CfWide + 1.5f, CfWide - 1.5f); q.v.gameObject.SetActive(true); fx.Play("Crack", 1f, 0.1f); } break; }
                        q.t += dt; float up = (FallSoon - q.t) * (FallPace + CfSpeed); Vector3 p = CF(cfS + cfP.y, q.a) + Vector3.up * up; q.v.SetPositionAndRotation(p, Quaternion.LookRotation(CfRight(cfS, q.a)) * Quaternion.Euler(0f, 90f + 15f * Mathf.Sin(q.t * 5f), 20f * Mathf.Sin(q.t * 3f))); if (Mathf.Repeat(q.t, 0.06f) < dt) { fx.Mote(p + Random.insideUnitSphere * 1.5f, Vector3.up * 2f, new Color(0.75f, 0.7f, 0.85f), 0.4f, 0.8f); if (up > 0f) fx.Mote(CF(cfS + cfP.y + Random.Range(0f, Mathf.Min(up, 18f)), q.a + Random.Range(-1.6f, 1.6f)), Vector3.up * (CfSpeed - 5f), new Color(1f, 0.45f, 0.4f), 0.28f, 0.4f); }
                        if (!q.done && up < 1f) { q.done = true; if (Mathf.Abs(cfP.x - q.a) < FallHits) CfHurt(me, null); } if (up < -30f) { q.off = true; q.v.gameObject.SetActive(false); } break;
                    case 'O': q.v.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(me - q.v.position, Vector3.up) * 0.3f + CfRad(q.s, q.a)); q.mark.pos = q.v.position + Vector3.up * 1f; if (q.t < 0f && d < CfAcornFrom) { q.t = 0f; q.rig?.Restart("Push", 0.1f); fx.Play("Fid2", 0.7f, 0.1f); } if (q.t >= 0f) { bool before = q.t < 0.5f; q.t += dt; if (before && q.t >= 0.5f) CfThrow(q); if (q.t > 1.5f && d > 16f) { q.t = 0f; q.rig?.Restart("Push", 0.1f); } } if (d < 1f) q.done = true; break;
                    case 'G': if (d < 0f) { q.done = true; cfGustT = 0f; cfGustWay = -cfGustWay; fx.Play("Wind", 1f, 0.05f); if (TellOnce(3)) { tip = "The wind! Steer against it"; tipT = 3f; } } break;
                    case 'X': if (d < 0f) { q.done = true; owlT = 0f; fx.Play("BirdCry", 0.5f, 0.05f); if (TellOnce(4)) { Say("Nyx", "Did the moon just BLINK?"); } } break;
                }
            }
        }
        void CfThrow(CfThing q)
        {
            Vector3 from = q.v.position + Vector3.up * 0.6f; float time = Mathf.Clamp((q.s - cfS - cfP.y) / (CfSpeed + 9f), 0.5f, 1.6f); Vector3 to = CF(cfS + cfP.y + CfSpeed * time, cfP.x); var x = new CfShot { p = from, v = (to - from) / time, view = InCe("WoodAcorn", from, 0f, 1.5f, woodsMat_) }; InkNew(x.view); x.mark = new Mark { pos = from, r = 1.5f, inside = true, foe = true, live = () => ceFly && cfShots.Contains(x), hit = (p, d) => CfPop(x) }; marks.Add(x.mark); cfShots.Add(x);
        }
        void CfPop(CfShot x) { if (!cfShots.Remove(x)) return; marks.Remove(x.mark); fx.Play("Crack", 0.7f, 0.1f); fx.Burst(x.p, new Color(0.75f, 0.5f, 0.28f), 18, 6f, 0.4f, 0.6f); Destroy(x.view.gameObject); }
        void StepCfShots(float dt, Vector3 me) { for (int i = cfShots.Count - 1; i >= 0; i--) { var x = cfShots[i]; x.t += dt; x.p += x.v * dt; x.view.SetPositionAndRotation(x.p, Quaternion.Euler(x.t * 300f, 0f, 90f)); x.mark.pos = x.p; if ((x.p - me).sqrMagnitude < 2.2f) { bool spin = Spinning; CfPop(x); if (!spin) CfHurt(me, null); if (!ceFly || inBlack != null) return; continue; } if (x.t > 2.6f) CfPop(x); } }
        void StepCfGust(float dt)
        {
            if (cfGustT > CfWarn + CfBlows) return; bool was = cfGustT < CfWarn; cfGustT += dt; float k = cfGustT < CfWarn ? 0.25f : 1f; if (was && cfGustT >= CfWarn) fx.Play("Whoosh", 1f, 0.1f); if (k >= 1f) { cfP.x += cfGustWay * CfGust * dt; shake = Mathf.Max(shake, 0.15f); } Vector3 r = CfRight(cfS, cfP.x); for (int i = 0; i < 3; i++) if (Random.value < k) fx.Mote(CF(cfS + Random.Range(-4f, 16f), cfP.x - cfGustWay * 7f, Random.Range(-1f, 4f)), r * cfGustWay * Random.Range(22f, 34f) + Vector3.up * CfSpeed, new Color(0.85f, 0.88f, 1f), Random.Range(0.25f, 0.5f), 0.6f);
        }

        // ---------------------------------------------------------------- the night round the tree

        /// <summary>k: how light it is. The moon always stands ahead, a little to the right.</summary>
        void CeibahSky(float k)
        {
            sky.gameObject.SetActive(false); cam.farClipPlane = 520f; bool storm = course == Course.Storm; Color dark = storm ? new Color(0.095f, 0.115f, 0.215f) : new Color(0.115f, 0.16f, 0.33f); if (cfFlash > 0f) { cfFlash -= Time.deltaTime; dark = Color.Lerp(dark, new Color(0.55f, 0.58f, 0.8f), Mathf.Clamp01(cfFlash * 4f)); } RealmLight.Clock(330f); RealmLight.Mood(cam, 0f); RealmLight.Inside(cam, new Color(0.64f, 0.66f, 0.84f) * k, new Color(0.34f, 0.34f, 0.5f) * k, dark * k, storm ? 50f : 70f, storm ? 190f : 260f, 0.9f * k); Shader.SetGlobalColor("_RealmSun", new Color(0.25f, 0.27f, 0.34f) * k); still.SetFloat("_Glow", 1f); glowMat.SetFloat("_Glow", 1.1f);
            foreach (var s in strokes) if (s.t.gameObject.activeSelf) s.t.gameObject.SetActive(false); bool moon = !storm || cfS < 200f; ceMoon.enabled = ceMoonSoft.enabled = moon; if (!moon) return; float half = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad); moonAt = cam.transform.position + (cam.transform.forward + cam.transform.right * half * (cam.aspect < 1f ? 0.72f * cam.aspect : 0.5f * cam.aspect) + cam.transform.up * half * 0.62f).normalized * 160f; ceMoon.transform.SetPositionAndRotation(moonAt, cam.transform.rotation); ceMoonSoft.transform.SetPositionAndRotation(moonAt, cam.transform.rotation); ceMoon.transform.localScale = Vector3.one * 38f; ceMoonSoft.transform.localScale = Vector3.one * 95f;
        }
        Vector3 moonAt; float cfFlash, cfFlashNext = 4f;
        void StepMoonOwl(float dt) { owlT += dt; bool on = owlT < 4.2f; if (moonOwl.gameObject.activeSelf != on) moonOwl.gameObject.SetActive(on); if (!on) return; Transform c = cam.transform; moonOwl.SetPositionAndRotation(moonAt - c.forward * 6f + c.right * (-26f + 17f * owlT) - c.up * (10f - 3f * Mathf.Sin(owlT)), Quaternion.LookRotation(c.right * 0.8f - c.forward * 0.5f, c.up)); moonOwl.localScale = Vector3.one * 1.5f; moonOwlRig?.Play("Fly", 0.1f); }
        /// <summary>Rain, clouds of leaves, and now and then the whole sky lights up.</summary>
        void StepCfStorm(float dt) { for (int i = 0; i < 4; i++) fx.Mote(CF(cfS + Random.Range(8f, 30f), cfP.x + Random.Range(-8f, 8f), Random.Range(-1f, 6f)), Vector3.down * 30f + CfRight(cfS, 0f) * 6f, new Color(0.6f, 0.68f, 0.95f), 0.16f, 0.55f); cfFlashNext -= dt; if (cfFlashNext <= 0f) { cfFlashNext = Random.Range(5f, 9f); cfFlash = 0.45f; fx.Play("Boom", 0.5f, 0.25f); } }

        Vector2 CfPilot()
        {
            float want = 0f; foreach (var q in cfThings) { float d = q.s - cfS - cfP.y; if (d < -1.5f || d > 16f || q.done) continue; if (q.kind == 'L') { want = 4.6f; break; } if (q.kind == 'H') { want = -4.6f; break; } if (q.kind == 'K') { want = q.a + (q.a > 0f ? -4.5f : 4.5f); break; } } foreach (var q in cfThings) if (q.kind == 'F' && q.t >= 0f && !q.done) want = q.a > 0f ? q.a - 4.5f : q.a + 4.5f; return new Vector2(Mathf.Clamp((want - cfP.x) * 0.5f, -1f, 1f), 0f);
        }
        void CfPut(float s) { cfS = s; foreach (var q in cfThings) if (q.s < s) q.done = true; CfCamera(0f, true); } void CfNote() { Debug.Log($"[Tour] ceibah flight {course} at {cfS:0} of {cfLen:0} hearts {hearts} lost {ceLost} at {cfP}"); }
    }
}
