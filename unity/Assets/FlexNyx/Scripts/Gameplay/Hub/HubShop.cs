using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Hub
{
    /// <summary>
    /// The shop hut's counter: Nyx skins for moths, with the HTML game's prices (Skins.json SKINS).
    /// Real-money moth packs come once store purchases are set up.
    /// </summary>
    public class HubShop
    {
        [System.Serializable] class Skin { public string id; public string name; public int moths; }
        [System.Serializable] class SkinFile { public Skin[] SKINS; }

        readonly List<Skin> skins = new List<Skin>();
        Vector2 scroll;
        string message;

        public bool Open { get; set; }

        public HubShop(TextAsset skinsJson)
        {
            if (skinsJson == null) return;
            var f = JsonUtility.FromJson<SkinFile>(skinsJson.text);
            if (f?.SKINS == null) return;
            // Only skins sold for moths (plus the free starter). Price 0 = earned elsewhere (bosses, secret worlds, packs).
            foreach (var s in f.SKINS)
                if (s != null && !string.IsNullOrEmpty(s.id) && (s.moths > 0 || s.id == "default")) skins.Add(s);
            skins.Sort((a, b) => a.moths.CompareTo(b.moths));
        }

        /// <summary>Draws the shop panel in GUI space (already scaled to the 932-pt reference height).</summary>
        GUIStyle text, textCenter;

        public void Draw(float w, float h, GUIStyle label, GUIStyle center)
        {
            if (text == null)
            {
                text = new GUIStyle(label); text.normal.textColor = new Color(1f, 0.96f, 0.85f);
                textCenter = new GUIStyle(center); textCenter.normal.textColor = new Color(1f, 0.85f, 0.35f);
            }
            label = text; center = textCenter;
            var c = GameState.Data.cosmetics;
            var panel = new Rect(16, 90, w - 32, h - 200);
            var prev = GUI.color;
            GUI.color = new Color(0.08f, 0.06f, 0.1f, 0.92f);
            GUI.DrawTexture(panel, Texture2D.whiteTexture);
            GUI.color = prev;
            GUI.Label(new Rect(panel.x + 12, panel.y + 8, panel.width - 120, 26), $"NYX'S SKIN SHOP   ·   {GameState.Data.wallet.moths} moths", label);
            if (GUI.Button(new Rect(panel.xMax - 100, panel.y + 6, 88, 30), "CLOSE")) { Open = false; message = null; }
            if (!string.IsNullOrEmpty(message)) GUI.Label(new Rect(panel.x + 12, panel.y + 36, panel.width - 24, 24), message, label);

            if (skins.Count == 0) { GUI.Label(new Rect(panel.x, panel.y + 80, panel.width, 30), "No skin data found", center); return; }
            const float row = 40f;
            var view = new Rect(0, 0, panel.width - 40, skins.Count * row);
            scroll = GUI.BeginScrollView(new Rect(panel.x + 8, panel.y + 64, panel.width - 16, panel.height - 72), scroll, view);
            for (int i = 0; i < skins.Count; i++)
            {
                var s = skins[i];
                float y = i * row;
                bool owned = c.nyxSkins.Contains(s.id), on = c.nyxSkin == s.id;
                GUI.Label(new Rect(4, y + 8, view.width - 140, 26), $"{s.name}   {(owned ? "" : s.moths + " moths")}", label);
                var b = new Rect(view.width - 126, y + 4, 122, 32);
                if (on) GUI.Label(b, "EQUIPPED", center);
                else if (owned) { if (GUI.Button(b, "EQUIP")) { c.nyxSkin = s.id; GameState.MarkDirty(); message = $"{s.name} equipped"; } }
                else if (GUI.Button(b, "BUY"))
                {
                    if (GameState.SpendMoths(s.moths))
                    {
                        c.nyxSkins.Add(s.id); c.nyxSkin = s.id; GameState.Save();
                        message = $"Bought {s.name}!";
                    }
                    else message = $"Not enough moths: {s.name} costs {s.moths}";
                }
            }
            GUI.EndScrollView();
        }
    }
}
