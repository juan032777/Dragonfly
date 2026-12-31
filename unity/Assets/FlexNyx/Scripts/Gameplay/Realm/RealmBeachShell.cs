using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 2, build part 4, first half: the giant shell. It comes loose at the top of the dune and rolls beside him in its own groove, always a little ahead. Two driftwood pegs hold it up: shoot their
    /// targets and it rolls on. It waits at a peg, never goes back, can't roll over him. At the end it smashes the castle gate as he gets there, and somebody very dizzy lives in it.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Metres it likes to be ahead of him; its fastest pace and how quickly it gets there; the last metres it takes by itself, this near to the gate (his distance), this fast.</summary>
        const float ShellAhead = 13f, ShellPace = 11f, ShellPush = 9f, ShellOwn = 24f, ShellDash = 14f;
        /// <summary>Where the two pegs stand, metres along the groove.</summary>
        static readonly float[] PegsAt = { 26f, 47f };

        // ----------------------------------------------------------------

        const float ShoreAt = 268f, ShellR = 2.76f, ShellFrom = 4f; enum Big_Shell { Waits, Rolls, Dash, Court, Still } Big_Shell shellS; float shellAt, shellV, shellT, shellTurn, rollT, hermitT, pegBump; Material shellMat, sandMat; Transform bigShell, shellAxle, hermit; GameObject castleFar, castleNear; Transform castleGate, castleGateBroken; readonly Transform[] pegs = new Transform[2], pegsBroken = new Transform[2]; readonly bool[] pegGone = new bool[2]; readonly Mark[] pegMarks = new Mark[2];
        static float GrooveLong => (BeachRoute.GrooveB - BeachRoute.GrooveA).magnitude; static float GrooveYaw => Mathf.Atan2(BeachRoute.GrooveB.x - BeachRoute.GrooveA.x, BeachRoute.GrooveB.y - BeachRoute.GrooveA.y) * Mathf.Rad2Deg;
        /// <summary>The bottom of the groove, this far along it (local).</summary>
        static Vector3 Groove(float s) { Vector2 p = BeachRoute.GrooveA + (BeachRoute.GrooveB - BeachRoute.GrooveA).normalized * s; float y = BeachRoute.Ground(p.x, p.y); if (p.y > 350f) y = Mathf.Lerp(y, BeachRoute.CastleY, Mathf.InverseLerp(350f, 354f, p.y)); return new Vector3(p.x, y + 0.06f, p.y); }
        static readonly Vector3 CourtA = new Vector3(BeachRoute.CastleX, BeachRoute.CastleY + 0.08f, BeachRoute.CastleZ - 9f), CourtB = new Vector3(BeachRoute.CastleX + 0.5f, BeachRoute.CastleY + 0.08f, BeachRoute.CastleZ + 2f), CourtC = new Vector3(BeachRoute.CastleX + 7.4f, BeachRoute.CastleY + 0.08f, BeachRoute.CastleZ + 4.2f);

        void BuildShell()
        {
            shellMat = new Material(Resources.Load<Shader>("Realm/RealmSuit")); shellMat.SetTexture("_BaseMap", Raw("ShellPalette", 64, 2, TextureFormat.RGBA32)); shellMat.SetFloat("_Lift", 0.12f); shellMat.SetFloat("_Shine", 0.45f); sandMat = new Material(shellMat); sandMat.SetFloat("_Lift", 0f); sandMat.SetFloat("_Shine", 0.12f); int n = 6; float piece = GrooveLong / n;
            for (int i = 0; i < n; i++) { Vector3 a = Groove(i * piece), b = Groove((i + 1) * piece); var t = PutB("ShellGroove", a + Vector3.up * 0.40f, 0f, 1f, sandMat); var hold = new GameObject("Groove").transform; hold.SetParent(beachRoot.transform, false); hold.position = BP(a + Vector3.up * 0.40f); t.SetParent(hold, true); hold.rotation = Quaternion.LookRotation(b - a); hold.localScale = new Vector3(1f, 1f, (b - a).magnitude / 12f * 1.004f); }
            for (int i = 0; i < 2; i++) { pegs[i] = PutB("ShellPeg", Groove(PegsAt[i]), GrooveYaw, 1f, shellMat); pegsBroken[i] = PutB("ShellPegBroken", Groove(PegsAt[i]), GrooveYaw, 1f, shellMat); }
            bigShell = new GameObject("The big shell").transform; bigShell.SetParent(beachRoot.transform, false); shellAxle = new GameObject("axle").transform; shellAxle.SetParent(bigShell, false); var s = Spawn("RollShell", Vector3.zero, Quaternion.identity, 1f, shellMat).transform; Quaternion q = s.localRotation; Vector3 z = s.localScale; s.SetParent(shellAxle, false); s.localPosition = Vector3.zero; s.localRotation = q; s.localScale = z;
            hermit = PutB("ShellHermit", Vector3.zero, 0f, 1.15f, shellMat); castleGateBroken = PutB("CastleGateSmashed", new Vector3(BeachRoute.CastleX, BeachRoute.CastleY, BeachRoute.CastleZ - 17.6f), 0f, 1f, beachMat);
        }
        /// <summary>done: the gate is already broken and the shell lies in the court.</summary>
        void ResetShell(bool done)
        {
            if (bigShell == null) return; shellS = done ? Big_Shell.Still : Big_Shell.Waits; shellAt = ShellFrom; shellV = shellT = shellTurn = pegBump = 0f; hermitT = done ? 99f : -1f; hermit.gameObject.SetActive(false); shore.gateOpen = done; castleGate.gameObject.SetActive(!done); castleGateBroken.gameObject.SetActive(done);
            for (int i = 0; i < 2; i++) { pegGone[i] = done; PegSolid(i, !done); pegs[i].gameObject.SetActive(!done); pegsBroken[i].gameObject.SetActive(done); int k = i; marks.Remove(pegMarks[i]); if (!done) marks.Add(pegMarks[i] = new Mark { pos = BP(Groove(PegsAt[i])) + Quaternion.Euler(0f, GrooveYaw, 0f) * new Vector3(-2.75f, 1.95f, -0.35f), r = 1.15f, inside = true, foe = true, live = () => !pegGone[k] && shellS == Big_Shell.Rolls && (k == 0 || pegGone[0]), hit = (p, d) => BreakPeg(k) }); } PoseShell();
        }
        void BreakPeg(int i)
        {
            if (pegGone[i]) return; pegGone[i] = true; PegSolid(i, false); pegs[i].gameObject.SetActive(false); pegsBroken[i].gameObject.SetActive(true); Vector3 p = pegMarks[i].pos; fx.Play("Shatter", 0.8f); fx.Play("Crack", 1f); fx.Play("Chime", 0.6f); fx.Burst(p, new Color(1f, 0.4f, 0.3f), 24, 5f, 0.3f, 0.6f); fx.Burst(BP(Groove(PegsAt[i])) + Vector3.up * 1.5f, new Color(0.75f, 0.52f, 0.32f), 34, 6f, 0.4f, 0.9f); shake = 0.4f; Moths(4, p); if (i == 0 && TellOnce(51)) Say("Flex", "And off it goes!");
        }

        /// <summary>Middle of the shell and which way it goes, from how far it has rolled.</summary>
        Vector3 ShellPlace(out float yaw)
        {
            float L = GrooveLong; yaw = GrooveYaw; if (shellAt < L) return Groove(shellAt) + Vector3.up * ShellR; Vector3 a = Groove(L); float first = (CourtA - a).magnitude; if (shellAt < L + first) { yaw = Bearing(a, CourtA); return Vector3.Lerp(a, CourtA, (shellAt - L) / first) + Vector3.up * ShellR; }
            float u = Mathf.Clamp01((shellAt - L - first) / CourtLong); Vector3 p = (1f - u) * (1f - u) * CourtA + 2f * u * (1f - u) * CourtB + u * u * CourtC, d = (1f - u) * (CourtB - CourtA) + u * (CourtC - CourtB); yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; return p + Vector3.up * ShellR;
        }
        const float CourtLong = 17f; float ShellEnd => GrooveLong + (CourtA - Groove(GrooveLong)).magnitude + CourtLong;
        void PoseShell()
        {
            if (shellS == Big_Shell.Still) shellAt = ShellEnd; Vector3 p = ShellPlace(out float yaw); float wob = shellS == Big_Shell.Waits ? 0f : shellV < 0.4f && shellS == Big_Shell.Rolls ? 1.6f * Mathf.Sin(Time.time * 5f) * Mathf.Exp(-pegBump * 0.9f) : 0f, lean = shellS == Big_Shell.Still ? 16f : 0f; bigShell.SetPositionAndRotation(BP(p) - Vector3.up * (lean > 0f ? 0.12f : 0f), Quaternion.Euler(0f, yaw, -lean)); shellTurn = shellAt / ShellR * Mathf.Rad2Deg; shellAxle.localRotation = Quaternion.Euler(shellTurn + wob, 0f, 0f);
        }

        void StepShell(float dt, Vector3 l, bool foot)
        {
            bool near = l.z > 238f; castleNear.SetActive(near); castleFar.SetActive(!near); if (l.z < 255f) return; BeachRoute.Beside(l.x, l.z, out float mine); shellT += dt; float before = shellAt;
            if (l.z > 266f && l.z < 280f && point.at.z - BeachRoute.O.z < 200f && foot && walk.OnGround) { point = new Point_ { at = BP(BeachRoute.On(ShoreAt)) }; checkpoint = point.at; }      // no lantern, but after a mishap he starts here
            switch (shellS)
            {
                case Big_Shell.Waits: if (l.z > 277f && foot) { shellS = Big_Shell.Rolls; shellT = 0f; fx.Play("Crack", 1f); fx.Play("Boom", 0.7f); shake = 0.5f; for (int i = 0; i < 5; i++) Smoke(BP(Groove(ShellFrom)) + Random.insideUnitSphere * 2f, Vector3.up * 1.5f, 2.6f, 1.4f); Say("Flex", "Is that a shell?"); Say("Nyx", "It WAS a shell. Now it's a wheel."); } break;
                case Big_Shell.Rolls:
                {
                    // He runs, it rolls: always a bit ahead, never back, and a peg stops it.
                    float want = Mathf.Max(shellAt, mine + ShellAhead), stop = !pegGone[0] ? PegsAt[0] - ShellR - 0.3f : !pegGone[1] ? PegsAt[1] - ShellR - 0.3f : 999f, go = Mathf.Clamp((Mathf.Min(want, stop) - shellAt) * 2.2f, 0f, ShellPace); shellV = Mathf.MoveTowards(shellV, go, ShellPush * dt); if (shellT < 0.8f) shellV = Mathf.Min(shellV, 3f); float next = shellAt + shellV * dt; if (next >= stop) { next = stop; if (shellV > 1.2f) { fx.Play("Boom", 0.6f); fx.Play("Crack", 0.6f); shake = 0.3f; pegBump = 0f; } shellV = 0f; } shellAt = next; pegBump += dt;
                    if (stop < 900f && shellAt > stop - 0.5f && pegBump > 0.5f && TellOnce(!pegGone[0] ? 52 : 53)) { if (!pegGone[0]) Say("Nyx", "It's stuck! Shoot the target!"); tip = "Shoot the target!"; tipT = 4f; } if (pegGone[0] && pegGone[1] && mine > GrooveLong - ShellOwn - 6f || pegGone[0] && pegGone[1] && shellAt > GrooveLong - 16f) { shellS = Big_Shell.Dash; shellT = 0f; } break;
                }
                case Big_Shell.Dash: shellV = Mathf.MoveTowards(shellV, ShellDash, 12f * dt); shellAt += shellV * dt; if (shellAt >= GrooveLong - 1.6f) { shellS = Big_Shell.Court; shellT = 0f; SmashGate(); } break;
                case Big_Shell.Court: { float left = ShellEnd - shellAt; shellV = Mathf.MoveTowards(shellV, Mathf.Clamp(left * 1.1f, 0.6f, ShellDash), 14f * dt); shellAt += shellV * dt; if (shellAt >= ShellEnd - 0.05f) { shellS = Big_Shell.Still; shellV = 0f; hermitT = -0.6f; fx.Play("Boom", 0.7f); shake = 0.4f; for (int i = 0; i < 4; i++) Smoke(BP(CourtC) + Random.insideUnitSphere * 2f, Vector3.up, 2.4f, 1.2f); } break; }
            }
            PoseShell(); Vector3 at = bigShell.position; float rolled = shellAt - before; if (rolled > 0f) { rollT -= dt; if (rollT <= 0f && shellV > 1f) { rollT = 0.42f; fx.Play("Roll", Mathf.Clamp01(shellV / 9f) * Mathf.Clamp01(1.4f - (at - Me).magnitude / 45f), 0.08f, 0f); } if (Mathf.Repeat(shellAt, 0.8f) < rolled) { Vector3 foot_ = at - Vector3.up * 2.5f - Dir_(GrooveYaw) * 1.2f; Smoke(foot_, new Vector3(0f, 1.2f, -1.5f), 1.5f, 0.8f); fx.Burst(foot_, new Color(0.95f, 0.82f, 0.55f), 6, 3f, 0.3f, 0.5f); } }
            // Solid: beside it he is moved to his own side, never under it.
            if (foot && mode == Mode.Walk) { Vector3 q = Quaternion.Inverse(Quaternion.Euler(0f, bigShell.eulerAngles.y, 0f)) * (walk.Position - at); if (q.y > -ShellR - 1f && q.y < ShellR && Mathf.Abs(q.x) < 1.9f && Mathf.Abs(q.z) < 2.9f) { if (shellS == Big_Shell.Still ? 1.9f - Mathf.Abs(q.x) < 2.9f - Mathf.Abs(q.z) : true) q.x = shellS == Big_Shell.Still ? 1.9f * Mathf.Sign(q.x) : -1.9f; else q.z = 2.9f * Mathf.Sign(q.z); Vector3 w = at + Quaternion.Euler(0f, bigShell.eulerAngles.y, 0f) * q; walk.Position = new Vector3(w.x, walk.Position.y, w.z); } }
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
