using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// A Light Drop: the music stops, a pale green beam comes down from a ship in the clouds, and Greys float down in it in three waves. Win and
    /// the ship flees, leaving a supply crate. Run 90 m away (190 m flying) and it just ends. The first one comes to the player by itself in the
    /// first two minutes, gun or no gun, on foot or in the air; after that it waits at its place and starts when you come within 60 m.
    /// </summary>
    public partial class RealmLevel
    {
        enum DropState { Off, Warn, Fight, Win, Leave }
        DropState drop; float dropT, dropWait, beamPower, mood, shake; int wave; Vector3 dropAt; Transform dropBeam, dropCore, ship, shipShade; Renderer dropBeamLook, dropCoreLook; Transform crate; float crateV; bool crateDown; const int DropGroup = 50; float waveWait; string bigText; float bigT; bool noHurt;
        /// <summary>For everyone: the beam breathes about once a second and never flashes.</summary>
        const float Breath = 0.9f;

        void SetUpDrop()
        {
            dropAt = new Vector3(-160f, land.Height(-160f, -240f), -240f); dropBeam = Beam("Light Drop", 5.2f, 62f, BeamGreen, out dropBeamLook); dropCore = Beam("Light Drop core", 2.6f, 62f, new Color(0.75f, 1f, 0.85f), out dropCoreLook); dropBeam.position = dropCore.position = dropAt - Vector3.up * 0.5f;
            var s = Spawn("GreyShip", dropAt + Vector3.up * 300f, Quaternion.identity, 1f); ship = s != null ? s.transform : new GameObject("Ship").transform; shipShade = Quad("Ship shade", 34f, new Material(shadow.GetComponent<Renderer>().sharedMaterial)); shipShade.position = dropAt + Vector3.up * 0.12f; HideDrop(); if (save.dropsWon > 0) dropWait = 60f;
        }
        bool calling; readonly List<int> dropped = new List<int>();
        /// <summary>After the first one: a pale light shows over one of the ten checked places, not too near and not too far, and it starts when you go there.</summary>
        void CallNext(Vector3 me)
        {
            if (map.drops == null || map.drops.Length == 0) return; if (dropped.Count >= map.drops.Length - 1) dropped.Clear(); int pick = -1; float best = 1e9f;
            for (int i = 0; i < map.drops.Length; i++) { if (dropped.Contains(i)) continue; var s = map.drops[i]; float d = Vector2.Distance(new Vector2(me.x, me.z), new Vector2(s.x, s.z)), off = (d < 110f ? 900f : 0f) + Mathf.Max(0f, d - 330f) + Random.Range(0f, 160f); if (off < best) { best = off; pick = i; } }
            dropped.Add(pick); var at = map.drops[pick]; MoveDrop(new Vector3(at.x, land.Height(at.x, at.z), at.z)); calling = true; dropBeam.gameObject.SetActive(true); fx.Play("Beam", 0.5f); Toast("A strange light in the distance...");
        }
        bool cameToYou;
        /// <summary>The first Light Drop finds you: on open ground near where you are, but only after the small first fight, and when he has had time to look around: two and a half minutes when he has gone far, else a little over four.</summary>
        bool FirstDrop(Vector3 me)
        {
            if (cameToYou || save.dropsWon > 0 || save.awake || tractorPull || Talking || !save.welcomed || fightT > 0f || calmT > 0f || save.runTime - save.welcomedAt < (save.campsBeaten != 0 || Vector2.Distance(new Vector2(me.x, me.z), new Vector2(-98f, -470f)) > 170f ? 150f : 260f) || arms.Current != Gun.Cannon && ringOpen) return false; float face = mode == Mode.Fly ? sim.Yaw : camYaw; Vector3 best = Vector3.zero; bool found = false;
            foreach (float far in mode == Mode.Fly ? new[] { 70f, 55f, 85f, 40f } : new[] { 32f, 24f, 40f, 50f })
            {
                for (int i = 0; i < 12 && !found; i++) { float a = face + (i % 2 == 0 ? 1f : -1f) * (i + 1) / 2 * 30f; var p = me + Quaternion.Euler(0f, a, 0f) * Vector3.forward * far; p.y = land.Height(p.x, p.z); if (Open(p)) { best = p; found = true; } } if (found) break;
            }
            if (!found) return false; cameToYou = true; MoveDrop(best); return true;
        }
        /// <summary>Flat, dry and clear for about 9 m round, away from the village and the camps.</summary>
        bool Open(Vector3 p)
        {
            if (p.y < 0.8f || solids.Hill(p.x, p.z) > p.y || Vector2.Distance(new Vector2(p.x, p.z), new Vector2(-98f, -470f)) < 34f || new Vector2(p.x, p.z).magnitude > 600f || Vector2.Distance(new Vector2(p.x, p.z), new Vector2(60f, -360f)) < 45f) return false; foreach (var c in posts) if (Vector3.Distance(c.at, p) < 60f) return false;
            for (int i = 0; i < 17; i++) { float r = i == 0 ? 0f : i < 9 ? 4.5f : 8.5f, a = i * 0.785f; float x = p.x + Mathf.Sin(a) * r, z = p.z + Mathf.Cos(a) * r, y = land.Height(x, z); if (y < 0.6f || Mathf.Abs(y - p.y) > 2.2f) return false; var q = new Vector3(x, y, z); if (i < 9 && solids.Push(ref q, 0.8f, 1.6f)) return false; } return true;
        }
        void MoveDrop(Vector3 at) { dropAt = at; dropBeam.position = dropCore.position = at - Vector3.up * 0.5f; shipShade.position = at + Vector3.up * 0.12f; ship.position = at + Vector3.up * 300f; }
        void HideDrop() { dropBeam.gameObject.SetActive(false); dropCore.gameObject.SetActive(false); ship.gameObject.SetActive(false); shipShade.gameObject.SetActive(false); }

        void StepDrop(float dt)
        {
            if (dropWait > 0f) dropWait -= dt * (Night ? 2f : 1f); if (bigT > 0f) bigT -= dt; if (shake > 0f) shake -= dt; dropT += dt; Vector3 me = Me; float d = Vector2.Distance(new Vector2(me.x, me.z), new Vector2(dropAt.x, dropAt.z)); bool there = (mode == Mode.Walk || mode == Mode.Fly) && !Racing;
            float wantMood = drop == DropState.Warn || drop == DropState.Fight ? 1f : 0f; if (mood != wantMood) { mood = Mathf.MoveTowards(mood, wantMood, dt * 0.45f); }
            if (drop == DropState.Off && !calling && save.dropsWon > 0 && dropWait <= 0f && there && fightT <= 0f) CallNext(me);
            if (calling) { float eye = Vector3.Distance(dropAt, cam.transform.position), wide = Mathf.Max(3f, eye * 0.012f); dropBeam.localScale = new Vector3(wide, 90f, wide); dropBeamLook.sharedMaterial.SetFloat("_Power", Mathf.Lerp(0.10f, 0.42f, eye / 260f) * (1f + 0.25f * Mathf.Sin(Time.time * Breath * Mathf.PI * 2f))); }
            switch (drop)
            {
                case DropState.Off: if (there && (FirstDrop(me) || save.dropsWon > 0 && dropWait <= 0f && d < 60f && me.y - dropAt.y < 90f)) { calling = false; dropBeam.gameObject.SetActive(false); dropBeam.localScale = new Vector3(5.2f, 62f, 5.2f); drop = DropState.Warn; dropT = 0f; wave = -1; fx.StopMusic(0.7f); fx.Play("Alarm", 0.9f); for (int i = 0; i < 5; i++) { float a = i * 1.26f; fx.Burst(dropAt + new Vector3(Mathf.Sin(a) * 15f, 7f, Mathf.Cos(a) * 15f), new Color(0.12f, 0.14f, 0.18f), 9, 7f, 0.45f, 1.4f); } Big("Something is coming..."); ship.gameObject.SetActive(true); shipShade.gameObject.SetActive(true); } break;
                case DropState.Warn:
                    ship.position = dropAt + Vector3.up * Mathf.Lerp(190f, 40f, Mathf.SmoothStep(0f, 1f, dropT / 3.6f)); if (mode == Mode.Walk && !input.Looking) { camPitch = Mathf.MoveTowards(camPitch, -24f, 14f * dt); camYaw = Mathf.MoveTowardsAngle(camYaw, Bearing(walk.Position, dropAt), 60f * dt); }     // look up: here they come
                    if (dropT < 4f) break;
                    drop = DropState.Fight; dropT = 0f; waveWait = 1.0f; beamPower = 0f; dropBeam.gameObject.SetActive(true); dropCore.gameObject.SetActive(true); fx.Play("Beam", 1f); fx.PlayMusic("LightDrop", 0.4f); fx.Burst(dropAt + Vector3.up * 0.5f, BeamGreen, 60, 8f, 0.6f, 1.1f); shake = 0.6f; Big("Light Drop!"); break;
                case DropState.Fight:
                    bool wait = waveWait > 0f; beamPower = Mathf.MoveTowards(beamPower, wait || greys.all.Exists(g => g.group == DropGroup && g.state == Grey.State.Hover) ? 1f : 0.22f, dt * 1.6f);
                    if (waveWait > 0f) { waveWait -= dt; if (wave < 0 && !input.Looking) camPitch = Mathf.MoveTowards(camPitch, 0f, 26f * dt); if (waveWait <= 0f) NextWave(); }
                    else if (greys.Alive(DropGroup) == 0) { if (wave >= RealmGreys.Waves.Length - 1) Win(); else { waveWait = 2.6f; fx.Play("Star", 0.7f); Big("Wave " + (wave + 1) + " beaten"); Drop(PickKind.Ammo, Gun.None, 0, dropAt + new Vector3(3f, 1.5f, 0f)); if (hearts < maxHearts) Drop(PickKind.Heart, Gun.None, 0, dropAt + new Vector3(-3f, 1.5f, 0f)); } }
                    if (d > (mode == Mode.Fly ? 190f : 90f)) { EndDrop(45f); Toast("You got away"); } break;
                case DropState.Win:
                    beamPower = Mathf.MoveTowards(beamPower, 0f, dt * 1.5f); ship.position += Vector3.up * (10f + 60f * dropT) * dt; ship.Rotate(0f, 200f * dt, 0f); if (crate != null) StepCrate(dt, me); if (dropT > 60f && crate != null && d > 160f) { Destroy(crate.gameObject); crate = null; } if (dropT > 4f && crate == null) { drop = DropState.Off; HideDrop(); } break;
                case DropState.Leave: beamPower = Mathf.MoveTowards(beamPower, 0f, dt * 1.5f); ship.position += Vector3.up * (10f + 50f * dropT) * dt; if (dropT > 3f) { drop = DropState.Off; HideDrop(); } break;
            }
            if (drop == DropState.Off) return; ship.Rotate(0f, 14f * dt, 0f); if (dropBeam.gameObject.activeSelf) { float breath = 1f + 0.16f * Mathf.Sin(Time.time * Breath * Mathf.PI * 2f), slam = Mathf.Clamp01(1f - dropT * 2.5f) * (drop == DropState.Fight ? 1f : 0f); dropBeamLook.sharedMaterial.SetFloat("_Power", beamPower * 0.34f * breath + slam * 0.2f); dropCoreLook.sharedMaterial.SetFloat("_Power", beamPower * 0.17f * breath); }
        }

        void NextWave()
        {
            wave++; var who = new List<GreyKind>(RealmGreys.Waves[wave]); for (int i = 0; i < Mathf.Min(2, save.dropsWon); i++) who.Add(i == 0 ? GreyKind.Scout : GreyKind.Trooper);      // the later ones are a little bigger
            Big("Wave " + (wave + 1) + " of " + RealmGreys.Waves.Length); fx.Play("Beam", 0.45f, 0.1f);
            for (int i = 0; i < who.Count; i++) { float a = i * Mathf.PI * 2f / who.Count + wave; AddGrey(who[i], dropAt + new Vector3(Mathf.Sin(a) * 3.6f, 15f + i * 2.2f, Mathf.Cos(a) * 3.6f), DropGroup, 21f, true); }
        }
        void Big(string s) { bigText = s; bigT = 2.6f; }

        void Win()
        {
            drop = DropState.Win; dropT = 0f; dropWait = Night ? 150f : 360f; save.dropsWon++; Fill(Charge.Camp, "Landing beaten!", dropAt); GameState.Save(); fx.PlayMusic(RealmMusic, 3f); fx.Play("LevelClear", 0.9f); Big("The ship is running!"); fx.Burst(dropAt + Vector3.up * 8f, BeamGreen, 70, 9f, 0.6f, 1.3f);
            var c = Spawn("SupplyCrate", dropAt + Vector3.up * 46f, Quaternion.Euler(0f, 25f, 0f), 1.15f); crate = c != null ? c.transform : null; crateV = 0f; crateDown = false; if (crate != null) { var b = Beam("Crate light", 0.9f, 22f, new Color(1f, 0.62f, 0.2f), out _); b.SetParent(crate, true); b.position = crate.position + Vector3.up; }
        }
        void StepCrate(float dt, Vector3 me)
        {
            if (!crateDown) { crateV = Mathf.Min(crateV + 16f * dt, 19f); crate.position += Vector3.down * crateV * dt; crate.Rotate(0f, 60f * dt, 0f); if (crate.position.y <= dropAt.y) { crateDown = true; crate.position = dropAt; shake = 0.35f; fx.Play("Boom", 0.8f); fx.Burst(dropAt + Vector3.up * 0.3f, new Color(0.7f, 0.65f, 0.45f), 40, 6f, 0.5f, 0.9f); Toast("A supply crate!"); } return; }
            if (Vector3.Distance(me, dropAt + Vector3.up) > (mode == Mode.Fly ? 6f : 3.4f)) return;
            fx.Play("Crack", 1f); fx.Play("Chime", 0.7f); fx.Burst(dropAt + Vector3.up, new Color(0.4f, 0.7f, 1f), 50, 5f, 0.4f, 1f); Destroy(crate.gameObject); crate = null; Moths(25, dropAt + Vector3.up * 1.5f); GiveItem(save.dropsWon % 4); var g = !arms.Holds(Gun.Comet) ? Gun.Comet : Gun.Spark;
            Drop(PickKind.Gun, g, GunInfo.Of(g).load * 2, dropAt + new Vector3(0f, 1.6f, 1.6f)); Drop(PickKind.Ammo, Gun.None, 0, dropAt + new Vector3(1.9f, 1.6f, -0.6f)); Drop(PickKind.Heart, Gun.None, 0, dropAt + new Vector3(-1.9f, 1.6f, -0.6f));
        }
        void EndDrop(float wait) { if (drop != DropState.Warn && drop != DropState.Fight) return; greys.Recall(DropGroup); drop = DropState.Leave; dropT = 0f; dropWait = wait; fx.PlayMusic(RealmMusic, 2f); }
    }
}
