using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>
    /// The Great Owl's babies on foot (index8.html 'hopowl' and 'babyowl'). Older ones hop at Flex on the ground. Little ones
    /// drift back and forth, stare at him for a moment when he comes close, swoop to where he was, and flutter back up.
    /// Stomp or shoot either.
    /// </summary>
    public class Owlet
    {
        public bool older, air, alive = true;
        public float x, y, hx, hy, vx, vy, ph, cool, t, face = -1f;
        public int act;   // little ones: 0 drifting, 1 staring, 2 swooping, 3 climbing back
    }

    public partial class OnFootMap
    {
        public readonly List<Owlet> owlets = new List<Owlet>();
        void HopOwlAt(float ox, float oy, float cool = 0.6f) => owlets.Add(new Owlet { older = true, x = ox, y = oy, hx = ox, hy = oy, cool = cool });
        void BabyOwlAt(float ox, float oy, float ph = 0f) => owlets.Add(new Owlet { x = ox, y = oy, hx = ox, hy = oy, ph = ph });

        bool OwletChunk(string type)
        {
            float gy = groundY;
            switch (type)
            {
                case "owlets1":   // meet them: one hopping alone on open ground
                    Ground(560f); HopOwlAt(x - 230f, gy, 0.9f); AddMoths(x - 420f, gy - 60f, 4, false);
                    return true;
                case "owlets2":   // a little one keeps watch over two big brothers, with a stump to jump from
                    Ground(760f); solids.Add(new Solid { x = x - 520f, y = gy - 64f, w = 74f, h = 64f, kind = SolidKind.Stump });
                    HopOwlAt(x - 350f, gy, 0.5f); HopOwlAt(x - 150f, gy, 1.1f); BabyOwlAt(x - 280f, gy - 190f);
                    AddMoths(x - 505f, gy - 130f, 2, false); AddMoths(x - 330f, gy - 95f, 4, true);
                    return true;
            }
            return false;
        }
    }

    public partial class OnFootTestLevel
    {
        const float StareTime = 0.6f;
        bool owletsMet;

        void StepOwlets(float prevY, float hy0, float hy1)
        {
            foreach (var o in map.owlets)
            {
                if (!o.alive) continue;
                float dx = flex.X - o.x;
                if (!owletsMet && Mathf.Abs(dx) < 300f) { owletsMet = true; Toast("Owlets! The Great Owl's little ones"); fx.Play("Hoot", 0.8f, 0f); }
                if (o.older) StepHopper(o, dx); else StepLittleOne(o, dx);

                float half = o.older ? 32f : 26f, bottom = o.older ? o.y : o.y + 13f;   // from the feet, or round the middle
                if (Mathf.Abs(o.x - flex.X) >= (o.older ? 23f : 20f) || hy1 <= bottom - half || hy0 >= bottom) continue;
                if (flex.VY > 0f && prevY <= bottom - half * 0.4f) { BeatOwlet(o); flex.VY = -480f; flex.OnGround = false; }
                else if (flex.Carry <= 0f && Hurt() && phase != Phase.Playing) return;
            }
        }

        void StepHopper(Owlet o, float dx)
        {
            if (!o.air)
            {
                o.face = Mathf.Sign(dx); o.cool -= Dt;
                if (o.cool > 0f || Mathf.Abs(dx) > 360f) return;
                o.air = true; o.vy = -390f; o.vx = o.face * 75f; o.cool = 1f + Random.value * 0.6f;
                if (Mathf.Abs(dx) < 260f) fx.Play("Hoot", 0.3f, 0.12f, 0.3f);
                return;
            }
            o.vy += 1500f * Dt; o.x += o.vx * Dt; o.y += o.vy * Dt;
            if (o.x < o.hx - 80f && o.vx < 0f || o.x > o.hx + 80f && o.vx > 0f) o.vx *= -1f;
            if (o.y >= o.hy) { o.y = o.hy; o.air = false; o.vy = 0f; }
        }

        void StepLittleOne(Owlet o, float dx)
        {
            o.t += Dt;
            switch (o.act)
            {
                case 0:
                    o.ph += Dt * 1.8f;
                    float nx = o.hx + Mathf.Sin(o.ph) * 60f;
                    o.face = nx < o.x ? -1f : 1f; o.x = nx; o.y = o.hy + Mathf.Sin(o.ph * 2.3f) * 14f;
                    if (o.cool > 0f) o.cool -= Dt;
                    else if (Mathf.Abs(dx) < 210f && flex.Y > o.y && flex.Y < o.y + 480f && flex.Carry <= 0f) { o.act = 1; o.t = 0f; fx.Play("Hoot", 0.75f, 0.06f); }
                    break;
                case 1:
                    o.face = Mathf.Sign(dx);
                    if (o.t < StareTime) break;
                    var d = new Vector2(dx, flex.Y - 26f - o.y); d = d.normalized * 310f;   // to where he is now: moving on is enough to dodge
                    o.vx = d.x; o.vy = Mathf.Max(90f, d.y); o.act = 2; o.t = 0f; fx.Play("Whoosh", 0.4f, 0.1f);
                    break;
                case 2:
                    o.x += o.vx * Dt; o.y += o.vy * Dt;
                    if (o.t > 1.3f || o.y > o.hy + 420f || o.y > map.groundY - 22f) { o.act = 3; o.t = 0f; }
                    break;
                default:
                    float k = 1f - Mathf.Exp(-2.2f * Dt);
                    o.x += (o.hx - o.x) * k; o.y += (o.hy - o.y) * k; o.face = o.hx < o.x ? -1f : 1f;
                    if (Mathf.Abs(o.y - o.hy) < 8f && Mathf.Abs(o.x - o.hx) < 14f) { o.act = 0; o.ph = 0f; o.cool = 1.4f; }
                    break;
            }
        }

        void BeatOwlet(Owlet o)
        {
            o.alive = false; moths += 3; Toast("HOOT! +3"); AddSnack(o.x, o.y);
            fx.Play("Hoot", 0.7f, 0.25f); fx.Play("Pop", 0.7f, 0.06f);
            fx.Burst(W(o.x, o.y - (o.older ? 24f : 0f)), o.older ? new Color(0.65f, 0.45f, 0.26f) : new Color(1f, 0.95f, 0.85f), 18, 2.4f, 0.14f, 0.7f);
        }

        bool BoltHitsOwlet(float bx, float by)
        {
            foreach (var o in map.owlets)
                if (o.alive && Mathf.Abs(bx - o.x) < 26f && Mathf.Abs(by - (o.older ? o.y - 22f : o.y)) < 30f) { BeatOwlet(o); return true; }
            return false;
        }
    }
}
