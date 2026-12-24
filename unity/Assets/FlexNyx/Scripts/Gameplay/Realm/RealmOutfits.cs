using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>The Outfits page of the bag and the mirror in the frog village: change what Flex and Nyx wear, any time. Some of Nyx's plain skins can be had for moths.</summary>
    public partial class RealmLevel
    {
        Transform mirror; Vector3 mirrorAt; bool atMirror; int outfitPage; bool outfitFlex; string buying = ""; float buyT; Material boltSkin; string boltFor = "";
        void SetUpOutfits() { mirrorAt = FlatNear(new Vector3(-98f, land.Height(-98f, -470f), -470f), 12f, 22f, rackAt); var away = Quaternion.Euler(0f, map.start.yaw, 0f) * Vector3.left; if (Vector2.Distance(new Vector2(mirrorAt.x, mirrorAt.z), new Vector2(map.start.x, map.start.z)) < 9f) { mirrorAt += away * 4.5f; mirrorAt.y = land.Height(mirrorAt.x, mirrorAt.z); }   /* not in the first picture of a new game */ float yaw = Bearing(mirrorAt, new Vector3(-98f, 0f, -474f)); mirror = Spawn("Mirror", mirrorAt, Quaternion.Euler(0f, yaw, 0f), 1f)?.transform; solids.Add(new RealmLayout.Deck { kind = "disc", x = mirrorAt.x, z = mirrorAt.z, y = mirrorAt.y + 2.6f, y2 = mirrorAt.y + 2.6f, a = 0.8f, b = 0.8f, thick = 3f }); }
        void StepOutfits(float dt) { if (buyT > 0f) buyT -= Time.unscaledDeltaTime; if (mirror == null || mode != Mode.Walk || Talking || fightT > 0f) return; float d = Vector3.Distance(walk.Position, mirrorAt); if (d > 4.5f) atMirror = false; else if (d < 2.3f && !atMirror && walk.OnGround) { atMirror = true; fx.Play("Chime", 0.6f); paused = true; settings = false; tab = 3; bagPage = 2; outfitFlex = false; outfitPage = 0; } }

        /// <summary>What Flex's glove shoots: some skins turn it into one of the special guns, slower but for ever.</summary>
        Gun GloveAs { get { var f = Outfits.FlexNow; return f == null ? Gun.Cannon : f.weapon == "bubble" ? Gun.Bubble : f.weapon == "grenade" ? Gun.Acorn : f.weapon == "chain" ? Gun.Storm : Gun.Cannon; } }
        Material GloveBolt { get { var f = Outfits.FlexNow; if (f == null || f.id == "classic") return boltBlue; if (boltFor != f.id || boltSkin == null) { boltFor = f.id; var c = Outfits.ShotColor; boltSkin = new Material(boltBlue); boltSkin.SetColor("_BaseColor", c); boltSkin.SetColor("_EmissionColor", new Color(c.r * c.r, c.g * c.g, c.b * c.b) * 2.4f); } return boltSkin; } }

        void OutfitPage(float x, float y, float w, float h)
        {
            for (int i = 0; i < 2; i++) { bool on = outfitFlex == (i == 1); var r = new Rect(x + i * 92f, y - 2f, 86f, 32f); Box(r, on ? new Color(0.3f, 0.5f, 0.82f) : new Color(0.16f, 0.24f, 0.34f), 16f); button.fontSize = 14; Label(r, i == 0 ? "Nyx" : "Flex", button, Color.white); if (Tap(r)) { outfitFlex = i == 1; outfitPage = 0; fx.Play("Pop", 0.3f); } }
            y += 42f; h -= 42f; int cols = Wide ? 3 : 2, rows = Mathf.Max(2, Mathf.FloorToInt((h - 44f) / 58f)), per = cols * rows; float cw = (w - 8f * (cols - 1)) / cols; var c = GameState.Data.cosmetics; int total = 0, at = 0, first = outfitPage * per;
            // Owned first, then what moths can buy. Skins from bosses, secret places and packs only show once you have them.
            for (int pass = 0; pass < 2; pass++)
            {
                int many = outfitFlex ? Outfits.Flex.Length : Outfits.Nyx.Length; for (int i = 0; i < many; i++)
                {
                    bool have = outfitFlex ? Outfits.Has(Outfits.Flex[i]) : Outfits.Has(Outfits.Nyx[i]); if (pass == 0 ? !have : have || outfitFlex || Outfits.Nyx[i].moths <= 0) continue; int k = total++ - first; if (k < 0 || k >= per) continue; at++;
                    var r = new Rect(x + k % cols * (cw + 8f), y + k / cols * 58f, cw, 52f); string id = outfitFlex ? Outfits.Flex[i].id : Outfits.Nyx[i].id, name = outfitFlex ? Outfits.Flex[i].name : Outfits.Nyx[i].name; bool on = id == (outfitFlex ? c.flexSkin : c.nyxSkin); int cost = outfitFlex ? 0 : Outfits.Nyx[i].moths;
                    Box(r, on ? new Color(0.2f, 0.46f, 0.3f) : have ? new Color(0.12f, 0.2f, 0.3f) : new Color(0.1f, 0.14f, 0.2f)); Color body = outfitFlex ? Outfits.Main(Outfits.Flex[i]) : Outfits.Main(Outfits.Nyx[i]), trim = outfitFlex ? Outfits.Flex[i].t != null && Outfits.Flex[i].t.Length > 1 ? Outfits.Hex(Outfits.Flex[i].t[1]) : new Color(0.89f, 0.66f, 0.2f) : Outfits.Hex(Outfits.Nyx[i].wing[0]); TouchHud.Disc(r.x + 25f, r.center.y, 16f, body, trim);
                    words.fontSize = 14; words.alignment = TextAnchor.UpperLeft; Plain(new Rect(r.x + 48f, r.y + 7f, cw - 52f, 20f), name, words, Color.white); note.fontSize = 12; Plain(new Rect(r.x + 48f, r.y + 27f, cw - 52f, 18f), on ? "Wearing it" : have ? "Tap to wear" : buying == id && buyT > 0f ? "Tap again to buy" : cost + " moths", note, have ? new Color(0.8f, 0.9f, 1f) : GameState.Data.wallet.moths >= cost ? new Color(1f, 0.86f, 0.5f) : new Color(0.6f, 0.6f, 0.65f)); if (!Tap(r) || on) continue;
                    if (!have) { if (GameState.Data.wallet.moths < cost) { fx.Play("Ting", 0.4f); continue; } if (buying != id || buyT <= 0f) { buying = id; buyT = 4f; fx.Play("Pop", 0.4f); continue; } GameState.Data.wallet.moths -= cost; c.nyxSkins.Add(id); }
                    if (outfitFlex) c.flexSkin = id; else c.nyxSkin = id; Outfits.DressAll(); fx.Play("Star", 0.6f); GameState.Save();
                }
            }
            if (outfitFlex && total < 2) { note.fontSize = 14; Plain(new Rect(x + 4f, y + 66f, w - 8f, 60f), "More armour for Flex waits in the secret places.", note, new Color(0.8f, 0.9f, 1f)); }
            if (total > per) { var r = new Rect(x + w * 0.5f - 80f, y + rows * 58f + 2f, 160f, 34f); Box(r, new Color(0.3f, 0.38f, 0.5f), 17f); button.fontSize = 14; bool last = first + per >= total; Label(r, last ? "Back to the first" : "More", button, Color.white); if (Tap(r)) { outfitPage = last ? 0 : outfitPage + 1; fx.Play("Pop", 0.3f); } }
        }
    }
}
