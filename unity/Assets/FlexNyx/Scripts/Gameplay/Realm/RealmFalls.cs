using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The secret of the night: a dry cliff with smooth stones and a bridge over nothing. After dark the water is there, somebody sings in it, and
    /// behind it a round stone has rolled aside: the Secret Grove. No marker, no compass, no clue in the list; three hints in three places (the note,
    /// Granny, the Elder's bridge) and none of them says when. The siren slips away and leaves her shell, which does nothing yet.
    /// </summary>
    public partial class RealmLevel
    {
        Vector3 FallsSpot(float across, float into) { var c = map.night.cliff; var p = new Vector3(c.x, 0f, c.z) + Quaternion.Euler(0f, c.yaw, 0f) * new Vector3(across, 0f, into); p.y = solids.Ground(p.x, p.z); return p; }
        /// <summary>The same, at a height above the pool's rim.</summary>
        Vector3 Falls(float across, float up, float into) { var c = map.night.cliff; return new Vector3(c.x, map.night.rim, c.z) + Quaternion.Euler(0f, c.yaw, 0f) * new Vector3(across, up, into); }

        Transform[] sheets; Transform fallPool, fallStream, stoneDoor, shellView; Person siren; AudioSource song; float flow, slipT, quietT; bool toldMissing, slipped, noteOpen; Lamp fallLamp, poolLamp; Material fallMat, poolMat, groveMat, moonMat; Texture2D notePic, nightIcons; Vector3 ShellAt => Falls(0.2f, 0.06f, -17.6f);

        void SetUpFalls()
        {
            if (map.night == null) return; var c = map.night.cliff; var turn = Quaternion.Euler(0f, c.yaw, 0f); Spawn("NightCliff", Falls(0f, 0f, 0f), turn, 1f); Spawn("NightBridge", new Vector3(map.night.bridge.x, map.night.bridgeY, map.night.bridge.z), Quaternion.Euler(0f, map.night.bridge.yaw, 0f), 1f); Spawn("NotePost", Spot3(map.night.note), Quaternion.Euler(0f, map.night.note.yaw, 0f), 1f);
            stoneDoor = new GameObject("Stone door").transform; stoneDoor.SetParent(transform, false); Part("StoneDoor", stoneDoor, Vector3.zero); moonMat = new Material(still); Part("StoneMoon", stoneDoor, Vector3.zero, 1f, moonMat); notePic = Resources.Load<Texture2D>("Realm/NotePicture"); nightIcons = Resources.Load<Texture2D>("Realm/NightIcons");
            fallMat = new Material(Resources.Load<Shader>("Realm/RealmFall")); fallMat.SetTexture("_Noise", noise); fallMat.SetFloat("_Glow", 1f); poolMat = new Material(water); poolMat.SetFloat("_Pond", 0.55f); poolMat.SetFloat("_PondGlow", 1f);
            // Three sheets of water, one behind the other, that grow down from the lip.
            sheets = new Transform[3]; for (int i = 0; i < 3; i++) { sheets[i] = Piece("Night waterfall", Sheet(i == 0 ? 7.4f : i == 1 ? 5.2f : 3.0f, map.night.high + 0.6f, 14, i), fallMat); sheets[i].SetPositionAndRotation(Falls(i == 1 ? -0.5f : i == 2 ? 0.9f : 0f, map.night.high + 0.35f, -1.5f - 0.55f * i), turn); }
            var disc = new Mesh { name = "Night pool" }; const int N = 30; var v = new Vector3[N + 1]; var t = new int[N * 3]; for (int i = 0; i < N; i++) { float a = i * 6.2832f / N; v[i + 1] = new Vector3(Mathf.Cos(a) * 11.7f, 0f, Mathf.Sin(a) * 11.7f); t[i * 3] = 0; t[i * 3 + 1] = (i + 1) % N + 1; t[i * 3 + 2] = i + 1; } disc.vertices = v; disc.triangles = t; disc.RecalculateBounds(); fallPool = Piece("Night pool", disc, poolMat);
            var s = map.night.stream; var f = new RealmLayout.Fall { w = 4.6f, p = new float[s.Length - 6] }; for (int j = 0; j < f.p.Length; j++) { int i = j + 6; f.p[j] = i % 3 == 1 ? Mathf.Max(s[i] + Mathf.Lerp(0.92f, 0.5f, i / (float)s.Length), 0.1f) : s[i]; } fallStream = Piece("Night stream", Ribbon(f), fallMat);
            fallLamp = new Lamp { pos = Falls(0f, 6f, -5f), reach = 30f, color = new Color(0.35f, 0.85f, 1f) }; poolLamp = new Lamp { pos = Falls(0f, 2.5f, -14f), reach = 20f, color = new Color(0.35f, 0.75f, 1f) }; outLamps.Add(fallLamp); outLamps.Add(poolLamp); shellView = new GameObject("The siren's shell").transform; shellView.SetParent(transform, false); Part("SirenShell", shellView, Vector3.zero, 1.05f); shellView.gameObject.SetActive(false); ShowWater(Night ? 1f : 0f); flow = Night ? 1f : 0f;
        }
        /// <summary>A hanging sheet of water: 1 high (scaled as it grows), a little wider at the bottom, bulging toward you.</summary>
        static Mesh Sheet(float w, float high, int n, int seed)
        {
            const int A = 5; var v = new Vector3[(n + 1) * (A + 1)]; var uv = new Vector2[v.Length]; var c = new Color[v.Length]; var t = new int[n * A * 6]; int q = 0;
            for (int y = 0; y <= n; y++) for (int x = 0; x <= A; x++) { float k = y / (float)n, u = x / (float)A; int i = y * (A + 1) + x; v[i] = new Vector3((u - 0.5f) * w * (0.86f + 0.24f * k), -k * high, 1.1f * Mathf.Exp(-k * 9f) - 0.5f * Mathf.Sin(u * Mathf.PI)); uv[i] = new Vector2(u + seed * 0.37f - Mathf.Floor(u + seed * 0.37f) * 0f, k * high); uv[i].x = u; c[i] = new Color(1, 1, 1, 1f); if (y < n && x < A) { t[q++] = i; t[q++] = i + 1; t[q++] = i + A + 1; t[q++] = i + 1; t[q++] = i + A + 2; t[q++] = i + A + 1; } }
            var m = new Mesh { name = "Sheet", vertices = v, uv = uv, colors = c, triangles = t }; m.RecalculateBounds(); return m;
        }

        /// <summary>0 = dry, 1 = the whole waterfall. First the sheets grow down, then the pool fills, then the stream runs and the stone rolls away.</summary>
        void ShowWater(float k)
        {
            bool on = k > 0.001f; for (int i = 0; i < 3; i++) { sheets[i].gameObject.SetActive(on); sheets[i].localScale = new Vector3(1f, Mathf.Max(0.01f, Mathf.SmoothStep(0f, 1f, k / 0.45f - 0.12f * i)), 1f); }
            float fill = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.35f, 0.85f, k)); fallPool.gameObject.SetActive(fill > 0.01f); fallPool.position = Falls(0f, Mathf.Lerp(-1.3f, -0.26f, fill), -11f); fallPool.localScale = Vector3.one * Mathf.Lerp(0.72f, 1f, fill); fallStream.gameObject.SetActive(k > 0.8f);
            float roll = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.8f, 1f, k)); stoneDoor.SetPositionAndRotation(Falls(-5.8f * roll, 1.9f, 1.3f + 0.9f * Mathf.Clamp01(roll * 4f)), Quaternion.Euler(0f, map.night.cliff.yaw, 0f) * Quaternion.Euler(0f, 0f, 140f * roll)); fallLamp.power = 0.5f * k; poolLamp.power = 0.34f * fill;
        }

        void StepFalls(float dt, Vector3 me)
        {
            if (map.night == null) return; StepNote(me); moonMat.SetFloat("_Glow", 0.05f + 1.1f * RealmLight.Dark); moonMat.SetColor("_Tint", Color.Lerp(new Color(0.62f, 0.62f, 0.6f), Color.white, RealmLight.Dark)); float d = Vector3.Distance(me, Falls(0f, 2f, -11f)); float want = Night ? 1f : 0f; if (flow != want) { flow = d > 260f ? want : Mathf.MoveTowards(flow, want, dt / 7f); ShowWater(flow); if (d < 60f && Night && flow < 0.5f && Mathf.Repeat(flow * 7f, 1f) < dt) fx.Play("Whoosh", 0.5f, 0.2f); if (flow == 0f) { shellView.gameObject.SetActive(false); slipped = false; } }
            if (!Night) { if (d < 24f && !toldMissing && !Talking && fightT <= 0f && !save.sawFalls) { toldMissing = true; Say("Nyx", "Something's missing here..."); } EndSong(dt); if (siren != null) ShowPerson(siren, false); return; }
            if (d > 200f) { EndSong(dt); return; }
            if (d < 90f && flow > 0.3f) { for (int i = 0; i < 2; i++) if (Random.value < dt * 22f) fx.Mote(Falls(Random.Range(-4.2f, 4.2f), Random.Range(-0.1f, 0.8f), Random.Range(-4.4f, -2f)), new Vector3(Random.Range(-0.6f, 0.6f), Random.Range(0.6f, 2f), -Random.Range(0.2f, 1f)), new Color(0.6f, 0.92f, 1f), Random.Range(0.4f, 1.1f), 1.3f); }
            if (!save.sawFalls && flow > 0.9f && d < 42f && !Talking) { save.sawFalls = true; GameState.Save(); fx.Play("LevelClear", 0.6f); Say("Flex", "That was NOT here this morning."); Say("Nyx", "Auntie Sea Moss's grandma wasn't making it up."); }
            StepSiren(dt, me, d); if (mode != Mode.Walk || flow < 0.98f || inBlack != null) return;
            Vector3 l = Quaternion.Inverse(Quaternion.Euler(0f, map.night.cliff.yaw, 0f)) * (walk.Position - Falls(0f, 0f, 0f)); if (Mathf.Abs(l.x) < 11f && l.z > -22f && l.z < 0f && walk.Position.y < map.night.rim - 0.35f && walk.Velocity.magnitude > 1f && Mathf.Repeat(Time.time, 0.16f) < dt) fx.Burst(new Vector3(walk.Position.x, map.night.rim - 0.2f, walk.Position.z), new Color(0.6f, 0.95f, 1f), 5, 1.6f, 0.22f, 0.4f);
            if (Mathf.Abs(l.x) < 2.4f && l.z > -2.9f && l.y < 4f) { fx.Play("Whoosh", 0.9f); Through(() => { GoInside(Place.Grove, new Vector3(0f, 0f, 5.6f), 0f); comeBack = Falls(0f, 0f, -13.5f); comeYaw = map.night.cliff.yaw + 180f; }); }     // coming out, he stands in front of the water, not in it
        }

        // ---------------------------------------------------------------- the siren

        void StepSiren(float dt, Vector3 me, float d)
        {
            if (save.shell || slipped && slipT > 3.2f) { EndSong(dt); if (siren != null) ShowPerson(siren, false); if (!save.shell) StepShell(dt, me); return; }
            if (flow < 0.95f || drop == DropState.Fight) { EndSong(dt); return; } if (siren == null) { siren = NewPerson(SirenWho); siren.pos = Falls(4.7f, -0.26f - 0.42f, -7.2f); siren.yaw = map.night.cliff.yaw + 200f; siren.Place(); }
            ShowPerson(siren, d < 130f); if (!slipped) { siren.rig?.Play("Sing", 0.3f); Sing(dt, Mathf.Clamp01((105f - d) / 70f)); if (d < 60f && Mathf.Repeat(Time.time, 1.1f) < dt) fx.Mote(siren.pos + new Vector3(Random.Range(-0.4f, 0.4f), 2f, Random.Range(-0.4f, 0.4f)), new Vector3(Random.Range(-0.3f, 0.3f), 0.8f, 0f), new Color(0.55f, 1f, 0.95f), 0.3f, 2.4f); if (Vector3.Distance(me, siren.pos) < 12.5f) { slipped = true; slipT = 0f; siren.rig?.Restart("Slip"); } return; }
            float was = slipT; slipT += dt; EndSong(dt * 4f); bool At(float t) => was < t && slipT >= t; if (At(0.95f)) { fx.Play("Whoosh", 0.7f); Splash(26); } if (At(1.5f)) Splash(14); if (At(2.1f)) ShowPerson(siren, false); if (At(3f)) { shellView.gameObject.SetActive(true); shellView.position = ShellAt; fx.Play("Chime", 0.6f); if (!Talking) Say("Flex", "Did you see that tail?"); }
            void Splash(int n) { Vector3 p = siren.pos; p.y = map.night.rim - 0.2f; fx.Burst(p, new Color(0.6f, 0.95f, 1f), n, 3.4f, 0.36f, 0.8f); for (int i = 0; i < n / 2; i++) fx.Mote(p + Random.insideUnitSphere * 0.5f, new Vector3(Random.Range(-1f, 1f), Random.Range(1.5f, 3.6f), Random.Range(-1f, 1f)), new Color(0.7f, 1f, 1f), 0.24f, 0.7f); }
        }
        void StepShell(float dt, Vector3 me)
        {
            shellView.rotation = Quaternion.Euler(0f, map.night.cliff.yaw + 160f + 6f * Mathf.Sin(Time.time), 0f); if (Mathf.Repeat(Time.time, 0.5f) < dt) fx.Mote(ShellAt + Vector3.up * 0.3f + Random.insideUnitSphere * 0.4f, Vector3.up * 0.6f, new Color(1f, 0.86f, 0.92f), 0.26f, 1.5f); if (mode != Mode.Walk || Vector3.Distance(me, ShellAt + Vector3.up * 0.9f) > 1.9f) return;
            save.shell = true; shellView.gameObject.SetActive(false); GameState.Save(); fx.Play("Star", 0.9f); fx.Burst(ShellAt + Vector3.up * 0.5f, new Color(1f, 0.88f, 0.95f), 40, 3f, 0.3f, 1f); Big("A shell"); Say("Flex", "It hums when you hold it."); Say("Nyx", "Same song. Keep it safe."); Toast("In your Bag");
        }
        /// <summary>The song gets louder as you come nearer, and the forest's own music steps back for it.</summary>
        void Sing(float dt, float loud)
        {
            if (song == null) { song = gameObject.AddComponent<AudioSource>(); song.clip = Resources.Load<AudioClip>("Music/SirenSong"); song.loop = true; song.playOnAwake = false; song.volume = 0f; } if (loud > 0f && !song.isPlaying) song.Play(); song.volume = Mathf.MoveTowards(song.volume, loud * loud * 0.62f, dt * 0.5f); fx.musicVolume = 0.45f * (1f - 0.8f * Mathf.Clamp01(song.volume / 0.4f));
        }
        void EndSong(float dt) { if (song == null || !song.isPlaying) return; song.volume = Mathf.MoveTowards(song.volume, 0f, dt * 0.6f); fx.musicVolume = 0.45f * (1f - 0.8f * Mathf.Clamp01(song.volume / 0.4f)); if (song.volume <= 0f) song.Stop(); }

        // ---------------------------------------------------------------- the note

        void StepNote(Vector3 me)
        {
            var at = Spot3(map.night.note); float d = Vector3.Distance(at + Vector3.up, me); if (save.note || d > 30f) return; if (Mathf.Repeat(Time.time, 0.7f) < Time.deltaTime) fx.Mote(at + Vector3.up * 1.5f + Random.insideUnitSphere * 0.5f, Vector3.up * 0.4f, new Color(1f, 0.95f, 0.75f), 0.22f, 1.2f); if (mode != Mode.Walk || d > 2.5f || fightT > 0f || Talking) return;
            save.note = true; GameState.Save(); fx.Play("Chime", 0.6f); noteOpen = true; Say("Flex", "Somebody scratched a picture. A waterfall, a bridge..."); Say("Nyx", "I've flown over this whole forest. I've never seen that place.");
        }
        void NotePage(float w, float h)
        {
            GUI.color = new Color(0f, 0.02f, 0.05f, 0.82f); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; float k = Mathf.Min((w - 40f) / 512f, (h - Top - 110f) / 640f), pw = 512f * k, ph = 640f * k; var r = new Rect((w - pw) * 0.5f, (h - ph) * 0.5f - 14f, pw, ph); if (notePic != null) GUI.DrawTexture(r, notePic); button.fontSize = 15; Label(new Rect(0f, r.yMax + 12f, w, 26f), "Tap to put it away", button, Color.white, 0.6f + 0.4f * Mathf.Sin(Time.unscaledTime * 3f)); if (Tap(new Rect(0f, 0f, w, h))) { noteOpen = false; fx.Play("Pop", 0.4f); }
        }
        void NightIcon(int i, Vector2 p, float size) { if (nightIcons == null) return; GUI.color = Color.white; GUI.DrawTextureWithTexCoords(new Rect(p.x - size / 2f, p.y - size / 2f, size, size), nightIcons, new Rect(i * 0.25f, 0f, 0.25f, 1f)); }

        // ---------------------------------------------------------------- behind the water: the Secret Grove

        static readonly Vector3 GroveO = new Vector3(-320f, 600f, 0f); GameObject groveRoot; Transform pearlView, groveLid; float groveT; bool toldGrove;
        void BuildGrove()
        {
            if (groveRoot != null) Destroy(groveRoot); groveRoot = new GameObject("The Secret Grove"); groveRoot.transform.SetParent(transform, false); if (groveMat == null) { groveMat = new Material(still); groveMat.SetFloat("_Glow", 0.5f); } In(groveRoot, "GroveInside", GroveO, Quaternion.identity, 1f, groveMat);
            AddLamp(GroveO + new Vector3(0f, 9f, 20f), 27f, new Color(0.62f, 0.78f, 1f), 0.5f); AddLamp(GroveO + new Vector3(6.2f, 2f, 23f), 13f, new Color(0.3f, 0.9f, 1f), 0.8f); AddLamp(GroveO + new Vector3(-4f, 3f, 22f), 15f, new Color(0.6f, 1f, 0.75f), 0.35f); AddLamp(GroveO + new Vector3(-11f, 2f, 14f), 10f, new Color(0.7f, 0.5f, 1f), 0.6f); AddLamp(GroveO + new Vector3(0f, 2.6f, 0f), 11f, new Color(0.4f, 0.85f, 1f), 0.8f); AddLamp(GroveO + new Vector3(11f, 2.5f, 12f), 10f, new Color(1f, 0.6f, 0.85f), 0.5f);
            var ray = Beam("Moonlight", 2.6f, 13f, new Color(0.72f, 0.85f, 1f), out var look); look.sharedMaterial.SetFloat("_Power", 0.16f); ray.SetParent(groveRoot.transform, false); ray.position = GroveO + new Vector3(0f, 0f, 19f); var sheet = Piece("Water at the door", Sheet(5.6f, 6f, 6, 0), fallMat); sheet.SetParent(groveRoot.transform, false); sheet.position = GroveO + new Vector3(0f, 5.2f, 0.4f);
            pearlView = null; if (!save.pearl) { pearlView = new GameObject("Moon Pearl").transform; pearlView.SetParent(groveRoot.transform, false); pearlView.position = GroveO + new Vector3(0f, 1.3f, 19f); Part("MoonPearl", pearlView, Vector3.zero, 1.25f); fx.Glow(pearlView, new Color(0.7f, 0.82f, 1f) * 0.42f, 2.8f); }
            var box = new GameObject("Grove chest").transform; box.SetParent(groveRoot.transform, false); box.SetPositionAndRotation(GroveO + new Vector3(-9f, 0f, 20f), Quaternion.Euler(0f, 90f, 0f)); Part("Chest", box, Vector3.zero, 1.15f); groveLid = new GameObject("lid").transform; groveLid.SetParent(box, false); groveLid.localPosition = new Vector3(0f, 0.84f, 0.575f); Part("ChestLid", groveLid, Vector3.zero, 1.15f); groveT = save.groveChest ? 9f : 0f; if (save.groveChest) groveLid.localRotation = Quaternion.Euler(105f, 0f, 0f);
        }
        void StepGrove(float dt, Vector3 l, bool foot)
        {
            if (Mathf.Repeat(Time.time, 0.25f) < dt) fx.Mote(GroveO + new Vector3(Random.Range(-10f, 10f), Random.Range(0.5f, 7f), Random.Range(10f, 31f)), new Vector3(0f, 0.25f, 0f), Random.value < 0.5f ? new Color(0.7f, 0.9f, 1f) : FlyGold, Random.Range(0.12f, 0.26f), 3f); if (groveT > 0f && groveT < 2f) { groveT += dt; groveLid.localRotation = Quaternion.Euler(105f * Mathf.SmoothStep(0f, 1f, groveT * 2f), 0f, 0f); }
            if (pearlView != null) { pearlView.position = GroveO + new Vector3(0f, 1.3f + 0.1f * Mathf.Sin(Time.time * 1.6f), 19f); foreach (Transform c in pearlView) if (c.name == "Glow") c.rotation = cam.transform.rotation; } if (!foot) return;
            if (l.z > 10.5f && !toldGrove) { toldGrove = true; fx.Play("Chime", 0.8f); ShowName("The Secret Grove", true); areaLine = "nobody has been here for a long time"; if (!save.pearl) { Say("Nyx", "Oh... Flex, look at it."); Say("Flex", "All this was behind some water?"); } }
            if (pearlView != null && (pearlView.position - Me - Vector3.up * 0.8f).sqrMagnitude < 4.4f) { save.pearl = true; Destroy(pearlView.gameObject); pearlView = null; Hush(); fx.Play("LevelClear", 0.9f); fx.Burst(GroveO + new Vector3(0f, 1.6f, 19f), new Color(0.85f, 0.92f, 1f), 90, 5f, 0.42f, 1.5f); Big("The Moon Pearl!"); Say("Flex", "It's warm."); Say("Nyx", "It's a piece of moonlight. I didn't know you could hold one."); Toast("In your Bag"); GameState.Save(); }
            if (groveT == 0f && (GroveO + new Vector3(-9f, 0.9f, 20f) - Me).sqrMagnitude < 5.5f) { groveT = 0.01f; save.groveChest = true; save.golden++; soulFlash = 1.6f; fx.Play("Crack", 0.7f); fx.Play("Treasure", 1f); fx.Burst(GroveO + new Vector3(-9f, 1.2f, 20f), Gold, 70, 5f, 0.4f, 1.1f); Moths(100, GroveO + new Vector3(-9f, 1.6f, 20f)); Big("Golden heart!"); GameState.Save(); }
            if (l.z < 1.1f) StepOut();
        }
    }
}
