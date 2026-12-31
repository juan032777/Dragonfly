using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 2: the giant shell. Flex pushes it up a small slope with the waves (RealmBeachPush.cs); from the top it rolls down its groove by itself and smashes the castle door, and somebody very dizzy lives in it.
    /// (The driftwood pegs that stopped it are gone: P, Dec 31.)
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>The fastest it rolls on the road, and how quickly it gets there.</summary>
        const float ShellDash = 15f, ShellGain = 4.2f;
        // ----------------------------------------------------------------

        const float ShellR = 2.76f; enum Big_Shell { Waits, Push, Dash, Court, Still } Big_Shell shellS; float shellAt, shellV, shellT, shellTurn, rollT, hermitT; Material shellMat, sandMat; Transform bigShell, shellAxle, hermit; GameObject castleFar, castleNear; Transform castleGate, castleGateBroken;
        static float GrooveLong => (BeachRoute.GrooveB - BeachRoute.GrooveA).magnitude; static float GrooveYaw => Mathf.Atan2(BeachRoute.GrooveB.x - BeachRoute.GrooveA.x, BeachRoute.GrooveB.y - BeachRoute.GrooveA.y) * Mathf.Rad2Deg;
        /// <summary>The bottom of the groove, this far along it (local).</summary>
        static Vector3 Groove(float s) { Vector2 p = BeachRoute.GrooveA + (BeachRoute.GrooveB - BeachRoute.GrooveA).normalized * s; float y = BeachRoute.Ground(p.x, p.y); if (p.y > 350f) y = Mathf.Lerp(y, BeachRoute.CastleY, Mathf.InverseLerp(350f, 354f, p.y)); return new Vector3(p.x, y + 0.06f, p.y); }
        static readonly Vector3 CourtA = new Vector3(BeachRoute.CastleX, BeachRoute.CastleY + 0.08f, BeachRoute.CastleZ - 9f), CourtB = new Vector3(BeachRoute.CastleX + 0.5f, BeachRoute.CastleY + 0.08f, BeachRoute.CastleZ + 2f), CourtC = new Vector3(BeachRoute.CastleX + 7.4f, BeachRoute.CastleY + 0.08f, BeachRoute.CastleZ + 4.2f);

        void BuildShell()
        {
            shellMat = new Material(Resources.Load<Shader>("Realm/RealmSuit")); shellMat.SetTexture("_BaseMap", Raw("ShellPalette", 64, 2, TextureFormat.RGBA32)); shellMat.SetFloat("_Lift", 0.12f); shellMat.SetFloat("_Shine", 0.45f); sandMat = new Material(shellMat); sandMat.SetFloat("_Lift", 0f); sandMat.SetFloat("_Shine", 0.12f); int n = 6; float piece = GrooveLong / n;
            for (int i = 0; i < n; i++) { Vector3 a = Groove(i * piece), b = Groove((i + 1) * piece); var t = PutB("ShellGroove", a + Vector3.up * 0.40f, 0f, 1f, sandMat); var hold = new GameObject("Groove").transform; hold.SetParent(beachRoot.transform, false); hold.position = BP(a + Vector3.up * 0.40f); t.SetParent(hold, true); hold.rotation = Quaternion.LookRotation(b - a); hold.localScale = new Vector3(1f, 1f, (b - a).magnitude / 12f * 1.004f); }
            bigShell = new GameObject("The big shell").transform; bigShell.SetParent(beachRoot.transform, false); shellAxle = new GameObject("axle").transform; shellAxle.SetParent(bigShell, false); var s = Spawn("RollShell", Vector3.zero, Quaternion.identity, 1f, shellMat).transform; Quaternion q = s.localRotation; Vector3 z = s.localScale; s.SetParent(shellAxle, false); s.localPosition = Vector3.zero; s.localRotation = q; s.localScale = z;
            hermit = PutB("ShellHermit", Vector3.zero, 0f, 1.15f, shellMat); castleGateBroken = PutB("CastleGateSmashed", new Vector3(BeachRoute.CastleX, BeachRoute.CastleY, BeachRoute.CastleZ - 17.6f), 0f, 1f, beachMat); BuildPush();
        }
        /// <summary>done: the gate is already broken and the shell lies in the court.</summary>
        void ResetShell(bool done)
        {
            if (bigShell == null) return; shellS = done ? Big_Shell.Still : Big_Shell.Waits; shellV = shellT = shellTurn = 0f; ResetPush(); hermitT = done ? 99f : -1f; hermit.gameObject.SetActive(false); shore.gateOpen = done; castleGate.gameObject.SetActive(!done); castleGateBroken.gameObject.SetActive(done);
            PoseShell();
        }
        /// <summary>Middle of the shell and which way it goes, from how far it has rolled.</summary>
        Vector3 ShellPlace(out float yaw)
        {
            float L = GrooveLong; yaw = GrooveYaw; if (shellAt < 0f) { yaw = PushYaw; return Slope(shellAt) + Vector3.up * (ShellR + pushLift); } if (shellAt < L) return Groove(shellAt) + Vector3.up * ShellR; Vector3 a = Groove(L); float first = (CourtA - a).magnitude; if (shellAt < L + first) { yaw = Bearing(a, CourtA); return Vector3.Lerp(a, CourtA, (shellAt - L) / first) + Vector3.up * ShellR; }
            float u = Mathf.Clamp01((shellAt - L - first) / CourtLong); Vector3 p = (1f - u) * (1f - u) * CourtA + 2f * u * (1f - u) * CourtB + u * u * CourtC, d = (1f - u) * (CourtB - CourtA) + u * (CourtC - CourtB); yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; return p + Vector3.up * ShellR;
        }
        const float CourtLong = 17f; float ShellEnd => GrooveLong + (CourtA - Groove(GrooveLong)).magnitude + CourtLong;
        void PoseShell()
        {
            if (shellS == Big_Shell.Still) shellAt = ShellEnd; Vector3 p = ShellPlace(out float yaw); float wob = shellS == Big_Shell.Push && pushWet > 0.5f ? 2.2f * Mathf.Sin(Time.time * 2.7f) : 0f, lean = shellS == Big_Shell.Still ? 16f : 0f; bigShell.SetPositionAndRotation(BP(p) - Vector3.up * (lean > 0f ? 0.12f : 0f), Quaternion.Euler(0f, yaw, -lean)); shellTurn = shellAt / ShellR * Mathf.Rad2Deg; shellAxle.localRotation = Quaternion.Euler(shellTurn + wob, 0f, 0f);
        }

        void StepShell(float dt, Vector3 l, bool foot)
        {
            bool near = l.z > 238f; castleNear.SetActive(near); castleFar.SetActive(!near); if (l.z < 255f) return; BeachRoute.Beside(l.x, l.z, out float mine); shellT += dt; float before = shellAt;
            if (l.z > 258f && l.z < 280f && point.at.z - BeachRoute.O.z < 200f && foot && walk.OnGround) { point = new Point_ { at = BP(ShoreSpot) }; checkpoint = point.at; }      // no lantern, but after a mishap he starts here
            switch (shellS)
            {
                case Big_Shell.Waits: ShowSwash(0f); if (l.z > 256f && foot && walk.OnGround) { shellS = Big_Shell.Push; shellT = 0f; if (TellOnce(70)) { Say("Flex", "The castle door is shut."); Say("Nyx", "Look at those cracks! One good hit and it breaks."); Say("Flex", "Then let's hit it with that shell."); } } break;
                case Big_Shell.Push: StepPush(dt, l, foot); break;
                case Big_Shell.Dash: ShowSwash(0f); shellV = Mathf.MoveTowards(shellV, ShellDash, ShellGain * dt); shellAt += shellV * dt; foreach (var c in shoreCrabs) if (!c.castle && c.s != Crab_.Out && c.s != Crab_.Away && (c.at - bigShell.position + Vector3.up * ShellR).sqrMagnitude < 9f) { c.bucketOn = false; BeatCrab(c, Dir_(GrooveYaw)); } if (shellAt >= GrooveLong - 1.6f) { shellS = Big_Shell.Court; shellT = 0f; SmashGate(); } break;
                case Big_Shell.Court: { float left = ShellEnd - shellAt; shellV = Mathf.MoveTowards(shellV, Mathf.Clamp(left * 1.1f, 0.6f, ShellDash), 14f * dt); shellAt += shellV * dt; if (shellAt >= ShellEnd - 0.05f) { shellS = Big_Shell.Still; shellV = 0f; hermitT = -0.6f; fx.Play("Boom", 0.7f); shake = 0.4f; for (int i = 0; i < 4; i++) Smoke(BP(CourtC) + Random.insideUnitSphere * 2f, Vector3.up, 2.4f, 1.2f); } break; }
            }
            PoseShell(); Vector3 at = bigShell.position; float rolled = shellAt - before; if (rolled > 0f) { rollT -= dt; if (rollT <= 0f && shellV > 1f) { rollT = 0.42f; fx.Play("Roll", Mathf.Clamp01(shellV / 9f) * Mathf.Clamp01(1.4f - (at - Me).magnitude / 45f), 0.08f, 0f); } if (Mathf.Repeat(shellAt, 0.8f) < rolled) { Vector3 foot_ = at - Vector3.up * 2.5f - Dir_(GrooveYaw) * 1.2f; Smoke(foot_, new Vector3(0f, 1.2f, -1.5f), 1.5f, 0.8f); fx.Burst(foot_, new Color(0.95f, 0.82f, 0.55f), 6, 3f, 0.3f, 0.5f); } }
            // Solid: he can go round it, never under it.
            if (foot && mode == Mode.Walk && !pushHeld) { Vector3 q = Quaternion.Inverse(Quaternion.Euler(0f, bigShell.eulerAngles.y, 0f)) * (walk.Position - at); if (q.y > -ShellR - 1f && q.y < ShellR && Mathf.Abs(q.x) < 1.9f && Mathf.Abs(q.z) < 2.9f) { if (1.9f - Mathf.Abs(q.x) < 2.9f - Mathf.Abs(q.z)) q.x = 1.9f * Mathf.Sign(q.x); else q.z = 2.9f * Mathf.Sign(q.z); Vector3 w = at + Quaternion.Euler(0f, bigShell.eulerAngles.y, 0f) * q; walk.Position = new Vector3(w.x, walk.Position.y, w.z); } }
            StepHermit(dt, l, foot);
        }
        void SmashGate()
        {
            shore.gateOpen = true; castleGate.gameObject.SetActive(false); castleGateBroken.gameObject.SetActive(true); Vector3 g = BP(new Vector3(BeachRoute.CastleX, BeachRoute.CastleY + 3f, BeachRoute.CastleZ - 17.6f)); shake = 1.4f; fx.Play("Boom", 1f); fx.Play("Shatter", 1f); fx.Play("Crack", 1f); for (int i = 0; i < 6; i++) { fx.Burst(g + Random.insideUnitSphere * 2.5f, i % 2 == 0 ? new Color(0.70f, 0.49f, 0.30f) : new Color(0.96f, 0.83f, 0.55f), 34, 9f, 0.55f, 1.2f); Smoke(g + Random.insideUnitSphere * 3f, new Vector3(Random.Range(-2f, 2f), 2f, -3f), 3.4f, 1.8f); } Moths(10, g); Big("Open sesame!"); point = new Point_ { at = BP(BeachRoute.On(343f)) }; checkpoint = point.at;
        }

        /// <summary>The one who lives in it comes out, eyes in two directions, wobbles, looks at Flex and goes back in. Short, never in the way.</summary>
        void StepHermit(float dt, Vector3 l, bool foot)
        {
            if (shellS != Big_Shell.Still || hermitT > 20f) return; if (hermitT < 0f) { if (Vector3.Distance(Me, BP(CourtC)) < 17f) hermitT += dt; if (hermitT >= 0f) { hermitT = 0f; hermit.gameObject.SetActive(true); fx.Play("Pop", 1f); Say("Flex", "Sorry! We didn't know somebody was home."); Say("Nyx", "He says do it again."); } else return; }
            hermitT += dt; float t = hermitT; Vector3 home = CourtC + new Vector3(-1.6f, 0f, -1.2f), outAt = CourtC + new Vector3(-4.2f, 0f, -2.6f), p; float yaw = Bearing(BP(outAt), Me) + 180f, roll = 0f, up = 0f; if (t < 1.1f) { float u = t / 1.1f; p = Vector3.Lerp(home, outAt, u); up = 0.8f * Mathf.Sin(u * Mathf.PI); roll = 360f * u; } else if (t < 4.6f) { float w = Mathf.Exp(-(t - 1.1f) * 0.45f); p = outAt + new Vector3(0.7f * Mathf.Sin(t * 2.6f), 0f, 0.5f * Mathf.Cos(t * 3.1f)) * w; yaw += 70f * Mathf.Sin(t * 3f) * w; roll = 16f * Mathf.Sin(t * 5f) * w; if (Mathf.Repeat(t, 0.16f) < dt) fx.Mote(BP(p) + new Vector3(Mathf.Sin(t * 8f) * 0.6f, 1.25f, Mathf.Cos(t * 8f) * 0.6f), Vector3.up * 0.1f, Gold, 0.4f, 0.5f); } else if (t < 5.4f) { p = outAt; up = 0.25f * Mathf.Abs(Mathf.Sin((t - 4.6f) * 8f)); } else { float u = Mathf.Clamp01((t - 5.4f) / 0.8f); p = Vector3.Lerp(outAt, home, u); yaw = Bearing(outAt, home) + 180f; up = 0.3f * Mathf.Abs(Mathf.Sin(u * 9f)); if (u >= 1f) { hermit.gameObject.SetActive(false); hermitT = 99f; fx.Play("Pop", 0.6f); return; } }
            hermit.SetPositionAndRotation(BP(p) + Vector3.up * up, Quaternion.Euler(0f, yaw, roll));
        }
    }
}
