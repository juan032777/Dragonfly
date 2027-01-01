using FlexNyx.Data;
using UnityEngine;

namespace FlexNyx.Gameplay
{
    /// <summary>
    /// One spawned character model (Flex or Nyx): sizing, facing, animation clips and bones.
    /// Models come from Blender (unity/Tools/art). After import, Flex faces +Z and Nyx faces -X.
    /// </summary>
    public class CharacterRig : MonoBehaviour
    {
        // Sizes in Blender metres, used to keep proportions when models are scaled to fit a level.
        /// <summary>All sizes in the levels are written for the old Flex with his horn (2.18). Design J ends where that helmet ended.</summary>
        public const float FlexModelHeight = 2.06f;
        public const float FlexBlenderHeight = 2.18f, FlexHipsHeight = 0.98f;
        public const float NyxBlenderLength = 3.53f;
        public const float FlexScaleOnNyx = 0.8f;                       // Nyx is drawn 1.25x Flex's size
        static readonly Vector3 SaddleBlender = new Vector3(0.08f, 0f, -0.38f); // where Flex's feet-origin sits on Nyx

        public Animation Anim { get; private set; }
        public Renderer[] Renderers { get; private set; }
        public Transform Model { get; private set; }
        /// <summary>Unity units per Blender metre inside the model, before fitting.</summary>
        public float UnitsPerMetre { get; private set; }
        /// <summary>Who this is, for the skins (Outfits).</summary>
        public bool IsFlex { get; private set; }
        public bool IsNyx { get; private set; }
        string current;

        public static CharacterModelSet Models => CharacterModelSet.Load();

        /// <summary>Spawns Flex so he is `height` units tall and faces `forward` in the parent's space.</summary>
        public static CharacterRig SpawnFlex(Transform parent, float height, Vector3 forward, bool closeUp = false)
        {
            var m = Models;
            if (m == null || m.flex == null) return null;
            var rig = Spawn(closeUp && m.flexHD != null ? m.flexHD : m.flex, parent, Vector3.forward, forward, height * FlexModelHeight / FlexBlenderHeight, FlexModelHeight, b => b.size.y); rig.LightGems(); rig.IsFlex = true; Outfits.Dress(rig, true); return rig;
        }

        /// <summary>Spawns Nyx so her body is `length` units long and her head points along `forward`.</summary>
        public static CharacterRig SpawnNyx(Transform parent, float length, Vector3 forward, bool closeUp = false)
        {
            var m = Models;
            if (m == null || m.nyx == null) return null;
            var rig = Spawn(closeUp && m.nyxHD != null ? m.nyxHD : m.nyx, parent, Vector3.left, forward, length, NyxBlenderLength, b => b.size.x); NyxFace.Add(rig); rig.IsNyx = true; Outfits.Dress(rig, false); return rig;
        }

        /// <summary>Spawns a Grey soldier (0 Scout, 1 Trooper, 2 Shield, 3 Sniper, 4 Captain) this tall, facing forward.</summary>
        public static CharacterRig SpawnGrey(Transform parent, int kind, float height)
        {
            var m = Models; if (m == null || m.greys == null || kind >= m.greys.Length || m.greys[kind] == null) return null;
            return Spawn(m.greys[kind], parent, Vector3.forward, Vector3.forward, height, height, b => b.size.y);
        }

        /// <summary>Spawns one of the night people (0 Mystic Fox, 1 Elder, 2 Granny, 3 Trickster, 4 Little Sprout, 5 Siren) this tall, facing forward.</summary>
        public static CharacterRig SpawnNight(Transform parent, int who, float height)
        {
            var m = Models; if (m == null || m.night == null || who >= m.night.Length || m.night[who] == null) return null;
            return Spawn(m.night[who], parent, Vector3.forward, Vector3.forward, height, height, b => b.size.y);
        }

        /// <summary>Spawns the thunderbird this wide from wingtip to wingtip, facing forward.</summary>
        public static CharacterRig SpawnThunder(Transform parent, float span)
        {
            var m = Models; return m == null || m.thunder == null ? null : Spawn(m.thunder, parent, Vector3.forward, Vector3.forward, span, span, b => b.size.x);
        }

        /// <summary>Spawns one of the four big creatures at its own size: 0 walking machine, 1 stone giant, 2 giant frog, 3 Elder pike.</summary>
        public static CharacterRig SpawnBig(Transform parent, int who)
        {
            var m = Models; return m == null || m.bigs == null || who >= m.bigs.Length || m.bigs[who] == null ? null : Spawn(m.bigs[who], parent, Vector3.forward, Vector3.forward, 1f, 1f, b => 1f);
        }

        /// <summary>Puts the model in the first frame of a clip right now (for fitting things into hands).</summary>
        public void Hold(string clip) { if (Anim == null || Anim[clip] == null) return; Anim.Play(clip); Anim[clip].time = 0f; Anim.Sample(); current = clip; }

        /// <summary>Freezes the model at one moment of a clip (for looking at a pose).</summary>
        public void Pose(string clip, float time) { if (Anim == null || Anim[clip] == null) return; Anim.Stop(); Anim.Play(clip); Anim[clip].time = time; Anim[clip].speed = 0f; Anim.Sample(); current = clip; }

        static CharacterRig Spawn(GameObject prefab, Transform parent, Vector3 modelForward, Vector3 viewForward,
                                  float size, float blenderSize, System.Func<Bounds, float> measure)
        {
            var model = Instantiate(prefab);
            model.name = prefab.name;
            var b = WorldBounds(model);
            float measured = Mathf.Max(1e-4f, measure(b));

            var pivot = new GameObject(prefab.name + " (model)").transform;
            pivot.SetParent(parent, false);
            pivot.localRotation = Quaternion.LookRotation(viewForward, Vector3.up) *
                                  Quaternion.Inverse(Quaternion.LookRotation(modelForward, Vector3.up));
            model.transform.SetParent(pivot, false);
            model.transform.localScale *= size / measured;

            var rig = pivot.gameObject.AddComponent<CharacterRig>();
            rig.Model = model.transform;
            rig.UnitsPerMetre = measured / blenderSize;
            rig.Anim = model.GetComponentInChildren<Animation>();
            rig.Renderers = model.GetComponentsInChildren<Renderer>();
            foreach (var r in rig.Renderers)
            {
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // cheap on phones; levels use blob-free lighting
                if (r is SkinnedMeshRenderer s) s.updateWhenOffscreen = false;
            }
            if (rig.Anim != null) { rig.Anim.playAutomatically = false; rig.Anim.cullingType = AnimationCullingType.AlwaysAnimate; }
            return rig;
        }

        static Bounds WorldBounds(GameObject go)
        {
            var rs = go.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return new Bounds(Vector3.zero, Vector3.one);
            var b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            return b;
        }

        /// <summary>Cross-fades to a clip unless it is already playing. Returns false if the clip is missing.</summary>
        public bool Play(string clip, float fade = 0.12f, float speed = 1f)
        {
            if (Anim == null || Anim[clip] == null) return false;
            Anim[clip].speed = speed;
            // A model that was switched off and on again has stopped: a looping clip has to be started again, or he stands frozen.
            if (current == clip && (Anim.isPlaying || !Anim.isActiveAndEnabled || Anim[clip].wrapMode != WrapMode.Loop && Anim[clip].clip.wrapMode != WrapMode.Loop)) return true;
            Anim.CrossFade(clip, fade);
            current = clip;
            return true;
        }

        /// <summary>Restarts a one-shot clip (jump, double jump, fire) from its first frame.</summary>
        public void Restart(string clip, float fade = 0.06f)
        {
            if (Anim == null || Anim[clip] == null) return;
            Anim[clip].time = 0f;
            Anim.CrossFade(clip, fade);
            current = clip;
        }

        /// <summary>The sockets on Flex's chest and back: one lights up for each Heartglow won (Owl, Drake, Leviathan, Tempest), with a small one sitting in the glass. The fifth, the violet one, waits for Space.</summary>
        public void LightGems(bool all = false)
        {
            var won = FlexNyx.Save.GameState.Data.progress.defeatedBosses; string[] boss = { "owl", "dragon", "leviathan", "tempest" };
            foreach (var r in Renderers)
            {
                var ms = r.sharedMaterials; Material lamp = null; foreach (var m in ms) if (m != null && m.name.StartsWith("Flex_glow")) lamp = m; if (lamp == null) continue; bool any = false;
                for (int i = 0; i < ms.Length; i++) for (int k = 0; k < 4; k++) if (ms[i] != null && ms[i].name.StartsWith("Flex_gem" + k) && (all || won.Contains(boss[k]))) { var c = Heartglow.Main(k); ms[i] = new Material(lamp) { name = ms[i].name + " lit" }; ms[i].SetColor("_BaseColor", c); ms[i].SetColor("_EmissionColor", c * 1.3f); any = true; }
                if (any) r.sharedMaterials = ms;
            }
            if (hearts != null || Bone("chest") == null) return; Vector3 Sock(int k, int s) => GameSock[k * 2 + s]; for (int k = 0; k < 4; k++) if (all || won.Contains(boss[k])) for (int s = 0; s < 2; s++) { var at = Sock(k, s) * UnitsPerMetre; var bone = Bone("chest"); var h = Heartglow.Make(Model, at, (s == 0 ? 0.015f : 0.021f) * UnitsPerMetre, k, 1f, 0.35f, 0.02f); h.transform.SetParent(bone, true);
                foreach (var r in Renderers) if (r is SkinnedMeshRenderer sk && sk.sharedMesh != null && r.name.StartsWith("Flex"))
                {
                    int i = System.Array.IndexOf(sk.bones, bone); if (i < 0) continue; var box = sk.sharedMesh.bounds; var to = Model.worldToLocalMatrix * sk.transform.localToWorldMatrix; float lo = 1e9f, hi = -1e9f; for (int c = 0; c < 8; c++) { float y = to.MultiplyPoint3x4(box.center + Vector3.Scale(box.extents, new Vector3((c & 1) * 2 - 1, (c & 2) - 1, (c & 4) / 2 - 1))).y; lo = Mathf.Min(lo, y); hi = Mathf.Max(hi, y); }
                    float u = (hi - lo) / FlexModelHeight; at = Sock(k, s) * u; h.transform.localPosition = sk.sharedMesh.bindposes[i].MultiplyPoint3x4(sk.transform.InverseTransformPoint(Model.TransformPoint(at + Vector3.up * lo))); h.transform.localScale *= u / UnitsPerMetre; break;      // where the glass is on the bone, whatever pose he is in
                }
                (hearts ??= new System.Collections.Generic.List<Heartglow>()).Add(h); }
        }
        System.Collections.Generic.List<Heartglow> hearts;
        /// <summary>The places for the Heartglows on Design J, front and back, in Blender metres (Tools/art/rig_flex_j.py).</summary>
        static readonly Vector3[] GameSock = { new Vector3(0f, 1.548f, 0.172f), new Vector3(0f, 1.551f, -0.156f), new Vector3(0.054f, 1.509f, 0.172f), new Vector3(0.045f, 1.518f, -0.156f), new Vector3(0.033f, 1.446f, 0.172f), new Vector3(0.028f, 1.465f, -0.156f), new Vector3(-0.033f, 1.446f, 0.172f), new Vector3(-0.028f, 1.465f, -0.156f) };

        /// <summary>Makes his lights stronger or weaker than the model's own (for scenes with a bloom).</summary>
        public void Brighten(float times)
        {
            foreach (var r in Renderers) { var ms = r.materials; foreach (var m in ms) if (m.HasProperty("_EmissionColor") && m.IsKeywordEnabled("_EMISSION")) m.SetColor("_EmissionColor", m.GetColor("_EmissionColor") * times); }
        }

        // The extra parts of a level look (LevelLooks): one skinned drawing on the bones of this rig.
        SkinnedMeshRenderer parts; LevelLooks.Extra worn; bool shown = true, partsOff;
        void ShowParts() { if (parts != null) parts.enabled = shown && !partsOff && worn != null; }
        /// <summary>While she is gold the leaves and the like are gone: her crown is lightning then.</summary>
        public bool PartsOff { set { partsOff = value; ShowParts(); } }
        public void Wear(LevelLooks.Extra x)
        {
            if (x == worn) return; worn = x; if (x != null)
            {
                if (parts == null) { SkinnedMeshRenderer near = null; foreach (var r in Renderers) if (r is SkinnedMeshRenderer q && q.name != "Level look" && (near == null || q.bones.Length > near.bones.Length)) near = q; if (near == null) { worn = null; return; } var g = new GameObject("Level look"); g.layer = near.gameObject.layer; g.transform.SetParent(near.transform.parent, false); g.transform.localPosition = near.transform.localPosition; g.transform.localRotation = near.transform.localRotation; g.transform.localScale = near.transform.localScale; parts = g.AddComponent<SkinnedMeshRenderer>(); parts.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; parts.receiveShadows = near.receiveShadows; parts.rootBone = near.rootBone; parts.localBounds = near.localBounds; parts.quality = SkinQuality.Bone1; shown = near.enabled; }
                parts.sharedMesh = x.mesh; parts.bones = System.Array.ConvertAll(x.bones, b => Bone(b) ?? Model); parts.sharedMaterial = x.mat; var box = parts.localBounds; box.Expand(box.size.magnitude * 0.12f); parts.localBounds = box;
            }
            ShowParts();
        }

        /// <summary>Nyx only: shows Happy, Focus, Shout or Sad for a moment (see NyxFace).</summary>
        public void Face(string clip, float keep = 0f) { if (TryGetComponent<NyxFace>(out var f)) f.Show(clip, keep); }

        public Transform Bone(string name) => Find(Model, name);

        static Transform Find(Transform t, string name)
        {
            if (t.name == name) return t;
            for (int i = 0; i < t.childCount; i++)
            {
                var f = Find(t.GetChild(i), name);
                if (f != null) return f;
            }
            return null;
        }

        public void SetVisible(bool visible)
        {
            shown = visible; foreach (var r in Renderers) r.enabled = visible; ShowParts(); if (hearts != null) foreach (var h in hearts) if (h != null) h.gameObject.SetActive(visible);
        }

        /// <summary>Seats Flex on Nyx's saddle, facing her head, and attaches him to her thorax so he follows her body.</summary>
        public static CharacterRig SeatRider(CharacterRig nyx, bool closeUp = false)
        {
            var m = Models;
            if (nyx == null || m == null || m.flex == null) return null;
            var source = closeUp && m.flexHD != null ? m.flexHD : m.flex;
            var model = Instantiate(source);
            model.name = source.name;
            float flexUnitsPerMetre = Mathf.Max(1e-4f, WorldBounds(model).size.y) / FlexModelHeight;

            // Blender (x, y, z) -> imported model space (-x, z, -y).
            float k = nyx.UnitsPerMetre;
            model.transform.SetParent(nyx.Model, false);
            model.transform.localPosition = new Vector3(-SaddleBlender.x, SaddleBlender.z, -SaddleBlender.y) * k;
            model.transform.localRotation = Quaternion.LookRotation(Vector3.left, Vector3.up); // Flex +Z -> Nyx forward (-X)
            model.transform.localScale = Vector3.one * (FlexScaleOnNyx * k / flexUnitsPerMetre);
            var thorax = nyx.Bone("thorax");
            if (thorax != null) model.transform.SetParent(thorax, true);

            var rig = model.AddComponent<CharacterRig>();
            rig.Model = model.transform;
            rig.UnitsPerMetre = flexUnitsPerMetre;
            rig.Anim = model.GetComponentInChildren<Animation>();
            rig.Renderers = model.GetComponentsInChildren<Renderer>();
            foreach (var r in rig.Renderers) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            if (rig.Anim != null) { rig.Anim.playAutomatically = false; rig.Anim.cullingType = AnimationCullingType.AlwaysAnimate; }
            rig.LightGems(); rig.IsFlex = true; Outfits.Dress(rig, true);
            rig.Play("Ride", 0f);
            return rig;
        }
    }
}
