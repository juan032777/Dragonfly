using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The thunderbird, golden guardian of the storm. He only comes in a storm and only fights in the air: he keeps ahead of Nyx, facing her, and
    /// every attack is shown first. Clap: gold lines show where the lightning will go. Gust: he blows them back. Swoop: a line, then he dives; if he
    /// gets Flex, tap FIRE to shake loose. He is never killed: beaten, he bows, and leaves a feather that calls him once for a ride.
    /// All his numbers are in the first lines.
    /// </summary>
    public partial class RealmLevel
    {
        static float BirdLife => Difficulty.BirdLife; static float ClapWarn => Difficulty.BirdWarn; static float ClapLock => Difficulty.BirdWarn - 0.58f; const float SwoopWarn = 1.35f, SwoopLock = 1.0f, SwoopSpeed = 52f, ShakeTime = 6.5f; static readonly float[] BirdRest = { 2.4f, 1.9f, 1.5f };
        enum Bird { Off, Hunt, Pass, Turn, Duel, Held, Drop, Bow, Leave, Ride } enum Does { Rest, Clap, Gust, Swoop, Hurt, Gold }
        Bird bird; Does does; Transform birdView, birdShade, perch; CharacterRig birdRig; LineRenderer[] warn; MaterialPropertyBlock birdFlash; Material birdMat; bool aimBird, birdTold, struck, lunged;
        Vector3 birdAt, birdFrom, birdDir, lockVel, rideTo, rideFrom; readonly Vector3[] ends = new Vector3[3], offs = new Vector3[3]; float birdT, doT, birdHp, birdYaw, birdHead, birdHurt, footT, shakeK, zapT, rideLen; int doN, lines;
        Vector3 BirdChest => birdAt + Vector3.up * 0.3f; bool BirdFights => bird == Bird.Duel || bird == Bird.Held || bird == Bird.Drop; bool BirdHas => bird == Bird.Held || bird == Bird.Drop || bird == Bird.Ride; bool BirdBusy => bird != Bird.Off; int BirdPhase => birdHp > BirdLife * 0.66f ? 0 : birdHp > BirdLife * 0.33f ? 1 : 2;

        void SetUpBird()
        {
            birdView = new GameObject("Thunderbird").transform; birdView.SetParent(transform, false); birdRig = CharacterRig.SpawnThunder(birdView, 12.5f); birdFlash = new MaterialPropertyBlock();
            if (birdRig != null) { birdMat = new Material(Resources.Load<Shader>("Realm/RealmSuit")); birdMat.SetTexture("_BaseMap", Raw("ThunderPalette", 64, 2, TextureFormat.RGBA32)); birdMat.SetFloat("_Lift", 0.62f); birdMat.SetFloat("_Shine", 0.5f); foreach (var r in birdRig.Renderers) { var m = r.sharedMaterials; for (int i = 0; i < m.Length; i++) m[i] = birdMat; r.sharedMaterials = m; r.receiveShadows = false; } }
            birdView.gameObject.SetActive(false); warn = Bolts(3); var sm = new Material(shadow.GetComponent<Renderer>().sharedMaterial) { color = new Color(0.01f, 0.03f, 0.06f, 0.5f) }; birdShade = Quad("Bird shadow", 1f, sm); birdShade.gameObject.SetActive(false);
            // The little cloud he stands on when he bows.
            perch = new GameObject("Cloud").transform; perch.SetParent(transform, false); var ball = Hub.HubArt.LowSphere(12, 8); var cm = new Material(Resources.Load<Shader>("Realm/RealmPuff")); float[,] c = { { 0f, 0f, 0f, 3.4f }, { -2.3f, -0.2f, 0.3f, 2.5f }, { 2.4f, -0.1f, -0.2f, 2.7f }, { -1.1f, 0.1f, 1.6f, 2.4f }, { 1.3f, 0f, 1.5f, 2.2f }, { 0.5f, -0.2f, -1.8f, 2.4f }, { -3.9f, -0.4f, 0f, 1.6f }, { 4.1f, -0.4f, 0.4f, 1.7f } };
            for (int i = 0; i < 8; i++) { var p = Piece("puff", ball, cm); p.SetParent(perch, false); p.localPosition = new Vector3(c[i, 0], c[i, 1], c[i, 2]); p.localScale = new Vector3(c[i, 3], c[i, 3] * 0.62f, c[i, 3]); } perch.gameObject.SetActive(false);
        }

        // ---------------------------------------------------------------- coming and going

        void BirdComes()
        {
            EndGold(); goldTries = 0; bird = Bird.Pass; birdT = 0f; birdHp = BirdLife; doN = 0; footT = 0f; does = Does.Rest; doT = 0f; float a = mode == Mode.Fly ? sim.Yaw : camYaw; birdHead = a; birdDir = Quaternion.Euler(0f, a, 0f) * Vector3.forward; birdFrom = Me; birdView.gameObject.SetActive(true); birdRig?.Play("Glide", 0f); fx.StopMusic(2.5f); fx.Play("Wind", 0.7f); Lightning(0.45f); Rumble(120f, 0.9f);
        }
        void EndBird(bool flyOff)
        {
            EndGold(); foreach (var l in warn) Fade(l, 0f, Warn); aimBird = false; birdShade.gameObject.SetActive(false); perch.gameObject.SetActive(false); if (BirdHas) Release(false); if (flyOff && bird != Bird.Off && birdView.gameObject.activeSelf) { bird = Bird.Leave; birdT = 0f; return; } bird = Bird.Off; birdView.gameObject.SetActive(false);
        }
        void PlaceBird(float pitch = 0f, float roll = 0f) => birdView.SetPositionAndRotation(birdAt, Quaternion.Euler(pitch, birdYaw, roll));

        void StepBird(float dt)
        {
            zapT -= dt; if (zapT > 0f) foreach (var l in warn) { if (l.enabled) Fade(l, Mathf.Clamp01(zapT * 3f), Volt); } else if (zapT > -0.1f && zapT <= 0f) foreach (var l in warn) Fade(l, 0f, Volt);
            if (bird == Bird.Off) return; birdT += dt; doT += dt; if (birdHurt > 0f) birdHurt -= dt; Vector3 me = Me; bool fly = mode == Mode.Fly; airWait = Mathf.Max(airWait, 6f); cargoWait = Mathf.Max(cargoWait, 25f); dropWait = Mathf.Max(dropWait, 25f);
            if (bird != Bird.Leave && (Racing || drop == DropState.Warn || drop == DropState.Fight || mode == Mode.Rescue || place != Place.Out)) { EndBird(place == Place.Out); if (bird == Bird.Off) return; }
            birdFlash.SetFloat("_Flash", birdHurt > 0f ? 0.2f : 0f); if (birdRig != null) foreach (var r in birdRig.Renderers) r.SetPropertyBlock(birdFlash);
            switch (bird)
            {
                case Bird.Hunt: HuntStep(dt, me); break;
                case Bird.Pass:
                {
                    // A giant shadow slides over them first, then he is overhead, going the same way.
                    float k = birdT / 3.4f; Vector3 on = birdFrom + (fly ? Vector3.ProjectOnPlane(me - birdFrom, Vector3.up) : Vector3.zero); birdAt = on + birdDir * Mathf.Lerp(-70f, 62f, k); birdAt.y = Mathf.Max(me.y + 15f, solids.Ground(birdAt.x, birdAt.z) + 14f); birdYaw = birdHead; PlaceBird(0f, 6f * Mathf.Sin(birdT * 1.4f)); Vector3 s = birdAt; s.y = Mathf.Max(0f, land.Height(s.x, s.z)) + 0.25f; birdShade.gameObject.SetActive(true); birdShade.position = s; birdShade.rotation = Quaternion.Euler(0f, birdHead, 0f); birdShade.localScale = new Vector3(19f, 1f, 11f);
                    if (k < 1f) break; bird = Bird.Turn; birdT = 0f; birdFrom = birdAt - me; birdRig?.Play("Hover", 0.5f); birdShade.gameObject.SetActive(false); break;
                }
                case Bird.Turn:
                {
                    float k = Mathf.SmoothStep(0f, 1f, birdT / 2.6f); Follow(dt); birdAt = me + Vector3.Lerp(birdFrom, Spot(me) - me, k); birdYaw = Mathf.LerpAngle(birdHead, Bearing(birdAt, me), Mathf.Clamp01(k * 1.3f)); PlaceBird(); if (birdT - dt < 1.1f && birdT >= 1.1f) { birdRig?.Restart("Cry", 0.2f); fx.Play("BirdCry", 1f, 0.02f); shake = Mathf.Max(shake, 0.5f); }
                    if (birdT < 3.2f) break; bird = Bird.Duel; birdT = 0f; SetDo(Does.Rest); fx.PlayMusic("Thunderbird", 0.6f); Big("The Thunderbird"); birdRig?.Play("Hover", 0.25f); if (!save.thunder && !birdTold) { birdTold = true; Say("Nyx", fly ? "He's testing us! When you see a line of light, get out of its way!" : "He wants a fight up there. Call me, quick!"); } break;
                }
                case Bird.Duel: if (fly) Duel(dt, me); else if (mode == Mode.Walk) Circle(dt, me); break;
                case Bird.Held: HeldStep(dt); break; case Bird.Drop: break;
                case Bird.Ride: break;
                case Bird.Bow: BowStep(dt, me); break;
                case Bird.Leave: if (strikeT >= 0f) { birdT = 0f; break; }
                    birdRig?.Play("Fly", 0.3f, 1.2f); birdYaw = Mathf.MoveTowardsAngle(birdYaw, birdHead, 200f * dt); birdAt += (Quaternion.Euler(0f, birdYaw, 0f) * Vector3.forward * 26f + Vector3.up * 15f) * dt; PlaceBird(-22f); if (birdT > 4.5f) { bird = Bird.Off; birdView.gameObject.SetActive(false); if (place == Place.Out && scene <= 0f && !results && drop == DropState.Off) fx.PlayMusic(RealmMusic, 4f); } break;
            }
        }
        void Follow(float dt) { float a = mode == Mode.Fly ? sim.Yaw + flyLook * 0.4f : camYaw; birdHead = Mathf.MoveTowardsAngle(birdHead, a, (14f + 1.5f * Mathf.Abs(Mathf.DeltaAngle(birdHead, a))) * dt); }
        /// <summary>His place in the fight: ahead of them, a little higher, drifting from side to side, never in the trees.</summary>
        Vector3 Spot(Vector3 me)
        {
            float t = Time.time, far = (cam.aspect < 1f ? 20.5f : 19f) + (Infi ? 6f : 0f); Quaternion q = Quaternion.Euler(0f, birdHead, 0f); Vector3 p = me + q * new Vector3((cam.aspect < 1f ? 3.4f : 8f) * Mathf.Sin(t * 0.8f), 3.2f + 1.9f * Mathf.Sin(t * 1.27f + 1f), far); p.y = Mathf.Clamp(p.y, solids.Ground(p.x, p.z) + 7f, tuning.ceiling + 12f); return p;
        }

        // ---------------------------------------------------------------- the fight in the air

        void SetDo(Does d) { does = d; doT = 0f; struck = lunged = false; }
        void NextMove()
        {
            if (birdHp <= BirdLife * 0.24f && doN % 2 == 0) { doN++; SetDo(Does.Gold); goldTries++; birdRig?.Restart("Cry", 0.12f); fx.Play("Charge", 1f, 0f); fx.Play("BirdCry", 0.8f, 0.03f); if (!GameState.Data.settings.skipChange) StartCoroutine(Movies.MoviePlayer.Prepare()); if (goldTries == 1) { Hush(); Say("Nyx", "That one's mine!"); } tip = "Fly INTO the golden bolt!"; tipT = 4.5f; return; }
            int p = BirdPhase; Does[] plan = p == 0 ? new[] { Does.Clap, Does.Clap, Does.Swoop } : p == 1 ? new[] { Does.Clap, Does.Swoop, Does.Gust, Does.Clap } : new[] { Does.Clap, Does.Gust, Does.Clap, Does.Swoop }; var d = plan[doN++ % plan.Length]; SetDo(d);
            if (d == Does.Clap)
            {
                lines = Mathf.Min(p + 1, Difficulty.BirdBolts); float s = Random.value < 0.5f ? -1f : 1f; offs[0] = Vector3.zero; offs[1] = new Vector3(6.5f * s, 0.5f, 0f); offs[2] = new Vector3(-6.5f * s, 1f, 0f); if (birdRig != null && birdRig.Anim["Clap"] != null) { var c = birdRig.Anim["Clap"]; c.speed = c.length * 0.5f / ClapWarn; birdRig.Restart("Clap", 0.12f); } fx.Play("Charge", 0.8f, 0.03f);
            }
            else if (d == Does.Gust) { birdRig?.Play("Hover", 0.15f, 2.3f); fx.Play("Wind", 1f, 0.05f); Toast("Hold on!"); offs[0] = new Vector3(Random.value < 0.5f ? -1f : 1f, 0f, 0f); }
            else { birdRig?.Restart("Cry", 0.12f); fx.Play("BirdCry", 0.8f, 0.06f); }
        }
        float Beat => 0.62f + 0.38f * Mathf.Sin(doT * 13f);

        void Duel(float dt, Vector3 me)
        {
            footT = 0f; if (Infi) { RaceOn(dt, me); return; } Follow(dt); Vector3 vel = sim.Forward * sim.Speed, spot = Spot(me); bool diving = does == Does.Swoop && lunged; if (!diving) { birdAt += vel * dt; if (does == Does.Swoop) spot += Vector3.up * 5f + Quaternion.Euler(0f, birdHead, 0f) * Vector3.forward * 8f; birdAt = Vector3.Lerp(birdAt, spot, 1f - Mathf.Exp(-(does == Does.Rest && doT < 1.2f ? 2.2f : 3.4f) * dt)); birdYaw = Mathf.MoveTowardsAngle(birdYaw, Bearing(birdAt, me), 260f * dt); PlaceBird(-6f, 5f * Mathf.Sin(Time.time * 0.8f)); }
            switch (does)
            {
                case Does.Rest: birdRig?.Play("Hover", 0.25f, 1.05f); if (doT > BirdRest[BirdPhase] && !Talking) NextMove(); break;
                case Does.Hurt: if (doT > 0.75f) { SetDo(Does.Rest); doT = 0.8f; } break;
                case Does.Gold: GoldStep(dt, me, vel); break;
                case Does.Clap:
                    for (int i = 0; i < lines; i++) { if (doT < ClapLock) ends[i] = me + Quaternion.Euler(0f, sim.Yaw, 0f) * offs[i]; else if (!struck) ends[i] += lockVel * dt; } if (doT < ClapLock) lockVel = vel;
                    if (!struck) { float hot = Mathf.InverseLerp(ClapLock, ClapWarn, doT); for (int i = 0; i < lines; i++) { Vector3 a = BirdChest, d = (ends[i] - a).normalized; Straight(warn[i], a, ends[i] + d * 26f, 0.34f + 0.55f * hot, 0.05f + 0.10f * hot); Fade(warn[i], doT < ClapLock ? 0.55f * Beat : 1f, doT < ClapLock ? Warn : Color.Lerp(Warn, Color.white, hot)); } }
                    if (!struck && doT >= ClapWarn)
                    {
                        struck = true; if (StoneTakes(me)) { zapT = 0.42f; fx.Play("Thunder", 1f, 0.08f); Lightning(0.55f); break; } zapT = 0.42f; fx.Play("Thunder", 1f, 0.08f); Lightning(0.55f); shake = Mathf.Max(shake, 0.55f); bool hit = false;
                        for (int i = 0; i < lines; i++) { Vector3 a = BirdChest, d = (ends[i] - a).normalized, b = ends[i] + d * 26f; if (Off(a, b, me) < 1.9f) hit = true; Zigzag(warn[i], a, b, 11, 1.3f, 1.5f, 0.34f); Fade(warn[i], 1f, Volt); fx.Burst(ends[i], Volt, 16, 5f, 0.4f, 0.5f); } if (hit) { Hurt("Zap! Get off the line of light"); nyxRig?.Face("Sad", 0.8f); }
                    }
                    if (doT > ClapWarn + 0.75f) SetDo(Does.Rest); break;
                case Does.Gust:
                {
                    Vector3 away = me - birdAt; away.y *= 0.2f; away.Normalize(); Quaternion q = Quaternion.Euler(0f, birdHead, 0f); float push = Mathf.Sin(Mathf.Clamp01(doT / 2.1f) * Mathf.PI); sim.Position += (away * 13f + q * offs[0] * 9f) * (push * dt); shake = Mathf.Max(shake, 0.18f * push);
                    for (int i = 0; i < 2; i++) fx.Mote(birdAt + q * new Vector3(Random.Range(-8f, 8f), Random.Range(-4f, 4f), -3f), away * 46f + vel + q * offs[0] * 14f, new Color(0.75f, 0.9f, 1f, 0.8f), Random.Range(0.25f, 0.6f), 0.7f); if (doT > 2.1f) { SetDo(Does.Rest); doT = 0.9f; } break;
                }
                case Does.Swoop:
                    if (!lunged)
                    {
                        if (doT < SwoopLock) { ends[0] = me; lockVel = vel; } else ends[0] += lockVel * dt; Vector3 a = BirdChest, d = (ends[0] - a).normalized; Straight(warn[0], a, ends[0] + d * 10f, 1.5f, 0.10f); Fade(warn[0], doT < SwoopLock ? 0.6f * Beat : 1f, Warn); if (doT < SwoopWarn) break;
                        lunged = true; Fade(warn[0], 0f, Warn); birdRig?.Play("Dive", 0.1f); fx.Play("Whoosh", 1f); birdFrom = birdAt; float time = Vector3.Distance(birdAt, ends[0]) / SwoopSpeed; birdDir = (ends[0] + lockVel * time - birdAt) / time; doT = 0f; break;
                    }
                    if (doT < 1.15f)
                    {
                        birdAt += birdDir * dt; if (doT > 0.75f) birdDir = Vector3.Lerp(birdDir, Vector3.up * 30f + lockVel * 1.5f, 1f - Mathf.Exp(-6f * dt)); float low = solids.Ground(birdAt.x, birdAt.z) + 2.5f; if (birdAt.y < low) birdAt.y = low; birdYaw = Mathf.Atan2(birdDir.x, birdDir.z) * Mathf.Rad2Deg; PlaceBird(Mathf.Clamp(-Mathf.Asin(birdDir.normalized.y) * Mathf.Rad2Deg, -50f, 50f)); fx.Mote(birdAt + Random.insideUnitSphere * 2f, Vector3.zero, new Color(1f, 0.8f, 0.35f), 0.5f, 0.6f);
                        if (safeT <= 0f && !Sheltered && (birdAt - me).sqrMagnitude < 3.0f * 3.0f) Grab(); break;
                    }
                    lunged = false; birdRig?.Play("Hover", 0.3f); birdAt = me + Vector3.ClampMagnitude(birdAt - me, 40f) + Vector3.up * 4f; SetDo(Does.Rest); doT = -0.9f; break;     // a miss gives them longer to shoot
            }
        }
        /// <summary>How far p is from the line between a and b.</summary>
        static float Off(Vector3 a, Vector3 b, Vector3 p) { Vector3 d = b - a; float k = Mathf.Clamp01(Vector3.Dot(p - a, d) / d.sqrMagnitude); return Vector3.Distance(p, a + d * k); }

        /// <summary>While Flex is on the ground he only circles above. If nobody comes up, he loses interest.</summary>
        void Circle(float dt, Vector3 me)
        {
            foreach (var l in warn) if (zapT <= 0f) Fade(l, 0f, Warn); does = Does.Rest; doT = 0.4f; footT += dt; float a = Time.time * 0.55f; Vector3 on = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)), want = me + on * 21f + Vector3.up * 17f; want.y = Mathf.Max(want.y, solids.Ground(want.x, want.z) + 6f); birdAt = Vector3.Lerp(birdAt, want, 1f - Mathf.Exp(-1.6f * dt)); birdYaw = Mathf.MoveTowardsAngle(birdYaw, a * Mathf.Rad2Deg + 90f, 160f * dt); PlaceBird(0f, -18f); birdRig?.Play("Fly", 0.3f); birdHead = camYaw;
            if (footT - dt < 5f && footT >= 5f) { tip = "Tap FLY. He only fights in the air"; tipT = 5f; } if (footT > 45f) { Toast("The thunderbird loses interest"); birdHead = birdYaw; EndBird(true); }
        }

        // ---------------------------------------------------------------- hitting him

        bool InBird(Vector3 p) { if (bird != Bird.Duel) return false; Vector3 d = Quaternion.Inverse(birdView.rotation) * (p - BirdChest); d.x *= 0.5f; return d.sqrMagnitude < 2.3f * 2.3f; }
        /// <summary>Where to shoot so the bolt meets him: he flies along with them.</summary>
        Vector3 BirdLead(Vector3 at, bool foot) => BirdChest + (foot ? Vector3.zero : sim.Forward * sim.Speed) * (Vector3.Distance(at, BirdChest) / (62f + (foot ? 0f : sim.Speed)));
        void HitBird(float power, Vector3 at)
        {
            int was = BirdPhase; birdHp -= power * (Infi ? 0.9f : Mathf.Min(1f, bossK * GunInfo.BirdMost / GunInfo.BossMost)); if (!Infi && birdHp < BirdLife * 0.14f) birdHp = BirdLife * 0.14f; birdHurt = 0.09f; fx.Play("Ting", 0.35f, 0.2f, 0.05f); fx.Burst(at, new Color(1f, 0.82f, 0.4f), 6, 3f, 0.25f, 0.35f); if (birdHp <= 0f) { Beaten(); return; }
            if (BirdPhase != was && !(does == Does.Swoop && lunged)) { foreach (var l in warn) Fade(l, 0f, Warn); SetDo(Does.Hurt); birdRig?.Restart("Hit", 0.06f); fx.Play("BirdCry", 0.7f, 0.12f); shake = Mathf.Max(shake, 0.3f); nyxRig?.Face("Shout", 0.8f); fx.Burst(birdAt, new Color(1f, 0.78f, 0.3f), 40, 7f, 0.5f, 0.9f); }
        }

        // ---------------------------------------------------------------- he has got Flex

        void Grab()
        {
            foreach (var l in warn) Fade(l, 0f, Warn); bird = Bird.Held; birdT = 0f; shakeK = 0f; lunged = false; does = Does.Rest; fx.Play("Hurt", 0.7f); fx.Play("Whoosh", 1f); shake = 0.7f; birdRig?.Restart("Grab", 0.08f); rider?.SetVisible(false); flexView.gameObject.SetActive(true); flexRig?.SetVisible(true); flexRig?.Play("Fall", 0f); nyxRig?.Face("Shout", 1.2f); Hush(); Big("He's got Flex!"); tapT = 0f; birdHead = sim.Yaw; heartShake = 0.3f;
        }
        /// <summary>Runs instead of Fly() while the bird is carrying Flex.</summary>
        void Carried(float dt)
        {
            if (bird == Bird.Ride) { RideStep(dt); return; } if (bird == Bird.Drop) { DropStep(dt); return; } float t = birdT; Vector3 fwd = Quaternion.Euler(0f, birdHead, 0f) * Vector3.forward; if (new Vector2(birdAt.x, birdAt.z).magnitude > 560f) birdHead = Mathf.MoveTowardsAngle(birdHead, Bearing(birdAt, Vector3.zero), 50f * dt); birdYaw = Mathf.MoveTowardsAngle(birdYaw, birdHead, 300f * dt); birdAt += (fwd * 15f + Vector3.up * (birdAt.y < tuning.ceiling - 20f ? 3.5f : 0f)) * dt; float low = solids.Ground(birdAt.x, birdAt.z) + 13f; if (birdAt.y < low) birdAt.y = Mathf.MoveTowards(birdAt.y, low, 26f * dt); PlaceBird(0f, 9f * Mathf.Sin(t * 9f) * shakeK);
            Vector3 hang = birdView.TransformPoint(new Vector3(0f, -3.1f, 0.2f)); flexView.SetPositionAndRotation(hang + Vector3.right * 0.25f * Mathf.Sin(t * 17f) * shakeK, Quaternion.Euler(12f, birdYaw, 16f * Mathf.Sin(t * 8f))); sim.Position = hang; sim.Yaw = birdYaw; sim.Pitch = sim.Bank = 0f; sim.Speed = 15f; Vector3 chase = birdAt - fwd * 6.5f + Quaternion.Euler(0f, birdHead, 0f) * new Vector3(2.6f + Mathf.Sin(t * 2f), -4.6f, 0f); nyxView.position = Vector3.Lerp(nyxView.position, chase, 1f - Mathf.Exp(-4f * dt)); nyxView.rotation = Quaternion.Slerp(nyxView.rotation, Quaternion.Euler(-12f, birdYaw, 0f), 6f * dt); nyxRig?.Play("Fly", 0.1f, 1.7f); if (t > 0.8f) birdRig?.Play("Hover", 0.3f, 1.5f);
            Aim(birdAt - fwd * 12.5f + new Vector3(0f, -1.2f, 0f), birdAt + Vector3.up * -1.6f, birdAt - Vector3.up * 2f, 5f, dt); camYaw = birdYaw; shadow.gameObject.SetActive(false);
        }
        void HeldStep(float dt)
        {
            if (input.FirePressed) { shakeK = Mathf.Min(1f, shakeK + 0.115f); fx.Play("Pop", 0.5f, 0.1f); fx.Burst(flexView.position + Vector3.up * 0.8f, new Color(0.4f, 0.95f, 1f), 8, 3.5f, 0.25f, 0.3f); shake = Mathf.Max(shake, 0.15f); } if (input.Fire) shakeK = Mathf.Min(1f, shakeK + 0.16f * dt); else shakeK = Mathf.Max(0f, shakeK - 0.03f * dt);
            if (shakeK >= 1f) { birdHp = Mathf.Max(BirdLife * 0.14f, birdHp - 5f); birdRig?.Restart("Hit", 0.06f); fx.Play("BirdCry", 0.7f, 0.1f); StartDrop(); }
            else if (birdT > ShakeTime) StartDrop();
        }
        /// <summary>Flex is back in the saddle.</summary>
        void Release(bool sound)
        {
            Vector3 at = sim.Position; float yaw = sim.Yaw; flexView.gameObject.SetActive(false); rider?.SetVisible(true); sim.Reset(at, yaw); sim.Pitch = -8f; safeT = 1.6f; tapT = fireHeldT = 0f; if (sound) { fx.Play("Flap", 1f); fx.Burst(at, new Color(0.8f, 0.7f, 1f), 24, 4f, 0.3f, 0.6f); } birdHead = yaw;
        }

        // ---------------------------------------------------------------- beaten: he bows

        void Beaten()
        {
            EndGold(); Fill(Charge.Boss, "Boss beaten!", birdAt); birdHp = 0f; foreach (var l in warn) Fade(l, 0f, Warn); bird = Bird.Bow; birdT = 0f; struck = false; birdRig?.Restart("Hit", 0.06f); fx.Play("BirdCry", 0.9f, 0.02f); shake = 0.6f; fx.Burst(birdAt, new Color(1f, 0.8f, 0.35f), 90, 9f, 0.6f, 1.3f); fx.StopMusic(2f); Hush(); foreach (var s in greys.shots) s.on = false;
        }
        void BowStep(float dt, Vector3 me)
        {
            bool fly = mode == Mode.Fly; if (fly) Follow(dt); safeT = Mathf.Max(safeT, 0.05f); Quaternion q = Quaternion.Euler(0f, birdHead, 0f); Vector3 spot = me + q * new Vector3(0f, cam.aspect < 1f ? 2.6f : 1.6f, cam.aspect < 1f ? 15f : 13f); spot.y = Mathf.Max(spot.y, solids.Ground(spot.x, spot.z) + 3f); if (fly) birdAt += sim.Forward * sim.Speed * dt; birdAt = Vector3.Lerp(birdAt, spot, 1f - Mathf.Exp(-3f * dt)); birdYaw = Mathf.MoveTowardsAngle(birdYaw, birdT > 6.4f ? 0f : Bearing(birdAt, me), (birdT > 6.4f ? 95f : 260f) * dt); PlaceBird();
            float grow = Mathf.SmoothStep(0f, 1f, (birdT - 0.7f) / 0.8f) * Mathf.SmoothStep(1f, 0f, (birdT - 11.6f) / 0.7f); perch.gameObject.SetActive(grow > 0.01f); perch.SetPositionAndRotation(birdAt - Vector3.up * 1.9f, Quaternion.Euler(0f, birdYaw, 0f)); perch.localScale = Vector3.one * grow; bool At(float t) => birdT - dt < t && birdT >= t;
            if (At(1.0f)) { birdRig?.Play("Idle", 0.5f); stormOn = false; stormWait = Random.Range(600f, 780f); if (!Night) rainbow = 1.8f; } if (At(2.3f)) { birdRig?.Restart("Bow", 0.25f); fx.Play("Chime", 0.9f); }
            if (At(3.1f))
            {
                bool first = !save.thunder; save.thunder = true; save.feathers = Mathf.Max(1, save.feathers); beatThis = true; save.golden++; soulFlash = 1.6f; fx.Play("LevelClear", 0.9f); fx.Play("MothGold", 0.8f); Moths(first ? 80 : 50, birdAt); fx.Burst(birdAt, new Color(1f, 0.85f, 0.45f), 70, 6f, 0.45f, 1.4f); Big("He bows to you"); Toast("Golden heart, and a storm feather in your Bag"); GameState.Save();
                if (first) { Say("Nyx", "He's bowing. Flex... bow back."); Say("Flex", "My neck doesn't bend that way."); Say("Nyx", "He left a feather. I think he'll come if we call."); }
            }
            if (At(4.9f)) birdRig?.Play("Idle", 0.4f); // He looks north, toward the frozen sky, calls once, and waits. Nobody answers.
            if (At(7.9f)) { fx.StopMusic(1f); birdRig?.Restart("Cry", 0.3f); fx.Play("BirdCry", 0.75f, 0f); } if (At(9.4f)) birdRig?.Play("Idle", 0.6f); if (birdT > 12f) { birdHead = 0f; EndBird(true); }
        }

        // ---------------------------------------------------------------- the golden bolt: Nyx catches it and turns Infinite

        InfiniteForm gold; float goldT = -1f; int goldTries; bool goldFly, beatThis; Vector3 goldAt, goldOff, goldVel; Renderer orb; bool Infi => goldT >= 0f; const float GoldLong = 19f;
        void GoldStep(float dt, Vector3 me, Vector3 vel)
        {
            if (orb == null) { orb = fx.Glow(transform, new Color(1f, 0.78f, 0.2f), 1f); orb.enabled = false; }
            if (doT < 1.7f) { birdRig?.Play("Hover", 0.4f, 1.6f); goldFly = false; goldAt = BirdChest + Quaternion.Euler(0f, birdYaw, 0f) * Vector3.forward * 2.4f; if (Random.value < dt * 40f) { Vector3 o = Random.onUnitSphere * 5f; fx.Mote(goldAt + o, -o * 1.8f + vel, new Color(1f, 0.82f, 0.3f), 0.5f, 0.5f); } }
            else
            {
                if (!goldFly) { goldFly = true; lunged = false; fx.Play("Comet", 1f); fx.Play("Whoosh", 0.9f); Vector3 side = Quaternion.Euler(0f, sim.Yaw, 0f) * new Vector3(Random.Range(-7f, 7f), Random.Range(-1f, 3.5f), 0f); goldOff = side; goldVel = vel; ends[0] = goldAt; ends[1] = me; }
                float k = (doT - 1.7f) / Difficulty.Of(3.1f, 2.6f, 2.2f); ends[1] += goldVel * dt; ends[0] += goldVel * dt; if (goldTries > 1) goldOff = Vector3.MoveTowards(goldOff, me - ends[1], (2f + 3f * goldTries) * dt); Vector3 was = goldAt; goldAt = Vector3.LerpUnclamped(ends[0], ends[1] + goldOff, k); fx.Mote(goldAt + Random.insideUnitSphere, Vector3.zero, new Color(1f, 0.7f, 0.2f), 0.9f, 0.5f);
                if ((goldAt - me).sqrMagnitude < Mathf.Pow(Difficulty.Of(6f, 4.6f, 3.6f), 2f)) { orb.enabled = false; Catch(); return; } if (k > 1.35f) { orb.enabled = false; goldFly = false; SetDo(Does.Rest); doT = 0.6f; doN++; Toast("It's gone past! Catch the next one"); return; }
            }
            float size = Mathf.Clamp01(doT / 1.5f) * (5.5f + 0.7f * Mathf.Sin(doT * 9f)); orb.enabled = true; orb.transform.position = goldAt; orb.transform.rotation = cam.transform.rotation; orb.transform.localScale = Vector3.one * size; Vector3 up = cam.transform.up, rt = cam.transform.right; for (int i = 0; i < 3; i++) { float a = doT * 3f + i * 2.1f; Zigzag(warn[i], goldAt - (rt * Mathf.Cos(a) + up * Mathf.Sin(a)) * size * 0.32f, goldAt + (rt * Mathf.Cos(a) + up * Mathf.Sin(a)) * size * 0.32f, 6, 0.35f, 0.5f, 0.12f); Fade(warn[i], 0.8f, new Color(1f, 0.76f, 0.2f)); }
        }
        void Catch()
        {
            foreach (var l in warn) Fade(l, 0f, Warn); goldFly = false; if (!goldNow && !GameState.Data.settings.skipChange) { GoldFilm(() => { goldNow = true; Catch(); goldNow = false; }); return; } NeedGold(); bool now = goldNow; Soul_.sawInfinite = true; gold.Begin(now, !now); goldT = now ? InfiniteForm.GoldAt + 1f : InfiniteForm.StrikeAt; Hush(); Big("Infinite Dragonfly!"); fx.Play("InfiniteOn", 1f, 0f); fx.PlayMusic("Infinite", 0.4f); Lightning(0.55f); shake = 0.6f; GoldSpeed(1.45f); SetDo(Does.Rest); nyxRig?.Face("Shout", 1.5f); birdRig?.Play("Fly", 0.4f, 1.7f); safeT = 0f; hearts = maxHearts; tip = "After him!"; tipT = 3f;
        }
        void EndGold() { goldFly = false; if (orb != null) orb.enabled = false; if (!Infi) return; goldT = -1f; gold.End(); ApplySpeed(); }
        /// <summary>The race: he flees through the storm and drops lightning left and right; nothing can hurt her now.</summary>
        void RaceOn(float dt, Vector3 me)
        {
            goldT += dt; gold.Fast = Mathf.InverseLerp(20f, 40f, sim.Speed); gold.Tick(goldT, sim.Position, 0f); gold.TakeShake(); GoldBreath(dt); safeT = Mathf.Max(safeT, 0.02f); float bend = 26f * Mathf.Sin(goldT * 0.75f); birdHead = Mathf.MoveTowardsAngle(birdHead, sim.Yaw + bend, 55f * dt); Vector3 vel = sim.Forward * sim.Speed; birdAt += vel * dt; Vector3 spot = Spot(me) + Quaternion.Euler(0f, birdHead, 0f) * new Vector3(6f * Mathf.Sin(goldT * 1.7f), 1.5f, 0f); birdAt = Vector3.Lerp(birdAt, spot, 1f - Mathf.Exp(-3f * dt)); birdYaw = Mathf.MoveTowardsAngle(birdYaw, birdHead, 200f * dt); PlaceBird(-4f, 24f * Mathf.Sin(goldT * 1.7f)); birdRig?.Play("Fly", 0.3f, 1.8f); doT = 0f;
            if (Mathf.Repeat(goldT, 1.5f) < dt) { int i = (int)(goldT / 1.5f) % 3; float s = (int)(goldT / 1.5f) % 2 == 0 ? 1f : -1f; Vector3 p = birdAt + Quaternion.Euler(0f, birdHead, 0f) * new Vector3(s * Random.Range(9f, 16f), 0f, 12f); p.y = Mathf.Max(0f, land.Height(p.x, p.z)); Zigzag(warn[i], birdAt + Vector3.up * 40f, p, 13, 4f, 2.2f, 0.5f); zapT = 0.4f; Fade(warn[i], 1f, Volt); fx.Burst(p, Volt, 20, 6f, 0.6f, 0.7f); fx.Play("Thunder", 0.55f, 0.15f); if (i == 0) Lightning(0.35f); }
            if (Random.value < dt * 30f) fx.Mote(sim.Position - sim.Forward * 1.5f + Random.insideUnitSphere * 0.8f, vel * 0.4f, new Color(1f, 0.8f, 0.25f), 0.5f, 0.6f); if (goldT > GoldLong) { EndGold(); fx.PlayMusic("Thunderbird", 0.6f); SetDo(Does.Rest); doN = 0; }
        }

        // ---------------------------------------------------------------- the catch: Flex falls, Nyx dives

        Vector3 fallFrom, fallTo, off_; float fallT; const float FallLong = 2.9f;
        void StartDrop()
        {
            bird = Bird.Drop; birdT = fallT = 0f; Vector3 fwd = Quaternion.Euler(0f, birdYaw, 0f) * Vector3.forward; fallFrom = sim.Position; fallTo = fallFrom + fwd * 26f; float y = solids.Ground(fallTo.x, fallTo.z) + 7f; fallTo.y = Mathf.Max(y, fallFrom.y - 34f); off_ = new Vector3(Random.value < 0.5f ? -6.5f : 6.5f, 9f, -7f); Big("Catch him!"); tip = "Steer Nyx under Flex"; tipT = 3f; fx.Play("Whoosh", 1f); nyxRig?.Face("Focus", 3f); birdHead = birdYaw; fx.StopMusic(1.2f);
        }
        void DropStep(float dt)
        {
            fallT += dt; float k = Mathf.Clamp01(fallT / FallLong); Quaternion q = Quaternion.Euler(0f, birdHead, 0f); Vector3 p = Vector3.Lerp(fallFrom, fallTo, k); p.y = Mathf.Lerp(fallFrom.y, fallTo.y, k * k); off_.x += input.Steer.x * 9.5f * dt - off_.x * 0.35f * dt; float near = 1f - Mathf.SmoothStep(0f, 1f, k); Vector3 o = new Vector3(off_.x + 0.6f * Mathf.Sin(fallT * 2.6f), Mathf.Lerp(-0.4f, off_.y, near), Mathf.Lerp(0f, off_.z, near));
            flexView.SetPositionAndRotation(p, q * Quaternion.Euler(55f * Mathf.Sin(fallT * 2.2f), 200f * fallT, 25f)); flexRig?.Play("Fall", 0.1f); nyxView.SetPositionAndRotation(p + q * o, q * Quaternion.Euler(Mathf.Lerp(52f, 12f, k), 0f, -input.Steer.x * 28f)); nyxRig?.Play("Dive", 0.12f); sim.Position = p; sim.Yaw = birdHead; if (Random.value < dt * 30f) fx.Mote(p + Random.insideUnitSphere * 5f, Vector3.up * 24f, new Color(0.8f, 0.92f, 1f, 0.8f), 0.3f, 0.5f); birdAt += (q * Vector3.forward * 9f + Vector3.up * 3f) * dt; PlaceBird(); Vector3 eye = p + q * new Vector3(o.x * 0.5f, 5.2f, -10.5f); Aim(eye, p + Vector3.down * 1f, p, 6f, dt); camYaw = birdHead;
            if (fallT < FallLong) return; bool got = Mathf.Abs(off_.x) < Difficulty.Of(4f, 3f, 2.3f); Release(true); bird = Bird.Duel; SetDo(Does.Rest); doT = -1.4f; sim.Pitch = 24f; fx.PlayMusic("Thunderbird", 0.8f); fx.Burst(sim.Position, new Color(1f, 0.85f, 0.5f), 50, 6f, 0.4f, 0.8f); if (got) { Big("Got him!"); fx.Play("Star", 1f); nyxRig?.Face("Happy", 1.5f); } else { safeT = 0f; Hurt("Nyx only just gets him"); }
        }

        // ---------------------------------------------------------------- he hates the Greys too

        const int HuntGroup = 60; float huntZap; Vector3 huntAt;
        /// <summary>Before he ever looks at Flex: he circles over two Greys far ahead and strikes them down one by one.</summary>
        bool StartHunt()
        {
            Vector3 me = Me; float a = mode == Mode.Fly ? sim.Yaw : camYaw; for (int i = 0; i < 26; i++) { Vector3 p = me + Quaternion.Euler(0f, a + (i % 2 == 0 ? 1f : -1f) * (i / 2) * 5f, 0f) * Vector3.forward * (mode == Mode.Fly ? 115f + i % 5 * 14f : 48f + i % 5 * 9f); p.y = land.Height(p.x, p.z); if (!Open(p)) continue; huntAt = p; for (int k = 0; k < 3; k++) AddGrey(k == 1 ? GreyKind.Trooper : GreyKind.Scout, p + new Vector3(k * 2.6f - 2.6f, 0.2f, k % 2 * 2f), HuntGroup, 12f, false); bird = Bird.Hunt; birdT = 0f; huntZap = 3.2f; birdAt = p + new Vector3(30f, 60f, 30f); birdView.gameObject.SetActive(true); birdRig?.Play("Fly", 0f, 1.2f); fx.Play("BirdCry", 0.45f, 0.02f); Rumble(200f, 0.8f); return true; } return false;
        }
        void HuntStep(float dt, Vector3 me)
        {
            float a = birdT * 0.8f; Vector3 want = huntAt + new Vector3(Mathf.Sin(a) * 15f, 19f, Mathf.Cos(a) * 15f); want.y = Mathf.Max(want.y, solids.Ground(want.x, want.z) + 5f); birdAt = Vector3.Lerp(birdAt, want, 1f - Mathf.Exp(-1.8f * dt)); birdYaw = Mathf.MoveTowardsAngle(birdYaw, a * Mathf.Rad2Deg + 90f, 220f * dt); PlaceBird(0f, -20f); huntZap -= dt; Grey g = null; foreach (var q in greys.all) if (q.group == HuntGroup && q.Alive) { g = q; break; }
            if (g != null && huntZap <= 0f) { huntZap = 2.3f; birdRig?.Restart("Clap", 0.1f); Zigzag(warn[0], BirdChest, g.pos, 11, 1.6f, 1.6f, 0.4f); Fade(warn[0], 1f, Volt); zapT = 0.42f; float far = Vector3.Distance(me, g.pos); fx.Play("Thunder", Mathf.Clamp(60f / Mathf.Max(60f, far), 0.35f, 1f), 0.1f); Lightning(0.4f); fx.Burst(g.Chest, Volt, 40, 7f, 0.5f, 0.8f); float keep = fightT; HitGrey(g, 99f, Vector3.up, g.Chest, true); fightT = keep; if (!save.sawHunt) { save.sawHunt = true; Say("Flex", "Is that bird... on our side?"); Say("Nyx", "He's on the forest's side. We're about to find out if that's us."); } }
            else if (huntZap < 1.2f) birdRig?.Play("Fly", 0.3f, 1.2f); if (g == null && huntZap <= 0.6f || birdT > 16f) { SendAway(HuntGroup); BirdComes(); }
        }

        // ---------------------------------------------------------------- three cold stones

        class Stone { public Vector3 pos; public GameObject mark; public Lamp lamp; public bool told; } readonly List<Stone> stones = new List<Stone>(); Prize stoneLoot;
        void SetUpStones()
        {
            foreach (var w in new[] { new Vector2(-250f, 330f), new Vector2(395f, -205f), new Vector2(-330f, -330f) })
            {
                var p = OpenNear(w.x, w.y, 70f); var turn = Quaternion.Euler(0f, w.x, 0f); Spawn("StormStone", p, turn, 1.35f); var s = new Stone { pos = p, mark = Spawn("StormMark", p, turn, 1.35f, glowMat), lamp = new Lamp { pos = p + Vector3.up * 4f, reach = 20f, color = new Color(0.45f, 0.85f, 1f) } }; s.mark?.SetActive((save.stones & 1 << stones.Count) != 0); outLamps.Add(s.lamp); stones.Add(s); Pillar(p, 1.3f, 6.4f);
            }
            if (Count(save.stones) >= 3) StoneTreasure(false);
        }
        /// <summary>He aimed at them beside a cold stone: the stone drinks the lightning.</summary>
        bool StoneTakes(Vector3 me)
        {
            for (int i = 0; i < stones.Count; i++)
            {
                var s = stones[i]; if ((save.stones & 1 << i) != 0 || new Vector2(s.pos.x - me.x, s.pos.z - me.z).magnitude > 19f || me.y - s.pos.y > 30f) continue; save.stones |= 1 << i; s.mark?.SetActive(true); Zigzag(warn[0], BirdChest, s.pos + Vector3.up * 5.5f, 12, 1.6f, 2f, 0.5f); Fade(warn[0], 1f, Volt); for (int k = 1; k < 3; k++) Fade(warn[k], 0f, Volt); fx.Burst(s.pos + Vector3.up * 4f, Volt, 90, 8f, 0.6f, 1.4f); fx.Play("Chime", 1f); fx.Play("Star", 0.8f); int n = Count(save.stones); Big(n < 3 ? $"The stone wakes! {n} of 3" : "All three stones are awake!"); if (n == 3) StoneTreasure(true); GameState.Save(); return true;
            }
            return false;
        }
        void StoneTreasure(bool news) { if (save.stoneChest || stoneLoot != null) return; var top = TopIsle(); stoneLoot = AddPrize(top, 0f, new Color(0.5f, 0.88f, 1f), () => { save.stoneChest = true; save.golden += 2; Moths(200, top + Vector3.up); Big("The storm's own treasure!"); Toast("2 golden hearts and 200 moths"); }); if (news) { Say("Nyx", "Something lit up. Way up on the highest island!"); } }
        void StepStones(float dt, Vector3 me)
        {
            for (int i = 0; i < stones.Count; i++) { var s = stones[i]; bool lit = (save.stones & 1 << i) != 0; s.lamp.power = lit ? 0.5f : 0f; float d = Vector3.Distance(s.pos, me); if (lit) { if (d < 80f && Random.value < dt * 3f) fx.Mote(s.pos + Vector3.up * Random.Range(1f, 6f) + Random.insideUnitSphere * 0.9f, Vector3.up * 0.6f, Volt, 0.3f, 1.2f); continue; } if (!s.told && mode == Mode.Walk && d < 6f && !Talking && fightT <= 0f) { s.told = true; if (!save.toldStone) { save.toldStone = true; Say("Nyx", "This stone is freezing. And it smells like a storm."); Say("Flex", "Stones don't smell."); Say("Nyx", "This one's waiting for something to hit it."); } else Toast("Another cold stone"); } }
        }

        // ---------------------------------------------------------------- the feather's strike

        float strikeT = -1f; readonly List<Vector3> strikeAt = new List<Vector3>();
        void StartStrike()
        {
            save.feathers = 0; GameState.Save(); strikeT = 0f; bird = Bird.Leave; birdT = -2.2f; float a = mode == Mode.Fly ? sim.Yaw : camYaw; Vector3 me = Me; birdHead = birdYaw = a; birdAt = me + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 58f, -30f); birdView.gameObject.SetActive(true); birdRig?.Play("Dive", 0f); fx.Play("BirdCry", 1f, 0f); Lightning(0.5f); fx.Play("Thunder", 0.8f); Big("The Thunderbird!");
        }
        void StepStrike(float dt)
        {
            if (strikeT < 0f) return; float was = strikeT; strikeT += dt; Vector3 me = Me; if (strikeT < 1.2f) { Vector3 to_ = me + Quaternion.Euler(0f, birdHead, 0f) * Vector3.forward * 13f + Vector3.up * 9f; birdAt = Vector3.Lerp(birdAt, to_, 1f - Mathf.Exp(-4.5f * dt)); PlaceBird(Mathf.Lerp(40f, 0f, strikeT)); return; } if (was < 1.2f) { birdRig?.Restart("Clap", 0.08f); shake = 0.8f; }
            int n = 0; for (int i = 0; i < 9; i++) { float t = 1.45f + i * 0.16f; if (was < t && strikeT >= t) n = i + 1; } if (n > 0)
            {
                Vector3 at = Vector3.zero; bool any = false; foreach (var g in greys.all.ToArray()) if (g.Alive && Vector3.Distance(g.pos, me) < 60f) { at = g.pos; HitGrey(g, 99f, Vector3.up, g.Chest, true); any = true; break; } if (!any) for (int i = beasts.Count - 1; i >= 0; i--) if (Vector3.Distance(beasts[i].Mid, me) < 60f && beasts[i].doing != Doing.Leave) { at = beasts[i].Mid; HitBeast(beasts[i], 99f, Vector3.up); any = true; break; }
                if (!any && ShipThere && Vector3.Distance(cargoAt, me) < 130f) { at = cargoAt; HitShip(99f, at); any = true; } if (!any) { if (n > 3) return; Vector2 r = Random.insideUnitCircle.normalized * 14f; at = new Vector3(me.x + r.x, 0f, me.z + r.y); at.y = Mathf.Max(0f, land.Height(at.x, at.z)); } var l = warn[n % 3]; Zigzag(l, birdAt, at, 18, 1.1f, 0.8f, 0.2f); Fade(l, 1f, Volt); zapT = 0.4f; fx.Burst(at, Volt, 34, 7f, 0.5f, 0.7f); fx.Play("Thunder", 0.8f, 0.12f, 0.2f); if (n % 3 == 1) Lightning(0.4f);
            }
            if (strikeT > 3.2f) { strikeT = -1f; bird = Bird.Leave; birdT = 0f; fightT = 0f; }
        }

        // ---------------------------------------------------------------- the storm feather: he comes once and carries them

        bool featherOpen;
        bool RideReady => place == Place.Out && StormFree && bird == Bird.Off && (mode == Mode.Fly || mode == Mode.Walk) && drop == DropState.Off;
        Vector3 RideGoal(out string name) { int f = Following; if (f >= 0 && GoalPlace(f, out var at) && Vector3.Distance(at, Me) > 90f) { name = GoalShort[f]; return at; } var s = new Vector3(map.start.x, land.Height(map.start.x, map.start.z), map.start.z); if (Vector3.Distance(s, Me) > 90f) { name = "The frog village"; return s; } name = "The Moon Tree"; return new Vector3(0f, 55f, -120f); }
        void StartRide()
        {
            Vector3 to_ = RideGoal(out _), me = Me; save.feathers = Mathf.Max(0, save.feathers - 1); GameState.Save(); DropLoad(); Hush(); if (mode == Mode.Walk) { me += Vector3.up * 2f; rider?.SetVisible(false); } sim.Reset(me, Bearing(me, to_)); Set(Mode.Fly); Vector3 d = to_ - me; d.y = 0f; to_ -= d.normalized * 34f; to_.y = Mathf.Max(to_.y, solids.Ground(to_.x, to_.z)) + 20f; rideFrom = me; rideTo = to_; rideLen = Mathf.Clamp(d.magnitude / 46f, 5f, 14f); bird = Bird.Ride; birdT = 0f; birdView.gameObject.SetActive(true); birdYaw = birdHead = sim.Yaw; rider?.SetVisible(false); flexView.gameObject.SetActive(true); flexRig?.SetVisible(true); flexRig?.Play("Idle", 0.1f); fx.Play("BirdCry", 0.9f, 0.02f); fx.Play("Whoosh", 0.8f); Lightning(0.35f); birdRig?.Play("Fly", 0f, 1.3f); fx.Burst(me, new Color(1f, 0.82f, 0.4f), 50, 6f, 0.4f, 1f);
        }
        Vector3 RideAt(float k) { float s = Mathf.SmoothStep(0f, 1f, k); Vector3 p = Vector3.Lerp(rideFrom, rideTo, s); p.y = Mathf.Lerp(rideFrom.y, rideTo.y, s) + Mathf.Sin(Mathf.Clamp01(k) * Mathf.PI) * 42f; return p; }
        float rideUp;
        void RideStep(float dt)
        {
            float k = birdT / rideLen; Vector3 p = RideAt(k), next = RideAt(k + 0.02f); float need = solids.Ground(p.x, p.z) + 8f - p.y; for (int i = 1; i < 4; i++) { var a = RideAt(k + i * 0.05f); need = Mathf.Max(need, solids.Ground(a.x, a.z) + 8f - a.y); } rideUp = birdT < 0.1f ? 0f : Mathf.Lerp(rideUp, Mathf.Max(0f, need), 1f - Mathf.Exp(-3f * dt)); p.y += rideUp; Vector3 d = next - RideAt(k); if (d.sqrMagnitude > 0.001f) birdYaw = Mathf.MoveTowardsAngle(birdYaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 120f * dt); birdAt = p; PlaceBird(-8f * Mathf.Cos(Mathf.Clamp01(k) * Mathf.PI), 6f * Mathf.Sin(birdT * 1.1f)); birdRig?.Play(k > 0.2f && k < 0.75f ? "Glide" : "Fly", 0.5f, 1.2f);
            flexView.SetPositionAndRotation(birdView.TransformPoint(new Vector3(0f, 1.0f, 0.1f)), birdView.rotation); sim.Position = p + Vector3.up * 1.2f; sim.Yaw = birdYaw; sim.Pitch = sim.Bank = 0f; Quaternion q = Quaternion.Euler(0f, birdYaw, 0f); nyxView.position = Vector3.Lerp(nyxView.position, p + q * new Vector3(6.5f, 1.5f + Mathf.Sin(birdT * 2f), 2.5f), 1f - Mathf.Exp(-5f * dt)); nyxView.rotation = q; nyxRig?.Play("Fly", 0.1f, 1.6f); Vector3 fwd = q * Vector3.forward; Aim(p - fwd * 14f + Vector3.up * 5.2f, p + fwd * 4f + Vector3.up * 0.8f, p + Vector3.up * 2f, 4.5f, dt); camYaw = birdYaw; shadow.gameObject.SetActive(false); if (Mathf.Repeat(birdT, 0.1f) < dt) fx.Mote(p + q * new Vector3(Random.Range(-5f, 5f), 0f, -2f), Vector3.zero, new Color(1f, 0.85f, 0.45f), 0.35f, 1f);
            if (k < 1f) return; bird = Bird.Leave; birdT = 0f; birdHead = birdYaw + 40f; Release(true); Toast("The thunderbird leaves you here");
        }

        void FeatherPage(float w, float h)
        {
            GUI.color = new Color(0.01f, 0.04f, 0.1f, 0.9f); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; float x = w * 0.5f, y = h * (Wide ? 0.12f : 0.26f); big.fontSize = 27; Label(new Rect(0f, y, w, 36f), "Storm feather", big, new Color(1f, 0.9f, 0.55f)); y += 42f; bool go = RideReady; RideGoal(out string where); Label(new Rect(24f, y, w - 48f, 46f), save.feathers > 0 ? "It crackles when you hold it up." : "All its lightning is spent. Ride out the next storm to charge it.", mid, Color.white); y += 58f;
            if (save.feathers > 0) { if (Btn(x, y, "Ride: " + where, go ? new Color(0.9f, 0.6f, 0.16f) : new Color(0.35f, 0.38f, 0.45f)) && go) { featherOpen = paused = false; StartRide(); return; } y += 24f; Label(new Rect(0f, y + 24f, w, 20f), "Uses the feather. It charges in the next storm", button, new Color(0.8f, 0.88f, 1f)); y += 60f; }
            if (save.feathers > 0) { if (Btn(x, y, "Strike everything near", go ? new Color(0.86f, 0.42f, 0.2f) : new Color(0.35f, 0.38f, 0.45f)) && go) { featherOpen = paused = false; StartStrike(); return; } y += 66f; }
            if (Btn(x, y, "Call a storm", go && !stormOn ? new Color(0.25f, 0.45f, 0.85f) : new Color(0.35f, 0.38f, 0.45f)) && go && !stormOn) { featherOpen = paused = false; StartStorm(); return; } y += 24f; Label(new Rect(0f, y + 24f, w, 20f), "He'll want another fight. The feather stays with you", button, new Color(0.8f, 0.88f, 1f)); y += 64f; if (!go) { Label(new Rect(20f, y - 8f, w - 40f, 24f), "Not here, not now", button, new Color(1f, 0.75f, 0.7f)); y += 22f; }
            if (Btn(x, y, "Back", new Color(0.3f, 0.38f, 0.5f))) { featherOpen = false; fx.Play("Pop", 0.4f); }
        }

        /// <summary>His name and life at the top, a sign when he is out of the picture, and the call to shake loose.</summary>
        void BirdHud(float w, float h)
        {
            if (bird == Bird.Duel)
            {
                float y = sayT > 0f ? TalkBox.yMax + 10f : HeartsY + 90f; var r = new Rect(w * 0.5f - 105f, y, 210f, 13f); Box(r, new Color(0.05f, 0.08f, 0.16f, 0.75f), 7f); Box(new Rect(r.x + 2f, r.y + 2f, Mathf.Max(9f, (r.width - 4f) * birdHp / BirdLife), 9f), new Color(1f, 0.74f, 0.22f), 5f); button.fontSize = 13; if (bigT <= 0f) Label(new Rect(r.x, r.y + 12f, r.width, 20f), "The Thunderbird", button, new Color(1f, 0.9f, 0.62f));
                if (mode == Mode.Fly) { Vector3 v = cam.WorldToViewportPoint(birdAt); if (v.z < 0f || v.x < -0.03f || v.x > 1.03f || v.y < 0f || v.y > 1.02f) Sign(birdAt, Me, new Color(0.9f, 0.62f, 0.15f, 0.95f), -1, "!", w, h, 4f); }
            }
            if (bird == Bird.Held) { float beat = 1f + 0.05f * Mathf.Sin(Time.unscaledTime * 9f); big.fontSize = (int)(23f * beat); Label(new Rect(0f, h * 0.60f, w, 34f), "Tap FIRE to shake loose!", big, new Color(1f, 0.93f, 0.6f)); var r = new Rect(w * 0.5f - 100f, h * 0.60f + 38f, 200f, 16f); Box(r, new Color(0.05f, 0.08f, 0.16f, 0.8f), 8f); Box(new Rect(r.x + 2f, r.y + 2f, Mathf.Max(12f, (r.width - 4f) * shakeK), 12f), new Color(0.35f, 0.9f, 1f), 6f); }
        }

        /// <summary>Test key shift+K: a storm at once; again: the bird at once; again: his next phase, and at last his bow.</summary>
        void StormTest() { save.welcomed = introDone = toldHow = true; if (!stormOn && bird == Bird.Off) { StartStorm(); storm = 0.8f; stormT = Omen; } else if (bird == Bird.Off) { Hush(); birdCame = true; BirdComes(); } else if (bird == Bird.Duel) HitBird(birdHp > BirdLife * 0.66f ? birdHp - BirdLife * 0.655f : birdHp > BirdLife * 0.33f ? birdHp - BirdLife * 0.325f : 99f, birdAt); }
        /// <summary>The test player in this fight: shoots, and turns away when the gold line locks.</summary>
        void BirdBot(Vector3 me)
        {
            if (mode == Mode.Walk) { input.Drive(Vector2.zero, Vector2.zero, false, false, false, botJump <= 0f, false); if (botJump <= 0f) botJump = 1.5f; return; } if (bird == Bird.Held) { bool tap = Mathf.Repeat(botT, 0.36f) < 0.03f; input.Drive(Vector2.zero, Vector2.zero, tap, false, false, false, false); return; }
            float turn = Mathf.DeltaAngle(sim.Yaw, Bearing(me, birdAt)); if (does == Does.Gold && goldFly) { float ta = Mathf.DeltaAngle(sim.Yaw, Bearing(me, goldAt)); input.Drive(new Vector2(Mathf.Clamp(ta / 9f, -1f, 1f), Mathf.Clamp((goldAt.y - me.y) / 3f, -1f, 1f)), Vector2.zero, true, false, false, false, false); return; } bool dodge = does == Does.Clap && !struck && doT > ClapLock - 0.25f || does == Does.Swoop && (lunged || doT > SwoopLock - 0.1f); float high = Mathf.Max(birdAt.y - 3f, solids.Ground(me.x, me.z) + 16f) - me.y; input.Drive(dodge ? new Vector2(botSide, 0.5f) : new Vector2(Mathf.Clamp(turn / 26f, -1f, 1f), Mathf.Clamp(high / 9f, -0.8f, 0.8f)), Vector2.zero, true, false, false, false, false);
        }
    }
}
