using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Gameplay.Hub;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The Earth realm, build steps 1 and 2: 1,300 m of open world. Fly as Nyx or walk as Flex whenever you like, shoot things open, light lanterns.
    /// Land, layout and models are made by Tools/realm and Tools/art/props_realm.py; this puts them together and runs the player.
    /// Parts: RealmShots.cs (FIRE), RealmGuns.cs (found guns, holding and aiming), RealmFight.cs (the Greys), RealmNyx.cs (Nyx helping),
    /// RealmDrop.cs (the Light Drop), RealmHud.cs (screen).
    /// </summary>
    public partial class RealmLevel : MonoBehaviour
    {
        public const string SceneName = "Test_Realm", SaveId = "earth";
        enum Mode { Fly, Landing, Walk, Mounting, Rescue }

        [System.NonSerialized] public HubTuning tuning = new HubTuning();
        RealmLayout map; RealmLand land; RealmSolids solids; RealmPlants plants; PropSet props;
        HubFlight sim; RealmWalk walk; RealmInput input; RealmSave save; LevelFx fx;
        Camera cam; Material still, sway, bob, glowMat;
        Transform nyxView, flexView, sky, shadow; CharacterRig nyxRig, rider, flexRig;
        Mode mode; float modeT; Vector3 from, to, camPos; float camYaw, camPitch, flyLook;
        int hearts, maxHearts = 3; float safeT, paintT; bool paused;
        RealmLayout.Area here;
        class Lantern { public RealmLayout.Area area; public GameObject light; public bool lit; }
        readonly List<Lantern> lanterns = new List<Lantern>();
        List<RealmPlants.Item> moths;

        void Awake()
        {
            LevelLooks.Wear("");
            Application.targetFrameRate = 60; testKeys = Application.isEditor || (Application.absoluteURL ?? "").Contains("?dev");
            tuning.cruiseSpeed = 15.5f; tuning.ceiling = 222f; tuning.islandRadius = 650f; tuning.windStartRadius = 640f; tuning.windBand = 45f; tuning.hardRadius = 708f; tuning.camBack = 7.6f; tuning.camUp = 2.9f; tuning.speedChange = 11f; tuning.landMaxAltitude = 16f;
            map = RealmLayout.Load(); land = new RealmLand(); solids = new RealmSolids(land, map); props = PropSet.Load("realm"); save = GameState.Data.Realm(SaveId); if (save.build < Build) NewRun();
            fx = gameObject.AddComponent<LevelFx>();
            cam = Camera.main; if (cam == null) cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
            var sun = new GameObject("Sun").AddComponent<Light>(); sun.transform.SetParent(transform, false); RealmLight.Day(cam, sun); shine = new RealmShine(cam, transform, save.glow);
            MakeMaterials(); SetUpMothLook(); land.Build(transform, ground); BuildWaterAndSky(); BuildLandmarks();
            plants = new RealmPlants(); var single = new HashSet<string>(map.breaks) { "Moth" }; plants.Load(props, still, sway, bob, single);
            SetUpBreakables(); SetUpMoths(); BuildLanterns(); BuildPlayer(); SetUpGreys(); SetUpBeasts(); SetUpGuns(); SetUpDrop(); SetUpHome(); SetUpLife(); SetUpFinds(); SetUpShip(); SetUpTalkers(); SetUpTime(); SetUpNight(); SetUpStorm(); SetUpMap(); SetUpCamps(); SetUpGiant(); SetUpTree(); SetUpBog(); SetUpWeapons(); SetUpOutfits(); SetUpFun(); SetUpExtras(); SetUpSurprises(); SetUpTrail(); SetUpBeach(); SetUpBogDoors(); SetUpWoodsDoors(); SetUpCeibahDoors(); SetUpLevels(); SetUpTeach(); SetUpCracks(); SetUpSecrets(); SetUpBodies(); SetUpWild(); SetUpHouses(); GameState.Saving += CountAll; GameState.CanAutosave = CalmNow;

            sim = new HubFlight(tuning) { GroundHeight = (x, z) => solids.Floor(x, z, sim.Position.y + 0.6f) };
            walk = new RealmWalk(solids, land) { glide = Did(Big_.Glide) }; input = new RealmInput { UiScale = () => UiScale, RoleAt = RoleAt };
            SetHearts(); hearts = maxHearts; ApplySpeed(); diffOpen = !Difficulty.Picked;
            var l = save.lantern >= 0 && save.lantern < lanterns.Count ? lanterns[save.lantern] : null;
            if (l != null) StandAt(LanternSpot(l), Bearing(LanternSpot(l), Vector3.zero)); else StandAt(new Vector3(map.start.x, land.Height(map.start.x, map.start.z), map.start.z), map.start.yaw); Shelter(walk.Position);
            land.Update(camPos, true); if (l != null && save.runTime > 30f && !bot && !Movies.MovieNight.On) IntoHouse(save.lantern); fx.PlayMusic(RealmMusic); BuildHud(); OldScenes(); if (testKeys && PlayerPrefs.GetInt("RealmBot", 0) == 1) BotOn();
        }

        /// <summary>Raise this when a new test version should start everyone from the beginning again.</summary>
        const int Build = 5;
        void NewRun() { NewFinds(); save.build = Build; save.dayStart = Now; save.sawNight = save.folkFriend = save.trickster = save.foxGift = save.note = save.shell = save.pearl = save.sawFalls = save.groveChest = save.thunder = save.sawStorm = save.sawHunt = save.toldStone = save.stoneChest = false; save.feathers = save.stones = save.heartPieces = save.bigs = save.looks = save.hearts9 = save.drawings = save.waveMedal = save.saved = save.geraldFlights = save.crab = save.crabBest = save.crabTune = save.crabDay = save.trail = save.beach = 0; save.river = save.woods = save.woodsAt = save.woodsMiss = 0; save.ceibah = save.ceibahAt = save.bossTries = 0; save.ceibahBest = save.ceibahClock = save.bossBest = 0f; save.woodsBest = 0f; save.trailBest = 0f; save.crabGift = false; save.hordeBest = 0f; save.cracks = 0; save.mothSum = 0; save.rackTold = false; GameState.Data.moves = 0; save.stoneLooks = 0; save.gunsKnown = save.gunFinds = save.gunSeen = 0; GameState.Data.guns = new GunSave { moved = true }; save.gunGift = false; save.taught = save.doorsSeen = 0; save.welcomedAt = 0f; save.explored.Clear(); save.blooms = save.fliesCaught = 0; save.lantern = -1; save.lit.Clear(); save.seen.Clear(); save.moths.Clear(); save.runTime = 0f; save.welcomed = save.awake = save.beam = save.shipDown = save.boarded = save.page = save.lunch = false; save.ships = save.dropsWon = save.follow = save.clues = save.campsBeaten = save.aliens = save.creatures = save.heartsLost = save.runMoths = save.souls = save.golden = save.soulsEaten = 0; save.gun0 = save.gun1 = -1; save.ammo0 = save.ammo1 = 0; GameState.MarkDirty(); }

        // ---------------------------------------------------------------- building

        Material ground;
        static Texture2D Raw(string name, int size, TextureFormat f, bool linear, FilterMode filter, TextureWrapMode wrap, bool mips)
        {
            var t = new Texture2D(size, size, f, false, linear) { filterMode = filter, wrapMode = wrap, name = name }; var b = Resources.Load<TextAsset>("Realm/" + name).bytes;
            t.LoadRawTextureData(b); t.Apply(false);
            if (!mips) return t;
            var m = new Texture2D(size, size, TextureFormat.RGBA32, true, linear) { filterMode = FilterMode.Trilinear, wrapMode = wrap, name = name }; var px = new Color32[size * size]; for (int i = 0; i < px.Length; i++) px[i] = new Color32(b[i], b[i], b[i], 255); m.SetPixels32(px); m.Apply(true, true); Destroy(t); return m;
        }

        void MakeMaterials()
        {
            var pal = Raw("Palette", 32, TextureFormat.RGBA32, false, FilterMode.Point, TextureWrapMode.Clamp, false); var glow = Raw("PaletteGlow", 32, TextureFormat.RGBA32, false, FilterMode.Point, TextureWrapMode.Clamp, false);
            Material Lit(float sway_, float bob_) { var m = new Material(Resources.Load<Material>("Realm/RealmLit")) { enableInstancing = true }; m.SetTexture("_BaseMap", pal); m.SetTexture("_GlowMap", glow); m.SetFloat("_Sway", sway_); m.SetFloat("_Bob", bob_); return m; }
            still = Lit(0f, 0f); sway = Lit(1f, 0f); bob = Lit(0f, 1f); glowMat = Lit(0f, 0f); glowMat.SetFloat("_Glow", 1.15f);
            noise = Raw("Noise", 256, TextureFormat.R8, true, FilterMode.Bilinear, TextureWrapMode.Repeat, true);
            var pic = Resources.Load<Texture2D>("Realm/Ground"); pic.wrapMode = TextureWrapMode.Clamp; pic.anisoLevel = 4;
            ground = new Material(Resources.Load<Shader>("Realm/RealmGround")); ground.SetTexture("_BaseMap", pic); ground.SetTexture("_Noise", noise);
        }
        Texture2D noise; Material water;

        void BuildWaterAndSky()
        {
            var wm = water = new Material(Resources.Load<Shader>("Realm/RealmWater")); wm.SetTexture("_Depth", Raw("EarthDepth", 512, TextureFormat.R8, true, FilterMode.Bilinear, TextureWrapMode.Clamp, false)); wm.SetTexture("_Noise", noise);
            var sea = Quad("Water", 4000f, wm);
            var sm = new Material(Resources.Load<Shader>("Realm/RealmSky")); sm.SetTexture("_Noise", noise);
            sky = Piece("Sky", HubArt.LowSphere(20, 12), sm); sky.localScale = Vector3.one * 2600f;
            var fm = new Material(Resources.Load<Shader>("Realm/RealmFall")); fm.SetTexture("_Noise", noise);
            foreach (var f in map.falls) Piece("Waterfall", Ribbon(f), fm);
        }

        Transform Piece(string name, Mesh mesh, Material m)
        {
            var go = new GameObject(name); go.transform.SetParent(transform, false); go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; return go.transform;
        }
        Transform Quad(string name, float size, Material m)
        {
            float h = size / 2f; var mesh = new Mesh { name = name, vertices = new[] { new Vector3(-h, 0, -h), new Vector3(-h, 0, h), new Vector3(h, 0, h), new Vector3(h, 0, -h) }, uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right }, normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up }, triangles = new[] { 0, 1, 2, 0, 2, 3 } };
            mesh.RecalculateBounds(); return Piece(name, mesh, m);
        }

        /// <summary>A strip of falling water through the given points.</summary>
        static Mesh Ribbon(RealmLayout.Fall f)
        {
            int n = f.p.Length / 3; var v = new Vector3[n * 2]; var uv = new Vector2[n * 2]; var c = new Color[n * 2]; var t = new int[(n - 1) * 6]; float run = 0f; Vector3 P(int i) => new Vector3(f.p[3 * i], f.p[3 * i + 1], f.p[3 * i + 2]);
            Vector3 flat = P(n - 1) - P(0); flat.y = 0f; Vector3 side = Vector3.Cross(Vector3.up, flat.normalized);
            for (int i = 0; i < n; i++)
            {
                if (i > 0) run += Vector3.Distance(P(i), P(i - 1)); float w = f.w * (0.5f + 0.28f * i / (n - 1)); v[2 * i] = P(i) - side * w; v[2 * i + 1] = P(i) + side * w; uv[2 * i] = new Vector2(0f, run); uv[2 * i + 1] = new Vector2(1f, run);
                float a = Mathf.Clamp01(i / 1.5f) * (n < 12 ? Mathf.Clamp01((n - 1 - i) / 2.5f) : 1f); c[2 * i] = c[2 * i + 1] = new Color(1, 1, 1, a);
                if (i < n - 1) { int k = i * 6, q = i * 2; t[k] = q; t[k + 1] = q + 1; t[k + 2] = q + 2; t[k + 3] = q + 1; t[k + 4] = q + 3; t[k + 5] = q + 2; }
            }
            var m = new Mesh { name = "Fall", vertices = v, uv = uv, colors = c, triangles = t }; m.RecalculateBounds(); return m;
        }

        GameObject Spawn(string name, Vector3 at, Quaternion turn, float scale, Material m = null)
        {
            var p = props != null ? props.Get(name) : null; if (p == null) { Debug.LogWarning("[Realm] model missing: " + name); return null; }
            var go = Instantiate(p, at, turn * p.transform.localRotation, transform); go.name = name; go.transform.localScale = p.transform.localScale * scale;
            foreach (var r in go.GetComponentsInChildren<Renderer>()) { r.sharedMaterial = m != null ? m : still; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; }
            return go;
        }

        void BuildLandmarks() { foreach (var p in map.props) if (p.name == "Pond") { var m = new Material(water); m.SetFloat("_Pond", 0.3f); var d = Quad("Pond", 26f, m); d.position = new Vector3(p.x, p.y, p.z); } else { var g = Spawn(p.name, new Vector3(p.x, p.y, p.z), Quaternion.Euler(p.pitch, p.yaw, 0f), p.scale); if (g != null && p.name.StartsWith("Umbrella")) cloths.Add((g.GetComponentInChildren<Renderer>(), g.transform.position + Vector3.up * 3.3f, 2.4f)); } }

        void BuildLanterns()
        {
            for (int i = 0; i < map.areas.Length; i++)
            {
                var a = map.areas[i]; var at = new Vector3(a.lx, a.ly, a.lz); var turn = Quaternion.Euler(0f, i * 47f, 0f); Spawn("Lantern", at, turn, 1f);
                var l = new Lantern { area = a, light = Spawn("LanternLight", at, turn, 1f, glowMat), lit = save.lit.Contains(a.name) };
                if (l.light != null) { var g = fx.Glow(transform, new Color(1f, 0.72f, 0.3f) * 0.7f, 3.4f); g.transform.position = at + turn * new Vector3(-0.62f, 1.95f, 0f); g.transform.SetParent(l.light.transform, true); l.light.SetActive(l.lit); }
                lanterns.Add(l);
            }
        }

        void BuildPlayer()
        {
            nyxView = new GameObject("Nyx").transform; nyxView.SetParent(transform, false); flexView = new GameObject("Flex (on foot)").transform; flexView.SetParent(transform, false);
            nyxRig = CharacterRig.SpawnNyx(nyxView, tuning.nyxLength, Vector3.forward); flexRig = CharacterRig.SpawnFlex(flexView, tuning.flexHeight, Vector3.forward);
            if (nyxRig != null) { rider = CharacterRig.SeatRider(nyxRig); nyxRig.Play("Hover", 0f); }
            flexRig?.Brighten(1.7f); rider?.Brighten(1.7f); nyxRig?.Brighten(1.35f);     // bright enough for the bloom to catch
            // A soft round shadow under whoever you are, so heights are easy to judge.
            var sm = new Material(Shader.Find("Sprites/Default")) { color = new Color(0.02f, 0.05f, 0.04f, 0.5f), renderQueue = 2990 }; sm.mainTexture = SoftDisc(); shadow = Quad("Shadow", 1f, sm);
        }
        static Texture2D SoftDisc()
        {
            const int N = 64; var t = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var px = new Color32[N * N];
            for (int i = 0; i < px.Length; i++) { float d = Vector2.Distance(new Vector2(i % N + 0.5f, i / N + 0.5f), Vector2.one * N / 2f) / (N / 2f); px[i] = new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((1f - d) * 1.6f))); }
            t.SetPixels32(px); t.Apply(); return t;
        }

        // ---------------------------------------------------------------- the loop

        void Update()
        {
            if (goldFilm) return; float dt = Mathf.Min(Time.deltaTime, 0.05f); input.Poll(dt); if (Movies.MovieNight.On) { if (StepWatch()) return; } else if (input.PausePressed && teach == null && (paused || scene <= 0f && glance <= 0f)) { paused = !paused; if (paused) OpenHome(); else settings = howOpen = false; } if (input.BagPressed && ride == null && !Movies.MovieNight.On) OpenBag();
            if (testKeys) TestKeys();
#if UNITY_EDITOR
            StepTour(dt);
#endif
            BotStep(dt); TrailBot(dt); BeachBot(dt); StepBlack(dt); StepLook(dt); if (!paused && teach == null) StepTalk(dt); if (!paused) StepLesson();
            if (scene > 0f) { if (SkipAsked("StepScene", scene)) { quick = true; fx.Quiet = true; try { for (int i = 0; i < 600 && scene > 0f; i++) StepScene(0.05f); } catch (System.Exception e) { Debug.LogException(e); } finally { quick = false; fx.Quiet = false; } Hush(); shake = 0f; } else { StepScene(dt); if (scene <= 0f) MarkScene("StepScene"); } }
            else if (glance > 0f) { if (!paused) StepGlance(dt); }
            else if (ride != null) { if (!paused && inBlack == null) StepRide(dt); }
            else if (!paused && !results && !PageOpen && inBlack == null)
            {
                modeT += dt; playT += dt; save.runTime += dt; if (safeT > 0f) safeT -= dt;
                switch (mode) { case Mode.Fly: if (BirdHas) Carried(dt); else Fly(dt); break; case Mode.Landing: Landing(dt); break; case Mode.Walk: if (gunner != null) Gunner(dt); else Walk(dt); break; case Mode.Mounting: Mounting(dt); break; case Mode.Rescue: Rescue(dt); break; }
                StepMount(dt); StepScale(); StepGold(dt); StepHavens(dt); StepCloths(); StepSpecials(dt); StepSecrets(dt); StepTractor(dt); StepLoose(dt); StepThings(); StepShots(dt); StepFight(dt); StepBeasts(dt); StepGuns(dt); StepSouls(dt); StepNyx(dt); StepSpinMove(dt); if (place == Place.Out) { StepPull(dt); StepDrop(dt); StepFinds(dt); StepWorld(dt); StepShipOut(dt); StepTalkers(dt); StepNight(dt); StepStorm(dt); StepPrize(dt); StepMap(dt); StepCamps(dt); StepGiant(dt); StepTree(dt); StepBog(dt); StepWeapons(dt); StepSurprises(dt); StepBeats(dt); StepConga(dt, Me); StepSurf(dt, Me); StepLessons(dt, Me); StepConcert(dt, Me); StepExtras(dt); StepOutfits(dt); StepIntro(); StepHow(); StepCampLook(dt); } else { if (bigT > 0f) bigT -= dt; if (shake > 0f) shake -= dt; } StepPlaces(dt); StepRest(); StepGoals(dt); StepHud(dt); StepGuide(dt); StepTeach(dt);
            }
            SkipRepeats(); StepSnap(); if (!paused) DrawStorm(dt); StepTime(dt); shine.Step(fps, mood, place == Place.Out ? RealmLight.Dark : 0f); sky.position = cam.transform.position; StepToon(); if (place == Place.Trail) DrawClumps(); else if (place == Place.Beach) DrawBeach(); SendLamps(); StepGunPage(); StepPause(); DrawSwarm(dt); DrawMoths(); DrawNight(dt); if (place == Place.Out) { land.Update(cam.transform.position); plants.Draw(cam, scene > 0f || results || glance > 0f ? sceneLook : Me + Vector3.up); }
            StepReport(); fps = Mathf.Lerp(fps, 1f / Mathf.Max(0.001f, Time.unscaledDeltaTime), 0.04f);
        }
        /// <summary>Seconds since this page was opened.</summary>
        float playT; int faceTest; RealmShine shine; float fps = 60f; bool flexShown = true;

        Vector3 Me => mode == Mode.Walk || mode == Mode.Mounting || mode == Mode.Rescue ? walk.Position : sim.Position;
        void Set(Mode m) { mode = m; modeT = 0f; }
        static float Bearing(Vector3 a, Vector3 b) => Mathf.Atan2(b.x - a.x, b.z - a.z) * Mathf.Rad2Deg;

        bool CanLand
        {
            get
            {
                Vector3 p = sim.Position; float y = solids.Floor(p.x, p.z, p.y); if (y < 0.12f || p.y - y > tuning.landMaxAltitude) return false;
                return y > land.Height(p.x, p.z) + 0.05f || land.Slope(p.x, p.z, out _) < 0.62f;
            }
        }

        void Fly(float dt)
        {
            if (WaveMoves(dt)) return;
            StepStop(dt); sim.Step(input.Steer, input.Main, dt); if (FreeSpins) { StepSpin(dt, input.Steer.x, false, true); if (Spinning) { safeT = Mathf.Max(safeT, 0.15f); sim.Position += Quaternion.Euler(0f, sim.Yaw, 0f) * Vector3.right * SpinPush * dt; if (Random.value < dt * 45f) fx.Mote(sim.Position + Random.insideUnitSphere * 1.6f, sim.Forward * sim.Speed * 0.5f, Gold, 0.35f, 0.5f); } }
            Vector3 body = sim.Position - Vector3.up * 0.6f; if (solids.Push(ref body, 1.15f, 1.5f)) { sim.Position.x = body.x; sim.Position.z = body.z; }
            float roof = solids.Ceiling(sim.Position); if (sim.Position.y > roof - 0.9f) sim.Position.y = roof - 0.9f;
            nyxView.SetPositionAndRotation(sim.Position + Vector3.up * (Hovering ? 0.16f * Mathf.Sin(Time.time * 2.3f) : 0f), Quaternion.Euler(-sim.Pitch, sim.Yaw, sim.Bank + (FreeSpins ? SpinAngle : 0f)));
            if (nyxRig != null) { if (Hovering) nyxRig.Play("Hover", 0.25f); else if (sim.Pitch < -14f) nyxRig.Play("Dive", 0.15f); else if (sim.Pitch > 8f || sim.Boosting) nyxRig.Play("Fly", 0.1f, sim.Boosting ? 1.7f : 1.3f); else nyxRig.Play("Glide", 0.3f); }
            rider?.Play("Ride", 0.12f);
            FlyCamera(dt); PutShadow(sim.Position, 2.6f);
            if (input.ActionPressed && CanLand) { from = sim.Position; to = sim.Position; to.y = solids.Floor(to.x, to.z, to.y) + tuning.nyxParkHover; Set(Mode.Landing); fx.Play("Flap", 0.7f); }
        }

        void Landing(float dt)
        {
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(modeT / 0.6f)); sim.Position = Vector3.Lerp(from, to, k);
            nyxView.SetPositionAndRotation(sim.Position, Quaternion.Euler(Mathf.Lerp(-sim.Pitch, 0f, k), sim.Yaw, Mathf.Lerp(sim.Bank, 0f, k))); nyxRig?.Play("Hover", 0.2f); FlyCamera(dt); PutShadow(sim.Position, 2.6f);
            if (modeT < 0.6f) return;
            var spot = to + Quaternion.Euler(0f, sim.Yaw, 0f) * Vector3.right * 1.4f; float y = solids.Floor(spot.x, spot.z, to.y); if (y < 0.1f || Mathf.Abs(y - (to.y - tuning.nyxParkHover)) > 1.2f) spot = to;
            spot.y = to.y - tuning.nyxParkHover; StandAt(spot, sim.Yaw, true); fx.Play("Pop", 0.4f);
        }

        /// <summary>Put Flex on his feet here, Nyx hovering beside him.</summary>
        void StandAt(Vector3 at, float yaw, bool keepCamera = false)
        {
            walk.Reset(at, yaw); bodyYaw = yaw; camYaw = yaw; camPitch = 0f; rider?.SetVisible(false); flexView.gameObject.SetActive(true); flexRig?.Play("Idle", 0f); Set(Mode.Walk);
            if (!keepCamera) { nyxView.position = NyxSpot(); nyxView.rotation = Quaternion.Euler(0f, yaw, 0f); camPos = WalkCameraWant(); cam.transform.SetPositionAndRotation(camPos, Quaternion.LookRotation(walk.Position + Vector3.up * 1.3f - camPos)); }
            SyncFlex();
        }

        Vector3 NyxSpot() => nestOn ? NestO + Quaternion.Euler(0f, camYaw, 0f) * new Vector3(cam.aspect < 1f ? 4.6f : 9f, 9.2f + 0.3f * Mathf.Sin(Time.time * 2.1f), 2f) : pushHeld && place == Place.Beach ? bigShell.position - bigShell.forward * 1.2f + Vector3.up * (2.4f + 0.12f * Mathf.Sin(Time.time * 6f)) + bigShell.right * (Vector3.Dot(Me - bigShell.position, bigShell.right) > 0f ? -4.2f : 4.2f) : listenTo != null && place == Place.Out ? ListenSpot() : slingNext != null ? slingNext.at + Vector3.up * (0.2f * Mathf.Sin(Time.time * 2.1f)) : JarOn && place != Place.Trail && place != Place.Beach ? walk.Position + Quaternion.Euler(0f, camYaw, 0f) * new Vector3(cam.aspect < 1f ? 1.9f : 3.6f, 2.9f + Mathf.Sin(Time.time * 2.1f) * 0.16f, 4.6f) : place == Place.Trail ? walk.Position + Quaternion.Euler(0f, camYaw, 0f) * (walk.Position.z < TrailRoute.O.z + 320f || walk.Position.z > TrailRoute.O.z + 950f ? new Vector3(cam.aspect < 1f ? 2.9f : 4.2f, 3.4f + Mathf.Sin(Time.time * 2.1f) * 0.16f, 5.6f) : new Vector3(1.7f, 3.0f + Mathf.Sin(Time.time * 2.1f) * 0.12f, 3.6f)) : place == Place.Crab && walk.Position.z > CrabO.z + 90f ? walk.Position + Quaternion.Euler(0f, camYaw, 0f) * new Vector3(-2.5f, 1.7f + Mathf.Sin(Time.time * 2.1f) * 0.12f, 1.4f) : place != Place.Out && place != Place.Beach ? walk.Position + Quaternion.Euler(0f, camYaw, 0f) * new Vector3(2.0f, 2.3f + Mathf.Sin(Time.time * 2.1f) * 0.12f, 0.2f) : walk.Position + Quaternion.Euler(0f, camYaw, 0f) * new Vector3(cam.aspect < 1f ? 2.7f : 4.2f, 3.5f + Mathf.Sin(Time.time * 2.1f) * 0.16f, 5.2f);     // up and to the side of the picture, never across it

        void Walk(float dt)
        {
            if (SlingMoves(dt) || TrailMoves(dt)) return; bool glass = StepScope(dt); Vector2 s = glass ? Vector2.zero : Wade(input.Steer, dt); float c = Mathf.Cos(camYaw * Mathf.Deg2Rad), n = Mathf.Sin(camYaw * Mathf.Deg2Rad); var move = new Vector2(s.x * c + s.y * n, -s.x * n + s.y * c);
            if (Aiming && input.Fire) move *= GunInfo.Of(arms.Current).slow; StepTurbo(dt); walk.Step(move, input.MainPressed, input.Main, dt); float v = walk.Velocity.magnitude;
            // He faces the way he runs. Aiming turns his upper body; his feet only follow when he stands still or the target is behind him.
            float aimAt = Mathf.Atan2(aimDir.x, aimDir.z) * Mathf.Rad2Deg; bool target = Aiming && Target, still = move.sqrMagnitude < 0.02f; if (target && still) walk.Yaw = Mathf.MoveTowardsAngle(walk.Yaw, aimAt, 720f * dt);
            bool behind = target && !still && Mathf.Abs(Mathf.DeltaAngle(walk.Yaw, aimAt)) > 100f; bodyYaw = Mathf.MoveTowardsAngle(bodyYaw, behind ? aimAt : walk.Yaw, 1100f * dt); SyncFlex();
            if (walk.JustJumped) fx.Play("Flap", 0.6f, 0.06f); if (walk.JustDoubled) fx.Play("Flap", 0.8f, 0.06f); if (walk.JustBounced) { fx.Play("Pop", 0.8f, 0.1f); fx.Burst(walk.Position, new Color(0.9f, 0.7f, 1f), 10, 2.5f, 0.25f, 0.5f); }
            if (walk.JustLanded) fx.Burst(walk.Position + Vector3.up * 0.1f, new Color(0.8f, 0.75f, 0.55f) * 0.5f, 6, 1.6f, 0.2f, 0.35f);
            if (flexRig != null)
            {
                if (walk.JustJumped) flexRig.Restart("Jump"); else if (walk.JustDoubled || walk.JustBounced) flexRig.Restart("DoubleJump");
                else if (walk.Gliding) flexRig.Play("Glide", 0.18f); else if (!walk.OnGround) { if (walk.VY < -3f) flexRig.Play("Fall", 0.2f); }
                else if (v > 4.2f) flexRig.Play("Run", 0.16f, (behind ? -1f : 1f) * (1.05f + v * 0.115f)); else if (v > 0.35f) flexRig.Play("Walk", 0.16f, (behind ? -1f : 1f) * Mathf.Clamp(0.55f + v * 0.36f, 0.6f, 2f)); else flexRig.Play("Idle", 0.16f);
            }
            // Nyx flies along beside him.
            if (job == Job.None) {
            Vector3 want = NyxSpot(), was = nyxView.position; nyxView.position = Vector3.Lerp(was, want, 1f - Mathf.Exp(-NyxCatch(want) * dt)); NyxRound(); Vector3 go = nyxView.position - was; float sp = go.magnitude / Mathf.Max(dt, 1e-4f); go.y *= 0.3f;
            var face = listenTo != null && place == Place.Out && sp < 3f ? Quaternion.LookRotation(Vector3.Scale(listenTo.pos - nyxView.position, new Vector3(1f, 0f, 1f)) + Vector3.down * 0.4f) : sp > 1.5f && go.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(go) : Quaternion.Euler(0f, bodyYaw, 0f); nyxView.rotation = Quaternion.Slerp(nyxView.rotation, face, 1f - Mathf.Exp(-6f * dt)); nyxRig?.Play(sp > 2f ? "Fly" : "Hover", 0.2f); }
            WalkCamera(dt); PutShadow(walk.Position + Vector3.up * 0.4f, mount != null ? 3.4f : 1.3f); if (input.FrogPressed && (FrogShown || testKeys)) ToggleFrog();

            if (walk.LandedHard && !InTheCastle) { fx.Play("Hurt", 0.8f); Hurt("That was a long way down!"); }
            if (place == Place.Out && (bobT > 0f || walk.InDeepWater)) { if (Bob(dt, 0f, walk.Safe, "Splash! Nyx pulls you out")) return; }
            if (input.ActionPressed && place != Place.Out) { if (toastT <= 0f) Toast(tunnelOn ? "Nyx is outside. She can't fit in here" : place == Place.Beach ? "She flies beside you here" : place == Place.Trail && Me.z < TrailRoute.O.z + 300f ? "Too many branches here. Nyx flies beside you" : "Too narrow in here for Nyx to carry you"); }
            else if (input.ActionPressed) { DropLoad(); from = nyxView.position; Set(Mode.Mounting); fx.Play("Whoosh", 0.5f); }
        }

        void Mounting(float dt)
        {
            // She swoops in and scoops him up, even out of the air.
            if (!walk.OnGround) { walk.Position += new Vector3(walk.Velocity.x, Mathf.Max(walk.VY, -6f) * 0.5f, walk.Velocity.y) * dt; walk.Position.y = Mathf.Max(walk.Position.y, solids.Floor(walk.Position.x, walk.Position.z, walk.Position.y)); SyncFlex(); }
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(modeT / 0.42f)); Vector3 pick = walk.Position + Vector3.up * 1.2f;
            nyxView.SetPositionAndRotation(Vector3.Lerp(from, pick, k), Quaternion.Slerp(nyxView.rotation, Quaternion.Euler(0f, camYaw, 0f), k)); nyxRig?.Play("Fly", 0.12f, 1.5f); WalkCamera(dt); if (modeT < 0.42f) return;
            flexView.gameObject.SetActive(false); rider?.SetVisible(true); sim.Reset(pick + Vector3.up * 1.0f, camYaw); sim.Pitch = 26f; flyLook = 0f; Set(Mode.Fly); fx.Play("Flap", 0.9f);
        }

        /// <summary>Nyx carries Flex through the air to a safe place.</summary>
        void StartRescue(Vector3 spot) { from = walk.Position; to = spot; Set(Mode.Rescue); }
        void Rescue(float dt)
        {
            float time = Mathf.Clamp(Vector3.Distance(from, to) / 40f, 0.9f, 2.2f), u = Mathf.Clamp01(modeT / time), k = Mathf.SmoothStep(0f, 1f, u); var p = Vector3.Lerp(from, to, k); p.y += Mathf.Sin(u * Mathf.PI) * (3f + Vector3.Distance(from, to) * 0.12f); walk.Position = p; SyncFlex(); flexRig?.Play("Fall", 0.2f);
            nyxView.position = p + Vector3.up * 1.9f; Vector3 d = to - from; d.y = 0f; if (d.sqrMagnitude > 0.5f) nyxView.rotation = Quaternion.Slerp(nyxView.rotation, Quaternion.LookRotation(d), 6f * dt); nyxRig?.Play("Fly", 0.1f, 1.5f); WalkCamera(dt); PutShadow(p, 1.3f);
            if (u >= 1f) { StandAt(to, walk.Yaw, true); if (place == Place.Out) shelterSoon = true; }
        }

        void SyncFlex()
        {
            flexView.SetPositionAndRotation(walk.Position, Quaternion.Euler(TurboLean(Time.deltaTime), bodyYaw, 0f)); bool on = safeT <= 0f || Mathf.Repeat(safeT * 7f, 1f) < 0.6f; flexRig?.SetVisible(on); flexShown = on;
        }

        void PutShadow(Vector3 p, float size)
        {
            float y = Mathf.Max(solids.Floor(p.x, p.z, p.y), 0.02f), up = p.y - y; shadow.gameObject.SetActive(up < 45f); shadow.position = new Vector3(p.x, y + 0.07f, p.z); shadow.localScale = Vector3.one * size * (1f + up * 0.03f);
            Vector3 n = Vector3.up; if (y <= land.Height(p.x, p.z) + 0.03f) { float s = land.Slope(p.x, p.z, out var d); n = new Vector3(-d.x * s, 1f, -d.y * s).normalized; } shadow.rotation = Quaternion.FromToRotation(Vector3.up, n);
        }

        // ---------------------------------------------------------------- cameras

        float Fov => cam.aspect < 1f ? 66f : 54f;

        void FlyCamera(float dt)
        {
            if (input.Looking) flyLook = Mathf.Repeat(flyLook + input.Look.x + 180f, 360f) - 180f; else flyLook = Mathf.Lerp(flyLook, 0f, 1f - Mathf.Exp(-2.5f * dt));
            float fast = Mathf.InverseLerp(tuning.cruiseSpeed, tuning.cruiseSpeed * tuning.boostMultiplier, sim.Speed), back = tuning.camBack + (Golden ? 4.6f : 3f) * fast + (Golden ? 1.2f : 0f); Vector3 dir = HubFlight.Dir(sim.Yaw + flyLook, sim.Pitch * 0.45f);
            Aim(sim.Position - dir * back + Vector3.up * tuning.camUp, sim.Position + HubFlight.Dir(sim.Yaw + flyLook, 0f) * 6f + Vector3.up * 0.6f, sim.Position + Vector3.up * 0.8f, 6.5f, dt); cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Fov + (Golden ? 13f : 7f) * fast, 4f * dt); camYaw = sim.Yaw;
        }

        Vector3 WalkCameraWant() { Vector3 look = walk.Position + Vector3.up * 1.35f; return look - Quaternion.Euler(14f - 9f * KingView + camPitch, camYaw, 0f) * Vector3.forward * (mount != null ? 10.5f : 6.0f + 1.6f * KingView + 1.3f * turboView) + Vector3.up * (mount != null ? 2.2f : 0.5f); }
        void WalkCamera(float dt)
        {
            if (place == Place.House) { HouseCamera(dt); return; } if (nestOn) { NestCamera(dt, false); return; }
            if (input.Looking) { camYaw += input.Look.x; camPitch = Mathf.Clamp(camPitch - input.Look.y, -28f, 42f); }
            else if (mode == Mode.Walk && Aiming && aimGrey != null) { float turn = Mathf.DeltaAngle(camYaw, Mathf.Atan2(aimDir.x, aimDir.z) * Mathf.Rad2Deg); if (Mathf.Abs(turn) > 9f) camYaw += Mathf.Clamp((turn - Mathf.Sign(turn) * 9f) * 2.6f, -110f, 110f) * dt; }     // keeps the alien he is shooting in the picture
            else if (place != Place.Trail && (place != Place.Beach || InTheCastle && (!tunnelOn || InTheDome) && !runOn) && mode == Mode.Walk && !Aiming && walk.Velocity.magnitude > 1f) { float turn = Mathf.DeltaAngle(camYaw, walk.Yaw); if (Mathf.Abs(turn) < 150f) camYaw += Mathf.Clamp(turn * 0.8f, -42f, 42f) * dt; }     // swings round behind him, slowly enough to see him turn
            if (!input.Looking && mode == Mode.Walk && treeAt >= 0 && !onTop && walk.Position.y > 111f) { float along = Bearing(Tree, walk.Position) + 78f; camYaw = Mathf.MoveTowardsAngle(camYaw, along, 95f * dt); }     // round the Giant Tree: always looking along the way up, never into the trunk
            Vector3 look = walk.Position + Vector3.up * 1.35f; Aim(WalkCameraWant(), look + Vector3.up * (0.25f + 1.35f * KingView), look, 11f, dt); cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Fov + 5f * turboView, 4f * dt); if (scopeOn) ScopeCamera();
        }

        /// <summary>Moves the camera to where it wants to be, stopping short of walls and never below the ground.</summary>
        void Aim(Vector3 want, Vector3 look, Vector3 head, float quick, float dt)
        {
            if (place == Place.Trail && route.flying) { TunnelCamera(want, look, quick, dt); return; } Vector3 d = want - head; float k = 1f; for (int i = 2; i <= 10; i++) if (solids.Inside(head + d * (i / 10f), 1.0f)) { k = Mathf.Max(0.16f, (i - 1.4f) / 10f); break; }
            want = head + d * k;
            for (int i = 1; i <= 6; i++) { float t = i / 6f; Vector3 p = head + (want - head) * t; float need = land.Height(p.x, p.z) + 0.5f - p.y; if (need > 0f) want.y += need / t; }     // look over a hillside, not through it
            camPos = Vector3.Lerp(camPos, want, 1f - Mathf.Exp(-(k < 1f ? 18f : quick) * dt));
            float floor = Mathf.Max(solids.Floor(camPos.x, camPos.z, camPos.y), 0f) + 0.55f; if (camPos.y < floor) camPos.y = floor;
            if (look != camPos) cam.transform.SetPositionAndRotation(camPos + (shake > 0f ? new Vector3(Mathf.Sin(Time.time * 61f), Mathf.Sin(Time.time * 53f + 1f), 0f) * 0.12f * shake : Vector3.zero), Quaternion.LookRotation(look - camPos));
        }

        // ---------------------------------------------------------------- hearts, lanterns, areas, moths

        void Hurt(string why)
        {
            if (safeT > 0f || Sheltered) return; RepLost(why); fightHurt = true; hearts--; save.heartsLost++; safeT = 1.6f * Difficulty.Safe; heartShake = 0.5f; nyxRig?.Face("Sad", 0.6f); fx.Play("Hurt", 0.9f); if (why != null) Toast(why);
            if (hearts > 0 || UseGolden()) return;
            if (place == Place.Trail) { TrailDown(); return; } if (place == Place.Beach) { BeachDown(); return; } if (place == Place.River) { RiverDown(); return; } if (place == Place.Woods) { WoodsDown(); return; } if (place == Place.Ceibah) { CeibahDown(); return; } if (place != Place.Out) { hearts = maxHearts; safeT = 3f; DropLoad(); Toast("Nyx pulls you back to safety"); fx.Play("GameOver", 0.6f); foreach (var s in greys.shots) s.on = false; if (alarm && place == Place.Ship) ResetTail(); StartRescue(checkpoint); return; }
            RepOver(); EndHorde(); Difficulty.Lost("realm"); if (Difficulty.OfferEasy) diffOpen = true; if (gunner != null) OffCannon(); hearts = maxHearts; DropLoad(); EndDrop(20f); if (mode == Mode.Fly || mode == Mode.Landing) { rider?.SetVisible(false); flexView.gameObject.SetActive(true); walk.Position = sim.Position; } safeT = 3f; Toast("Nyx carries you back to the nearest lantern"); fx.Play("GameOver", 0.6f);
            Lantern l = null; float near = 1e9f; foreach (var q in lanterns) if (q.lit) { float d = Vector3.Distance(LanternSpot(q), walk.Position); if (d < near) { near = d; l = q; } } StartRescue(l != null ? LanternSpot(l) : new Vector3(map.start.x, land.Height(map.start.x, map.start.z), map.start.z));
        }

        Vector3 LanternSpot(Lantern l) { var a = l.area; for (int i = 0; i < 8; i++) { float x = a.lx + Mathf.Sin(i * 0.8f) * 2.4f, z = a.lz + Mathf.Cos(i * 0.8f) * 2.4f, y = solids.Floor(x, z, a.ly + 0.5f); if (Mathf.Abs(y - a.ly) < 0.8f && y > 0.2f) return new Vector3(x, y, z); } return new Vector3(a.lx, a.ly, a.lz); }

        void SetUpMoths()
        {
            if (!plants.items.TryGetValue("Moth", out moths)) moths = new List<RealmPlants.Item>();
            plants.hidden = "Moth";      // only their places are used now (RealmMoths.cs)
        }

        void StepWorld(float dt)
        {
            Vector3 me = Me + Vector3.up * (mode == Mode.Fly ? 0f : 0.9f); float reach = mode == Mode.Fly ? 5.2f : 3.0f;      // moths near her come along by themselves
            StepWild(me, reach);
            for (int i = 0; i < lanterns.Count; i++)
            {
                var l = lanterns[i]; float d = Vector3.Distance(me, new Vector3(l.area.lx, l.area.ly + 1.2f, l.area.lz)); bool foot = mode == Mode.Walk; if (d > (foot ? 3.6f : 9f)) continue;
                bool news = !l.lit; if (news) { l.lit = true; l.light?.SetActive(true); save.lit.Add(l.area.name); fx.Play("Chime", 1f); fx.Burst(new Vector3(l.area.lx, l.area.ly + 1.9f, l.area.lz), new Color(1f, 0.75f, 0.3f), 24, 3f, 0.35f, 0.9f); Toast("Lantern lit. Your place is saved"); }
                if (foot && hearts < maxHearts) { hearts = maxHearts; heartShake = 0.4f; fx.Play("Star", 0.7f); Toast("Hearts full"); }
                if (news || save.lantern != i && foot) { save.lantern = i; GameState.Save(); }
            }
            // Which area is this?
            RealmLayout.Area at = null; float best = 1f; foreach (var a in map.areas) { if (a.minY > 0f && me.y < a.minY) continue; float q = Vector2.Distance(new Vector2(a.x, a.z), new Vector2(me.x, me.z)) / (a.r * (a.minY > 0f ? 2.6f : 1f)); if (a.minY > 0f) q *= 0.6f; if (q < best) { best = q; at = a; } }
            if (at != null && at != here) { here = at; bool first = !save.seen.Contains(at.name); if (first) { save.seen.Add(at.name); GameState.MarkDirty(); } ShowName(at.name, first); }
        }

        int skip;
        /// <summary>Test key V: on to the next big moment. In front of the cave, inside at the round door, the four objectives done beside the ship, the ship on the ground, the hold, the way out, home.</summary>
        void SkipOn()
        {
            if (UnityEngine.InputSystem.Keyboard.current.shiftKey.isPressed && place == Place.Ship && alarm) { FlyHome(); return; }
            if (UnityEngine.InputSystem.Keyboard.current.shiftKey.isPressed && place != Place.Out) { Vector3 on = Me + Vector3.forward * 12f; StandAt(on, 0f); return; }     // shift+V: 12 m further inside
            Hush(); glance = 0f; introDone = toldHow = true; save.welcomed = true; int s = skip++ % 8; void Fly(Vector3 p, float yaw) { LeaveInside(); flexView.gameObject.SetActive(false); rider?.SetVisible(true); sim.Reset(p, yaw); camPos = p - sim.Forward * 7f + Vector3.up * 3f; Set(Mode.Fly); land.Update(p, true); }
            if (s == 0) { LeaveInside(); StandAt(CaveDoorAt + new Vector3(0f, 0f, -9f), 0f); land.Update(Me, true); } if (s == 1) { LeaveInside(); GoInside(Place.Cave, new Vector3(0f, 0f, 72f), 0f); }
            if (s == 2) { LeaveInside(); save.shipDown = save.awake = false; pull = 0f; ClearHull(); cargoShip.gameObject.SetActive(true); save.beam = true; save.campsBeaten = 15; save.frogs = 7; save.raceMedal = Mathf.Max(1, save.raceMedal); foreach (var p in posts) { p.away = 99999f; p.here = false; SendAway(p.group); } prisoners.Clear(); Fly(new Vector3(-4f, ShipHigh, -400f), 60f); } if (s == 3) { pull = 0.995f; save.beam = true; }
            if (s == 4) { LeaveInside(); save.shipDown = true; LandShip(); StandAt(new Vector3(24f, land.Height(24f, -364f), -364f), 84f); land.Update(Me, true); } if (s == 5) { save.shipDown = true; LandShip(); if (place != Place.Ship) GoInside(Place.Ship, new Vector3(0f, 0f, 2.5f), 0f); } if (s == 6) { stage = 1; SendAway(GuardGroup); SendAway(HallGroup); StandAt(ShipO + new Vector3(0f, 0f, 64f), 0f); } if (s == 7) foreach (var t in tanks.ToArray()) { HitTank(t, 99f); SendAway(HoldGroup); }
        }

        void OnApplicationPause(bool p) { if (p) GameState.SaveIfDirty(); }
        /// <summary>Not in a fall, a fade, a film or a fight with the ground far below.</summary>
        bool CalmNow() => inBlack == null && black <= 0f && scene <= 0f && glance <= 0f && ride == null && (mode == Mode.Fly || mode == Mode.Walk && walk.OnGround);
        void OnDestroy() { LevelLooks.Wear(""); GameState.Saving -= CountAll; GameState.CanAutosave = null; Time.timeScale = 1f; Pale(0f, 0f); Shader.SetGlobalVector("_RealmOut", Vector4.zero); Shader.SetGlobalFloat("_RealmLamps", 0f); if (cam != null) { RealmLight.Clock(0f); RealmLight.Mood(cam, 0f); } GameState.SaveIfDirty(); }

        bool testKeys;
        int tour = -1, spot = -1, patrolTour, crateTour, chestTour, frogTour, geraldTour;
        /// <summary>In the editor, or on a web page opened with ?dev: T flies to the next area, H loses a heart, G try-out spots (shift+G back), 1 pistol, 2 rifle, 3 no guns, K beats a wave, Y lines up the soldiers (again = next pose), 4 the supply ship, 5 next patrol, 6 next crate, 7 next Light Drop, 8 next chest, 9 next caged frog, 0 the race, shift+8 Gerald, I can't be hurt, O saves a picture in Builds/shots.</summary>
        void TestKeys()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current; if (kb == null) return;
            if (kb.bKey.wasPressedThisFrame) shine.Glow = !shine.Glow;
            if (kb.mKey.wasPressedThisFrame && !kb.shiftKey.isPressed) nyxRig?.Face(new[] { "Happy", "Focus", "Shout", "Sad" }[faceTest++ % 4], 4f);     // her faces, one after another
            if (kb.zKey.wasPressedThisFrame) ToggleBot(); if (kb.commaKey.wasPressedThisFrame) AdvTour(kb.shiftKey.isPressed); if (kb.f9Key.wasPressedThisFrame) { advStop = kb.ctrlKey.isPressed ? 41 : kb.shiftKey.isPressed ? 35 : 21; AdvTour(true); } if (kb.f8Key.wasPressedThisFrame || kb.f7Key.wasPressedThisFrame) TrailTour(kb.shiftKey.isPressed);      // comma: the next big adventure, shift+comma: the same one again
            if (kb.vKey.wasPressedThisFrame) SkipOn();
            if (kb.shiftKey.isPressed) for (int i = 0; i < 7; i++) if (kb[UnityEngine.InputSystem.Key.Digit1 + i].wasPressedThisFrame) AdvTest(i + 1);      // shift+1 to 7: the new adventures (RealmAdventure.cs)
            if (kb.kKey.wasPressedThisFrame && kb.shiftKey.isPressed) StormTest();      // shift+K: storm, then the thunderbird, then his next phase
            if (kb.jKey.wasPressedThisFrame && kb.shiftKey.isPressed) MoveClock(Clock < SunsetAt + HalfTurn ? SunsetAt + HalfTurn : Clock < 1500f ? 1500f : Clock < SunriseAt + HalfTurn ? SunriseAt + HalfTurn : 300f);      // shift+J: middle of the sunset, night, middle of the sunrise, day
            if (kb.mKey.wasPressedThisFrame && kb.shiftKey.isPressed) MoveClock((Clock < SunsetAt || Clock > SunriseAt ? SunsetAt : SunriseAt) + HalfTurn - 10f);      // shift+M: ten seconds before the creatures change
            if (kb.xKey.wasPressedThisFrame && kb.shiftKey.isPressed) { var q = talkers[talkTour++ % talkers.Count]; Vector3 to = q.pos + new Vector3(0f, 0f, -4.4f); to.y = solids.Floor(to.x, to.z, q.pos.y + 1f); StandAt(to, 0f); land.Update(to, true); }      // the next talking plant
            if (kb.nKey.wasPressedThisFrame && kb.shiftKey.isPressed) StartNightBot();      // shift+N: a test player goes through the night's stories
            if (kb.eKey.wasPressedThisFrame && kb.shiftKey.isPressed) NightTour();      // shift+E: the next night thing
            if (kb.uKey.wasPressedThisFrame && kb.shiftKey.isPressed && RideReady) { save.thunder = true; StartRide(); }      // shift+U: ride the thunderbird
            if (kb.uKey.wasPressedThisFrame && !kb.shiftKey.isPressed) for (int i = 0; i < 8; i++) AddSoul(Me + Quaternion.Euler(0f, camYaw + i * 16f - 56f, 0f) * Vector3.forward * (5f + i % 3 * 1.5f) + Vector3.up, i % 2 == 1, mode == Mode.Fly);     // eight souls
            if (kb.jKey.wasPressedThisFrame && !kb.shiftKey.isPressed) { flexRig?.LightGems(true); rider?.LightGems(true); }      // all four Heartglows, just to look at
            if (kb.cKey.wasPressedThisFrame) camYaw += 45f;
            if (kb.backslashKey.wasPressedThisFrame) { if (kb.shiftKey.isPressed) { var c = cracks[crackTour++ % cracks.Count]; Vector3 to = c.pos + new Vector3(0f, 0f, -9f); to.y = solids.Floor(to.x, to.z, c.pos.y + 3f); StandAt(to, 0f); land.Update(to, true); } else FillJar(); }      // backslash: the bar is full at once; shift+backslash: the next rock with gold cracks
            if (kb.oKey.wasPressedThisFrame) { System.IO.Directory.CreateDirectory("Builds/shots"); ScreenCapture.CaptureScreenshot($"Builds/shots/{System.DateTime.Now:HHmmss}.png"); }
            if (kb.gKey.wasPressedThisFrame)      // try-out spots: log on foot, flying into the log, castle gate, near a crate, high up, over deep water
            {
                spot = (spot + (kb.shiftKey.isPressed ? 6 : 1)) % 7; sim.Reset(spot == 1 ? new Vector3(170f, 27f, 312f) : new Vector3(-150f, 60f, -380f), 162f); Break near = null; foreach (var b in breaks) if (b.item.kind == "Crate" && (near == null || Vector3.Distance(b.mid, new Vector3(-98f, 8f, -470f)) < Vector3.Distance(near.mid, new Vector3(-98f, 8f, -470f)))) near = b;
                if (spot == 1) { flexView.gameObject.SetActive(false); rider?.SetVisible(true); Set(Mode.Fly); camPos = sim.Position - sim.Forward * 7f; }
                else { var q = spot == 0 ? new Vector3(173f, 23f, 304f) : spot == 2 ? new Vector3(330f, 26f, 280f) : spot == 3 ? near.item.pos + new Vector3(2f, 1.5f, -9f) : spot == 4 ? new Vector3(-98f, 60f, -450f) : spot == 6 ? new Vector3(60f, 9f, -380f) : new Vector3(-180f, 6f, 60f); if (spot < 4) q.y = solids.Floor(q.x, q.z, q.y); StandAt(q, spot == 0 ? 162f : spot == 3 ? Bearing(q, near.mid) : 0f); if (spot == 4) walk.Position.y = 45f; }
            }
            if (kb.yKey.wasPressedThisFrame) LineUp();
            if (kb.digit4Key.wasPressedThisFrame && !kb.shiftKey.isPressed) { cargoWait = 0f; fightT = 0f; }      // the supply ship, now
            if (kb.digit5Key.wasPressedThisFrame && !kb.shiftKey.isPressed) { var p = patrols[patrolTour++ % patrols.Count]; p.away = 0f; var a = p.way[p.way.Length / 2]; var b = p.way[p.way.Length / 2 + 1]; Vector3 at = Vector3.Lerp(a, b, 0.5f) + (p.way[0] - a).normalized * 2f; at = p.way[0]; at.y = solids.Floor(at.x, at.z, at.y + 1f); StandAt(at, Bearing(at, p.way[2])); land.Update(at, true); }      // the start of the next patrol's path
            if (kb.digit6Key.wasPressedThisFrame && !kb.shiftKey.isPressed) { var s = supplies[crateTour++ % supplies.Count]; Vector3 at = s.pos + new Vector3(0f, 0f, -9f); at.y = solids.Floor(at.x, at.z, s.pos.y + 1f); StandAt(at, 0f); land.Update(at, true); }      // by the next crate
            if (kb.digit8Key.wasPressedThisFrame && !kb.shiftKey.isPressed) { var c = chests[chestTour++ % chests.Count]; Vector3 at = c.pos + c.view.rotation * new Vector3(0f, 0f, c.i == 5 ? -2f : -5f); at.y = solids.Floor(at.x, at.z, c.pos.y + 1.5f); if (Mathf.Abs(at.y - c.pos.y) > 3f) at = c.pos + c.view.rotation * new Vector3(0f, 0f, -1.9f); StandAt(at, Bearing(at, c.pos)); land.Update(at, true); }      // by the next chest
            if (kb.digit9Key.wasPressedThisFrame && prisoners.Count > 0) { var c = prisoners[frogTour++ % prisoners.Count]; if (c.camp != null) { c.camp.away = Mathf.Max(c.camp.away, 200f); c.camp.here = false; SendAway(c.camp.group); } Vector3 at = c.pos + new Vector3(0f, 0f, -6f); at.y = solids.Floor(at.x, at.z, c.pos.y + 1.5f); StandAt(at, 0f); land.Update(at, true); }      // by the next caged frog, camp cleared
            if (kb.digit0Key.wasPressedThisFrame && rings.Count > 2) { Vector3 d = rings[1] - rings[0]; sim.Reset(rings[0] - d.normalized * 40f, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); flexView.gameObject.SetActive(false); rider?.SetVisible(true); Set(Mode.Fly); land.Update(sim.Position, true); }      // in front of the race's first ring
            if (kb.digit8Key.wasPressedThisFrame && kb.shiftKey.isPressed) { var g = geralds[geraldTour++ % geralds.Count]; Vector3 at = g.top + new Vector3(1.2f, 0f, -5f); at.y = solids.Floor(at.x, at.z, g.top.y); StandAt(at, Bearing(at, g.top)); land.Update(at, true); }      // by Gerald
            if (kb.digit7Key.wasPressedThisFrame && !kb.shiftKey.isPressed) { if (calling) { var at = dropAt + (Vector3.zero - dropAt).normalized * 24f; at.y = solids.Floor(at.x, at.z, land.Height(at.x, at.z) + 1f); StandAt(at, Bearing(at, dropAt)); land.Update(at, true); } save.dropsWon = Mathf.Max(1, save.dropsWon); dropWait = fightT = 0f; }      // the next Light Drop calls; again = go there
            if (kb.iKey.wasPressedThisFrame) noHurt = !noHurt;
            if (kb.digit1Key.wasPressedThisFrame && !kb.shiftKey.isPressed) { arms.Take(Gun.Hornet, 180, true); GunChanged(); }
            if (kb.digit2Key.wasPressedThisFrame && !kb.shiftKey.isPressed) { arms.Take(Gun.Comet, 120, true); GunChanged(); }
            if (kb.digit3Key.wasPressedThisFrame && !kb.shiftKey.isPressed) { arms.slot[0] = arms.slot[1] = Gun.None; arms.Use(0); GunChanged(); }
            if (kb.kKey.wasPressedThisFrame && !kb.shiftKey.isPressed) foreach (var g in greys.all.ToArray()) if (g.group == DropGroup) HitGrey(g, 99f, Vector3.down, g.Chest, true);
            if (kb.hKey.wasPressedThisFrame && !kb.shiftKey.isPressed) Hurt("Test: a heart lost");
            if (kb.tKey.wasPressedThisFrame)
            {
                tour = (tour + 1) % map.areas.Length; var a = map.areas[tour]; var c = new Vector3(a.x, Mathf.Max(solids.Ground(a.x, a.z), a.minY), a.z); Vector3 dir = new Vector3(a.x, 0f, a.z); dir = dir.magnitude < 5f ? Vector3.back : -dir.normalized; var p = c + dir * a.r * 1.05f; p.y = Mathf.Max(solids.Ground(p.x, p.z), c.y) + 16f;
                flexView.gameObject.SetActive(false); rider?.SetVisible(true); sim.Reset(p, Bearing(p, c)); camPos = p - sim.Forward * 7f + Vector3.up * 3f; Set(Mode.Fly); land.Update(p, true); if (kb.shiftKey.isPressed) StandAt(new Vector3(a.lx, a.ly + 0.5f, a.lz) + dir * 3f, Bearing(p, c));
            }
        }
    }
}
