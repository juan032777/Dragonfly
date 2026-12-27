using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Something always happens: about every 60 to 90 seconds of travelling one small surprise, never two at once and never during a fight or a puzzle.
    /// A small ship beaming up a frog, a thief on a scooter with a chest, a stampede of beetles, and at night a falling star.
    /// </summary>
    public partial class RealmLevel
    {
        enum Sur { None, BeamUp, Thief, Stampede, Star } Sur sur; float surWait = 45f, surT, surHp; int surLast = -1; Vector3 surAt, surVel; Transform surShip, surBeam, surPet, surStar; Renderer surLook; CharacterRig thief; Transform thiefView; readonly List<Transform> runners = new List<Transform>(); readonly List<BeastView> runLooks = new List<BeastView>(); OwletView chaser; Mark surMark; float surYaw; Prize starPrize; readonly List<Transform> wavers = new List<Transform>();
        bool Quiet => save.welcomed && StormFreeForFun && !Racing && !Talking && fightT <= 0f && !Seated && drop == DropState.Off && bird == Bird.Off && gi != Giant_.Climb && treeAt < 0 && horde == 0 && !WalkerFights && prank == 0 && foxState == FoxDoes.Off && !BeatOn && introDone; bool StormFreeForFun => stormT <= 0f || !stormOn || storm < 0.3f;

        void SetUpSurprises() { surMark = new Mark { r = 2.6f, foe = true, live = () => sur == Sur.BeamUp && surT > 1f || sur == Sur.Thief && surT > 0.5f, hit = (p, d) => HitSur(p) }; marks.Add(surMark); for (int i = 0; i < Mathf.Min(6, save.saved); i++) AddWaver(i); }
        void AddWaver(int i) { var f = NewFrog(0.7f + 0.08f * (i % 3)); float a = (20f + i * 29f) * Mathf.Deg2Rad; var at = new Vector3(-98f + Mathf.Sin(a) * 16f, 0f, -470f + Mathf.Cos(a) * 16f); at.y = land.Height(at.x, at.z); f.position = at; f.gameObject.SetActive(false); wavers.Add(f); }

        void StepSurprises(float dt)
        {
            Vector3 me = Me; foreach (var f in wavers) { float d = Vector3.Distance(f.position, me); bool on = d < 90f; if (f.gameObject.activeSelf != on) f.gameObject.SetActive(on); if (!on) continue; float t = Time.time * 3f + f.position.x; var p = f.position; p.y = land.Height(p.x, p.z) + (d < 16f ? 0.45f * Mathf.Abs(Mathf.Sin(t)) : 0f); f.SetPositionAndRotation(p, Quaternion.Euler(0f, Bearing(p, me), d < 16f ? 14f * Mathf.Sin(t) : 0f)); }
            if (sur == Sur.None) { if (!Quiet || mode != Mode.Walk && mode != Mode.Fly) return; surWait -= dt; if (surWait > 0f) return; StartSur(me); return; }
            surT += dt; switch (sur) { case Sur.BeamUp: StepBeamUp(dt, me); break; case Sur.Thief: StepThief(dt, me); break; case Sur.Stampede: StepStampede(dt, me); break; case Sur.Star: StepStar(dt, me); break; }
        }
        void StartSur(Vector3 me)
        {
            surWait = 12f; int k = -1; for (int t = 0; t < 8 && (k < 0 || k == surLast); t++) k = Random.Range(0, Night ? 4 : 3); if (surOnly >= 0) k = surOnly; float face = mode == Mode.Fly ? sim.Yaw : camYaw; float near = mode == Mode.Fly ? 75f : 42f; Vector3 at = Vector3.zero; bool ok = false; for (int i = 0; i < 14 && !ok; i++) { float a = face + (i % 2 == 0 ? 1f : -1f) * ((i + 1) / 2) * 13f; at = me + Dir_(a) * (k == 3 ? 120f : near); at.y = land.Height(at.x, at.z); ok = Open(at) && !NearNight(at, 50f); } if (!ok) return; surLast = k; surT = 0f; surAt = at;
            if (k == 0) { sur = Sur.BeamUp; surHp = 9f; surShip = new GameObject("Small ship").transform; surShip.SetParent(transform, false); Part("GreyShip", surShip, Vector3.zero, 0.2f); surBeam = Beam("Lifting light", 1.8f, 17f, BeamGreen, out surLook); surPet = NewFrog(1.1f); fx.Play("Beam", 0.8f); fx.Play("Croak", 0.8f); Toast("They're taking a frog! Shoot the ship"); }
            else if (k == 1) { sur = Sur.Thief; surHp = 7f; surYaw = face + Random.Range(-30f, 30f); surAt += Vector3.up * 2.4f; thiefView = new GameObject("Thief").transform; thiefView.SetParent(transform, false); Part("Scooter", thiefView, Vector3.zero, 1.15f); var s = new GameObject("rider").transform; s.SetParent(thiefView, false); s.localPosition = new Vector3(0f, 0.62f, -0.2f); thief = CharacterRig.SpawnGrey(s, 0, 1.57f * GreyTall); if (thief != null) { foreach (var r in thief.Renderers) { r.sharedMaterials = new[] { suit, glass }; r.receiveShadows = false; } thief.Play("Aim", 0f); } Part("Chest", thiefView, new Vector3(0f, 0.75f, -1.1f), 0.6f); fx.Play("Alarm", 0.5f); fx.Play("Comet", 0.7f); Toast(mode == Mode.Fly ? "He's stolen a chest! Get him!" : "A thief with a chest! Get on Nyx!"); }
            else if (k == 2) { sur = Sur.Stampede; surYaw = face + 90f * (Random.value < 0.5f ? 1f : -1f); surAt = me + Dir_(face) * (mode == Mode.Fly ? 40f : 16f) - Dir_(surYaw) * 44f; for (int i = 0; i < 10; i++) { var v = BeastLook(Critter.Beetle); runLooks.Add(v); v.glow.enabled = false; } chaser = new OwletView(transform, true, fx); fx.Play("Boom", 0.3f); Toast("What's that rumbling?"); }
            else { sur = Sur.Star; surStar = new GameObject("Falling star").transform; surStar.SetParent(transform, false); var g = fx.Glow(surStar, new Color(1f, 0.85f, 0.5f), 9f); g.transform.localPosition = Vector3.zero; fx.Play("Comet", 0.7f); Toast("A falling star!"); }
        }
        void TestSur(int k) { if (sur != Sur.None) EndSur(); surOnly = k; if (place != Place.Out) LeaveInside(); Vector3 p = OpenNear(-160f, -240f, 90f); StandAt(p, 20f); land.Update(p, true); StartSur(p); surOnly = -1; } int surOnly = -1;
        void HitSur(float p) { surHp -= p; fx.Play("Armor", 0.5f, 0.1f, 0.05f); fx.Burst(surMark.pos, new Color(0.8f, 1f, 1f), 8, 3f, 0.25f, 0.3f); }
        void EndSur() { sur = Sur.None; surWait = Random.Range(60f, 88f); if (surShip != null) Destroy(surShip.gameObject); if (surBeam != null) Destroy(surBeam.gameObject); if (surPet != null) Destroy(surPet.gameObject); if (thiefView != null) Destroy(thiefView.gameObject); if (surStar != null) Destroy(surStar.gameObject); surShip = surBeam = surPet = thiefView = surStar = null; foreach (var v in runLooks) { v.root.gameObject.SetActive(false); if (!spareBeasts.TryGetValue(v.kind, out var s)) spareBeasts[v.kind] = s = new Stack<BeastView>(); s.Push(v); } runLooks.Clear(); if (chaser != null) { Destroy(chaser.root.gameObject); chaser = null; } }

        void StepBeamUp(float dt, Vector3 me)
        {
            float k = Mathf.Clamp01(surT / 25f), up = surT < 25f ? 0f : (surT - 25f); bool saved_ = surHp <= 0f; if (surPet == null) { if (surShip == null) { EndSur(); return; } surShip.position += (Vector3.up * 22f + Dir_(surT * 90f) * 9f) * dt; surShip.Rotate(200f * dt, 90f * dt, 0f); if (Mathf.Repeat(surT, 0.1f) < dt) Smoke(surShip.position, Vector3.zero, 2.4f, 1.5f); if (surShip.position.y > surAt.y + 90f) EndSur(); return; }
            surShip.SetPositionAndRotation(surAt + Vector3.up * (15f + 0.4f * Mathf.Sin(surT * 2f)), Quaternion.Euler(0f, surT * 40f, 0f)); surMark.pos = surShip.position; surBeam.position = surAt; surLook.sharedMaterial.SetFloat("_Power", 0.6f + 0.15f * Mathf.Sin(surT * 6f)); surPet.SetPositionAndRotation(surAt + Vector3.up * Mathf.Lerp(0.3f, 13f, k * k), Quaternion.Euler(20f * Mathf.Sin(surT * 5f), surT * 120f, 0f)); if (Mathf.Repeat(surT, 2.2f) < dt) fx.Play("Croak", 0.6f, 0.2f);
            if (saved_) { fx.Play("Boom", 0.8f); fx.Burst(surShip.position, new Color(1f, 0.7f, 0.3f), 50, 8f, 0.5f, 0.9f); Vector3 p = surAt; Destroy(surPet.gameObject); surPet = null; Destroy(surBeam.gameObject); surBeam = null; save.saved++; if (wavers.Count < 6) AddWaver(wavers.Count); fx.Play("Star", 0.9f); fx.Burst(p + Vector3.up, new Color(0.6f, 1f, 0.5f), 40, 4f, 0.35f, 0.9f); Moths(15, p + Vector3.up * 1.5f); Big("Saved!"); Toast("He'll wave at you in the village"); save.aliens++; GameState.MarkDirty(); surT = 0f; return; }
            if (surT > 25f || Vector3.Distance(me, surAt) > 240f) { Toast("They took him... next time"); EndSur(); }
        }
        void StepThief(float dt, Vector3 me)
        {
            float d = Vector3.Distance(me, surAt); bool fly = mode == Mode.Fly; float want = fly ? Mathf.Clamp(27f - d * 0.16f, 11f, 24f) : 9f; if (!fly) surYaw += 38f * dt; else { float away = Bearing(me, surAt); surYaw = Mathf.MoveTowardsAngle(surYaw, away + 42f * Mathf.Sin(surT * 0.7f), 65f * dt); Vector3 h = surAt; h.y = 0f; if (h.magnitude > 560f) surYaw = Mathf.MoveTowardsAngle(surYaw, Bearing(surAt, Vector3.zero), 150f * dt); }
            surAt += Dir_(surYaw) * want * dt; float g = Mathf.Max(solids.Floor(surAt.x, surAt.z, surAt.y + 1f), 0f), ahead = Mathf.Max(land.Height(surAt.x + Dir_(surYaw).x * 9f, surAt.z + Dir_(surYaw).z * 9f), 0f); surAt.y = Mathf.Lerp(surAt.y, Mathf.Max(g, ahead) + 2.2f, 1f - Mathf.Exp(-5f * dt)); var q = surAt; if (solids.Push(ref q, 1.2f, 2f)) { surAt = q; surYaw += 90f * dt; } thiefView.SetPositionAndRotation(surAt, Quaternion.Euler(0f, surYaw, 14f * Mathf.Sin(surT * 1.4f))); surMark.pos = surAt + Vector3.up; if (Mathf.Repeat(surT, 0.08f) < dt) fx.Mote(surAt - Dir_(surYaw), Vector3.down, Lime, 0.4f, 0.5f);
            if (surHp <= 0f) { Vector3 p = surAt; fx.Play("Boom", 0.9f); fx.Play("Beamed", 0.8f); fx.Burst(p, new Color(1f, 0.7f, 0.3f), 60, 8f, 0.5f, 0.9f); fx.Burst(p + Vector3.up, BeamGreen, 30, 4f, 0.4f, 1.2f); save.aliens++; p = OpenNear(p.x, p.z, 40f); int gift = Random.Range(0, 4); AddPrize(p, surYaw, Gold, () => { Moths(40, p + Vector3.up); GiveItem(gift); Big("Got it back!"); }); Toast("He dropped the chest! Land and open it"); EndSur(); return; }
            if (surT > 42f || d > 260f) { Toast("He got away"); EndSur(); }
        }
        void StepStampede(float dt, Vector3 me)
        {
            Vector3 f = Dir_(surYaw), s = Vector3.Cross(Vector3.up, f); float run = surT * 15f; shake = Mathf.Max(shake, Mathf.Clamp01(1f - Mathf.Abs(surT - 3f) / 3f) * 0.5f); for (int i = 0; i < runLooks.Count; i++) { Vector3 p = surAt + f * (run - i * 1.9f) + s * ((i % 4 - 1.5f) * 2.2f + 0.7f * Mathf.Sin(surT * 3f + i)); p.y = Mathf.Max(solids.Ground(p.x, p.z), 0f) + 0.4f * Mathf.Abs(Mathf.Sin(surT * 11f + i)); runLooks[i].root.gameObject.SetActive(true); runLooks[i].root.SetPositionAndRotation(p, Quaternion.Euler(8f * Mathf.Sin(surT * 11f + i), surYaw, 0f)); if (Mathf.Repeat(surT + i * 0.03f, 0.2f) < dt) Smoke(p, Vector3.up * 0.6f, 1.1f, 0.7f); }
            { Vector3 p = surAt + f * (run - 32f); p.y = Mathf.Max(solids.Ground(p.x, p.z), 0f) + 0.6f * Mathf.Abs(Mathf.Sin(surT * 7f)); chaser.Pose(p, 0.62f, 0f, 0f, 40f * Mathf.Abs(Mathf.Sin(surT * 7f)), 1f); chaser.root.rotation = Quaternion.Euler(0f, surYaw + 180f, 0f); if (Mathf.Repeat(surT, 0.8f) < dt) fx.Play("Hoot", 0.5f, 0.3f); } if (surT > 4.6f && surT - dt <= 4.6f) { Toast("...running from that?"); Moths(8, me + Vector3.up); nyxRig?.Face("Happy", 1.5f); } if (surT > 7.5f) EndSur();
        }
        void StepStar(float dt, Vector3 me)
        {
            float fall = 2.6f; if (surT < fall) { float k = surT / fall; surStar.position = Vector3.Lerp(surAt + new Vector3(-110f, 190f, 80f), surAt, k * k); fx.Mote(surStar.position, Vector3.up, new Color(1f, 0.8f, 0.4f), 2.4f, 0.9f); return; }
            if (surT - dt < fall) { fx.Play("Boom", 0.8f); shake = 0.7f; Destroy(surStar.gameObject); surStar = new GameObject("Crater").transform; surStar.SetParent(transform, false); surStar.position = surAt; Part("Meteor", surStar, Vector3.zero, 1.5f); surBeam = Beam("Star light", 1.2f, 70f, new Color(1f, 0.75f, 0.35f), out surLook); surBeam.position = surAt; fx.Burst(surAt + Vector3.up, new Color(1f, 0.8f, 0.4f), 90, 12f, 0.7f, 1.3f); Toast("Get there before it cools!"); }
            float left_ = 45f - (surT - fall), eye = Vector3.Distance(surAt, cam.transform.position); surBeam.localScale = new Vector3(Mathf.Max(1f, eye * 0.012f), 70f, Mathf.Max(1f, eye * 0.012f)); surLook.sharedMaterial.SetFloat("_Power", 0.15f + 0.75f * Mathf.Clamp01(left_ / 45f)); if (Mathf.Repeat(surT, 0.2f) < dt) fx.Mote(surAt + Random.insideUnitSphere * 1.5f, Vector3.up * 2f, new Color(1f, 0.6f, 0.25f), 0.6f, 1f);
            if (left_ <= 0f) { Toast("The star has gone cold"); EndSur(); return; } if (mode == Mode.Walk && Vector3.Distance(me, surAt) < 3.4f) { fx.Play("MothGold", 0.9f); fx.Play("LevelClear", 0.7f); fx.Burst(surAt + Vector3.up, Gold, 90, 9f, 0.5f, 1.3f); Moths(50, surAt + Vector3.up * 1.5f); GiveItem(0); Big("Star metal!"); EndSur(); }
        }
        void SurSigns(Vector3 me, float w, float h) { if (sur == Sur.BeamUp && surPet != null || sur == Sur.Thief || sur == Sur.Star && surT > 2.6f) Sign(sur == Sur.BeamUp ? surShip.position : surAt + Vector3.up * 2f, me, sur == Sur.Star ? new Color(0.95f, 0.65f, 0.2f, 0.95f) : new Color(0.9f, 0.35f, 0.25f, 0.95f), -1, sur == Sur.Star ? Mathf.CeilToInt(47.6f - surT).ToString() : "!", w, h, 6f); }
    }
}
