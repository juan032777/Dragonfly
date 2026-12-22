using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>What the owlets of OnFootOwlets.cs look like.</summary>
    public partial class OnFootTestLevel
    {
        readonly Dictionary<Owlet, OwletView> owletViews = new Dictionary<Owlet, OwletView>();

        void SyncOwlets()
        {
            float now = Time.time;
            foreach (var o in map.owlets)
            {
                if (!owletViews.TryGetValue(o, out var v)) owletViews[o] = v = new OwletView(levelRoot, o.older, fx);
                bool show = o.alive && o.x > cam - 200f && o.x < cam + screenW + 200f;
                v.root.gameObject.SetActive(show);
                if (!show) continue;
                float turn = -o.face * (o.act == 1 ? 14f : 38f), flap = Mathf.Sin(now * 24f + o.hx) * 38f;
                if (o.older)
                {
                    float crouch = o.air ? 1.06f : 1f - Mathf.Clamp(0.25f - o.cool, 0f, 0.25f) * 1.1f;   // squats just before a hop
                    v.Pose(ToWorld(o.x, o.y, -0.12f), 0.56f, turn, 0f, o.air ? flap : -48f, crouch);
                }
                else
                {
                    float roll = o.act == 2 ? Mathf.Clamp(o.vx * 0.08f, -25f, 25f) : 0f, stare = o.act == 1 ? Mathf.Clamp01(o.t / 0.2f) : 0f;
                    v.Pose(ToWorld(o.x, o.y, -0.12f), 0.62f * (1f + 0.12f * stare), turn, -roll, o.act == 2 ? 62f : flap, 1f, stare);
                }
            }
        }
    }
}
