using System.Collections.Generic;
using FlexNyx.Data;
using UnityEngine;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// The boss level on top of the side-scroll flight: The Great Owl (OwlBoss) with her Blender model
    /// (Art/Environments/GreatOwl), flapping wings, feathers, warning glow, red eyes when enraged, hit flashes,
    /// a health bar and the victory. Editor: O switches the test scene between Ancient Forest and the boss.
    /// </summary>
    public partial class FlyingTestLevel
    {
        static bool testBoss;
        OwlBoss boss;
        PropSet owlArt;
        Transform owlRoot, owlBody, wingL, wingR, featherRoot;
        Renderer owlGlow, owlShield; Heartglow heart;
        readonly List<Material> owlEyes = new List<Material>();
        readonly List<Renderer> owlRenderers = new List<Renderer>();
        float bossBanner, shieldFlash;
        bool bossCleared;

        bool chaseDone;
        bool IsBoss => testBoss || (level != null && (!string.IsNullOrEmpty(level.bossType) || level.id == "boss_owl")) || Drake;
        static readonly Color OwlEye = new Color(1f, 0.67f, 0f), OwlEyeRage = new Color(1f, 0.13f, 0f);
        float OwlScale => Drake ? 0.72f : 0.6f;

        void StartBoss()
        {
            if (DrakeRestartInLair()) return;
            boss?.ClearAll();
            boss = null; bossCleared = false; bossBanner = 0f;
            if (owlRoot != null) owlRoot.gameObject.SetActive(false);
            if (!IsBoss) return;
            rules.Boss = true;
            boss = new OwlBoss(gameW, gameH, System.Environment.TickCount, Drake);
            boss.Removed += v => { if (v != null) Destroy(v.gameObject); };
            boss.Toast += Toast;
            boss.Announce += () => { bossBanner = 3f; fx.Play("Thunder", 0.6f, 0f); };
            boss.Arrived += () => { shake = 0.4f; fx.Play("Boom", 0.9f, 0f); };
            boss.Enraged += () => { shake = 0.45f; fx.Play("Thunder", 0.9f, 0f); fx.Burst(OwlPos(-0.4f), new Color(1f, 0.3f, 0.1f), 30, 3.5f, 0.16f, 0.7f); };
            boss.ChargeStart += () => fx.Play("Whoosh", 0.9f, 0.05f);
            boss.BreathWarned += () => { fx.Play("Whoosh", 0.7f, 0f); Toast("🔥 FIRE BREATH! Get out of the line!"); };
            boss.BreathStarted += () => fx.Play("Boom", 0.8f, 0.05f);
            boss.Volley += () => fx.Play("Whoosh", 0.5f, 0.15f);
            boss.Struck += (x, y) =>
            {
                shake = Mathf.Max(shake, 0.12f);
                fx.Play("Crack", 0.8f, 0.1f, 0.05f);
                fx.Burst(ToWorld(x, y, -0.6f), new Color(1f, 0.85f, 0.5f), 10, 2.6f, 0.12f, 0.4f);
                pops.Add(new Pop { world = ToWorld(x, y - 70f, -0.6f), text = "HIT!", golden = true });
            };
            boss.Shielded += (x, y) =>
            {
                shieldFlash = 0.6f;
                fx.Play("Armor", 0.6f, 0.05f);
                pops.Add(new Pop { world = ToWorld(boss.X, boss.Y - 80f, -0.6f), text = "SHIELDED", golden = false });
            };
            boss.Blocked += (x, y, bonus) =>
            {
                fx.Play("Pop", 0.7f, 0.1f, 0.04f);
                fx.Burst(ToWorld(x, y, -0.4f), new Color(1f, 0.85f, 0.6f), 8, 2f, 0.1f, 0.35f);
                if (bonus) rules.AddMoths(1);
                pops.Add(new Pop { world = ToWorld(x, y, -0.5f), text = bonus ? "BLOCKED +1" : "BLOCKED", golden = bonus });
            };
            boss.Died += () =>
            {
                shake = 0.6f;
                fx.StopMusic(1f);
                fx.Play("Shatter", 1f, 0f);
                Toast(Drake ? "THE DRAKE FALLS!" : "The Great Owl has fallen!");
            };
            BuildOwl();
            owlRoot.gameObject.SetActive(true);
            chaseDone = false;
            if (BossChase.Returning)
            {
                // Back from the 3D chase: she bursts out of the tree with what health she has left.
                BossChase.Returning = false; chaseDone = true;
                boss.Entry = 0; boss.X = gameW * 0.72f; boss.Y = gameH * 0.38f;
                boss.HP = Mathf.Max(1, BossChase.HP); boss.Phase = 2;   // already enraged
                rules.Restore(BossChase.Lives, BossChase.Moths);
                readyFrames = 30;
                if (BossChase.HP <= 0) { boss.Hit(); Toast("The light strike brings her down!"); }
                else Toast(Drake ? "Out of the crater! Finish the Drake!" : "The Owl bursts out of the tree! Finish her!");
                return;
            }
            if (Drake)
            {
                // The flying phase always starts at 70%: the on-foot phase took the rest. Dying here or in the chase restarts from here.
                boss.HP = Mathf.RoundToInt(boss.Full * FlexNyx.Gameplay.OnFoot.DrakeGround.EndFraction);
                if (BossChase.FromFoot) { BossChase.FromFoot = false; rules.Restore(BossChase.Lives, BossChase.Moths); readyFrames = 45; Toast("Nyx caught you! Now take him on in the air!"); return; }
            }
            Toast(Drake ? "The Inferno Drake rises..." : "The Great Owl approaches...");
        }

        Vector3 OwlPos(float z = 0f) => ToWorld(boss.X, boss.Y, z);

        void BuildOwl()
        {
            if (owlRoot != null) return;
            owlArt = PropSet.Load(Drake ? "infernodrake" : "greatowl");
            owlRoot = new GameObject(BossName).transform;
            owlRoot.SetParent(transform, false);
            owlBody = OwlModel(Drake ? "InfernoDrake" : "GreatOwl", owlRoot);
            if (owlBody == null)
            {
                owlBody = Prim(PrimitiveType.Sphere, owlRoot, Mat(new Color(0.36f, 0.25f, 0.1f)));
                owlBody.localScale = new Vector3(1.1f, 1.4f, 1f);
            }
            // Wings hinge at the shoulders, just behind the body; the left one is the right one mirrored.
            wingR = new GameObject("Wing R").transform; wingR.SetParent(owlRoot, false); wingR.localPosition = new Vector3(0.45f, 0.35f, 0.15f) * OwlScale;
            wingL = new GameObject("Wing L").transform; wingL.SetParent(owlRoot, false); wingL.localPosition = new Vector3(-0.45f, 0.35f, 0.15f) * OwlScale;
            var mr = OwlModel(Drake ? "DrakeWing" : "OwlWing", wingR); var ml = OwlModel(Drake ? "DrakeWing" : "OwlWing", wingL);
            float ws = Drake ? OwlScale : OwlScale * 1.5f;   // a big wingspan, so she reads as a giant next to Nyx
            if (mr != null) mr.localScale = new Vector3(-ws, ws, ws);   // Blender +X imports as Unity -X: flip for the right wing
            if (ml != null) ml.localScale = Vector3.one * ws;
            if (owlBody != null && owlBody.childCount > 0) owlBody.localScale = Vector3.one * OwlScale;
            owlGlow = fx.Glow(owlRoot, new Color(1f, 0.7f, 0.2f), 3.2f);
            owlShield = fx.Glow(owlRoot, new Color(1f, 0.85f, 0.45f), 2.4f);
            owlRenderers.AddRange(owlRoot.GetComponentsInChildren<Renderer>());
            owlRenderers.Remove(owlGlow); owlRenderers.Remove(owlShield); if (!Drake) heart = Heartglow.Make(owlRoot, new Vector3(0f, -0.55f, -0.8f) * OwlScale, 0.30f * OwlScale, 0, 1f, 1f, 0.4f * OwlScale);      // the Earth Heartglow she holds
            if (Drake) FitDrake();
            foreach (var r in owlRenderers)
                foreach (var m in r.materials)
                    if (m.name.ToLowerInvariant().Contains("eye")) owlEyes.Add(m);
            featherRoot = new GameObject("Feathers").transform; featherRoot.SetParent(transform, false);
        }

        Transform OwlModel(string name, Transform parent)
        {
            var prefab = owlArt != null ? owlArt.Get(name) : null;
            if (prefab == null) return null;
            var holder = new GameObject(name).transform;
            holder.SetParent(parent, false);
            var go = Instantiate(prefab, holder);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = prefab.transform.localRotation;
            go.transform.localScale = prefab.transform.localScale;
            foreach (var r in go.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return holder;
        }

        /// <summary>Each flap may strike her (HTML: tap near the boss).</summary>
        void BossTap()
        {
            if (boss == null || phase != Phase.Playing) return;
            boss.Tap(NyxX, nyx.Y);
        }

        void StepBoss()
        {
            if (boss == null) return;
#if UNITY_EDITOR
            var kb = UnityEngine.InputSystem.Keyboard.current;   // hold K: about three hits a second, to test the enrage and the ending
            if (kb != null && kb.kKey.isPressed && Time.frameCount % 20 == 0 && boss.Entry == 0) boss.Hit();
#endif
            string hit = boss.Step(NyxX, nyx.Y, rules.Infinite, fire.Shots);
            if (hit != null) rules.TryHurt(hit);   // no-damage mode is handled inside the rules
            // 30% health: she flees into the giant tree and the 3D chase takes over (once per fight).
            if (boss.ChaseReady && !chaseDone && !boss.Defeated && !rules.Dead)
            {
                chaseDone = true;
                BossChase.StartChase(boss.HP, rules.Lives, rules.RunMoths, testBoss, Drake);
                return;
            }
            if (boss.Done && !bossCleared) { bossCleared = true; Finish(); }
        }

        void SyncBoss()
        {
            if (boss == null) return;
            float now = Time.time;
            shieldFlash = Mathf.Max(0f, shieldFlash - Time.deltaTime);
            bossBanner = Mathf.Max(0f, bossBanner - Time.deltaTime);
            owlRoot.position = OwlPos(0.2f) + (Drake ? Vector3.down * 0.3f : Vector3.zero);
            // Face Nyx (left) a little; lean into a lunge; tumble away when defeated.
            float lean = boss.Charging ? (Drake ? 16f : -18f) : Mathf.Sin(now * 1.3f) * 4f;
            if (boss.Defeated)
            {
                float d = boss.DeathTimer / (float)OwlBoss.DeathFrames;
                owlRoot.rotation = Quaternion.Euler(0f, 30f, lean + d * 200f);
                owlRoot.localScale = Vector3.one * Mathf.Lerp(1f, 0.2f, d * d);
                if (Random.value < 0.4f) fx.Burst(owlRoot.position, Random.value < 0.5f ? new Color(1f, 0.55f, 0f) : new Color(1f, 0.93f, 0.27f), 2, 2f, 0.12f, 0.6f);
                if (boss.DeathTimer >= OwlBoss.DeathFrames) owlRoot.gameObject.SetActive(false);
            }
            else
            {
                owlRoot.rotation = Quaternion.Euler(0f, Drake ? 8f : 25f, lean);
                owlRoot.localScale = Vector3.one;
            }
            // Big slow wingbeats, faster when lunging or enraged.
            float rate = boss.Charging ? 14f : boss.Phase >= 2 ? 8f : 5.5f;
            float flap = Mathf.Sin(now * rate) * 38f - 8f;
            wingR.localRotation = Quaternion.Euler(0f, 0f, flap);
            wingL.localRotation = Quaternion.Euler(0f, 0f, -flap);
            // Hit flash: flicker; eyes burn red once enraged.
            bool vis = boss.Hurt == 0 || (boss.Hurt / 3) % 2 == 0 || boss.Defeated;
            foreach (var r in owlRenderers) if (r != null) r.enabled = vis;
            var eye = boss.Phase >= 2 ? OwlEyeRage : OwlEye;
            foreach (var m in owlEyes) { m.SetColor("_BaseColor", eye); m.SetColor("_EmissionColor", eye * 2.5f); }
            // Warning glow before a volley grows and brightens; the shield shows when shots bounce.
            float tel = boss.Telegraph > 0 ? 1f - boss.Telegraph / (float)OwlBoss.TelegraphFrames : 0f;
            owlGlow.transform.localScale = Vector3.one * (1.5f + tel * 2.2f + (boss.Charging ? 1f : 0f));
            LevelFx.SetGlow(owlGlow, (boss.Phase >= 2 ? new Color(1f, 0.25f, 0.1f) : new Color(1f, 0.7f, 0.2f)) * (0.15f + tel * 0.9f + (boss.Hurt > 0 ? 0.4f : 0f)));
            owlGlow.enabled = !boss.Defeated; if (heart != null) heart.gameObject.SetActive(!boss.Defeated);
            LevelFx.SetGlow(owlShield, new Color(1f, 0.85f, 0.45f) * (shieldFlash * 0.8f));
            owlShield.enabled = shieldFlash > 0.01f;

            if (Drake) SyncBreath();
            foreach (var f in boss.feathers)
            {
                if (f.view == null)
                {
                    f.view = OwlModel(Drake ? "DrakeFireball" : "OwlFeather", featherRoot);
                    if (f.view == null) { f.view = Prim(PrimitiveType.Capsule, featherRoot, Mat(new Color(0.85f, 0.7f, 0.45f))); f.view.localScale = new Vector3(0.06f, 0.18f, 0.06f); }
                    else f.view.GetChild(0).localScale = Vector3.one * (Drake ? 0.42f : 0.22f);
                    fx.Glow(f.view, new Color(1f, 0.6f, 0.25f) * 0.5f, 0.5f);
                }
                f.view.position = ToWorld(f.x, f.y, -0.2f);
                // Point along the flight, spinning a little like the HTML feather.
                float a = Mathf.Atan2(-f.vy, f.vx) * Mathf.Rad2Deg;
                f.view.rotation = Quaternion.Euler(0f, 0f, a + 180f + Mathf.Sin(f.ang) * 20f);
            }
        }

        void BossGUI(float w)
        {
            if (boss == null) return;
            if (boss.Entry == 0 || boss.Defeated)
            {
                float bw = Mathf.Min(420f, w - 160f), bx = (w - bw) / 2f, by = 104f;
                GUI.Label(new Rect(bx, by - 24, bw, 22), BossName.ToUpperInvariant(), hint);
                var prev = GUI.color;
                GUI.color = new Color(0f, 0f, 0f, 0.6f);
                GUI.DrawTexture(new Rect(bx - 2, by - 2, bw + 4, 14), Texture2D.whiteTexture);
                float p = boss.HPFraction;
                GUI.color = p > 0.5f ? new Color(1f, 0.6f, 0.1f) : p > 0.25f ? new Color(1f, 0.35f, 0.05f) : new Color(1f, 0.05f, 0.05f);
                GUI.DrawTexture(new Rect(bx, by, bw * p, 10), Texture2D.whiteTexture);
                GUI.color = prev;
                GUI.Label(new Rect(bx, by + 12, bw, 20), $"<size=12>TAP NEAR {(Drake ? "THE DRAKE" : "THE OWL")} TO ATTACK</size>", hint);
            }
            if (bossBanner > 0f)
            {
                var c = GUI.color; GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(bossBanner));
                GUI.Label(new Rect(0, RefScreenHeight * 0.3f, w, 60), $"<color=#ffcf6a>{BossName.ToUpperInvariant()}</color>", big);
                GUI.color = c;
            }
        }

        /// <summary>
        /// After the boss falls, the first tap on Level Clear plays her "after" story once (The Forest Wakes), then
        /// goes back to the hub (or to this test scene when it was opened directly).
        /// </summary>
        // The boss level's own story (after_e7); the editor boss test runs on the e1 scene, so it uses The Great Owl's.
        string AfterId => "after_" + (level != null && !string.IsNullOrEmpty(level.bossType) ? level.id : "e7");
        bool AfterStoryWaiting => !Drake && boss != null && boss.Defeated && StoryFlow.ShouldPlay(AfterId);

        bool AfterStory()
        {
            if (boss == null || !boss.Defeated || Drake) return false;   // the Drake's after-scene waits for the updated story text
            string after = AfterId;
            if (!StoryFlow.ShouldPlay(after)) return false;
            bool fromHub = HubSession.FromHub;
            if (fromHub) HubSession.LeaveLevel();   // keeps the hub's return spot and the new-clear note
            StoryFlow.Play(after, fromHub ? HubSession.HubScene : WebPilot.Active ? WebPilot.MenuScene : BossChase.FlyingScene);
            return true;
        }

#if UNITY_EDITOR
        /// <summary>Autopilot for the boss: hover near the middle, dodge feathers, and fly in to strike during lunges.</summary>
        void AutoBoss()
        {
            float x = NyxX, target = gameH * 0.45f;
            bool strike = boss.Charging || (boss.Entry == 0 && Mathf.Abs(boss.X - x) < OwlBoss.TapRange * 0.9f);
            if (strike) target = boss.Y + 30f;
            foreach (var f in boss.feathers)
                if (f.x > x - 30f && f.x < x + 160f && Mathf.Abs(f.y - nyx.Y) < 40f) target = f.y > nyx.Y ? f.y - 80f : f.y + 80f;
            if (boss.Breathing) target = boss.MouthY + (nyx.Y < boss.MouthY && boss.MouthY > 200f ? -110f : 110f);
            target = Mathf.Clamp(target, 80f, gameH - 90f);
            if (autoCool > 0) autoCool--;
            if (nyx.Y > target + 6f && nyx.VY > -3f && autoCool == 0) { if (nyx.Press()) BossTap(); autoCool = 6; }
            else if (strike && autoCool == 0 && Mathf.Abs(nyx.Y - target) < 40f && nyx.VY > 1f) { if (nyx.Press()) BossTap(); autoCool = 6; }
            if (nyx.Holding) nyx.Release();
            foreach (var f in boss.feathers) if (f.x > x && Mathf.Abs(f.y - (nyx.Y - 8f)) < 30f) { fire.TryFire(NyxX, nyx.Y); break; }
        }
#endif
    }
}
