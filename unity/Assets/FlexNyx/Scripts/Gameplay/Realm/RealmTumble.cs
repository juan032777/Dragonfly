using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Tumble the owlet in level 1 (called Gerald in the code of the open world). He stands on a stump beside the path, three times at most: at the start, at the mill stream and at the way out.
    /// He copies Flex's jumps and falls off, until the very end. He is solid, shots only make him cover his head, and jumping on him throws Flex up high.
    /// </summary>
    public partial class RealmLevel
    {
        enum Tum { Away, Come, Look, Jump, Lie, Up, Duck, Squash, Bump, Leave }
        Tum tum; float tumT, tumUp, tumBump; int tumAt = -1; Vector3 tumPos, tumSide; bool tumTold, tumMark; OwletView hopper; static readonly Vector3[] TumbleSpots = { new Vector3(-3.9f, 0f, 24f), new Vector3(5.4f, 0f, 73.5f), new Vector3(-4.6f, 0f, 993f) }; const float TumbleSize = 1.05f, StumpH = 1.1f;
        void ResetTumble() { tum = Tum.Away; tumAt = -1; tumT = 0f; tumTold = false; if (hopper != null) hopper.root.gameObject.SetActive(false); }
        bool marksHaveTumble => marks.Exists(m => m.view != null && hopper != null && m.view == hopper.root);
        Vector3 TumbleTop(int i) => TRP(TrailRoute.OnWay(TumbleSpots[i].z, TumbleSpots[i].x)) + Vector3.up * StumpH;
        void BuildTumble() { hopper = new OwletView(transform, true, fx); Dress_(hopper); hopper.root.name = "Tumble"; hopper.root.SetParent(trailRoot.transform, true); for (int i = 0; i < 3; i++) { Vector3 p = TrailRoute.OnWay(TumbleSpots[i].z, TumbleSpots[i].x); Put_("Stump", p, i * 70f, 1.1f); Solid_("Stump", TRP(p), 1.1f); } AddFind("SeaTreasure", TrailRoute.OnWay(TumbleSpots[1].z, TumbleSpots[1].x) + Vector3.up * 7.6f, 200f, 25); }
        /// <summary>His scarf and backpack, his big friendly eyes and the little green helmet.</summary>
        void Dress_(OwletView o) { Part("GeraldGear", o.root.GetChild(0), Vector3.zero); Part("TumbleFace", o.root.GetChild(0), Vector3.zero); }

        void StepTumble(float dt, Vector3 l, bool foot)
        {
            if (hopper == null) BuildTumble(); if (!marksHaveTumble) marks.Add(new Mark { pos = Vector3.down * 999f, r = 0.95f, inside = true, view = hopper.root, live = () => tum != Tum.Away && tum != Tum.Leave && tum != Tum.Come, hit = (p, d) => { if (tum == Tum.Duck) return; Squawk(); tum = Tum.Duck; tumT = 0f; } });
            // Which stump: he only changes place while nobody can see him.
            int here = l.z > 940f ? 2 : l.z > 57f && l.z < 100f ? 1 : l.z < 46f ? 0 : -1; float d; if (tum == Tum.Away) { hopper.root.gameObject.SetActive(false); if (here < 0 || here <= tumAt) return; tumAt = here; tum = here == 0 ? Tum.Look : Tum.Come; tumT = 0f; tumPos = TumbleTop(here); }
            Vector3 top = TumbleTop(tumAt); d = Vector3.Distance(Me, top); if (d > 75f) { tum = Tum.Away; hopper.root.gameObject.SetActive(false); return; } hopper.root.gameObject.SetActive(film == null || tumAt != 2); tumT += dt; foreach (var m in marks) if (m.view == hopper.root) m.pos = tumPos + Vector3.up * 0.7f; bool end = tumAt == 2; float lift = 6f + 4f * Mathf.Sin(Time.time * 3f), squash = 1f + 0.03f * Mathf.Sin(Time.time * 3.4f), roll = 0f, pitch = 0f, yaw = Bearing(tumPos, Me);
            if (tumAt == 0 && !tumTold && foot && (l.z > 11f && sayT <= 0f || l.z > 17f) && walk.OnGround && glance <= 0f && inBlack == null) { tumTold = true; sayT = 0f; Vector3 eye = top + new Vector3(1.9f, 0.95f, -3.6f); Glance(eye, () => top + Vector3.up * 0.65f, 3.8f, "Nyx: That's Tumble. He thinks he's you."); glanceDrift = 0.25f; fx.Play("Hoot", 0.8f); }
            switch (tum)
            {
                case Tum.Come: { float k = Mathf.Clamp01(tumT / 1.1f); tumPos = top + new Vector3(4f, 7f, 3f) * (1f - k) * (1f - k); lift = 55f * Mathf.Sin(tumT * 34f); if (k >= 1f) { tum = Tum.Look; tumT = 0f; fx.Play("Pop", 0.5f); } break; }
                case Tum.Look: tumPos = top; if (foot && d < 15f && walk.JustJumped && tumT > 0.3f) { tum = Tum.Jump; tumT = 0f; tumUp = end ? 7.4f : 6f; fx.Play("Flap", 0.6f, 0.2f); tumSide = Quaternion.Euler(0f, yaw, 0f) * Vector3.right * (tumJumps++ % 2 == 0 ? 1f : -1f); } if (!end && (l.z > TumbleSpots[tumAt].z + (tumAt == 0 ? 15f : 34f))) { tum = Tum.Leave; tumT = 0f; } break;
                case Tum.Jump:
                    tumUp -= 15f * dt; tumPos += Vector3.up * tumUp * dt; lift = 50f * Mathf.Sin(tumT * 40f); squash = 1.08f; if (end) { tumPos.x = top.x + 0f; if (tumUp < 0f && tumPos.y <= top.y) { tumPos = top; tum = Tum.Look; tumT = -6f; fx.Play("Star", 1f); Big("Tumble landed it!"); fx.Burst(top + Vector3.up, Gold, 50, 5f, 0.4f, 1f); Moths(10, top + Vector3.up); } break; }
                    tumPos += tumSide * 1.9f * dt; if (tumJumps % 3 == 2) pitch = -360f * Mathf.Clamp01(tumT / 0.8f); else roll = 200f * tumT * tumT * -Mathf.Sign(Vector3.Dot(tumSide, cam.transform.right)); if (tumUp < 0f && tumPos.y <= top.y - StumpH + 0.15f) { tumPos.y = top.y - StumpH + 0.15f; tum = Tum.Lie; tumT = 0f; fx.Play("Pop", 0.8f); fx.Burst(tumPos + Vector3.up * 0.2f, new Color(0.95f, 0.9f, 0.7f), 16, 2.6f, 0.3f, 0.6f); } break;
                case Tum.Lie: roll = 95f; lift = 55f + 5f * Mathf.Sin(tumT * 9f); if (Mathf.Repeat(tumT, 0.2f) < dt) fx.Mote(tumPos + new Vector3(Mathf.Sin(tumT * 7f) * 0.5f, 0.9f, Mathf.Cos(tumT * 7f) * 0.5f), Vector3.up * 0.2f, Gold, 0.35f, 0.5f); if (tumT > 1.4f) { tum = Tum.Up; tumT = 0f; tumSide = tumPos; } break;
                case Tum.Up: { float k = Mathf.Clamp01(tumT / 0.7f); tumPos = Vector3.Lerp(tumSide, top, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 1.1f; lift = 50f * Mathf.Sin(tumT * 40f); if (k >= 1f) { tum = Tum.Look; tumT = 0f; } break; }
                case Tum.Duck: tumPos = Vector3.MoveTowards(tumPos, top, 6f * dt); squash = 0.62f + 0.03f * Mathf.Sin(tumT * 40f); lift = 118f; yaw += 7f * Mathf.Sin(tumT * 45f); if (tumT > 1.3f) { tum = Tum.Look; tumT = 0f; } break;
                case Tum.Squash: tumPos = top; squash = tumT < 0.16f ? 0.35f : 1f + 0.35f * Mathf.Sin(tumT * 22f) * Mathf.Exp(-tumT * 4f); lift = 80f; if (tumT > 1f) { tum = Tum.Look; tumT = 0f; } break;
                case Tum.Bump: roll = 24f * Mathf.Sin(tumT * 16f) * Mathf.Exp(-tumT * 2.4f); lift = 35f; yaw += 60f * Mathf.Clamp01(tumT * 3f); if (tumT > 1.3f) { tum = Tum.Look; tumT = 0f; } break;
                case Tum.Leave: { Vector3 way = new Vector3(Mathf.Sign(TumbleSpots[tumAt].x), 0f, 0.35f).normalized; tumPos += way * 3.4f * dt; float g = TrailRoute.O.y + TrailRoute.Ground(tumPos.x - TrailRoute.O.x, tumPos.z - TrailRoute.O.z); tumPos.y = Mathf.MoveTowards(tumPos.y, Mathf.Max(g, TrailRoute.O.y + 7f), 6f * dt); yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg; roll = 13f * Mathf.Sin(tumT * 13f); lift = 18f; if (tumT > 3.6f) { tum = Tum.Away; hopper.root.gameObject.SetActive(false); return; } break; }
            }
            hopper.Pose(tumPos, TumbleSize, 0f, 0f, lift, squash); hopper.root.rotation = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(pitch, 0f, roll) * Quaternion.Euler(0f, 180f, 0f);
            // He is solid: land on him and he throws you up, run into him and he looks offended.
            if (!foot || tum == Tum.Leave || tum == Tum.Come) return; Vector3 o = walk.Position - tumPos; float up = o.y; o.y = 0f; if (o.magnitude > 0.98f || up > 1.5f || up < -1.7f) return; if (!walk.OnGround && walk.VY < 0f && up > 0.5f) { walk.Launch(15.2f); tum = Tum.Squash; tumT = 0f; Squawk(); fx.Play("Pop", 1f); return; }
            if (up < 1.2f) { Vector3 out_ = o.sqrMagnitude > 0.01f ? o.normalized : Vector3.right; walk.Position = new Vector3(tumPos.x, walk.Position.y, tumPos.z) + out_ * 0.99f; if (tumBump <= 0f && (tum == Tum.Look || tum == Tum.Squash)) { tum = Tum.Bump; tumT = 0f; tumBump = 2f; fx.Play("Hoot", 0.9f, 0.2f); } } if (tumBump > 0f) tumBump -= dt;
        }
        int tumJumps; void Squawk() { fx.Play("Hoot", 1f, 0.3f); fx.Burst(tumPos + Vector3.up * 0.8f, new Color(0.75f, 0.6f, 0.45f), 18, 3f, 0.32f, 1f); }
    }
}
