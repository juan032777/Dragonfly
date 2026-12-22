using UnityEngine;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// The Great Owl's babies in side-scroll levels: they flutter in, hover in front of Nyx and stare (that is the warning), then
    /// swoop at where she is. One shot from Flex is enough.
    /// </summary>
    public partial class FlyingRules
    {
        const float OwletSwoop = 6.2f;   // pixels a frame
        public event System.Action<float, float> OwletStare, OwletSwooped, OwletHit;
        /// <summary>How far ahead of Nyx an owlet hovers: close enough to be seen well on an upright phone.</summary>
        float OwletAhead(float nx) => Mathf.Min(270f, gameW - nx - 50f);

        /// <summary>One owlet reaches its hovering place when Nyx has flown w, stares for "stare" frames, then swoops.</summary>
        void OwletAt(float w, float y, int stare = 55) =>
            Put(w + 270f, x => foes.Add(new Foe { kind = FoeKind.Owlet, x = x, y = y, y0 = y, ph = w * 0.01f, hp = 1, r = 16f, cool = stare }));

        /// <summary>vy above 0 or below: swooping. cool: frames of staring left. ty: 1 once it is staring.</summary>
        void StepOwlet(Foe e, float s, float nx, float ny)
        {
            float slow = SlowMo ? 0.4f : 1f;
            if (e.diving) { e.x += e.vx * slow; e.y += e.vy * slow; if (e.y > gameH + 40f || e.y < -60f) e.dead = true; return; }
            float stop = nx + OwletAhead(nx);
            if (e.ty < 1f)
            {
                e.x -= s; e.y = e.y0 + Mathf.Sin(e.ph * 1.7f) * 12f;
                if (e.x <= stop) { e.ty = 1f; OwletStare?.Invoke(e.x, e.y); }
                return;
            }
            // Holding its place in front of her and following her height a little: it is picking its moment.
            e.x += (stop - e.x) * 0.1f; e.y0 += Mathf.Clamp(ny - e.y0, -1f, 1f) * 0.7f * slow; e.y = e.y0 + Mathf.Sin(e.ph * 1.7f) * 7f;
            e.cool -= slow;
            if (e.cool > 0f) return;
            var d = new Vector2(nx - 20f - e.x, ny - e.y).normalized * OwletSwoop;
            e.diving = true; e.vx = d.x; e.vy = d.y;
            OwletSwooped?.Invoke(e.x, e.y);
        }
    }
}
