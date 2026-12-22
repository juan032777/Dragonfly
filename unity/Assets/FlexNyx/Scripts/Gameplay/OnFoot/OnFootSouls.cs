using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>
    /// What a beaten enemy leaves behind: a glowing little grub (its soul) that floats up until Nyx swoops down
    /// and eats it (index8.html gSnack, drawGrub and G.swoop). Eight of them = +1 life.
    /// Also: which of the plain enemies Flex's shots can hit.
    /// </summary>
    public partial class OnFootTestLevel
    {
        const float SwoopTime = 0.7f;
        static readonly Color SoulCol = new Color(0.8f, 0.96f, 0.4f);

        float swoopT, swoopX, swoopY;

        void AddSnack(float x, float y)
        {
            var root = new GameObject("Soul").transform; root.SetParent(transform, false);
            // Four plump segments, the head in front with an eye.
            for (int i = 3; i >= 0; i--)
            {
                var s = Prim(PrimitiveType.Sphere, root, Color.Lerp(new Color(0.95f, 1f, 0.55f), new Color(0.5f, 0.68f, 0.2f), i / 3f));
                s.name = "segment"; s.localScale = Vector3.one * (0.17f - i * 0.02f); s.localPosition = new Vector3(0.12f - i * 0.085f, 0f, i * 0.01f);
                if (i > 0) continue;
                var eye = Prim(PrimitiveType.Sphere, root, new Color(0.12f, 0.07f, 0.03f));
                eye.name = "eye"; eye.localScale = Vector3.one * 0.045f; eye.localPosition = new Vector3(0.16f, 0.03f, -0.08f);
            }
            var glow = fx.Glow(root, SoulCol * 0.6f, 0.95f); glow.transform.localPosition = new Vector3(0f, 0f, 0.12f);
            root.localScale = Vector3.one * 1.45f;
            snacks.Add(new Snack { x = x, y = Mathf.Min(y - 26f, map.groundY - 40f), vy = -400f, view = root });
        }

        void SyncSouls()
        {
            float now = Time.time;
            for (int n = 0; n < snacks.Count; n++)
            {
                var s = snacks[n];
                s.view.position = ToWorld(s.x, s.y + Mathf.Sin(now * 5f + n) * 3f, -0.6f);
                s.view.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(now * 10f + n) * 14f);
                for (int i = 0; i < 4; i++)   // wriggles
                {
                    var c = s.view.GetChild(i);
                    var p = c.localPosition; p.y = Mathf.Sin(now * 12f + i) * 0.018f; c.localPosition = p;
                }
            }
        }

        /// <summary>Nyx flies above Flex. A soul floating about: she curves down to it and eats it.</summary>
        void StepNyx()
        {
            float t = Time.time;
            float tx = flex.X + 18f * flex.Face + Mathf.Sin(t * 1.3f) * 14f;
            float ty = (flex.Carry > 0f || flex.Lift > 0f) ? flex.Y - 62f : flex.Y - 150f + Mathf.Sin(t * 2f) * 10f;
            float lx = 0.12f, ly = 0.18f;
            foreach (var sn in snacks) { sn.t += Dt; sn.vy *= 0.94f; sn.y += sn.vy * Dt; sn.x += flex.VX * 0.75f * Dt; }   // drifts along with Flex, so it stays in the picture
            bool busy = flex.Carry > 0f || flex.Lift > 0f || flex.Ride > 0f;   // she has Flex in her hands
            if (busy) diving = null;
            else if (diving == null && snacks.Count > 0 && snacks[0].t > 0.55f) { diving = snacks[0]; swoopT = 0f; swoopX = nyxX; swoopY = nyxY; fx.Play("Whoosh", 0.35f, 0.1f); }
            if (diving != null)
            {
                swoopT += Dt;
                float u = Mathf.Clamp01(swoopT / SwoopTime), e = u < 0.25f ? u * 0.6f : 0.15f + (u - 0.25f) / 0.75f * 0.85f;   // hangs a moment, then drops
                float cx = (swoopX + diving.x) / 2f - 60f * flex.Face, cy = Mathf.Min(swoopY, diving.y) - 70f, k = 1f - e;
                nyxX = k * k * swoopX + 2f * k * e * cx + e * e * diving.x;
                nyxY = k * k * swoopY + 2f * k * e * cy + e * e * diving.y;
                fx.Mote(W(nyxX, nyxY), Vector3.zero, new Color(0.8f, 0.65f, 1f), 0.13f, 0.35f);
                if (u >= 1f) EatSoul();
                return;
            }
            if (flex.Carry > 0f || flex.Ride > 0f) { tx = flex.X; ty = flex.Y - 62f; lx = ly = 0.3f; }
            nyxX += (tx - nyxX) * lx;
            nyxY += (ty - nyxY) * ly;
        }

        void EatSoul()
        {
            fx.Burst(W(diving.x, diving.y), SoulCol, 12, 2f, 0.11f, 0.5f);
            snacks.Remove(diving); Destroy(diving.view.gameObject); diving = null;
            feed++;
            fx.Play("Pop", 0.6f, 0.1f);
            if (feed < tuning.snacksPerOneUp) { Toast($"CHOMP!  {feed}/{tuning.snacksPerOneUp}"); return; }
            feed = 0; lives++;
            Toast("Nyx is full!  +1 LIFE"); toastT = 2.4f;
            fx.Play("Chime", 1f, 0f); fx.Burst(W(flex.X, flex.Y - 40f), new Color(1f, 0.55f, 0.75f), 28, 3f, 0.16f, 0.9f);
        }

        // ---------------------------------------------------------------- Flex's shots

        /// <summary>Wasps, frogs, skimmers and coconuts, and the spider (a shot knocks its silk loose for him).</summary>
        bool BoltHitsBug(float bx, float by)
        {
            foreach (var f in map.wasps)
                if (f.alive && Near(bx, by, f.x, f.y, 26f, 28f)) { f.alive = false; Shot(f.x, f.y, new Color(1f, 0.8f, 0.2f), "WASP +3"); return true; }
            foreach (var f in map.frogs)
                if (f.alive && Near(bx, by, f.x, f.y - 16f, 28f, 32f)) { f.alive = false; Shot(f.x, f.y - 10f, new Color(0.35f, 0.8f, 0.3f), "FROG +3"); return true; }
            foreach (var f in map.skimmers)
                if (f.alive && Near(bx, by, f.x, f.y, 28f, 28f)) { f.alive = false; Shot(f.x, f.y, new Color(1f, 0.55f, 0.2f), "BUG +3"); return true; }
            foreach (var c in map.coconuts)
                if (c.alive && Near(bx, by, c.x, c.y, 24f, 26f)) { c.alive = false; fx.Play("Crack", 0.7f, 0.08f); fx.Burst(W(c.x, c.y), new Color(0.75f, 0.55f, 0.35f), 12, 2.4f, 0.12f, 0.5f); return true; }
            foreach (var sp in map.spiders)
                if (!sp.got && Near(bx, by, sp.x, sp.y, 24f, 28f)) { GetSilk(sp); return true; }
            return false;
        }

        static bool Near(float bx, float by, float x, float y, float w, float h) => Mathf.Abs(bx - x) < w && Mathf.Abs(by - y) < h;

        void Shot(float x, float y, Color c, string words)
        {
            moths += 3; Toast(words); AddSnack(x, y);
            fx.Play("Pop", 0.85f, 0.06f); fx.Burst(W(x, y), c, 16, 2.8f, 0.14f, 0.55f);
        }

        void GetSilk(Spider sp)
        {
            sp.got = true; flex.Silk = 25f;
            fx.Play("Chime", 0.7f, 0f); fx.Burst(W(sp.x, sp.y), Color.white, 16, 2f, 0.1f, 0.5f);
            Toast("Spider silk! Tap jump in the air near a glowing branch to swing");
        }
    }
}
