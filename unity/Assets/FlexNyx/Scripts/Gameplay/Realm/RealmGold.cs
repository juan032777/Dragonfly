using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Infinite Dragonfly while you play (claude/infinite-dragonfly.md and fix-list-dec-27.md, part F): souls and good deeds fill Nyx's bar, a tap on the full gold button turns
    /// her gold, and then the same button is her flame beam. She smashes through what she hits, every smash keeps her gold a little longer, she breaks gold cracks and gives a heart back.
    /// She stays gold beside Flex when he gets off. Where she isn't with him there is no button, only the bar.
    /// </summary>
    public partial class RealmLevel
    {
        const float GoldTime = 20f, GoldMost = 40f, ChangeTime = InfiniteForm.GoldAt; static readonly Color GoldC = new Color(0.95f, 0.72f, 0.15f);
        bool JarOn, goldNow, goldFilm, wantGold, toldJar, toldBeam; float jarT, goldLeft, goldSpent, breathT, burnT, ramT, goldFade; bool Golden => JarOn || Infi; bool Ghosted => false;
        /// <summary>Is she beside him or under him here? Not inside the tree, the caves, the ship and the other places she doesn't fit into.</summary>
        bool NyxWithHim => place == Place.Out || place == Place.Beach && !gloomOn && !tunnelOn || place == Place.Trail && !sideOn && !climbing; bool ItemShown => !Seated && !Slinging && NyxWithHim && (mode == Mode.Walk || mode == Mode.Fly); Vector2 ItemAt => new Vector2(W - 234f, H - 136f);
        class Spark_ { public Vector2 from; public float t; } readonly List<Spark_> toJar = new List<Spark_>(); float jarFlash;

        // ---------------------------------------------------------------- the bar

        static Boosts Soul_ => GameState.Data.boosts; bool toldSouls; string barWord = ""; float barWordT, barSing;
        /// <summary>Something good happened: that much more in Nyx's bar (Save/SaveData.cs, Charge). Nothing counts while it is full or she is gold, so nobody can save up a second charge.</summary>
        void Fill(int much, string word, Vector3 from)
        {
            if (Golden || Soul_.Full) return; Soul_.Bar += much; GameState.MarkDirty(); if (word != null) { barWord = word; barWordT = 1.8f; } Vector3 p = cam.WorldToScreenPoint(from); Vector2 at = p.z > 0f ? new Vector2(Mathf.Clamp(p.x / UiScale, 10f, W - 10f), Mathf.Clamp((Screen.height - p.y) / UiScale, 10f, H - 10f)) : new Vector2(W * 0.5f, H * 0.4f); int n = Mathf.Clamp(much / 3, 1, 9); for (int i = 0; i < n && toJar.Count < 24; i++) toJar.Add(new Spark_ { from = at + (n > 1 ? Random.insideUnitCircle * 26f : Vector2.zero), t = -0.07f * i });
            if (Soul_.Full) JarFull(); else if (!toldSouls && !Soul_.sawInfinite && much == Charge.Soul) { toldSouls = true; tip = "Souls and good deeds fill Nyx's bar. Fill the bar and Nyx turns gold!"; tipT = 6f; }
        }
        void CountSoul(Vector3 from) => Fill(Charge.Soul, null, from);
        int inRow, fightWins; bool inFight, fightHurt; int lastHitFrame = -1, twoFrame = -1; object lastHit;
        /// <summary>An enemy was hit: did one shot get two?</summary>
        void CountHit(object who, Vector3 at) { if (Golden) return; if (Time.frameCount == lastHitFrame && !ReferenceEquals(who, lastHit) && twoFrame != Time.frameCount) { twoFrame = Time.frameCount; Fill(Charge.TwoInOne, "Two in one!", at); } lastHitFrame = Time.frameCount; lastHit = who; }
        /// <summary>An enemy is beaten.</summary>
        void CountWin(Vector3 at) { fightWins++; if (Golden) return; if (++inRow >= 3) { inRow = 0; Fill(Charge.Triple, "Triple!", at); } }
        void StepBar(float dt)
        {
            if (barWordT > 0f) barWordT -= dt; if (sideOn ? sf.OnGround : mode == Mode.Walk && walk.OnGround) inRow = 0;
            if (fightT > 0f) inFight = true; else if (inFight) { inFight = false; if (fightWins >= 2 && !fightHurt) Fill(Charge.Untouched, "Untouched!", Me + Vector3.up); fightWins = 0; fightHurt = false; }
        }
        void Longer() { if (goldSpent + goldLeft < GoldMost) goldLeft += 1f; }
        void JarFull() { jarFlash = 1.5f; GameState.Save(); fx.Play("Charge", 0.8f); fx.Play("Chime", 0.7f); nyxRig?.Face("Happy", 1.5f); if (toldJar) Toast("Nyx is ready to turn gold!"); toldJar = true; }
        /// <summary>Test only: the bar is full at once.</summary>
        void FillJar() { if (Soul_.Full) return; Soul_.Bar = 100; JarFull(); }
        /// <summary>Presents: number 0 is an extra life (a golden heart), the rest are 20 moths.</summary>
        void GiveItem(int i) { if (i != 0) { Moths(20, Me + Vector3.up); return; } save.golden++; soulFlash = 1.6f; GameState.Save(); Toast("An extra life: a golden heart for Flex"); fx.Play("Chime", 1f); }

        void NeedGold() { if (gold == null) { gold = gameObject.AddComponent<InfiniteForm>(); gold.Init(fx, nyxRig.Renderers, nyxRig); } }
        void GoldSpeed(float times) { tuning.cruiseSpeed = FlySpeeds[save.flySpeed] * times; float top = place == Place.Out ? 42f : 26f; if (place != Place.Out) tuning.cruiseSpeed = FlySpeeds[save.flySpeed]; tuning.boostMultiplier = Mathf.Max(1.2f, top / tuning.cruiseSpeed); tuning.speedChange = 42f; }

        // ---------------------------------------------------------------- the scene, every time until it is switched off

        void GoldFilm(System.Action then)
        {
            bool first = !Soul_.sawInfinite; goldFilm = true; Soul_.sawInfinite = true; GameState.Save(); fx.StopMusic(0.3f); Hush(); foreach (var s in greys.shots) s.on = false; Movies.MoviePlayer.Skipped = false; Movies.MoviePlayer.Over("10_infinite", () => { goldFilm = false; goldFade = 1f; if (Movies.MoviePlayer.Skipped) { input.Swallow(0.4f); fx.Play("Thunder", 0.7f); } safeT = Mathf.Max(safeT, 2f); then(); if (first) { Say("Flex", "...You can DO that?"); Say("Nyx", "I guess I can do that!"); } });
        }

        // ---------------------------------------------------------------- the button

        void StepGold(float dt)
        {
            if (goldFade > 0f) goldFade = Mathf.Max(0f, goldFade - dt * 2.2f); if (jarFlash > 0f) jarFlash -= dt; StepBar(dt); for (int i = toJar.Count - 1; i >= 0; i--) { toJar[i].t += dt * 1.8f; if (toJar[i].t >= 1f) { toJar.RemoveAt(i); jarFlash = Mathf.Max(jarFlash, 0.25f); fx.Sing("Ting", 0.28f, 0.75f + 1.05f * Soul_.jar); } }
            StepCracks(dt); if (JarOn) StepJar(dt);
            if (wantGold && mode == Mode.Fly && modeT > 0.05f) { wantGold = false; StartJar(); } else if (wantGold && mode == Mode.Walk && modeT > 0.4f) wantGold = false;
            if (!ItemShown || !input.ItemReleased || Golden || wantGold) return; if (!Soul_.Full) { Toast("Fill the bar and Nyx turns gold!"); fx.Play("Ting", 0.4f); return; }
            if (Racing || gi == Giant_.Climb) { Toast("Not here"); fx.Play("Ting", 0.4f); return; } if (BirdFights) { Toast("Not while he's here. Catch his own bolt!"); fx.Play("Ting", 0.4f); return; }
            if (mode == Mode.Fly) { StartJar(); return; } if (place != Place.Out) { StartJar(); return; }
            wantGold = true; DropLoad(); from = nyxView.position; Set(Mode.Mounting); fx.Play("Whoosh", 0.7f); fx.Play("Charge", 0.6f);
        }
        void StartJar()
        {
            bool bolt = GameState.Data.settings.skipChange; if (!goldNow && !bolt) { GoldFilm(() => { goldNow = true; StartJar(); goldNow = false; }); return; }
            NeedGold(); bool now = goldNow; gold.Begin(now, !now); JarOn = true; jarT = now ? ChangeTime + 1f : InfiniteForm.StrikeAt; goldLeft = GoldTime; goldSpent = 0f; ramT = 0f; Soul_.Bar = 0; Soul_.sawInfinite = true; fx.Play("InfiniteOn", 1f, 0f); fx.PlayMusic("Infinite", 0.4f); shake = 0.6f; if (mode == Mode.Fly) GoldSpeed(1.45f); nyxRig?.Face("Shout", 1.5f); Heal(null); Big("Infinite Dragonfly!"); if (!toldBeam) { toldBeam = true; tip = "Hold the gold button: Nyx breathes fire!"; tipT = 7f; } GameState.Save();
        }
        void EndJar() { if (!JarOn) return; JarOn = false; gold.End(); ApplySpeed(); if (!sideOn && film == null && !gloomOn) fx.PlayMusic(place == Place.Beach ? tunnelOn ? runOn ? "CaveChase" : "CaveDark" : shaftOn ? "CaveChase" : waveS == Wave_.Fly ? "HollowEscape" : "BeachDay" : place == Place.Trail ? Me.z > TrailRoute.O.z + 300f ? "HollowRun" : "AncientForest" : RealmMusic, 1.5f); fx.Play("Pop", 0.6f); if (mode == Mode.Fly) safeT = Mathf.Max(safeT, 1.2f); }

        bool goldFast;
        /// <summary>Gold in the air: fast, nothing hurts her, and she goes through crates, creatures and soldiers. When he gets off she stays gold beside him and her time runs on; he can be hurt then.</summary>
        void StepJar(float dt)
        {
            if (BirdFights || Racing || !NyxWithHim) { EndJar(); return; } bool fly = mode == Mode.Fly; if (fly != goldFast) { goldFast = fly; if (fly) GoldSpeed(1.45f); }
            jarT += dt; if (jarT > ChangeTime) { goldLeft -= dt; goldSpent += dt; } gold.Fast = fly ? Mathf.InverseLerp(20f, 40f, sim.Speed) : 0f; gold.Tick(jarT, nyxView.position, 0f); gold.TakeShake(); if (goldLeft <= 0f) { EndJar(); return; } if (!fly) { if (jarT > ChangeTime && mode == Mode.Walk) GoldBreath(dt); return; } safeT = Mathf.Max(safeT, 0.02f); if (jarT < InfiniteForm.StrikeAt) return; Vector3 me = sim.Position;
            for (int i = beasts.Count - 1; i >= 0; i--) if (i < beasts.Count && (beasts[i].Mid - me).sqrMagnitude < 14f) { gold.Bang(beasts[i].Mid, 1.3f); HitBeast(beasts[i], 9f, sim.Forward); } foreach (var g in greys.all.ToArray()) if (g.Alive && (g.Chest - me).sqrMagnitude < 12f) { gold.Bang(g.Chest, 1.3f); HitGrey(g, 9f, sim.Forward, g.Chest, true); }
            foreach (var b in breaks) if (!b.item.gone && (b.mid - me).sqrMagnitude < 11f) { BreakOpen(b); Longer(); break; } if (ramT > 0f) ramT -= dt; else if (InShip(me)) { ramT = 8f; gold.Bang(me + sim.Forward * 2f, 3f); fx.Play("Boom", 1f); shake = 0.8f; HitShip(14f, me); }
            if (bigJolt <= 0f) { if (HitMark(me, 3f, sim.Forward, true)) { bigJolt = 1.2f; gold.Bang(me + sim.Forward * 1.5f, 2f); Longer(); } } else bigJolt -= dt; GoldBreath(dt);
        }
        float bigJolt; int crackTour;

        // ---------------------------------------------------------------- the flame beam

        /// <summary>Hold the gold button: a steady beam of fire with lightning round it. A tap is a short burst. It costs nothing.</summary>
        void GoldBreath(float dt)
        {
            if (input.ItemHeld > 0f) breathT = Mathf.Max(breathT, 0.28f); bool on = breathT > 0f; breathT -= dt; if (!on || gold == null) { roar = 0f; return; } bool foot = mode == Mode.Walk; Vector3 at = gold.Mouth, ahead = foot ? Quaternion.Euler(-camPitch * 0.4f, camYaw, 0f) * Vector3.forward : FlyAim; if (!input.Fire) FindTarget(foot ? walk.Position + Vector3.up * 1.2f : at, foot ? 34f : 50f, foot, false); Vector3 to = aimGrey != null ? aimGrey.Chest : aimBeast != null ? aimBeast.Mid : aimBird ? BirdChest : aimShip ? cargoAt : aimBreak != null ? aimBreak.mid : aimMark != null ? aimMark.pos : at + ahead * 50f, dir = (to - at).normalized; if (Vector3.Angle(dir, ahead) > (foot ? 75f : 42f)) dir = ahead; if (foot) nyxView.rotation = Quaternion.Slerp(nyxView.rotation, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-16f * dt));
            breathDir = roar <= 0f ? dir : Vector3.Slerp(breathDir, dir, 1f - Mathf.Exp(-12f * dt)); float len = 52f; bool touch = false; for (float s = 2f; s < 52f; s += 1.5f) { Vector3 p = at + breathDir * s; if (solids.Inside(p, 0.2f) || p.y < Mathf.Max(0f, land.Height(p.x, p.z))) { len = s; touch = true; break; } } if (InShip(at + breathDir * Mathf.Min(len, Vector3.Distance(at, cargoAt)))) { len = Mathf.Max(3f, Vector3.Distance(at, cargoAt) - 2f); touch = true; } if (bird == Bird.Duel) { float s = Vector3.Dot(BirdChest - at, breathDir); if (s > 0f && s < len && (at + breathDir * s - BirdChest).sqrMagnitude < 7f) { len = s; touch = true; } }
            if (roar <= 0f) { fx.Play("Boom", 0.55f, 0.1f); fx.Play("Whoosh", 0.7f); nyxRig?.Face("Shout", 0.5f); shake = Mathf.Max(shake, 0.25f); } else if (Mathf.Repeat(roar, 0.4f) < dt) { nyxRig?.Face("Shout", 0.5f); fx.Play("FireRoar", 0.6f, 0.05f); } if (Mathf.Repeat(roar, 0.17f) < dt) fx.Play("Spark", 0.25f, 0.2f); roar += dt; gold.Breathe(breathDir, len, touch); burnT -= dt; if (burnT > 0f) return; burnT = 0.1f;
            bool Near(Vector3 p, float r, out Vector3 q) { float s = Mathf.Clamp(Vector3.Dot(p - at, breathDir), 0f, len + 1f); q = at + breathDir * s; return (q - p).sqrMagnitude < r * r; }
            Vector3 first = Vector3.zero; bool hit = false; object struck = null; foreach (var g in greys.all.ToArray()) if (g.Alive && Near(g.Chest, 1.5f, out var q)) { HitGrey(g, 1.2f, breathDir, q, true); first = g.Chest; hit = true; struck = g; if (!g.Alive) gold.Bang(g.Chest, 1.5f); }
            for (int i = beasts.Count - 1; i >= 0; i--) if (i < beasts.Count && beasts[i].doing != Doing.Leave && Near(beasts[i].Mid, beasts[i].air ? 1.9f : 1.4f, out _)) { var b = beasts[i]; first = b.Mid; hit = true; struck = b; if (b.hp <= 1.2f) gold.Bang(b.Mid, 1.5f); HitBeast(b, 1.2f, breathDir); }
            foreach (var b in breaks) if (!b.item.gone && Near(b.mid, b.size + 0.7f, out _)) { gold.Bang(b.mid, 1.2f); BreakOpen(b); Longer(); break; } for (int i = supplies.Count - 1; i >= 0; i--) if (!supplies[i].gone && Near(supplies[i].pos + Vector3.up * 0.7f, 1.5f, out _)) { OpenSupply(supplies[i]); break; }
            foreach (var c in cracks) if (!c.gone && Near(c.pos + Vector3.up * 1.6f, 2.8f, out _)) { c.heat += 0.1f; if (c.heat > 0.45f) BreakCrack_(c); break; } for (float s = 2f; s < len; s += 1.6f) if (HitMark(at + breathDir * s, 1f, breathDir, false)) break; Vector3 tipAt = at + breathDir * len; if (InShip(at + breathDir * (len + 2.2f))) HitShip(1f, tipAt); if (InBird(at + breathDir * (len + 0.2f)) || InBird(at + breathDir * Mathf.Max(0f, len - 1.5f))) HitBird(0.9f, tipAt);
            if (hit && (leapT -= 0.1f) <= 0f) { leapT = 0.35f; Grey next = null; Beast nb = null; float best = 9f; foreach (var g in greys.all) if (g.Alive && g != struck) { float m = Vector3.Distance(g.Chest, first); if (m < best) { best = m; next = g; } } foreach (var b in beasts) if (b != struck) { float m = Vector3.Distance(b.Mid, first); if (m < best) { best = m; nb = b; next = null; } } if (next == null && nb == null) return; if (jolts == null) { jolts = Bolts(6); foreach (var l in jolts) Fade(l, 0f, Volt); } joltT = 0.2f; Vector3 end = nb != null ? nb.Mid : next.Chest; Zigzag(jolts[0], first, end, 9, 0.7f, 0.5f, 0.13f); Fade(jolts[0], 1f, Volt); if (nb != null) HitBeast(nb, 0.8f, Vector3.up); else HitGrey(next, 0.8f, Vector3.up, next.Chest, true); }
        }
        float roar, leapT; Vector3 breathDir = Vector3.forward;

        // ---------------------------------------------------------------- rocks with gold cracks

        class Crack_ { public int i; public Vector3 pos; public Transform view; public RealmLayout.Deck wall; public bool gone, told; public float heat; } readonly List<Crack_> cracks = new List<Crack_>();
        /// <summary>Six big rocks in the open world, each with something good inside. Never needed for the story.</summary>
        void SetUpCracks()
        {
            seams = new Material(Resources.Load<Shader>("Movies/GoldCrack")); foreach (var w in new[] { new Vector2(-60f, -430f), new Vector2(300f, -120f), new Vector2(-300f, 60f), new Vector2(150f, 420f), new Vector2(430f, 200f), new Vector2(-420f, -190f) }) AddCrack(OpenNear(w.x, w.y, 70f), w.x);
        }
        Material seams;
        /// <summary>One more in level 1, in the valley beside the path.</summary>
        void TrailCrack() { if (cracks.Count == 6) AddCrack(TRP(TrailRoute.OnWay(42f, -7.5f)), 40f); }
        void AddCrack(Vector3 p, float turn)
        {
            var c = new Crack_ { i = cracks.Count, pos = p, gone = (save.cracks & 1 << cracks.Count) != 0 }; cracks.Add(c); if (c.gone) return; c.view = new GameObject("Gold cracked rock").transform; c.view.SetParent(transform, false); c.view.SetPositionAndRotation(p - Vector3.up * 0.3f, Quaternion.Euler(0f, turn, 0f)); Part("CaveBoulder", c.view, Vector3.zero, 3.1f); foreach (var r in c.view.GetComponentsInChildren<MeshRenderer>()) { var g = new GameObject("Cracks"); g.transform.SetParent(r.transform, false); g.AddComponent<MeshFilter>().sharedMesh = r.GetComponent<MeshFilter>().sharedMesh; var q = g.AddComponent<MeshRenderer>(); q.sharedMaterial = seams; q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
            c.wall = new RealmLayout.Deck { kind = "disc", x = p.x, z = p.z, y = p.y + 3.4f, y2 = p.y + 3.4f, a = 2.3f, b = 2.3f, thick = 5f }; solids.Add(c.wall);
        }
        void StepCracks(float dt)
        {
            if (place != Place.Out && place != Place.Trail) return; Vector3 me = Me; foreach (var c in cracks) { if (c.gone) continue; float d = (c.pos + Vector3.up * 1.6f - me).magnitude; if (d < 60f && Random.value < dt * 5f) fx.Mote(c.pos + Vector3.up * Random.Range(0.4f, 3.4f) + Random.insideUnitSphere * 2.2f, Vector3.up * 0.7f, new Color(1f, 0.78f, 0.25f), 0.2f, 1f); if (Golden && d < 5.2f) { BreakCrack_(c); Longer(); break; } if (!c.told && !Golden && d < 11f) { c.told = true; Toast("Gold cracks... only something golden could break this"); } if (c.heat > 0f) c.heat = Mathf.Max(0f, c.heat - dt * 0.3f); }
        }
        void BreakCrack_(Crack_ c)
        {
            c.gone = true; save.cracks |= 1 << c.i; Fill(Charge.Hidden, "Found!", c.pos); solids.Remove(c.wall); Vector3 p = c.pos + Vector3.up * 1.6f; if (c.view != null) Destroy(c.view.gameObject); gold?.Bang(p, 3.2f); fx.Play("Boom", 1f); fx.Play("Shatter", 0.9f); shake = 1f; fx.Burst(p, new Color(1f, 0.8f, 0.3f), 80, 9f, 0.45f, 1.2f); fx.Burst(p, new Color(0.6f, 0.58f, 0.55f), 50, 7f, 0.5f, 1f); Moths(40, p); int n = Count(save.cracks); if (c.i % 3 == 0) { save.golden++; soulFlash = 1.6f; Big("A golden heart!"); } else Big("Treasure!"); Toast(n >= 7 ? "That was the last rock with gold cracks!" : $"Gold cracks broken: {n} of 7"); GameState.Save();
        }

        // ---------------------------------------------------------------- the screen

        void ItemHud()
        {
            { var b = BagAt; TouchHud.Disc(b.x, b.y, 21f, new Color(0.62f, 0.4f, 0.2f, 0.95f), new Color(1f, 1f, 1f, 0.95f)); GUI.color = new Color(1f, 0.9f, 0.7f); GUI.DrawTexture(new Rect(b.x - 9f, b.y - 5f, 18f, 14f), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(1f, 0.9f, 0.7f), 0f, 4f); GUI.DrawTexture(new Rect(b.x - 6f, b.y - 11f, 12f, 9f), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(1f, 0.9f, 0.7f), 2.4f, 4f); GUI.color = Color.white; }
            if (!Seated && !NyxWithHim && (mode == Mode.Walk || mode == Mode.Fly)) { SlimBar(ItemAt); Sparks_(ItemAt); BarWord(ItemAt); return; } if (!ItemShown) { toJar.Clear(); return; } var at = ItemAt; const float R = 29f; float left = JarOn ? goldLeft / GoldTime : 1f - goldT / GoldLong; TouchHud.Jar(at, R, Golden ? Mathf.Clamp01(left) : Soul_.jar, Golden, Golden && input.ItemHeld > 0f, hearts <= 1, jarFlash); if (Golden) { button.fontSize = 12; Label(new Rect(at.x - 34f, at.y + 8f, 68f, 18f), "BURN", button, Color.white); } BarWord(at);
            Sparks_(at);
        }
        /// <summary>What just filled it, in a word beside the button.</summary>
        void BarWord(Vector2 at) { if (barWordT <= 0f) return; float u = 1.8f - barWordT, a = Mathf.Clamp01(barWordT * 2.5f) * Mathf.Clamp01(u * 8f); button.fontSize = 17; Label(new Rect(at.x - 70f, at.y - 62f - 10f * u, 140f, 24f), barWord, button, new Color(1f, 0.86f, 0.35f), a); }
        void Sparks_(Vector2 at) { foreach (var s in toJar) { if (s.t < 0f) continue; float u = s.t * s.t * (3f - 2f * s.t); Vector2 p = Vector2.Lerp(s.from, at, u) + Vector2.up * (-60f * Mathf.Sin(s.t * Mathf.PI)); TouchHud.Disc(p.x, p.y, 5f, new Color(1f, 0.88f, 0.4f, 0.95f), new Color(1f, 1f, 1f, 0.8f)); } }
        /// <summary>Where Nyx isn't beside him there is no button, only this: how full her bar is.</summary>
        void SlimBar(Vector2 at) { const float L = 58f; float k = Soul_.jar; var r = new Rect(at.x - L * 0.5f, at.y - 4f, L, 8f); Box(new Rect(r.x - 2f, r.y - 2f, r.width + 4f, r.height + 4f), new Color(0.12f, 0.10f, 0.22f, 0.75f), 6f); if (k > 0.02f) Box(new Rect(r.x, r.y, Mathf.Max(8f, L * k), r.height), Color.Lerp(new Color(0.95f, 0.72f, 0.15f), Color.white, Mathf.Clamp01(jarFlash) * 0.6f + (k >= 1f ? 0.25f + 0.25f * Mathf.Sin(Time.unscaledTime * 5f) : 0f)), 4f); }
        void GoldFlash(float w, float h) { if (goldFade <= 0f && (gold == null || !gold.Active || gold.Flash < 0.01f)) return; float a = Mathf.Max(goldFade, gold != null && gold.Active ? gold.Flash * (save.softFlash ? 0.25f : 0.7f) : 0f); GUI.color = new Color(1f, 0.906f, 0.584f, a); GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture); GUI.color = Color.white; }
    }
}
