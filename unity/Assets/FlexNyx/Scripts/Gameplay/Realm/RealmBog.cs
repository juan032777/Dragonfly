using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Frog Bog: a giant frog sits by the water with his mouth shut. Bring him three fireflies (by day they sleep in the reeds) and he opens up: it's a
    /// door. Inside there is a party. The way out is under water, and the Elder pike is awake: a chase to the surface. Gives the big frog to ride on.
    /// </summary>
    public partial class RealmLevel
    {
        class Fly_ { public Vector3 pos; public Transform view; public Renderer glow; public bool got; } readonly List<Fly_> snacks = new List<Fly_>(); int fed; Vector3 frogAt; float frogYaw, mouth, frogT, croakT; Transform bigFrog, partyRoot; CharacterRig frogRig; string frogDoes = ""; readonly List<RealmLayout.Deck> frogShut = new List<RealmLayout.Deck>(); bool frogOpen; bool toldFrog; static readonly Vector3 PartyO = new Vector3(-640f, 600f, 0f); class Dancer { public Transform view; public Vector3 pos; public float beat, size; } readonly List<Dancer> dancers = new List<Dancer>(); bool danced; float partyT;

        void SetUpBog()
        {
            frogAt = ShoreNear(265f, -379f, 60f, 112f); frogYaw = Bearing(frogAt, new Vector3(265f, 0f, -379f)) + 180f; bigFrog = new GameObject("Giant frog").transform; bigFrog.SetParent(transform, false); bigFrog.SetPositionAndRotation(frogAt - Vector3.up * 0.15f, Quaternion.Euler(0f, frogYaw, 0f)); frogRig = Big_Rig(2, bigFrog, "Idle");
            Quaternion q = bigFrog.rotation; RealmLayout.Deck S_(float x, float z, float r, float h) { var p = frogAt + q * new Vector3(x, 0f, z); var d = new RealmLayout.Deck { kind = "disc", x = p.x, z = p.z, y = frogAt.y + h, y2 = frogAt.y + h, a = r, b = r, thick = h + 2f }; solids.Add(d); return d; } S_(0f, -4.6f, 4.0f, 6.4f); S_(-5f, -3.6f, 1.9f, 3.6f); S_(5f, -3.6f, 1.9f, 3.6f); S_(-3.9f, 0.2f, 1.2f, 4.2f); S_(3.9f, 0.2f, 1.2f, 4.2f); frogShut.Add(S_(0f, 1.6f, 3.8f, 6.8f));
            for (int i = 0; i < 3; i++) { Vector3 at = Vector3.zero; for (int t = 0; t < 60; t++) { float a = (i * 120f + t * 23f) * Mathf.Deg2Rad, r = 20f + (t * 7 + i * 13) % 26; at = frogAt + new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r); at.y = land.Height(at.x, at.z); var z = at; if (at.y > 0.25f && at.y < 12f && !solids.Push(ref z, 1f, 2f) && land.Slope(at.x, at.z, out _) < 0.6f) break; } Spawn("Reeds", at, Quaternion.Euler(0f, i * 70f, 0f), 1.6f); Solid_("Reeds", at, 1.6f); var s = new Fly_ { pos = at + Vector3.up * 1.6f, view = new GameObject("Sleepy firefly").transform }; s.view.SetParent(transform, false); s.view.position = s.pos; s.glow = fx.Glow(s.view, new Color(1f, 0.92f, 0.4f), 1.6f); Part("LampBall", s.view, Vector3.zero, 0.09f, glowMat); snacks.Add(s); }
        }
        Vector3 ShoreNear(float x, float z, float r0, float r1) { Vector3 best = new Vector3(x, 1f, z); float score = 1e9f; for (float r = r0; r <= r1; r += 5f) for (int i = 0; i < 48; i++) { float a = i * 0.1309f; var p = new Vector3(x + Mathf.Sin(a) * r, 0f, z + Mathf.Cos(a) * r); p.y = land.Height(p.x, p.z); if (p.y < 0.5f || p.y > 3.4f || p.x < 60f) continue; float s = Mathf.Abs(p.y - 1.3f); for (int k = 0; k < 8; k++) { float h = land.Height(p.x + Mathf.Sin(k * 0.785f) * 6f, p.z + Mathf.Cos(k * 0.785f) * 6f); s += Mathf.Abs(h - p.y) * 1.4f + (h < 0.2f ? 4f : 0f); } var q = p; if (solids.Push(ref q, 5f, 4f)) s += 12f; q = p; if (solids.Push(ref q, 10f, 4f)) s += 6f; { Vector3 f = (p - new Vector3(x, p.y, z)).normalized; for (int k = 1; k < 4; k++) { q = p + f * (6f + k * 4f); q.y = land.Height(q.x, q.z); if (q.y < 0.3f || Mathf.Abs(q.y - p.y) > 3f || solids.Push(ref q, 3f, 4f)) s += 10f; } } if (s < score) { score = s; best = p; } } return best; }

        void StepBog(float dt)
        {
            float d = Vector3.Distance(Me, frogAt); bool show = d < 420f; if (bigFrog.gameObject.activeSelf != show) bigFrog.gameObject.SetActive(show); if (!show) return; frogT += dt; bool foot = mode == Mode.Walk; float want = fed >= 3 || Did(Big_.Swallowed) ? 1f : fed > 0 && frogT < 1.4f ? 0.5f * Mathf.Abs(Mathf.Sin(frogT * 7f)) : 0f; mouth = Mathf.MoveTowards(mouth, want, dt * 1.6f); bool open = fed >= 3 && frogT > 1.3f || Did(Big_.Swallowed); if (open && !frogOpen) OpenFrog(); if (frogOpen && frogT > 2.6f && frogDoes != "Party") { frogDoes = "Party"; frogRig?.Play("Party", 0.4f); } if (!frogOpen && frogDoes != "" && frogT > 2.3f) { frogDoes = ""; frogRig?.Play("Idle", 0.3f); } croakT -= dt; if (d < 60f && croakT <= 0f) { croakT = Random.Range(4f, 7f); fx.Play("Croak", Mathf.Clamp01(1.1f - d / 60f), 0f); if (!frogOpen && frogDoes == "") { frogDoes = "Croak"; frogT = 0f; frogRig?.Restart("Croak"); } }
            int have = snacks.FindAll(s => s.got).Count; bool hungry = !Did(Big_.Swallowed) && fed < 3; foreach (var s in snacks)
            {
                if (s.view.gameObject.activeSelf != (hungry && !s.got && d < 140f)) s.view.gameObject.SetActive(hungry && !s.got && d < 140f); if (!hungry || s.got) continue; Vector3 p = s.pos + (Night ? new Vector3(Mathf.Sin(Time.time * 0.9f + s.pos.x) * 2.2f, 0.6f + Mathf.Sin(Time.time * 1.7f) * 0.5f, Mathf.Cos(Time.time * 0.8f) * 2.2f) : Vector3.zero); s.view.position = p; s.glow.transform.rotation = cam.transform.rotation; if (!foot || Vector3.Distance(Me + Vector3.up * 0.8f, p) > 2.1f) continue; s.got = true; fx.Play("Chime", 0.8f); fx.Burst(p, new Color(1f, 0.92f, 0.4f), 26, 3f, 0.3f, 0.7f); Toast($"A sleepy firefly! {have + 1} of 3"); }
            if (hungry && foot && d < 17f && !toldFrog) { toldFrog = true; Say("Flex", "That is a very big frog."); Say("Nyx", "He looks hungry. Three fireflies ought to do it. By day they sleep in the reeds."); }
            if (hungry && have > fed && foot && d < 14f && (frogT > 1.9f || frogDoes == "Croak") && !Talking) { fed++; frogT = 0f; frogDoes = "Gulp"; frogRig?.Restart("Gulp"); fx.Play("Croak", 1f); fx.Play("Pop", 0.8f); fx.Burst(bigFrog.position + bigFrog.forward * 6f + Vector3.up * 4f, new Color(1f, 0.92f, 0.4f), 30, 3f, 0.3f, 0.6f); Big(fed < 3 ? "Gulp!" : "Aaaah!"); if (fed >= 3) { Say("Flex", "There's music in there."); Say("Nyx", "You're not going in, are you?"); Say("Flex", "There's MUSIC in there."); } }
            if (foot && frogOpen && mouth > 0.9f && inBlack == null && !Talking && Vector3.Distance(walk.Position, frogAt + bigFrog.forward * 1.2f + Vector3.up * 3.6f) < 1.8f) { fx.Play("Croak", 1f); Through(GoToParty); }
        }

        /// <summary>His mouth is a door: the lower lip is on the ground, the tongue is the way in.</summary>
        void OpenFrog()
        {
            frogOpen = true; frogT = 0f; frogDoes = "Open"; frogRig?.Restart("Open"); foreach (var x in frogShut) solids.Remove(x); frogShut.Clear(); Quaternion q = bigFrog.rotation; var p = frogAt + q * new Vector3(0f, 0f, 2.9f); solids.Add(new RealmLayout.Deck { kind = "box", x = p.x, z = p.z, y = frogAt.y + 4.0f, y2 = frogAt.y + 1.35f, a = 2.2f, b = 2.9f, yaw = frogYaw, thick = 1.1f }); for (int i = 0; i < 2; i++) { var s = frogAt + q * new Vector3(0f, 0f, 6.5f + i * 1.3f); solids.Add(new RealmLayout.Deck { kind = "disc", x = s.x, z = s.z, y = frogAt.y + 0.95f - i * 0.48f, y2 = frogAt.y + 0.95f - i * 0.48f, a = 1.3f, b = 1.3f, thick = 0.6f }); }
            Spawn("LilyPad", frogAt + q * new Vector3(0f, 0.9f, 6.5f), q, 1f);
        }

        // ---------------------------------------------------------------- the frog party

        void GoToParty()
        {
            Hush(); place = Place.Frog; DropLoad(); DropRide(); greys.shots.ForEach(s => s.on = false); while (beasts.Count > 0) { var b = beasts[0]; if (b.nest != null) b.nest.here = false; Forget(b); } while (souls.Count > 0) RemoveSoul(souls[0]); lamps.Clear(); comeBack = frogAt + bigFrog.forward * 10.5f; comeYaw = frogYaw;
            if (partyRoot == null) { partyRoot = new GameObject("Frog party").transform; partyRoot.SetParent(transform, false); In(partyRoot.gameObject, "FrogParty", PartyO, Quaternion.identity); solids.Add(new RealmLayout.Deck { kind = "box", x = PartyO.x, z = PartyO.z + 13f, y = PartyO.y, y2 = PartyO.y, a = 9f, b = 15f, thick = 1f }); void W(float x, float z, float a, float b, float h) => solids.Add(new RealmLayout.Deck { kind = "box", x = PartyO.x + x, z = PartyO.z + z, y = PartyO.y + h, y2 = PartyO.y + h, a = a, b = b, thick = h }); W(-7.2f, 13f, 1f, 15f, 8f); W(7.2f, 13f, 1f, 15f, 8f); W(0f, -1.6f, 8f, 1f, 8f); W(-4.6f, 15f, 1f, 2.5f, 0.75f); W(4.7f, 13f, 0.7f, 2.2f, 1f); for (int i = 0; i < 11; i++) { float a = i * 0.571f, r = i < 3 ? 0f : 3.9f + (i % 3) * 0.5f; var p = i < 3 ? new Vector3(-4.6f, 0.75f, 13.4f + i * 1.6f) : new Vector3(Mathf.Sin(a) * r * 0.95f, 0f, 14f + Mathf.Cos(a) * r * 1.25f); var f = new Dancer { pos = PartyO + p, size = 0.8f + (i * 37 % 10) * 0.07f, beat = i * 0.4f }; f.view = NewFrog(f.size); f.view.SetParent(partyRoot, true); dancers.Add(f); } }
            partyRoot.gameObject.SetActive(true); InsideLook(true); RealmLight.Inside(cam, new Color(0.62f, 0.44f, 0.62f), new Color(0.40f, 0.26f, 0.42f), new Color(0.20f, 0.06f, 0.16f), 26f, 80f, 0.7f); for (int i = 0; i < 4; i++) AddLamp(PartyO + new Vector3(i % 2 == 0 ? -3f : 3f, 4f, 6f + i * 5f), 13f, new[] { new Color(0.3f, 1f, 0.9f), new Color(1f, 0.45f, 0.8f), new Color(1f, 0.85f, 0.4f), new Color(0.6f, 0.5f, 1f) }[i], 0.9f); checkpoint = PartyO + new Vector3(0f, 0f, 5.5f); checkYaw = 0f; StandAt(checkpoint, 0f); fx.PlayMusic("Infinite", 0.4f); Big("The frog party!"); partyT = 0f; danced = false;
        }
        void StepParty(float dt, Vector3 l, bool foot)
        {
            partyT += dt; float beat = partyT * 2.15f; for (int i = 0; i < lamps.Count; i++) lamps[i].power = 0.45f + 0.65f * Mathf.Pow(Mathf.Abs(Mathf.Sin((beat * 0.5f + i * 0.25f) * Mathf.PI)), 2f);
            foreach (var f in dancers) { float b = beat + (dancers.IndexOf(f) % 2) * 0.5f, hop = Mathf.Abs(Mathf.Sin(b * Mathf.PI)); f.view.SetPositionAndRotation(f.pos + Vector3.up * hop * 0.55f, Quaternion.Euler(0f, Bearing(f.pos, PartyO + Vector3.forward * 14f) + 25f * Mathf.Sin(beat * 0.5f * Mathf.PI) + (Mathf.Floor(b / 8f) % 2 == 0 ? 0f : b * 90f), 12f * Mathf.Sin(b * Mathf.PI))); f.view.localScale = new Vector3(1f + 0.1f * (1f - hop), 0.88f + 0.16f * hop, 1f + 0.1f * (1f - hop)); }
            if (mode == Mode.Rescue || !foot) return; if (l.z > 6f && !danced && walk.JustJumped) { danced = true; Say("Flex", "I'm a very good dancer."); Say("Nyx", "You're a very excited dancer."); Moths(15, Me + Vector3.up); foreach (var f in dancers) fx.Burst(f.pos + Vector3.up, Gold, 6, 2f, 0.25f, 0.6f); } if (partyT > 5f && tipT <= 0f && toastT <= 0f && l.z < 22f && Mathf.Repeat(partyT, 14f) < dt) Toast("Dance! Or slip out at the back");
            if (l.z < 0.6f) { StepOut(); return; } if (l.z > 24.2f && inBlack == null) { fx.Play("Whoosh", 0.9f); Through(() => { Hush(); LeaveInside(); StartRide(RideKind.Pike, () => { bool first = !Did(Big_.Frog); LeaveInside(); InsideLook(false); Vector3 at = comeBack; at.y = land.Height(at.x, at.z); StandAt(at, frogYaw); land.Update(at, true); walk.Launch(9f); fx.PlayMusic(RealmMusic, 1f); fx.Burst(at + Vector3.up, new Color(0.7f, 0.95f, 1f), 80, 8f, 0.5f, 1.1f); fx.Play("Whoosh", 1f); save.bigs |= 1 << (int)Big_.Swallowed; Done(Big_.Frog); if (first) { fx.Play("LevelClear", 1f); Big("The frog whistle!"); Moths(40, at + Vector3.up); Say("Flex", "He bit my foot! I still have the foot!"); Say("Nyx", "And the frogs gave you something for dancing. Blow it and see who comes."); tip = "Tap the frog button to call a big frog and ride him"; tipT = 9f; } else Big("Out again!"); }); }); }
        }

        // ---------------------------------------------------------------- riding a big frog

        Transform mount; float mountT, mountHop; bool FrogShown => Did(Big_.Frog) && mode == Mode.Walk && place == Place.Out && !Seated && !Loaded && fightT <= 3f || mount != null && !Seated; Vector2 FrogAt => new Vector2(W * 0.13f + 2f, H - (Wide ? 200f : 268f));
        void ToggleFrog()
        {
            if (mount != null) { DropRide(); walk.Launch(6f); return; } if (mode != Mode.Walk || !walk.OnGround) return; mount = NewFrog(3.1f); mountT = 0f; fx.Play("Croak", 1f); fx.Play("Chime", 0.8f); fx.Burst(walk.Position + Vector3.up, new Color(0.6f, 0.95f, 0.4f), 40, 5f, 0.35f, 0.8f); Toast("Hold on!"); ApplySpeed(); walk.runSpeed = 15f; walk.jump = 15.5f; walk.doubleJump = 9f; walk.hardLanding = 60f; walk.gravity = 25f;
        }
        void DropRide() { if (mount == null) return; fx.Burst(mount.position + Vector3.up, new Color(0.6f, 0.95f, 0.4f), 26, 4f, 0.3f, 0.6f); fx.Play("Croak", 0.6f, 0.2f); Destroy(mount.gameObject); mount = null; walk.jump = 8.2f; walk.doubleJump = 7.6f; walk.hardLanding = 24f; walk.gravity = 21f; ApplySpeed(); }
        void StepMount(float dt)
        {
            if (mount == null) return; if (mode != Mode.Walk || place != Place.Out || gunner != null || ride != null) { DropRide(); return; } mountT += dt; float v = walk.Velocity.magnitude; mountHop += dt * (v > 1f && walk.OnGround ? 2.3f : 0f); float hop = walk.OnGround ? Mathf.Abs(Mathf.Sin(mountHop * Mathf.PI)) * Mathf.Min(1f, v / 9f) : 0f, air = walk.OnGround ? 0f : Mathf.Clamp(walk.VY * 2.2f, -30f, 30f); if (walk.OnGround && v > 2f && Mathf.Repeat(mountHop, 1f) < dt * 2.3f) fx.Play("Croak", 0.18f, 0.3f);
            mount.SetPositionAndRotation(walk.Position + Vector3.up * hop * 0.8f, Quaternion.Euler(-air + (walk.OnGround ? -8f * hop : 0f), bodyYaw, 0f)); mount.localScale = new Vector3(1f, walk.OnGround ? 0.88f + 0.2f * hop : 1.12f, 1f); flexView.position = mount.position + mount.rotation * new Vector3(0f, 1.42f * mount.localScale.y, -0.1f); flexRig?.Play("Ride", 0.1f);
            if (walk.JustJumped) fx.Play("Croak", 0.7f, 0.15f); if (walk.JustLanded) { shake = Mathf.Max(shake, 0.4f); fx.Play("Boom", 0.4f, 0.1f); fx.Burst(walk.Position, new Color(0.8f, 0.75f, 0.55f), 26, 6f, 0.35f, 0.5f); for (int i = beasts.Count - 1; i >= 0; i--) if (i < beasts.Count && (beasts[i].Mid - walk.Position).magnitude < 4.2f) HitBeast(beasts[i], 5f, Vector3.up); foreach (var g in greys.all.ToArray()) if (g.Alive && (g.pos - walk.Position).magnitude < 3.8f) HitGrey(g, 3f, Vector3.up, g.Chest, true); }
        }
        void FrogHud() { if (!FrogShown) return; var at = FrogAt; TouchHud.Disc(at.x, at.y, 27f, mount != null ? new Color(0.35f, 0.75f, 0.25f, 0.97f) : new Color(0.24f, 0.5f, 0.2f, 0.9f), new Color(1f, 1f, 1f, 0.95f)); GoalIcon(2, at, 38f); }
    }
}
