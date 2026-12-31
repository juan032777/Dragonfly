using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay
{
    /// <summary>
    /// The skins of Flex and Nyx: colours from the HTML game put on the Unity models, in every level and cutscene.
    /// Resources/Outfits.json is a short copy of Data/Exported/Skins.json (SKINS and FLEX_SKINS).
    /// </summary>
    public static class Outfits
    {
        [System.Serializable] public class NyxLook { public string id, name; public int moths; public string[] body, wing, thorax; public string eye; }
        [System.Serializable] public class FlexLook { public string id, name, set, weapon, does; public string[] g, m, t; public string v; }
        [System.Serializable] class All_ { public NyxLook[] nyx; public FlexLook[] flex; }
        static All_ all; static All_ All { get { if (all == null) { var t = Resources.Load<TextAsset>("Outfits"); all = t != null ? JsonUtility.FromJson<All_>(t.text) : new All_ { nyx = new NyxLook[0], flex = new FlexLook[0] }; } return all; } }
        public static NyxLook[] Nyx => All.nyx; public static FlexLook[] Flex => All.flex;
        static NyxLook NyxNow { get { foreach (var s in All.nyx) if (s.id == GameState.Data.cosmetics.nyxSkin) return s; return null; } } public static FlexLook FlexNow { get { foreach (var s in All.flex) if (s.id == GameState.Data.cosmetics.flexSkin) return s; return null; } }

        public static bool Has(NyxLook s) => s.id == "default" || GameState.Data.cosmetics.nyxSkins.Contains(s.id); public static bool Has(FlexLook s) => s.id == "classic" || GameState.Data.cosmetics.flexSkins.Contains(s.id);
        /// <summary>Set skins keep their shield: fire for Tidewing, water for Storm, ice for Gale. Empty = looks only.</summary>
        public static string Shield { get { string id = GameState.Data.cosmetics.nyxSkin; if (!id.StartsWith("nyx_")) return ""; foreach (var f in All.flex) if ("nyx_" + f.id == id) return f.set == "Tidewing" ? "fire" : f.set == "Storm" ? "water" : f.set == "Gale" ? "ice" : ""; return ""; } }

        public static Color Hex(string s) => string.IsNullOrEmpty(s) || s.Length < 7 ? Color.white : new Color(Two(s, 1), Two(s, 3), Two(s, 5)); static float Two(string s, int i) => (Digit(s[i]) * 16 + Digit(s[i + 1])) / 255f; static int Digit(char c) => c <= '9' ? c - '0' : (c | 32) - 'a' + 10; static Color Rgb(string s) { var p = s.Split(','); return p.Length < 3 ? Color.white : new Color(N(p[0]), N(p[1]), N(p[2])); } static float N(string s) { return float.Parse(s, System.Globalization.CultureInfo.InvariantCulture) / 255f; }
        static Color Mix(Color a, Color b, float k) => Color.Lerp(a, b, k);
        public static Color Main(NyxLook s) => s.id == "default" ? new Color(0.48f, 0.25f, 0.94f) : Mix(Hex(s.body[0]), Hex(s.body[1]), 0.4f); public static Color Main(FlexLook s) => s.g == null || s.g.Length < 3 ? new Color(0.15f, 0.66f, 0.31f) : Hex(s.g[1]);
        /// <summary>The colour of the glove blaster's shots with this skin.</summary>
        public static Color ShotColor { get { var f = FlexNow; return f == null || string.IsNullOrEmpty(f.v) ? new Color(0.4f, 0.95f, 1f) : Rgb(f.v); } }

        static readonly List<CharacterRig> rigs = new List<CharacterRig>(); static readonly Dictionary<string, Material> made = new Dictionary<string, Material>(); static readonly Dictionary<Renderer, Material[]> plain = new Dictionary<Renderer, Material[]>();
        /// <summary>Puts the chosen skin on this Flex or Nyx. Call again after a change.</summary>
        public static void Dress(CharacterRig rig, bool flex)
        {
            if (rig == null || rig.Renderers == null) return; if (!rigs.Contains(rig)) rigs.Add(rig); var n = NyxNow; var f = FlexNow; bool own = flex ? f == null || f.g == null || f.g.Length < 3 : n == null || n.id == "default"; string id = flex ? f?.id : n?.id, level = LevelLooks.Now(flex); if (level != "") { own = false; id = "level " + level; } rig.Wear(LevelLooks.Parts(flex));
            foreach (var r in rig.Renderers)
            {
                if (r == null) continue; if (!plain.TryGetValue(r, out var was)) { if (own && !Toon.On) continue; plain[r] = was = r.sharedMaterials; } if (own) { r.sharedMaterials = Toon.On ? Toon.Dress(r, was) : was; continue; }
                var ms = (Material[])was.Clone(); for (int i = 0; i < ms.Length; i++)
                {
                    if (ms[i] == null) continue; string name = ms[i].name.Split(' ')[0]; float metal = -1f; Color c; float glow; if (level != "") { if (!LevelLooks.Colour(name, flex, out c, out glow, out metal)) continue; } else if (!(flex ? Of(f, name, out c, out glow) : Of(n, name, out c, out glow))) continue;
                    string key = id + "/" + ms[i].name; if (!made.TryGetValue(key, out var m) || m == null) { m = new Material(ms[i]) { name = ms[i].name }; float a = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor").a : 1f; c.a = a; m.SetColor("_BaseColor", c); if (m.HasProperty("_Color")) m.SetColor("_Color", c); if (m.HasProperty("_EmissionColor") && m.IsKeywordEnabled("_EMISSION")) m.SetColor("_EmissionColor", c * glow); if (metal >= 0f && m.HasProperty("_Metallic")) { m.SetFloat("_Metallic", metal); m.SetFloat("_Smoothness", metal > 0.2f ? 0.5f : 0.22f); } made[key] = m; } ms[i] = m;
                }
                r.sharedMaterials = Toon.On ? Toon.Dress(r, ms) : ms;
            }
        }
        /// <summary>Everyone on the scene changes at once.</summary>
        public static void DressAll()
        {
            var gone = new List<Renderer>(); foreach (var k in plain.Keys) if (k == null) gone.Add(k); foreach (var k in gone) plain.Remove(k);
            rigs.RemoveAll(q => q == null); foreach (var r in rigs) Dress(r, r.IsFlex);
        }

        /// <summary>The colour the chosen skin gives this part (the movies ask for it), or false when it keeps its own.</summary>
        public static bool Look(string part, bool flex, out Color c, out float glow) { c = Color.white; glow = 1f; if (LevelLooks.Now(flex) != "") return LevelLooks.Colour(part, flex, out c, out glow, out _); if (flex) { var f = FlexNow; return f != null && f.g != null && f.g.Length > 2 && Of(f, part, out c, out glow); } var n = NyxNow; return n != null && n.id != "default" && Of(n, part, out c, out glow); }

        static bool Of(FlexLook s, string name, out Color c, out float glow)
        {
            c = Color.white; glow = 1f; switch (name)
            {
                case "Flex_green": c = Hex(s.g[1]); return true; case "Flex_dgreen": c = Mix(Hex(s.g[1]), Hex(s.g[2]), 0.72f); return true; case "Flex_gun": c = Mix(Hex(s.m[1]), Hex(s.m[2]), 0.35f); return true; case "Flex_suit": c = Hex(s.m[2]) * 0.8f; return true;
                case "Flex_pants": c = Mix(Hex(s.g[2]), Hex(s.m[2]), 0.5f); return true; case "Flex_gold": c = Hex(s.t[1]); return true; case "Flex_glow": c = Mix(Hex(s.t[0]), Hex(s.t[1]), 0.5f); return true; case "Flex_water": case "Flex_eye": c = Rgb(s.v); glow = 1.5f; return true; case "Flex_wing": c = Rgb(s.v); glow = 0.35f; return true;
            } return false;
        }
        static bool Of(NyxLook s, string name, out Color c, out float glow)
        {
            c = Color.white; glow = 0.8f; Color a = Hex(s.body[0]), b = Hex(s.body[1]), d = Hex(s.body[2]), e = Hex(s.eye); if (name.StartsWith("Nyx_wing") && name.Length > 8) { float k = (name[8] - '0') / 5f; Color w0 = Hex(s.wing[0]), w1 = Hex(s.wing[1]), w2 = Mix(Hex(s.wing[1]), Hex(s.wing[2]), 0.55f); c = k < 0.5f ? Mix(w2, w1, k * 2f) : Mix(w1, w0, k * 2f - 1f); return true; }
            switch (name)
            {
                case "Nyx_violet": c = Mix(a, b, 0.4f); return true; case "Nyx_dviolet": c = Mix(b, d, 0.6f); return true; case "Nyx_dark": c = d * 0.7f; return true; case "Nyx_lilac": c = s.thorax != null && s.thorax.Length > 0 ? Hex(s.thorax[0]) : Mix(a, Color.white, 0.4f); return true;
                case "Nyx_iris": c = e; return true; case "Nyx_irisl": c = Mix(e, Color.white, 0.5f); return true; case "Nyx_eyeo": c = e * 0.4f; glow = 0.4f; return true;
            } return false;
        }
    }
}
