using FlexNyx.Data;
using FlexNyx.Gameplay.Flying;
using UnityEngine;

namespace FlexNyx.Gameplay.Flight3D
{
    /// <summary>
    /// The Great Owl's last stand (index8.html f3StartOwl, theme 'owl'): she flees into the giant tree and Nyx chases
    /// her down a dark violet tunnel. Every golden ring is a LIGHT STRIKE: lightning jumps to the owl for 4 damage.
    /// When she falls the side-scroll scene plays her defeat; if the tunnel ends first she flies back out and the
    /// fight goes on outside. Editor: 5 starts a chase test from here.
    /// </summary>
    public partial class Flight3DTestLevel
    {
        bool OwlChase => BossChase.Active;
        PropSet owlProps;
        Transform chaseOwl, chaseWingL, chaseWingR;
        LineRenderer bolt;
        Light boltLight;
        float boltT, owlHurtT, chaseEndT = -1f;
        const int StrikeDamage = 4;
        const float ChaseSeconds = 60f;

        void BuildChaseLook()
        {
            // HTML theme owl: wall #3c2c40, fog (8, 6, 20), sky #0a0618, a lavender light at the end.
            var bg = new Color(10 / 255f, 6 / 255f, 24 / 255f);
            cam.backgroundColor = bg; RenderSettings.fogColor = bg;
            RenderSettings.ambientLight = new Color(0.12f, 0.09f, 0.16f);
            var tm = tunnelView.GetComponent<Renderer>().material;
            tm.color = new Color(0.55f, 0.45f, 0.95f);
            foreach (var l in GetComponentsInChildren<Light>())
                if (l.name == "Daylight") l.color = new Color(0.78f, 0.69f, 1f);

            owlProps = PropSet.Load("greatowl");
            chaseOwl = new GameObject("The Great Owl").transform; chaseOwl.SetParent(transform, false);
            var body = OwlPart("GreatOwl", chaseOwl, Vector3.one * 1.0f);
            if (body == null) { var s = Prim(PrimitiveType.Sphere, chaseOwl, new Color(0.36f, 0.25f, 0.1f)); s.localScale = new Vector3(1.6f, 2f, 1.4f); }
            chaseWingR = new GameObject("Wing R").transform; chaseWingR.SetParent(chaseOwl, false); chaseWingR.localPosition = new Vector3(0.45f, 0.35f, 0.15f);
            chaseWingL = new GameObject("Wing L").transform; chaseWingL.SetParent(chaseOwl, false); chaseWingL.localPosition = new Vector3(-0.45f, 0.35f, 0.15f);
            OwlPart("OwlWing", chaseWingR, new Vector3(-1.5f, 1.5f, 1.5f));
            OwlPart("OwlWing", chaseWingL, Vector3.one * 1.5f);
            var glow = new GameObject("Owl light").AddComponent<Light>();
            glow.type = LightType.Point; glow.range = 14f; glow.intensity = 3f; glow.color = new Color(1f, 0.78f, 0.47f);
            glow.transform.SetParent(chaseOwl, false); glow.transform.localPosition = new Vector3(0f, 0f, -2f);

            MakeBolt();
        }

        void MakeBolt()
        {
            bolt = new GameObject("Light strike").AddComponent<LineRenderer>();
            bolt.transform.SetParent(transform, false);
            bolt.positionCount = 12; bolt.widthMultiplier = 0.12f; bolt.useWorldSpace = true;
            bolt.numCapVertices = 2; bolt.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            // Unlit and over-bright so it reads (and blooms) in the dark tunnel; the lit ring material barely showed.
            var bm = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { color = new Color(2.4f, 2.2f, 1.4f) };
            bolt.sharedMaterial = bm; bolt.enabled = false;
            boltLight = new GameObject("Strike light").AddComponent<Light>();
            boltLight.type = LightType.Point; boltLight.range = 30f; boltLight.color = new Color(1f, 0.92f, 0.6f); boltLight.intensity = 0f;
            boltLight.transform.SetParent(transform, false);
        }

        Transform OwlPart(string name, Transform parent, Vector3 scale)
        {
            var prefab = owlProps != null ? owlProps.Get(name) : null;
            if (prefab == null) return null;
            var holder = new GameObject(name).transform; holder.SetParent(parent, false);
            var go = Instantiate(prefab, holder);
            go.transform.localRotation = prefab.transform.localRotation;
            go.transform.localScale = Vector3.Scale(prefab.transform.localScale, scale);
            return holder;
        }

        void StartChase()
        {
            lives = Mathf.Max(1, BossChase.Lives); moths = BossChase.Moths; chaseEndT = -1f; bossChips = 0;
            fx.PlayMusic(Throat ? "InfernoDrake" : null, 0.5f);
            fx.Play("Thunder", 0.9f, 0f);
            if (Throat) { StartThroat(); return; }
            Toast("🦉 The Owl flees! Chase her through the tree!");
        }

        /// <summary>A ring was flown through: lightning strikes the owl.</summary>
        void LightStrike()
        {
            if (chaseEndT >= 0f) return;
            if (Throat && !ThroatStrike()) return;
            if (!Throat) BossChase.HP = Mathf.Max(0, BossChase.HP - StrikeDamage);
            boltT = 0.6f; owlHurtT = 0.4f;
            fx.Play("Thunder", 0.8f, 0.05f);
            if (chaseOwl != null) fx.Burst(chaseOwl.position, new Color(1f, 0.85f, 0.5f), 24, 4f, 0.16f, 0.6f);
            Toast("💥 LIGHT STRIKE!");
            if (!Throat && BossChase.HP <= 0) OwlFalls();
        }
        void OwlFalls() { chaseEndT = 1.2f; owlHurtT = 0.4f; fx.Play("Thunder", 0.8f, 0f); Toast("💥 The Great Owl is falling!"); }

        void StepChase()
        {
            if (chaseEndT >= 0f) return;
            if (Throat) { if (sim.Progress >= 1f) EndThroat(); return; }
            if (sim.Progress >= 1f && BossChase.HP > 0) { chaseEndT = 1.2f; Toast("The Owl breaks out of the tree!"); }
        }

        void SyncChase()
        {
            if (!OwlChase || chaseOwl == null) return;
            float t = Time.time, dt = Time.deltaTime;
            if (Throat) SyncThroatDrake();
            else {
            // She stays ahead of Nyx, weaving (HTML: boss.z = camZ + dist + 330 + sin(t*0.7)*40).
            float bz = sim.CamZ + tuning.nyxDistance + 430f + Mathf.Sin(t * 0.7f) * 40f;
            chaseOwl.position = U(TunnelPath.X(bz) + Mathf.Sin(t * 1.3f) * 16f, TunnelPath.Y(bz) - 22f + Mathf.Cos(t * 1.7f) * 8f, bz);
            PlaceBoss(TunnelPath.X(bz) + Mathf.Sin(t * 1.3f) * 16f, TunnelPath.Y(bz) - 22f + Mathf.Cos(t * 1.7f) * 8f, bz);
            chaseOwl.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 1.3f) * 10f);
            }
            float flap = Mathf.Sin(t * 9f) * 40f - 5f;
            chaseWingR.localRotation = Quaternion.Euler(0f, 0f, flap);
            chaseWingL.localRotation = Quaternion.Euler(0f, 0f, -flap);
            owlHurtT = Mathf.Max(0f, owlHurtT - dt);
            bool vis = owlHurtT <= 0f || ((int)(owlHurtT * 20f)) % 2 == 0;
            foreach (var r in chaseOwl.GetComponentsInChildren<Renderer>()) r.enabled = vis;
            // The lightning: a jagged line from Nyx to the owl.
            boltT = Mathf.Max(0f, boltT - dt);
            bolt.enabled = boltT > 0f;
            boltLight.intensity = boltT > 0f ? 12f * (boltT / 0.6f) : 0f;
            if (bolt.enabled)
            {
                Vector3 a = nyxView.position, b = chaseOwl.position;
                for (int i = 0; i < bolt.positionCount; i++)
                {
                    float k = i / (float)(bolt.positionCount - 1);
                    var p = Vector3.Lerp(a, b, k);
                    if (i > 0 && i < bolt.positionCount - 1) p += (Vector3)Random.insideUnitCircle * 0.6f;
                    bolt.SetPosition(i, p);
                }
                bolt.widthMultiplier = 0.28f * Mathf.Sqrt(boltT / 0.6f);
                boltLight.transform.position = Vector3.Lerp(a, b, 0.5f);
            }
            if (chaseEndT >= 0f)
            {
                chaseEndT -= dt;
                if (chaseEndT < 0.6f && !Throat) chaseOwl.position += Vector3.down * (0.6f - chaseEndT) * 4f;
                if (chaseEndT <= 0f) { chaseEndT = 99f; BossChase.EndChase(BossChase.HP, lives, moths); }
            }
        }

        void ChaseGUI(float w)
        {
            if (!OwlChase) return;
            bool tall = w < 640f;   // upright phone: below the counters, not over them
            float bw = Mathf.Min(420f, w - (tall ? 48f : 160f)), bx = (w - bw) / 2f, by = tall ? 174f : 120f;
            GUI.Label(new Rect(bx, by - 24, bw, 22), ChaseName.ToUpperInvariant(), center);
            var prev = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.6f);
            GUI.DrawTexture(new Rect(bx - 2, by - 2, bw + 4, 14), Texture2D.whiteTexture);
            float p = BossChase.HP / (float)(Throat ? OwlBoss.DrakeHP : OwlBoss.MaxHP);
            GUI.color = p > 0.25f ? new Color(1f, 0.35f, 0.05f) : new Color(1f, 0.05f, 0.05f);
            GUI.DrawTexture(new Rect(bx, by, bw * p, 10), Texture2D.whiteTexture);
            GUI.color = prev;
            GUI.Label(new Rect(bx, by + 12, bw, 22), "SHOOT  ·  RINGS STRIKE HARDER", center);
        }
    }
}
