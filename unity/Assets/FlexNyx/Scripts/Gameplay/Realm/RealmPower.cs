using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>The moth ship's longer middle: the hallway where the lights go out, and the power room whose three cells open the big door.</summary>
    public partial class RealmLevel
    {
        class Cup { public Vector3 pos; public Transform cell; public Lamp lamp; public bool full; }
        readonly List<Cup> cups = new List<Cup>(); int powered; bool hallSeen, hallDark, toldPower; float darkT; readonly List<Renderer> helmets = new List<Renderer>(); readonly List<Lamp> helmetLamps = new List<Lamp>(); const int PowerGroup = 204;

        void BuildPower()
        {
            cups.Clear(); powered = 0; hallSeen = hallDark = false; darkT = 0f; helmets.Clear(); helmetLamps.Clear(); for (int i = 0; i < 3; i++)
            {
                var p = ShipO + new Vector3(-15.2f, 0f, 24f + i * 4f); In(shipRoot, "PowerSocket", p, Quaternion.Euler(0f, 90f, 0f)); Wall(p, 0.9f, 0.9f, 0.5f); Wall(p + new Vector3(-1.3f, 0f, 0f), 0.4f, 0.9f, 3.4f); cups.Add(new Cup { pos = p + Vector3.up * 0.55f, lamp = AddLamp(p + new Vector3(1.5f, 2.2f, 0f), 9f, new Color(1f, 0.71f, 0.28f), 0.55f) });
            }
            shipLamps.Add(AddLamp(ShipO + new Vector3(-10f, 5f, 28f), 14f, new Color(0.86f, 1f, 0.94f), 0.9f)); foreach (var c in new[] { new Vector3(-8f, 0f, 33f), new Vector3(9.5f, 0f, 25f), new Vector3(3f, 0f, 38.5f) }) { var l = AddLoose("PowerCell", ShipO + c, 0.6f, 1f, false, true); var g = fx.Glow(l.view, new Color(0.3f, 0.9f, 1f) * 0.7f, 2.6f); g.transform.localPosition = Vector3.up * 0.6f; }
        }
        bool IsCell(Loose l) => l.model == "PowerCell";

        void StepPower(float dt, Vector3 l, bool foot)
        {
            // The hallway: the lights go out when you are well inside, and come back when the last of them is beaten.
            if (!hallSeen && l.z > 19f && foot) { hallSeen = hallDark = true; darkT = 0f; fx.Play("Charge", 0.6f); fx.Play("Crack", 0.7f); Big("Lights out!"); Say("Nyx", "Look for the green lights on their helmets. If you can see them, they can't see you yet."); RealmLight.Inside(cam, new Color(0.10f, 0.12f, 0.17f), new Color(0.07f, 0.08f, 0.12f), new Color(0.015f, 0.02f, 0.035f), 10f, 60f, 0.25f); still.SetFloat("_Glow", 0.18f); foreach (var g in greys.all) if (g.group == HallGroup && views.TryGetValue(g, out var v)) { var e = fx.Glow(v.root, Lime, 0.85f); e.transform.localPosition = new Vector3(0f, 1.75f, 0.1f); helmets.Add(e); helmetLamps.Add(AddLamp(g.pos, 5.5f, Lime, 0.8f)); } }
            if (hallDark)
            {
                darkT += dt; int k = 0; foreach (var g in greys.all) if (g.group == HallGroup && g.Alive && k < helmetLamps.Count) helmetLamps[k++].pos = g.Chest + Vector3.up * 1.2f; for (int i = k; i < helmetLamps.Count; i++) helmetLamps[i].power = 0f; foreach (var h in helmets) if (h != null) h.transform.rotation = cam.transform.rotation; foreach (var q in shipLamps) if (q.pos.z - ShipO.z < 42f) q.power = darkT < 0.8f && Mathf.Repeat(darkT, 0.4f) < 0.12f ? 0.6f : 0.03f;
                if (greys.Alive(HallGroup) == 0 || l.z > 44f) { hallDark = false; InsideLook(true); foreach (var h in helmets) if (h != null) Destroy(h.gameObject); helmets.Clear(); foreach (var q in helmetLamps) lamps.Remove(q); helmetLamps.Clear(); foreach (var q in shipLamps) q.power = 0.95f; fx.Play("Beam", 0.6f); Toast("The lights come back"); }
            }
            if (powered >= 3) return; if (l.x < -5.5f && !toldPower) { toldPower = true; Say("Flex", "Three empty sockets."); Say("Nyx", "And three glowing cells lying around. Use the Tractor Beam. They'll come running, so keep one eye on the door."); Check(new Vector3(0f, 0f, 28f), 0f, ShipO); }
            for (int i = looses.Count - 1; i >= 0; i--)
            {
                var c = looses[i]; if (!IsCell(c)) continue; Cup to_ = null; foreach (var u in cups) if (!u.full && Vector3.Distance(u.pos, c.pos) < (c.flying ? 2.2f : 3.0f)) to_ = u; if (to_ == null) continue;
                if (load == c) { load = null; tractorLook.enabled = false; loadT = 0f; } looses.RemoveAt(i); c.view.SetPositionAndRotation(to_.pos, Quaternion.identity * props.Get("PowerCell").transform.localRotation); c.view.SetParent(shipRoot.transform, true); to_.full = true; to_.cell = c.view; to_.lamp.color = new Color(0.3f, 0.9f, 1f); to_.lamp.power = 1.3f; powered++; fx.Play("Chime", 1f); fx.Play("Charge", 0.7f); shake = 0.4f; fx.Burst(to_.pos + Vector3.up * 0.6f, new Color(0.3f, 0.95f, 1f), 50, 6f, 0.35f, 0.8f); Big($"{powered} of 3"); if (powered >= 3) { fx.Play("LevelClear", 0.8f); fx.Play("Beam", 1f); Toast("The big door has power again"); Moths(10, to_.pos); return; }
                for (int k = 0; k < powered + 1; k++) AddGrey(k == 1 ? GreyKind.Trooper : GreyKind.Scout, ShipO + new Vector3(powered == 1 ? 0f : 2f, 0f, 17f + k * 1.5f), PowerGroup, 40f, false); greys.Wake(PowerGroup); Toast("Guards!"); fx.Play("Alarm", 0.6f);
            }
        }
        /// <summary>Freed moths help: every few seconds they swarm round one guard's head.</summary>
        float mothHelp; void MothsHelp(float dt) { if (!swarmOn || place != Place.Ship || alarm || (mothHelp -= dt) > 0f) return; mothHelp = 2.4f; Grey g = null; float best = 26f; foreach (var q in greys.all) if (q.Alive && q.state != Grey.State.Hover && q.state != Grey.State.Stun) { float d = Vector3.Distance(q.pos, Me); if (d < best) { best = d; g = q; } } if (g == null) return; greys.Stun(g, 1.5f); HitGrey(g, 0.6f, Vector3.up, g.Chest, true); fx.Burst(g.Chest + Vector3.up * 0.7f, new Color(0.85f, 0.75f, 1f), 40, 2.4f, 0.32f, 1.3f); fx.Play("Moth", 0.8f, 0.1f); }

        void BotPower(Vector3 l, ref Vector3 to, ref Vector3 look, ref bool press)
        {
            Vector3 Door(float x) => Mathf.Abs(l.z - 28f) > 1f ? new Vector3(Mathf.Clamp(l.x, x < 0f ? -7f : -1f, x < 0f ? 1f : 7f), 0f, 28f) : new Vector3(x, 0f, 28f); if (Loaded) { Cup c = cups.Find(q => !q.full); Vector3 at = c.pos - ShipO; to = l.x > 5f ? Door(0f) : l.x > -5.5f ? Door(-8f) : new Vector3(-12.6f, 0f, at.z); look = at; return; }
            Loose n = null; float best = 1e9f; foreach (var q in looses) if (IsCell(q)) { float d = Vector3.Distance(q.pos, Me); if (d < best) { best = d; n = q; } } if (n == null) return; Vector3 p = n.pos - ShipO; bool sameRoom = p.x < -5f == l.x < -5f && p.x > 5f == l.x > 5f; if (!sameRoom) { to = l.x < -5f || l.x > 5f ? Door(0f) : Door(p.x); return; } to = p + (l - p).normalized * 2.6f; to.y = 0f; look = p; press = Vector3.Distance(l, p) < 5f && beamCan && grabLoose == n && botHold <= 0f;
        }
    }
}
