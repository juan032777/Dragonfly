using System.Collections.Generic;
using FlexNyx.Gameplay.Flying;
using UnityEngine;

namespace FlexNyx.Gameplay.Flight3D
{
    /// <summary>FIRE in every 3D level: shots, what they break, hits on a chased boss, the aiming marks and the touch controls.</summary>
    public partial class Flight3DTestLevel
    {
        readonly List<ShotHit> shotHits = new List<ShotHit>();
        const int BossShotsPerHP = 8;   // a ring is still worth far more than a shot
        int bossChips;

        Vector3 ShotPos(float x, float y, float z) => Climb ? CP(z, NyxFlight3D.ClimbRF, y) : U(x, y, z);

        void SetUpFire()
        {
            fire.Fired += () =>
            {
                fx.Play("Shot", 0.55f, 0.08f, 0.05f); glove?.Point(Climb ? Tangent(sim.ClimbPA) : Vector3.forward, 0.4f, true);
                fx.Burst(nyxView.position + (Climb ? Tangent(sim.ClimbPA) : Vector3.forward) * 0.6f, new Color(1f, 0.75f, 0.3f), 3, 1.2f, 0.08f, 0.15f);
            };
        }

        void StepFire()
        {
            fire.Held = input.FireHeld || (autopilot && (sim.Lock != null || sim.LockBoss));
            if (input.FirePressed) fire.TryFire(0f, 0f);
            input.ConsumeEvents();
            fire.Step(0f, 0f, float.MaxValue);
            for (int i = 0; i < fire.Shots.Count; i++) sim.FireShot();   // each FIRE shot becomes a 3D shot
            fire.Shots.Clear();
        }

        void StepShotHits()
        {
            shotHits.Clear();
            sim.StepShots(shotHits);
            foreach (var h in shotHits)
            {
                var pos = ShotPos(h.x, h.y, h.z);
                if (h.boss) { BossShot(pos); continue; }
                if (h.solid) { fx.Play("Crack", 0.25f, 0.15f, 0.08f); fx.Burst(pos, new Color(1f, 0.9f, 0.6f), 5, 2.2f, 0.07f, 0.25f); continue; }
                var col = Dust(h.o);
                if (!h.killed) { fx.Play("Crack", 0.45f, 0.1f, 0.05f); fx.Burst(pos, col, 9, 2.6f, 0.13f, 0.4f); continue; }
                bool enemy = NyxFlight3D.IsEnemy(h.o);
                if (enemy) targetsHit++;
                moths += h.o.kind == Obj3DKind.Target ? 2 : 1;
                fx.Play(enemy || h.o.kind == Obj3DKind.Pod ? "Pop" : "Shatter", 0.7f, 0.1f);
                fx.Burst(pos, col, enemy ? 16 : 26, enemy ? 3f : 4f, enemy ? 0.13f : 0.2f, 0.6f);
                if (h.o.kind == Obj3DKind.Log || (h.o.kind == Obj3DKind.Branch && River))
                    for (int s = -2; s <= 2; s++) if (s != 0) fx.Burst(pos + Vector3.right * s * 1.3f, col, 8, 3f, 0.2f, 0.7f);
                if (h.o.view != null && h.o.kind != Obj3DKind.Birds) h.o.view.gameObject.SetActive(false);
            }
            sim.FindLock();
        }

        Color Dust(Obj3D o)
        {
            bool hot = Lava || Magma || Ash || Throat;
            switch (o.kind)
            {
                case Obj3DKind.Target: case Obj3DKind.Birds: case Obj3DKind.Acorn: return hot ? new Color(1f, 0.55f, 0.2f) : new Color(1f, 0.85f, 0.3f);
                case Obj3DKind.Fish: return hot ? new Color(1f, 0.5f, 0.15f) : new Color(0.7f, 0.9f, 1f);
                case Obj3DKind.Web: return hot ? new Color(1f, 0.5f, 0.15f) : new Color(0.9f, 0.93f, 1f);
                case Obj3DKind.Pod: return hot ? new Color(1f, 0.55f, 0.2f) : Color.white;
            }
            return hot ? new Color(0.45f, 0.24f, 0.18f) : new Color(0.62f, 0.42f, 0.22f);
        }

        /// <summary>A shot lands on the boss: every eighth one takes a point of its health.</summary>
        void BossShot(Vector3 pos)
        {
            if (chaseEndT >= 0f) return;
            fx.Play("Pop", 0.35f, 0.15f, 0.06f); fx.Burst(pos, new Color(1f, 0.85f, 0.45f), 7, 2.6f, 0.12f, 0.3f);
            if (++bossChips < BossShotsPerHP) return;
            bossChips = 0;
            if (Throat)
            {
                if (BossChase.HP <= DrakeFloorHP) return;
                BossChase.HP--; owlHurtT = 0.12f;
                if (BossChase.HP <= DrakeFloorHP) DrakeReels();
                return;
            }
            BossChase.HP = Mathf.Max(0, BossChase.HP - 1); owlHurtT = 0.12f;
            if (BossChase.HP <= 0) OwlFalls();
        }

        /// <summary>Tells the rules where the boss is, so shots can reach it.</summary>
        void PlaceBoss(float x, float y, float z) { sim.BossOn = chaseEndT < 0f && phase == Phase.Playing; sim.BossX = x; sim.BossY = y; sim.BossZ = z; }

        // ---------------------------------------------------------------- controls on screen

        void ControlsGUI(float s, float w, float h)
        {
            if (phase == Phase.Playing) AimMarks(s);
            var o = input.StickOrigin / s; o.y = h - o.y;
            var k = o + new Vector2(input.Stick.x, -input.Stick.y) * tuning.stickRadius;
            TouchHud.Stick(o, k, tuning.stickRadius, input.StickHeld || input.Stick != Vector2.zero);
            TouchHud.Fire(w, h, fire.Held, fire.Overheated, fire.Heat);
        }

        /// <summary>Four corner marks round whatever the next shot will hit.</summary>
        void AimMarks(float s)
        {
            Vector3 p; float r = 17f;
            if (sim.Lock != null)
            {
                var o = sim.Lock;
                if (Climb) p = CP(o.angle, o.kind == Obj3DKind.Web ? NyxFlight3D.ClimbRT + 36f : NyxFlight3D.ClimbRF, o.y);
                else { var q = sim.Spot(o, sim.LockPart, sim.PX - TrackCentre(sim.CamZ + tuning.nyxDistance) + TrackCentre(o.z)); p = U(q.x, q.y, o.z); }
            }
            else if (sim.LockBoss && chaseOwl != null) { p = chaseOwl.position; r = 34f; }
            else return;
            var sp = cam.WorldToScreenPoint(p);
            if (sp.z <= 0f) return;
            float x = sp.x / s, y = (Screen.height - sp.y) / s;
            var c = GUI.color; GUI.color = new Color(1f, 0.55f, 0.15f, 0.95f);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sy = -1; sy <= 1; sy += 2)
                {
                    float cx = x + sx * r, cy = y + sy * r;
                    GUI.DrawTexture(new Rect(sx > 0 ? cx - 9f : cx, cy - 1.5f, 9f, 3f), Texture2D.whiteTexture);
                    GUI.DrawTexture(new Rect(cx - 1.5f, sy > 0 ? cy - 9f : cy, 3f, 9f), Texture2D.whiteTexture);
                }
            GUI.color = c;
        }

        float TrackCentre(float z) => River ? NyxFlight3D.RiverX(z) : Sky ? NyxFlight3D.SkyX(z) : TunnelPath.X(z);
    }
}
