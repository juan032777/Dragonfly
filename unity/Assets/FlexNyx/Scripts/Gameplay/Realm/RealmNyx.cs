using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Nyx in a fight, while Flex is on foot. One button, and she does the most useful thing: out of ammo = she fetches the nearest gun or ammo
    /// (or snatches a gun out of an alien's hands); a Shield in front = she pulls his shield away; otherwise she dives at the one he aims at.
    /// </summary>
    public partial class RealmLevel
    {
        enum Job { None, Fetch, Dive, Snatch, PullShield, Bring, Home, Eat, Pull }
        Job job; Pick jobPick; Grey jobGrey; Vector3 nyxFrom; float jobT, nyxWait, nyxDizzy; int fetched; Job nyxNext; Grey nyxSees; bool stickOut; const float NyxEvery = 6f, NyxFast = 24f;

        /// <summary>What she would do now, for the little picture on the button.</summary>
        Job NyxChoice(out Pick p, out Grey g)
        {
            p = null; g = null; if (mode != Mode.Walk) return Job.None; Vector3 me = walk.Position + Vector3.up; bool dry = !arms.HasAmmo;
            if (dry) { float best = 45f; foreach (var q in picks) { if (q.gone || q.carried || q.kind != PickKind.Gun && !(q.kind == PickKind.Ammo && arms.HasGun)) continue; float d = Vector3.Distance(q.pos, me); if (d < best) { best = d; p = q; } } if (p != null) return Job.Fetch; }
            float score = 34f; foreach (var q in greys.all) { if (!q.Alive || q.state == Grey.State.Hover || q.state == Grey.State.Patrol) continue; float d = Vector3.Distance(q.pos, me); if (q == aimGrey && Aiming) d -= 14f; else d += Mathf.Abs(Mathf.DeltaAngle(camYaw, Bearing(me, q.pos))) * 0.08f; if (q.HasShield) d -= 5f; if (d < score) { score = d; g = q; } }
            if (g == null && !arms.Full) { float best = 32f; foreach (var q in picks) { if (q.gone || q.carried || q.spot || q.kind != PickKind.Gun || arms.Holds(q.gun)) continue; float d = Vector3.Distance(q.pos, me); if (d > 3f && d < best) { best = d; p = q; } } if (p != null) return Job.Fetch; }
            if (g == null) return Job.None; if (g.HasShield) return Job.PullShield; if (g.armed && (dry || !arms.Full && !arms.Holds(GunOf(g)))) return Job.Snatch; return Job.Dive;
        }
        static Gun GunOf(Grey g) => g.kind == GreyKind.Trooper ? Gun.GreyRifle : Gun.GreyBlaster;

        void StepNyx(float dt)
        {
            if (nyxWait > 0f) nyxWait -= dt; if (nyxDizzy > 0f) nyxDizzy -= dt; nyxNext = NyxChoice(out var p, out var g); nyxSees = g;
            if (mode != Mode.Walk) { if (job != Job.None) DropIt(); job = Job.None; meal = null; return; }
            if (input.NyxPressed && (job == Job.None || job == Job.Eat && nyxNext != Job.None) && nyxDizzy <= 0f)
            {
                if (nyxNext == Job.None) return; if (nyxWait > 0f) { fx.Play("Ting", 0.2f); return; }
                nyxWait = NyxEvery; meal = null; jobPick = p; jobGrey = g; StartJob(nyxNext); fx.Play("Whoosh", 0.7f); if (nyxNext != Job.Fetch) nyxRig?.Face("Focus", 1f);
            }
            // She picks up loose ammo and hearts nearby by herself.
            if (JarOn && (job == Job.Eat || job == Job.Home)) { job = Job.None; meal = null; }      // gold, she stays at his side
            if (!JarOn && job == Job.None && nyxDizzy <= 0f && nyxWait < NyxEvery - 1.5f) foreach (var q in picks) if (!q.gone && !q.carried && q.t > 1.2f && (q.kind == PickKind.Ammo && arms.NeedsAmmo || q.kind == PickKind.Heart && hearts < maxHearts) && Vector3.Distance(q.pos, walk.Position) < 13f) { jobPick = q; StartJob(Job.Fetch); break; }
            if (job == Job.Pull) return;
            if (!JarOn && NyxEats(dt)) return;
            if (job == Job.None) return; jobT += dt; Vector3 to = job == Job.Fetch ? jobPick.pos + Vector3.up * 0.5f : job == Job.Bring ? walk.Position + Vector3.up * 1.7f : job == Job.Home ? NyxSpot() : jobGrey.pos + Vector3.up * 1.5f, was = nyxView.position, d = to - was; float far = d.magnitude, step = NyxFast * dt * (job == Job.Home ? 0.7f : 1f);
            if (job == Job.Fetch && jobPick.gone || (job == Job.Dive || job == Job.Snatch || job == Job.PullShield) && !jobGrey.Alive || jobT > 5f) { DropIt(); job = Job.Home; jobT = 0f; return; }
            // A swoop: down in an arc, up again.
            nyxView.position = far <= step ? to : was + d / far * step + Vector3.up * Mathf.Sin(Mathf.Clamp01(far / 14f) * Mathf.PI) * 2.2f * dt; if (d.sqrMagnitude > 0.05f) nyxView.rotation = Quaternion.Slerp(nyxView.rotation, Quaternion.LookRotation(d), 1f - Mathf.Exp(-12f * dt)); nyxRig?.Play(job == Job.Bring || job == Job.Home ? "Fly" : "Dive", 0.1f, 1.4f);
            if (jobPick != null && jobPick.carried) { jobPick.pos = nyxView.position - Vector3.up * 0.75f; jobPick.view.SetPositionAndRotation(jobPick.pos, nyxView.rotation); if (HitCarrying()) { DropIt(); nyxDizzy = 3f; nyxRig?.Face("Sad", 1f); job = Job.Home; jobT = 0f; Toast("They made Nyx drop it!"); fx.Play("Hurt", 0.5f); return; } }
            if (far > step + 0.25f) return;
            switch (job)
            {
                case Job.Fetch:
                    if (jobPick.kind == PickKind.Gun && ++fetched == 2 && !stickOut) { stickOut = true; Toast("Nyx brought you... a stick"); fx.Play("Pop", 0.7f); jobPick = Drop(PickKind.Stick, Gun.None, 0, nyxView.position); nyxWait = 0f; }
                    jobPick.carried = true; jobPick.post.enabled = false; fx.Play("Flap", 0.7f); job = Job.Bring; jobT = 0f; break;
                case Job.Bring: job = Job.Home; jobT = 0f; nyxRig?.Face("Happy", 1.5f); if (jobPick != null) { var q = jobPick; jobPick = null; q.carried = false; if (q.kind == PickKind.Stick) { fx.Burst(q.pos, new Color(0.6f, 0.4f, 0.2f), 10, 2f, 0.2f, 0.4f); Remove(q); } else if (!Collect(q)) q.t = 0f; } break;
                case Job.Dive: nyxRig?.Face("Shout", 0.4f); greys.Stun(jobGrey, 1.3f); HitGrey(jobGrey, 2.5f, d.sqrMagnitude > 0.01f ? d : Vector3.down, jobGrey.Chest, true); fx.Play("Crack", 0.7f); job = Job.Home; jobT = 0f; break;
                case Job.PullShield: greys.PullShield(jobGrey); fx.Play("Shatter", 0.6f); fx.Burst(jobGrey.Chest, new Color(1f, 0.5f, 0.85f), 18, 3f, 0.3f, 0.6f); Toast("Nyx pulled his shield away!"); job = Job.Home; jobT = 0f; break;
                case Job.Snatch: greys.Disarm(jobGrey); jobPick = Drop(PickKind.Gun, GunOf(jobGrey), GunInfo.Of(GunOf(jobGrey)).load, nyxView.position); jobPick.carried = true; jobPick.post.enabled = false; Toast("Nyx snatched his gun!"); fx.Play("Reload", 0.7f); job = Job.Bring; jobT = 0f; break;
                case Job.Home: job = Job.None; break;
            }
        }
        void StartJob(Job j) { job = j; jobT = 0f; nyxFrom = nyxView.position; }
        void DropIt() { if (jobPick != null && jobPick.carried) { jobPick.carried = false; jobPick.t = 0f; } jobPick = null; }
        bool HitCarrying() { foreach (var s in greys.shots) if (s.on && (s.pos - nyxView.position).sqrMagnitude < 0.45f) { s.on = false; return true; } return false; }
    }
}
