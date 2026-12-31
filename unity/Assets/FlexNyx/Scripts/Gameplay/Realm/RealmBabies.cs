using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 3, "Nobody Gets Left Behind" (claude/level-3-final-plan.md): Old Gulp's five babies. They sit on Nyx's back in a row and are really there: they lean in turns, bounce on hits, duck together.
    /// Each one is a joke and a small help. They only croak. Nobody ever falls off by accident.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>On her back (metres in her own model): the first one, from one to the next, height at the front and at the end, size, how far they are turned to the side.</summary>
        const float BabyFirst = -0.95f, BabyStep = 0.42f, BabyLow = 0.36f, BabyHigh = 0.60f, BabySize = 0.74f, BabyTurn = 118f;
        /// <summary>Green hiccups about this often (seconds); Orange fetches moths this near (metres), this fast; Blue covers his eyes this long before a danger.</summary>
        const float HiccupEvery = 10f, TongueFar = 9f, TongueFast = 26f, BlueEarly = 1.0f;

        // ----------------------------------------------------------------

        const int Green_ = 0, Orange_ = 1, Blue_ = 2, Pink_ = 3, Purple_ = 4; static readonly string[] BabyNames = { "Green", "Orange", "Blue", "Pink", "Purple" };
        class Frogling { public int who, seat = -1; public CharacterRig rig; public Transform root; public Vector3 home; public float t, once, hop, hop_; } readonly Frogling[] babies_ = new Frogling[5]; int babyMask; Material heronMat; float hicT = 7f, hicBump, babyBounce = 9f, slurpT = 9f; Transform tongue; Glint slurp; Frogling OnBack(int who) => (babyMask & 1 << who) != 0 ? babies_[who] : null;
        int BabyCount => Count(babyMask);

        Material HeronMat { get { if (heronMat == null) { heronMat = new Material(Resources.Load<Shader>("Realm/RealmSuit")); heronMat.SetTexture("_BaseMap", Raw("HeronPalette", 64, 2, TextureFormat.RGBA32)); heronMat.SetFloat("_Lift", 0.14f); heronMat.SetFloat("_Shine", 0.1f); } return heronMat; } }
        CharacterRig HeronRig(Transform root, int big) { var r = CharacterRig.SpawnBig(root, big); if (r == null) return null; Dress(r, HeronMat); if (Toon.On) foreach (var q in r.Renderers) Toon.InkBody(q); return r; }
        Frogling BabyOf(int who)
        {
            if (babies_[who] != null) return babies_[who]; var b = babies_[who] = new Frogling { who = who, root = new GameObject("Frog baby " + BabyNames[who]).transform }; b.root.SetParent(transform, false); b.rig = HeronRig(b.root, 11 + who); foreach (var c in new[] { "Sit", "Cheer", "Hide", "Tumble", "LeanLeft", "LeanRight" }) Loop_(b.rig, c); b.rig?.Play("Sit", 0f); b.root.gameObject.SetActive(false); return b;
        }
        /// <summary>Puts him on her back, in the next free place.</summary>
        void SeatBaby(int who, bool quiet = false)
        {
            var b = BabyOf(who); if (nyxRig == null) return; int seat = BabyCount; babyMask |= 1 << who; b.seat = seat; float k = nyxRig.UnitsPerMetre, x = BabyFirst - BabyStep * seat; b.root.gameObject.SetActive(true); b.root.SetParent(nyxRig.Model, false); b.root.localPosition = new Vector3(-x, Mathf.Lerp(BabyLow, BabyHigh, seat / 4f), 0f) * k; b.root.localRotation = Quaternion.LookRotation(Vector3.left, Vector3.up) * Quaternion.Euler(0f, seat % 2 == 0 ? BabyTurn : -BabyTurn, 0f); Vector3 all = nyxRig.Model.lossyScale; b.root.localScale = Vector3.one * (BabySize * k);
            // On the part of her body under him, so he goes along when her tail swings.
            Transform best = null; float least = 1e9f; foreach (var t in nyxRig.Model.GetComponentsInChildren<Transform>()) { string n = t.name.ToLower(); if (t == nyxRig.Model || t.IsChildOf(b.root) || n.Contains("wing") || n.Contains("leg") || n.Contains("flex") || n.Contains("frog") || t.GetComponent<Renderer>() != null || rider != null && t.IsChildOf(rider.Model)) continue; float d = (t.position - b.root.position).sqrMagnitude; if (d < least) { least = d; best = t; } } if (best != null) b.root.SetParent(best, true); b.home = b.root.localPosition; b.hop = 0f; b.once = 0f; b.rig?.Play("Sit", 0.1f);
            if (!quiet) { FrogsCheer(); fx.Play("Croak", 0.9f, 0.1f); fx.Play("Chime", 0.7f); fx.Burst(b.root.position, Gold, 30, 4f, 0.32f, 0.7f); foreach (var q in babies_) if (q != null && q != b && q.seat >= 0) Once(q, "Croak", 1f); }
        }
        void DropBabies() { foreach (var b in babies_) if (b != null) { b.seat = -1; b.root.SetParent(transform, false); b.root.gameObject.SetActive(false); } babyMask = 0; if (tongue != null) tongue.gameObject.SetActive(false); slurp = null; }
        void Once(Frogling b, string clip, float time) { if (b.rig == null) return; b.rig.Restart(clip, 0.08f); b.once = time; }
        /// <summary>A hit: they all go up and shout.</summary>
        void BounceBabies() { babyBounce = 0f; if (BabyCount == 0) return; fx.Play("Croak", 0.7f, 0.25f); fx.Play("Boing", 0.35f, 0.2f); foreach (var b in babies_) if (b != null && b.seat >= 0) Once(b, "Croak", 0.7f); }

        /// <summary>Every frame while she carries them. lean: -1 left, 1 right; danger: seconds until the next one is there (big = none); duck: all heads down.</summary>
        void StepBabies(float dt, float lean, float danger, bool duck)
        {
            babyBounce += dt; foreach (var b in babies_)
            {
                if (b == null || b.seat < 0) continue; b.t += dt; float wait = babyBounce - 0.05f * b.seat, up = wait > 0f && wait < 0.8f ? 0.42f * Mathf.Abs(Mathf.Sin(wait * 7.8f)) * (1f - wait / 0.8f) : 0f; if (b.hop > 0f) { b.hop -= dt; up += 0.3f * Mathf.Sin(Mathf.Clamp01(b.hop / 0.35f) * Mathf.PI); } var par = b.root.parent; b.root.localPosition = b.home + (par != null ? par.InverseTransformVector(nyxView.up * up) : Vector3.zero);
                if (b.once > 0f) { b.once -= dt; continue; } string clip = "Sit"; float side = b.seat % 2 == 0 ? 1f : -1f; if (Spinning) clip = b.who == Pink_ ? "Cheer" : "Hide"; else if (duck) clip = "Hide"; else if (b.who == Blue_ && danger < BlueEarly) clip = "Hide"; else if (Mathf.Abs(lean) > 0.45f) clip = lean * side > 0f ? "LeanLeft" : "LeanRight"; else if (b.who == Pink_ && Mathf.Repeat(b.t, 9f) < 2f) clip = "Cheer"; if (b.who == Blue_ && clip == "Sit" && Mathf.Repeat(b.t, 7f) < dt) { Once(b, "Peek", 1.2f); continue; } b.rig?.Play(clip, 0.12f);
            }
            // Green: a hiccup, and she jumps a bit.
            hicBump = Mathf.MoveTowards(hicBump, 0f, dt * 2.6f); var g = OnBack(Green_); if (g != null) { hicT -= dt; if (hicT <= 0f) { hicT = HiccupEvery * Random.Range(0.8f, 1.25f); Hiccup(g); } }
            // Orange: his tongue fetches every moth that comes near.
            var o = OnBack(Orange_); slurpT += dt; if (o != null)
            {
                Vector3 mouth = o.root.position + nyxView.up * 0.25f; if (slurp == null && slurpT > 0.5f) foreach (var q in bits) if (!q.got && (q.at - mouth).sqrMagnitude < TongueFar * TongueFar) { slurp = q; slurpT = 0f; fx.Play("Boing", 0.4f, 0.3f); Once(o, "Croak", 0.6f); break; }
                if (tongue == null) { tongue = Spawn("FrogTongue", mouth, Quaternion.identity, 1f, HeronMat)?.transform; if (tongue != null) { tongue.SetParent(transform, true); tongue.gameObject.SetActive(false); } }
                if (slurp != null) { if (slurpT > 0.1f) slurp.at = Vector3.MoveTowards(slurp.at, nyxView.position, (TongueFast + 20f) * dt); if (slurp.got || slurpT > 1.2f) { slurp = null; slurpT = 0f; } } if (tongue != null) { bool on = slurp != null; if (tongue.gameObject.activeSelf != on) tongue.gameObject.SetActive(on); if (on) { Vector3 to = slurp.at - mouth; tongue.SetPositionAndRotation(mouth, Quaternion.LookRotation(to.sqrMagnitude > 0.01f ? to : Vector3.forward)); tongue.localScale = new Vector3(1f, 1f, Mathf.Max(0.1f, to.magnitude)); } }
            }
        }
        void Hiccup(Frogling g) { Once(g, "Hiccup", 0.7f); g.hop = 0.35f; hicBump = 1f; fx.Sing("Pop", 0.8f, 1.7f); fx.Sing("Croak", 0.35f, 2.1f); fx.Mote(g.root.position + nyxView.up * 0.4f, Vector3.up * 1.5f, new Color(0.7f, 1f, 0.9f), 0.5f, 0.9f); }
    }
}
