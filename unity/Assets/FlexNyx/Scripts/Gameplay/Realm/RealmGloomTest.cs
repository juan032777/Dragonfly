using System.Collections.Generic;
using FlexNyx.Gameplay.OnFoot;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>The test player in the cave and the shaft (see RealmBeachTest.cs): tries jumps in its head with the real movement code and takes the one that gets it furthest along this way.</summary>
    public partial class RealmLevel
    {
        /// <summary>x, height, and the mushroom that has to shine before he goes there (0 = none).</summary>
        static readonly float[] GloomWay = { 560, 0, 0, 715, 105, 590, 840, 200, 590, 1000, 280, 0, 1240, 280, 0, 1360, 300, 1165, 1510, 335, 1165, 1712, 350, 0, 1785, 350, 0, 1900, 385, 1712, 2040, 430, 1712, 2250, 440, 0, 2460, 440, 0, 2600, 381, 0, 2810, 451, 0, 3020, 531, 0, 3220, 710, 0, 3700, 710, 0, 4120, 710, 0, 4300, 330, 0, 4540, 330, 0, 4760, 330, 0, 5140, 330, 0, 5380, 330, 0, 5900, 330, 0, 6300, 330, 0, 6900, 330, 0, 7500, 330, 0, 8050, 330, 0, 8210, 351, 0, 8400, 401, 0, 8590, 371, 0, 8780, 431, 0, 8990, 430, 0, 9400, 430, 0, 9700, 430, 0,
            9800, 430, 0, 9952, 454, 0, 10104, 490, 0, 10256, 526, 0, 10408, 502, 0, 10560, 470, 0, 10712, 508, 0, 10864, 550, 0, 11016, 580, 0, 11168, 540, 0, 11320, 500, 0, 11472, 460, 0, 11700, 430, 0, 12060, 430, 0, 12330, 430, 0, 12420, 481, 0, 12640, 790, 0, 12620, 790, 0, 12430, 1010, -1, 12290, 1130, 0, 12480, 1270, 0, 12660, 1401, 0, 12440, 1640, 0, 12490, 1640, 0, 12560, 1870, -1, 12770, 2010, 0, 12560, 2150, 0, 12450, 2150, 0, 12390, 2281, 0, 12600, 2540, 0, 12640, 2790, -1, 13100, 2830, 0, 13430, 2830, 0 };
        FlexOnFoot gloomFlex; int gloomAt, gloomWait; readonly List<Vector3> gloomPlan = new List<Vector3>(); int gloomStep; string gloomWas = "";
        void GloomBot(ref Vector2 stick)
        {
            int many = GloomWay.Length / 3; Vector3 Way(int i) => new Vector3(GloomWay[i * 3], GloomWay[i * 3 + 1], GloomWay[i * 3 + 2]); bool Bounced() { foreach (var c in gm.caps) if (c.sq < 0.02f) return true; return false; } if (gloomFlex != sf) { gloomFlex = sf; gloomPlan.Clear(); gloomStep = 0; gloomAt = 0; float near = 1e9f; for (int i = 0; i < many; i++) { float d = Mathf.Abs(Way(i).x - SX) + Mathf.Abs(Way(i).y - SH); if (d < near) { near = d; gloomAt = i; } } }
            int far_ = (int)(SX / 400f) * 400; string say = $"cave {far_},{(int)(SH / 400f) * 400}"; if (say != gloomWas) { gloomWas = say; BeachNote(say); } bool fire = false; foreach (var s in gm.spiders) if (!s.out_ && Mathf.Abs(s.x - SX) < 400f && Mathf.Abs(s.h - SH) < 330f) fire = true; void Out(float x) { gloomDrive = new Vector2(x, 0f); gloomFire = fire; }
            if (denRound > 0) { DenBot(ref stick); return; } if (sf.Carry > 0f) { gloomPlan.Clear(); gloomStep = 0; float near = 1e9f; for (int i = 0; i < many; i++) { float d = Mathf.Abs(Way(i).x - sf.SafeX) + 2f * Mathf.Abs(Way(i).y + sf.SafeY); if (d < near) { near = d; gloomAt = i; } } Out(0f); stick = Vector2.zero; return; }
            if (flingS > 0) { gloomPlan.Clear(); gloomStep = 0; Out(fling != null && fling.crosses ? 1f : 0f); stick = gloomDrive; if (flingS == 1 && flingT > 0.7f) LetFly(); while (gloomAt < many - 1 && Way(gloomAt).z >= 0f) gloomAt++; if (Way(gloomAt).z < 0f) gloomAt++; return; }
            bool air = Bounced(); if (air) { gloomPlan.Clear(); gloomStep = 0; for (int i = gloomAt; i < Mathf.Min(many, gloomAt + 3); i++) if (Mathf.Abs(Way(i).x - SX) < 64f && Mathf.Abs(Way(i).y - SH) < 30f) { gloomAt = i + 1; break; } }
            if (echoAwake && SX < 8060f && (echo == Echo_.Go || echo == Echo_.Warn) && Mathf.Abs(echoAt - SX) < 260f) { gloomPlan.Clear(); gloomStep = 0; Out(Mathf.Abs(echoAt - SX) < 125f ? -Mathf.Sign(echoAt - SX) : 0f); stick = gloomDrive; return; }
            if (gloomStep < gloomPlan.Count) { var q = gloomPlan[gloomStep++]; if (q.y > 0f) SidePress(); if (q.z > 0f && sf.Hold) sf.Release(); Out(q.x); stick = gloomDrive; if (!(sf.OnGround && gloomStep > 16)) return; } gloomPlan.Clear(); gloomStep = 0; if (sf.Hold) sf.Release(); if (!sf.OnGround && !air) { stick = gloomDrive; return; } if (gloomWait > 0) { gloomWait--; Out(0f); stick = Vector2.zero; return; }
            if (!air) for (int i = Mathf.Min(many - 1, gloomAt + 3); i >= gloomAt; i--) if (Way(i).z >= 0f && Mathf.Abs(Way(i).x - SX) < 42f && Mathf.Abs(Way(i).y - SH) < 10f) { gloomAt = i + 1; break; } if (gloomAt >= many) { Out(1f); stick = gloomDrive; return; } Vector3 goal = Way(gloomAt); if (goal.z > 0f) { GloomMap.Singer s = null; foreach (var q in gm.singers) if (q.home == goal.z) s = q; if (s != null && s.lit < 1.6f) { fire = true; Out(0f); stick = Vector2.zero; return; } }
            float Far(FlexOnFoot f, bool there) => there ? 0f : Mathf.Abs(goal.x - f.X) + 1.6f * Mathf.Abs(goal.y + f.Y); float best = Far(sf, false) - 5f, D = Mathf.Sign(goal.x - SX); if (air) best = 1e9f; List<Vector3> plan = null; float low = SX > 12080f && SX < 12960f ? SH - 260f : SX > 12960f ? 2500f : -9999f;
            void Try(float dir, int run, int hold, int two, int cut)
            {
                var f = (FlexOnFoot)Copy_.Invoke(sf, null); f.CrateBroken = null; f.SwingStarted = null; var got = new List<Vector3>(); bool there = false; void Do(float x, float press, float let) { got.Add(new Vector3(x, press, let)); if (press > 0f) f.Press(); if (let > 0f) f.Release(); f.Step(new Vector2(x, 0f)); }
                if (run < 0) { for (int i = 0; i < 9; i++) Do(dir, 0f, 0f); if (!f.OnGround) return; }
                else { for (int i = 0; i < run && f.OnGround; i++) Do(dir, 0f, 0f); if (!f.OnGround && !air) return; bool down = false; for (int i = 0; i < 190; i++) { float prev = -f.Y; Do(i < cut ? dir : 0f, !air && i == 0 || i == two ? 1f : 0f, !air && i == hold || two > 0 && i == two + 3 ? 1f : 0f); if (-f.Y < SH - 900f || -f.Y < low) return; if (goal.z < 0f && flingNext != null && new Vector2(f.X - flingNext.x, -f.Y + 56f - flingNext.h).magnitude < FlingReach - 25f) { there = down = true; break; } foreach (var c in gm.caps) if (c.gone <= 0f && Mathf.Abs(f.X - c.x) < 50f && f.VY >= 0f && prev >= c.Top - 3f && -f.Y <= c.Top) { down = true; if (Mathf.Abs(c.x - goal.x) < 5f) there = true; } if (down) break; if (f.OnGround && i > 1) { down = true; break; } } if (!down) return; }
                float far = Far(f, there); if (far < best) { best = far; plan = got; }
            }
            if (air) { foreach (float dir in new[] { D, -D }) foreach (int two in new[] { -1, 40, 60 }) for (int cut = 0; cut < 90; cut += 6) Try(dir, 0, 0, two, cut); } else foreach (float dir in new[] { D, -D }) { Try(dir, -1, 4, -1, 999); foreach (int run in new[] { 0, 10 }) foreach (int hold in new[] { 4, 16 }) foreach (int two in new[] { -1, 24, 40 }) foreach (int cut in new[] { 999, 18, 30, 42 }) Try(dir, run, hold, two, cut); }
            if (plan == null) { gloomWait = 3; Out(0f); } else gloomPlan.AddRange(plan); stick = gloomDrive;
        }
        Vector2 gloomDrive; bool gloomFire;
        void DenBot(ref Vector2 stick)
        {
            gloomFire = false; int at = -1; float near = 1e9f; for (int i = 0; i < 4; i++) if (spikeK[i] > 0.8f && spikeFall[i] > 8f && Mathf.Abs(DenSinger(i).x - SX) < near) { near = Mathf.Abs(DenSinger(i).x - SX); at = i; } float want = SX, face = 1f; if (echo == Echo_.Dizzy) { gloomFire = true; want = echoX + (SX < echoX ? -170f : 170f); face = Mathf.Sign(echoX - SX); } else if (at >= 0) { var s = DenSinger(at); float side = s.home > 14300f ? -1f : SX < s.x ? -1f : 1f; want = s.x + side * 210f; face = -side; if (Mathf.Abs(SX - want) < 30f && echo == Echo_.Listen) gloomFire = true; }
            if ((echo == Echo_.Warn || echo == Echo_.Go) && Mathf.Abs(echoAt - SX) < 150f) want = SX + Mathf.Sign(SX - echoAt + 0.01f) * 120f; gloomDrive = new Vector2(Mathf.Abs(want - SX) < 18f ? 0f : Mathf.Sign(want - SX), 0f); if (gloomDrive.x == 0f) sf.Face = (int)face; stick = gloomDrive;
        }
        void ShaftBot()
        {
            Vector2 want = Vector2.zero; float best = -1e9f; for (int a = 0; a < 24; a++) for (int r = 0; r < 3; r++) { Vector2 p = new Vector2(Mathf.Sin(a * 0.2618f), Mathf.Cos(a * 0.2618f)) * r * 2.7f; float room = 6f; foreach (var q in shaftStones) if (!q.gone && q.x - shaftX > -3f && q.now - shaftX < 62f && q.now > shaftX) room = Mathf.Min(room, new Vector2(q.y - p.x, q.z - p.y).magnitude); if (shaftX > ForkAt - 60f && shaftX < ForkAt + ForkLong && p.y > -2.2f) room -= 5f; float score = room * 2f - 0.25f * (p - shaftP).magnitude; if (score > best) { best = score; want = p; } } string say = "shaft " + (int)(shaftX / 200f) * 200; if (say != gloomWas) { gloomWas = say; BeachNote(say); }
            input.Drive(new Vector2(Mathf.Clamp((shaftP.y - want.y) * 0.6f, -1f, 1f), Mathf.Clamp((want.x - shaftP.x) * 0.6f, -1f, 1f)), Vector2.zero, true, false, false, false, false);
        }
    }
}
