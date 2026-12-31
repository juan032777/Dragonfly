using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 2, behind the sandcastle and in the water (claude/safe-houses-and-scope.md, step 8; P, Dec 31): room to walk round the back, a big chest with the Grey lance, and a sea without an invisible wall.
    /// He wades in, slower and slower; where it gets deep he goes in with a splash, bobs for a moment and Nyx pulls him out to the last dry spot. No heart lost.
    /// </summary>
    public partial class RealmLevel
    {
        const int LanceChest = 2097152; const float BobTime = 1.0f; static readonly Vector3 LanceAt = new Vector3(BeachRoute.CastleX + 2f, 0f, BeachRoute.CastleZ + 26.5f), NapAt = new Vector3(BeachRoute.CastleX - 19.5f, 0f, BeachRoute.CastleZ + 17.5f);
        Transform lanceChest, lanceLid; Renderer lanceGlow; CrabView napper; bool lanceGot; float lanceT, bobT, wadeT;

        void BuildBack()
        {
            Vector3 On_(Vector3 p) => new Vector3(p.x, BeachRoute.Ground(p.x, p.z), p.z); lanceChest = new GameObject("Chest behind the castle").transform; lanceChest.SetParent(beachRoot.transform, false); lanceChest.SetPositionAndRotation(BP(On_(LanceAt)), Quaternion.Euler(0f, 0f, 0f)); Part("Chest", lanceChest, Vector3.zero); lanceLid = new GameObject("lid").transform; lanceLid.SetParent(lanceChest, false); lanceLid.localPosition = new Vector3(0f, 0.73f, 0.5f); Part("ChestLid", lanceLid, Vector3.zero); lanceChest.localScale = Vector3.one * 1.5f;
            lanceGlow = fx.Glow(beachRoot.transform, Color.black, 4.2f); lanceGlow.transform.position = lanceChest.position + Vector3.up * 1.1f; Block(lanceChest.position, 1.0f, 1.2f, 1f, false);
            napper = MakeCrab(); napper.root.SetPositionAndRotation(BP(On_(NapAt)), Quaternion.Euler(0f, 215f, 0f)); for (int i = 0; i < 6; i++) { float a = (40f + i * 21f) * Mathf.Deg2Rad; Vector3 p = On_(new Vector3(BeachRoute.CastleX + Mathf.Cos(a) * (24f + 2.5f * (i % 3)), 0f, BeachRoute.CastleZ + Mathf.Sin(a) * (24f + 2.5f * (i % 3)))); PutB("Shells", p - Vector3.up * 0.04f, i * 70f, 0.9f); }
            for (int i = 0; i < 4; i++) { float a = (178f - i * 22f) * Mathf.Deg2Rad; Vector3 p = On_(new Vector3(BeachRoute.CastleX + Mathf.Cos(a) * 24f, 0f, BeachRoute.CastleZ + Mathf.Sin(a) * 24f)); AddGlint(BP(p) + Vector3.up * 1.2f, i == 3); }      // moths lead round the corner
        }
        void ResetBack() { if (lanceLid == null) return; lanceGot = false; lanceT = bobT = 0f; lanceLid.localRotation = Quaternion.identity; }

        void StepBack(float dt, Vector3 l, bool foot)
        {
            if (l.z < 330f) return; float T = Time.time; { float breath = 1f + 0.05f * Mathf.Sin(T * 1.6f); napper.Pose(0f, 0f, 0, 0f, 0.86f * breath, -0.8f, 0f); if ((napper.root.position - Me).sqrMagnitude < 900f) Zzz(napper.root.position + Vector3.up * 1.7f, dt, 0.3f); }
            bool shut = !lanceGot; lanceGlow.enabled = shut; if (shut) { lanceGlow.transform.rotation = cam.transform.rotation; LevelFx.SetGlow(lanceGlow, Gold * (0.34f + 0.14f * Mathf.Sin(T * 2.4f))); if (Mathf.Repeat(T, 0.6f) < dt) fx.Mote(lanceChest.position + new Vector3(Random.Range(-0.9f, 0.9f), 1.2f, Random.Range(-0.6f, 0.6f)), Vector3.up * 0.9f, Gold, 0.3f, 1.1f); }
            else if (lanceT < 1.3f) { lanceT += dt; float k = Mathf.Clamp01(lanceT / 0.45f); lanceLid.localRotation = Quaternion.Euler(105f * (1f - (1f - k) * (1f - k)), 0f, 0f); }
            if (!shut || !foot || !walk.OnGround || (walk.Position - lanceChest.position).magnitude > 2.7f) return;
            lanceGot = true; lanceT = 0f; bool first = (save.beach & LanceChest) == 0; save.beach |= LanceChest; fx.Play("Crack", 0.7f); fx.Play("MothGold", 0.9f); fx.Burst(lanceChest.position + Vector3.up * 1.4f, Gold, first ? 80 : 30, 5f, 0.4f, 1.1f); if (first) { Fill(Charge.Hidden, "Found!", lanceChest.position); Big("Treasure!"); fx.Play("Star", 0.8f); } Moths(first ? 30 : 6, lanceChest.position + Vector3.up * 1.4f);
            var q = Drop(PickKind.Gun, Gun.GreyLance, GunInfo.Of(Gun.GreyLance).load * 2, lanceChest.position + new Vector3(0f, 1.6f, -2.4f)); q.keep = true; q.t = -0.4f; Know(Gun.GreyLance); var eye = secrets.Find(s => s.level && s.gun == Gun.GreyLance); if (eye != null && eye.state < 2 && TellOnce(73)) { Say("Flex", "A Grey lance! It shoots really far."); Say("Nyx", "The big eye at the start of the beach! Same gun!"); } GameState.Save();
        }

        // ---------------------------------------------------------------- the water

        /// <summary>How deep he stands in the sea, in metres (0 = dry). The same for every shore.</summary>
        float WadeDepth => mode != Mode.Walk || sideOn || gloomOn || shaftOn ? 0f : place == Place.Beach ? Mathf.Clamp(BeachRoute.O.y - walk.Position.y, 0f, 1.2f) : place == Place.Out ? Mathf.Clamp(-walk.Position.y, 0f, 1.2f) : 0f;
        /// <summary>Slower with every step into the water: knees, hips.</summary>
        Vector2 Wade(Vector2 s, float dt)
        {
            float d = walk.OnGround ? WadeDepth : 0f; if (d < 0.15f) return s; float v = walk.Velocity.magnitude; wadeT += v * dt; if (wadeT > 1.5f) { wadeT = 0f; float y = place == Place.Beach ? BeachRoute.O.y : 0f; fx.Burst(new Vector3(walk.Position.x, y + 0.08f, walk.Position.z), new Color(0.8f, 1f, 1f), 7, 2.2f, 0.22f, 0.4f); fx.Play("Pop", 0.18f, 0.3f); } return s * Mathf.Lerp(1f, 0.5f, Mathf.InverseLerp(0.15f, 0.9f, d));
        }
        /// <summary>In the deep: a splash, he bobs like a cork, then Nyx has him. True while that goes on.</summary>
        bool Bob(float dt, float sea, Vector3 dry, string words)
        {
            if (bobT <= 0f) { if (walk.Position.y > sea + BeachRoute.Deep) return false; bobT = BobTime; fx.Burst(new Vector3(walk.Position.x, sea + 0.1f, walk.Position.z), new Color(0.7f, 0.95f, 1f), 34, 5f, 0.45f, 0.8f); fx.Play("Whoosh", 0.9f); fx.Play("Surf", 0.5f); }
            bobT -= dt; float u = 1f - bobT / BobTime; walk.Position.y = sea - 1.05f + 0.55f * Mathf.Sin(Mathf.Min(1f, u * 1.6f) * Mathf.PI * 0.5f) + 0.07f * Mathf.Sin(u * 15f); walk.VY = 0f; walk.Velocity = Vector2.zero; SyncFlex(); flexRig?.Play("Fall", 0.15f); if (Mathf.Repeat(u, 0.22f) < dt) fx.Mote(new Vector3(walk.Position.x, sea + 0.1f, walk.Position.z) + Random.insideUnitSphere * 0.7f, Vector3.up * 1.4f, new Color(0.8f, 1f, 1f), 0.3f, 0.4f);
            if (bobT > 0f) return true; bobT = 0f; Toast(words); StartRescue(dry); return true;
        }
    }
}
