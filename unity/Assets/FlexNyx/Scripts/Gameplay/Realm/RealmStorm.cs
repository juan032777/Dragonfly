using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Storms: every ten minutes or so the sky darkens, rain falls and thunder rolls, and the thunderbird comes (RealmThunder.cs). Lightning is one slow
    /// swell of light, at least four seconds apart, never a flicker. When the storm has gone by day there is a rainbow for a while.
    /// </summary>
    public partial class RealmLevel
    {
        float storm, boltLight, rainbow, stormT, stormWait = 60f, boltWait, thunderIn = -1f, thunderLoud; bool stormOn, birdCame; Transform rainView; Renderer rainLook; AudioSource rain; LineRenderer[] sheet; float sheetT;
        const float StormLong = 215f, Omen = 24f; bool omenSaid;

        void SetUpStorm()
        {
            rainView = Piece("Rain", RainMesh(900), new Material(Resources.Load<Shader>("Realm/RealmRain"))); rainLook = rainView.GetComponent<Renderer>(); rainLook.enabled = false; sheet = Bolts(2); SetUpBird(); SetUpStones();
        }
        /// <summary>Thin streaks; each corner carries its streak's own place in the box of rain round the camera. The shader does the falling.</summary>
        static Mesh RainMesh(int n)
        {
            var v = new Vector3[n * 4]; var s = new Vector3[n * 4]; var t = new int[n * 6]; var r = new System.Random(7);
            for (int i = 0; i < n; i++)
            {
                var seed = new Vector3((float)r.NextDouble(), (float)r.NextDouble(), (float)r.NextDouble()); int q = i * 4, k = i * 6; for (int c = 0; c < 4; c++) { v[q + c] = new Vector3(c % 2 - 0.5f, c / 2, 0f); s[q + c] = seed; }
                t[k] = q; t[k + 1] = q + 2; t[k + 2] = q + 1; t[k + 3] = q + 1; t[k + 4] = q + 2; t[k + 5] = q + 3;
            }
            return new Mesh { name = "Rain", vertices = v, normals = s, triangles = t, bounds = new Bounds(Vector3.zero, Vector3.one * 200f) };
        }

        bool NearFalls => map.night != null && Night && (Falls(0f, 0f, 0f) - Me).sqrMagnitude < 130f * 130f; int GoalsDone { get { int n = 0; for (int i = 0; i < Goals; i++) if (GoalDone(i)) n++; return n; } }
        bool StormFree => place == Place.Out && !NearFalls && scene <= 0f && glance <= 0f && !results && !Racing && inBlack == null && mode != Mode.Rescue && (drop == DropState.Off || drop == DropState.Leave) && !PullReady && !tractorPull;
        /// <summary>First you only feel it: the wind picks up, the animals go quiet, the frogs in the village start to sing, thunder far away. Then the rain.</summary>
        void StartStorm() { stormOn = true; stormT = 0f; birdCame = beatThis = omenSaid = false; boltWait = Omen + 3f; fx.Play("Wind", 0.8f); }
        void StormOmen(float dt)
        {
            float was = stormT - dt; bool At(float t) => was < t && stormT >= t; if (At(2f)) foreach (var b in beasts) if (!b.air && fightT <= 0f) b.doing = Doing.Leave; if (At(6f)) { fx.Play("Croak", 0.6f, 0.3f); fx.Play("Wind", 0.9f); } if (At(8f)) fx.Play("Croak", 0.7f, 0.3f); if (At(9f)) Rumble(500f, 0.4f); if (At(15f)) { fx.Play("Wind", 1f); fx.Play("Croak", 0.6f, 0.3f); } if (At(18f)) Rumble(330f, 0.55f); if (At(Omen)) Rumble(200f, 0.75f);
            if (mode != Mode.Fly && Random.value < dt * (4f + stormT * 0.5f) || Random.value < dt * 6f) { Vector3 p = cam.transform.position + Random.insideUnitSphere * 14f; fx.Mote(p, new Vector3(9f, -1f, 4f), new Color(0.75f, 0.82f, 0.6f, 0.7f), 0.14f, 1.2f); } if (!omenSaid && stormT > 10f && !Talking) { omenSaid = true; StormWords(); }
        }
        void StormWords() { if (!save.sawStorm) { save.sawStorm = true; Say("Nyx", "Flex? Do you feel that? The birds have all stopped singing."); Say("Flex", "It's just rain. Rain can't fight."); } else Toast("A storm is coming"); }
        void EndStorm() { if (!stormOn) return; stormOn = false; stormWait = Random.Range(780f, 1020f); if (stormT > 60f && !beatThis && save.thunder && save.feathers == 0) { save.feathers = 1; Toast("Your storm feather is charged again"); } WetGrass(); if (!Night) rainbow = 1.6f; }

        /// <summary>Once a frame while the game runs, out in the open.</summary>
        void StepStorm(float dt)
        {
            if (stormOn)
            {
                stormT += dt; if (stormT < Omen + 1f) StormOmen(dt); if (bird == Bird.Duel && stormT > StormLong + 60f && !Infi) { Toast("The storm moves on, and he goes with it"); EndBird(true); } if (bird == Bird.Off && !birdCame && stormT > Omen + 14f && StormFree && fightT <= 0f && !Talking && (mode == Mode.Fly || mode == Mode.Walk)) { birdCame = true; if (!StartHunt()) BirdComes(); }
                if (bird == Bird.Off && stormT > (birdCame ? Omen + 20f : StormLong)) EndStorm();
            }
            else if (StormFree && !bot && save.welcomed && bird == Bird.Off && (GoalsDone >= 2 || save.sawStorm)) { stormWait -= dt; if (stormWait <= 0f && fightT <= 0f && !Talking && !calling && cargo == Cargo.Away) StartStorm(); }
            if (stormOn && storm > 0.6f && bird != Bird.Bow) { boltWait -= dt; if (boltWait <= 0f) { boltWait = Random.Range(6f, 11f); FarBolt(); } }
            StepBird(dt); StepStrike(dt); StepStones(dt, Me);
        }
        /// <summary>After the rain some of the moths you had already caught are back in the wet grass near you.</summary>
        void WetGrass() { int n = 0; Vector3 me = Me; for (int i = 0; i < moths.Count && n < 14; i++) if (moths[i].gone && (moths[i].pos - me).sqrMagnitude < 110f * 110f) { plants.Show(moths[i], true); save.moths.Remove(i); n++; } }

        /// <summary>A bolt somewhere far off in the picture. It never hits anything.</summary>
        void FarBolt()
        {
            float a = cam.transform.eulerAngles.y + Random.Range(-32f, 32f), far = Random.Range(170f, 420f); Vector3 p = cam.transform.position + Quaternion.Euler(0f, a, 0f) * Vector3.forward * far; p.y = Mathf.Max(0f, land.Height(p.x, p.z)); Vector3 top = p + new Vector3(Random.Range(-40f, 40f), 230f - p.y * 0.5f, Random.Range(-40f, 40f));
            Zigzag(sheet[0], top, p, 24, 11f, far * 0.030f, far * 0.0075f); int k = Random.Range(5, 9); Vector3 fork = sheet[0].GetPosition(k); Zigzag(sheet[1], fork, fork + new Vector3(Random.Range(-45f, 45f), -60f, Random.Range(-45f, 45f)), 7, 7f, far * 0.014f, far * 0.004f); sheetT = 0.5f; Lightning(0.5f); Rumble(far, 0.75f);
        }
        float lastLight = -9f;
        /// <summary>Never more than two in a second; with soft lightning on, only a faint slow glow.</summary>
        void Lightning(float how) { if (Time.time - lastLight < 0.55f) return; lastLight = Time.time; boltLight = Mathf.Max(boltLight, save.softFlash ? how * 0.3f : how); }
        void Rumble(float far, float loud) { thunderIn = far / 340f; thunderLoud = loud; }

        /// <summary>The look and the sound, every frame, whatever else is going on.</summary>
        void DrawStorm(float dt)
        {
            bool still_ = scene > 0f || results; if (still_ && storm > 0f && bird == Bird.Off) { stormOn = false; storm = Mathf.MoveTowards(storm, 0f, dt * 2f); } storm = Mathf.MoveTowards(storm, stormOn ? stormT < Omen ? 0.32f * stormT / Omen : 1f : 0f, dt / (stormOn ? 7f : 9f)); boltLight = boltLight < 0.01f ? 0f : boltLight * Mathf.Exp((save.softFlash ? -1.2f : -3.2f) * dt); if (rainbow > 0f && !stormOn) rainbow -= dt / 34f;
            bool out_ = place == Place.Out; float k = Mathf.SmoothStep(0f, 1f, storm), wet = Mathf.InverseLerp(0.45f, 1f, storm); RealmLight.Storm = out_ ? k : 0f; RealmLight.Flash = out_ ? boltLight : 0f; Shader.SetGlobalVector("_RealmStorm", out_ ? new Vector4(k, boltLight, Mathf.Clamp01(rainbow) * Mathf.Clamp01(1f - k * 1.6f) * (1f - RealmLight.Dark), 0f) : Vector4.zero);
            bool show = out_ && wet > 0.01f; if (rainLook.enabled != show) rainLook.enabled = show; if (show) { rainView.position = cam.transform.position; rainLook.sharedMaterial.SetFloat("_Power", wet); }
            if (thunderIn >= 0f) { thunderIn -= dt; if (thunderIn < 0f) fx.Play("Thunder", (out_ ? 1f : 0.35f) * thunderLoud, 0.12f); }
            if (sheetT > 0f) { sheetT -= dt; float a = Mathf.Clamp01(sheetT * 2.4f); foreach (var l in sheet) Fade(l, out_ ? a : 0f, Volt); }
            if (rain == null && storm > 0f) { rain = gameObject.AddComponent<AudioSource>(); rain.clip = Resources.Load<AudioClip>("Music/Rain"); rain.loop = true; rain.playOnAwake = false; rain.volume = 0f; } if (rain != null) { float v = wet * (out_ ? 0.34f : 0.10f); if (v > 0f && !rain.isPlaying) rain.Play(); rain.volume = v; if (v <= 0f && rain.isPlaying) rain.Stop(); }
            if (out_) RealmLight.Fog(Mathf.Lerp(260f, 150f, k), Mathf.Lerp(1500f, 1050f, k));
        }

        // ---------------------------------------------------------------- lightning lines: a wide soft one with a thin bright one in it

        static readonly Color Volt = new Color(0.62f, 0.88f, 1f), Warn = new Color(0.45f, 0.80f, 1f); static Material lineMat;
        LineRenderer[] Bolts(int n) { var a = new LineRenderer[n]; for (int i = 0; i < n; i++) a[i] = NewLine(true); return a; }
        LineRenderer NewLine(bool child)
        {
            if (lineMat == null) lineMat = new Material(Shader.Find("Sprites/Default")) { renderQueue = 3120 }; var go = new GameObject("Lightning"); go.transform.SetParent(transform, false); var l = go.AddComponent<LineRenderer>(); l.sharedMaterial = lineMat; l.useWorldSpace = true; l.alignment = LineAlignment.View; l.numCornerVertices = 2; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; l.receiveShadows = false; l.enabled = false;
            if (child) { var c = NewLine(false); c.transform.SetParent(go.transform, false); c.name = "core"; } return l;
        }
        static LineRenderer Core(LineRenderer l) => l.transform.GetChild(0).GetComponent<LineRenderer>();
        static void Zigzag(LineRenderer l, Vector3 a, Vector3 b, int n, float wild, float wide, float thin)
        {
            var c = Core(l); l.positionCount = c.positionCount = n; Vector3 d = (b - a).normalized, u = Vector3.Cross(d, Mathf.Abs(d.y) > 0.9f ? Vector3.right : Vector3.up).normalized, w = Vector3.Cross(d, u); for (int i = 0; i < n; i++) { float k = i / (n - 1f), m = wild * Mathf.Sin(k * Mathf.PI) + (i > 0 && i < n - 1 ? wild * 0.35f : 0f); Vector3 p = Vector3.Lerp(a, b, k) + (u * Random.Range(-1f, 1f) + w * Random.Range(-1f, 1f)) * m; l.SetPosition(i, p); c.SetPosition(i, p); } l.widthMultiplier = wide; c.widthMultiplier = thin;
        }
        static void Straight(LineRenderer l, Vector3 a, Vector3 b, float wide, float thin) { var c = Core(l); l.positionCount = c.positionCount = 2; l.SetPosition(0, a); l.SetPosition(1, b); c.SetPosition(0, a); c.SetPosition(1, b); l.widthMultiplier = wide; c.widthMultiplier = thin; }
        static void Fade(LineRenderer l, float a, Color tint) { var c = Core(l); bool on = a > 0.01f; l.enabled = c.enabled = on; if (!on) return; var soft_ = tint; soft_.a = 0.34f * a; l.startColor = l.endColor = soft_; var hot = Color.Lerp(tint, Color.white, 0.72f); hot.a = a; c.startColor = c.endColor = hot; }
    }
}
