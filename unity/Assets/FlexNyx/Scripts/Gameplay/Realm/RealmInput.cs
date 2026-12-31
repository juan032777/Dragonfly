using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Realm controls. Touch: joystick under the left thumb, FIRE, JUMP / BOOST and LAND / FLY on the right, drag anywhere else on the right
    /// to look around. Controller: left stick, right stick looks, RT or X fires, A jumps / boosts, Y lands / takes off, Start pauses.
    /// Keys: WASD, Q/E look, F fire, Space jump / boost, L or Enter land / fly, P pause.
    /// </summary>
    public class RealmInput
    {
        public enum Role { None, Stick, Look, Fire, Main, Action, Gun, Nyx, Swap, Pause, Beam, Talk, Rest, Ui, Frog, Bag, Item, Thing, Stop, Turbo, Scope }
        /// <summary>What a finger that lands here controls (screen pixels, from the bottom left).</summary>
        public System.Func<Vector2, Role> RoleAt = _ => Role.None;
        public System.Func<float> UiScale = () => 1f;
        public float stickRadius = 58f, lookPerPx = 0.32f, lookSpeed = 150f;

        class Finger { public Role role; public Vector2 from, now, last; public bool seen, over; }
        readonly Dictionary<int, Finger> fingers = new Dictionary<int, Finger>();
        readonly List<int> gone = new List<int>();
        const int MouseId = -99999;

        /// <summary>A controller was the last thing used: words name its buttons.</summary>
        public bool OnPad { get; private set; }
        public Vector2 Steer { get; private set; }
        public Vector2 Look { get; private set; }     // degrees this frame: x turns, y tilts
        public bool Looking { get; private set; }
        /// <summary>The Spin on a controller: D-pad left (-1) or right (1).</summary>
        public int SpinDir;
        public bool Fire { get; private set; }
        public bool FirePressed { get; private set; }
        public bool Main { get; private set; }
        public bool MainPressed { get; private set; }
        public bool ActionPressed { get; private set; }
        public bool PausePressed { get; private set; }
        public bool NyxPressed { get; private set; }
        public bool SwapPressed { get; private set; }
        /// <summary>The Tractor Beam button.</summary>
        public bool Beam { get; private set; }
        public bool BeamPressed { get; private set; }
        public bool FrogPressed { get; private set; }
        public bool BagPressed { get; private set; }
        /// <summary>The item button: how long it has been held, and the moment it is let go.</summary>
        public float ItemHeld { get; private set; }
        public bool ItemReleased { get; private set; }
        bool itemDown;
        /// <summary>STOP / GO while flying.</summary>
        public bool StopPressed { get; private set; }
        /// <summary>The Comet Rifle's scope: in and out.</summary>
        public bool ScopePressed { get; private set; }
        /// <summary>TURBO held on foot. A controller clicks the left stick instead (TurboPadPressed): on until he stands still.</summary>
        public bool Turbo { get; private set; }
        public bool TurboPadPressed { get; private set; }
        public bool TalkPressed { get; private set; }
        public bool RestPressed { get; private set; }
        /// <summary>The TALK button beside a plant or a frog.</summary>
        public bool ThingPressed { get; private set; }
        /// <summary>The gun button: how long it has been held, where the finger is, and whether it was let go this frame.</summary>
        public float GunHeld { get; private set; }
        public Vector2 GunAt { get; private set; }
        public Vector2 GunStick { get; private set; }
        public bool GunReleased { get; private set; }
        bool gunDown;
        public bool StickOn { get; private set; }
        public Vector2 StickFrom { get; private set; }
        public Vector2 StickNow { get; private set; }

        float swallow; /// <summary>For this long nothing that is pressed counts: taps left over from skipping a scene must not shoot or jump.</summary>
        public void Swallow(float seconds) { swallow = Time.unscaledTime + seconds; foreach (var f in fingers.Values) f.role = Role.None; }
        public void Poll(float dt)
        {
            SpinDir = 0; float s = UiScale(); Steer = Look = Vector2.zero; Fire = FirePressed = Main = MainPressed = ActionPressed = PausePressed = Looking = StickOn = NyxPressed = SwapPressed = GunReleased = Beam = BeamPressed = TalkPressed = RestPressed = FrogPressed = BagPressed = ItemReleased = ThingPressed = StopPressed = ScopePressed = Turbo = TurboPadPressed = false; bool item = false; bool gun = false; float real = Time.unscaledDeltaTime;
            foreach (var f in fingers.Values) f.seen = false;
            var ts = Touchscreen.current;
            if (ts != null) foreach (var t in ts.touches) { if (t.press.isPressed || t.press.wasPressedThisFrame) Touch(t.touchId.ReadValue(), t.position.ReadValue(), t.press.wasPressedThisFrame); }
            var mouse = Mouse.current; if (mouse != null && ts == null && mouse.leftButton.isPressed) Touch(MouseId, mouse.position.ReadValue(), mouse.leftButton.wasPressedThisFrame);
            gone.Clear(); foreach (var kv in fingers) if (!kv.Value.seen) gone.Add(kv.Key); foreach (var id in gone) fingers.Remove(id);
            foreach (var f in fingers.Values)
                switch (f.role)
                {
                    case Role.Stick:
                        float max = stickRadius * s; var d = f.now - f.from; if (d.magnitude > max) f.from = f.now - d.normalized * max;    // the ring follows the thumb, so turning back is instant
                        Steer = Vector2.ClampMagnitude((f.now - f.from) / max, 1f); StickOn = true; StickFrom = f.from; StickNow = f.now; break;
                    case Role.Look: Look += (f.now - f.last) / s * lookPerPx; Looking = true; break;
                    case Role.Fire: Fire = true; if ((f.now - f.from).magnitude > 14f * s) { Look += (f.now - f.last) / s * lookPerPx; Looking |= (f.now - f.last).sqrMagnitude > 0f; } break;     // sliding the thumb on FIRE looks around too
                    case Role.Gun: gun = true; GunAt = f.now; GunStick = Vector2.zero; break;
                    case Role.Main: Main = true; break;
                    case Role.Turbo: { Turbo = true; bool on = RoleAt(f.now) == Role.Main; if (on && !f.over) MainPressed = true; f.over = on; Main |= on; break; }      // the thumb slides from TURBO onto JUMP
                    case Role.Beam: Beam = true; break;
                    case Role.Item: item = true; break;
                }
            foreach (var f in fingers.Values) f.last = f.now;

            var pad = Gamepad.current;
            if (pad != null)
            {
                var l = pad.leftStick.ReadValue(); if (l.sqrMagnitude > 0.02f) Steer = l;
                var r = pad.rightStick.ReadValue(); if (r.sqrMagnitude > 0.03f) { Look += r * lookSpeed * dt; Looking = true; }
                Fire |= pad.rightTrigger.isPressed || pad.buttonWest.isPressed; FirePressed |= pad.rightTrigger.wasPressedThisFrame || pad.buttonWest.wasPressedThisFrame;
                if (pad.leftStick.ReadValue().sqrMagnitude > 0.1f || pad.rightStick.ReadValue().sqrMagnitude > 0.1f || pad.buttonSouth.isPressed || pad.buttonNorth.isPressed || pad.buttonWest.isPressed || pad.rightTrigger.isPressed || pad.startButton.isPressed) OnPad = true; if (fingers.Count > 0) OnPad = false;
                Main |= pad.buttonSouth.isPressed; MainPressed |= pad.buttonSouth.wasPressedThisFrame; ActionPressed |= pad.buttonNorth.wasPressedThisFrame; PausePressed |= pad.startButton.wasPressedThisFrame;
            }
            if (pad != null) { if (pad.rightShoulder.isPressed) { gun = true; GunAt = new Vector2(-1f, -1f); GunStick = pad.rightStick.ReadValue().sqrMagnitude > 0.2f ? pad.rightStick.ReadValue() : pad.leftStick.ReadValue(); } Beam |= pad.leftTrigger.isPressed; BeamPressed |= pad.leftTrigger.wasPressedThisFrame; NyxPressed |= pad.leftShoulder.wasPressedThisFrame; SwapPressed |= pad.dpad.up.wasPressedThisFrame; RestPressed |= pad.dpad.down.wasPressedThisFrame; if (pad.dpad.left.wasPressedThisFrame) SpinDir = -1; if (pad.dpad.right.wasPressedThisFrame) SpinDir = 1; ThingPressed |= pad.buttonEast.wasPressedThisFrame; StopPressed |= pad.buttonEast.wasPressedThisFrame; ScopePressed |= pad.rightStickButton.wasPressedThisFrame; TurboPadPressed |= pad.leftStickButton.wasPressedThisFrame; }
            var kb = Keyboard.current;
            if (kb != null)
            {
                var k = Vector2.zero; if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) k.x -= 1f; if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) k.x += 1f; if (kb.wKey.isPressed || kb.upArrowKey.isPressed) k.y += 1f; if (kb.sKey.isPressed || kb.downArrowKey.isPressed) k.y -= 1f;
                if (k != Vector2.zero) Steer = Vector2.ClampMagnitude(k, 1f);
                float q = (kb.eKey.isPressed ? 1f : 0f) - (kb.qKey.isPressed ? 1f : 0f); if (q != 0f) { Look += new Vector2(q * lookSpeed * dt, 0f); Looking = true; }
                Fire |= kb.fKey.isPressed; FirePressed |= kb.fKey.wasPressedThisFrame; Main |= kb.spaceKey.isPressed; MainPressed |= kb.spaceKey.wasPressedThisFrame;
                ActionPressed |= kb.lKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame; PausePressed |= kb.pKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame;
                if (kb.rKey.isPressed) { gun = true; GunAt = new Vector2(-1f, -1f); GunStick = k; } Beam |= kb.tabKey.isPressed; BeamPressed |= kb.tabKey.wasPressedThisFrame; NyxPressed |= kb.nKey.wasPressedThisFrame; SwapPressed |= kb.xKey.wasPressedThisFrame; ThingPressed |= kb.tKey.wasPressedThisFrame; StopPressed |= kb.vKey.wasPressedThisFrame; ScopePressed |= kb.cKey.wasPressedThisFrame; Turbo |= kb.leftShiftKey.isPressed; FrogPressed |= kb.slashKey.wasPressedThisFrame; item |= kb.semicolonKey.isPressed; RestPressed |= kb.hKey.wasPressedThisFrame && kb.shiftKey.isPressed;
            }
            if (Time.unscaledTime < swallow) { foreach (var f in fingers.Values) if (f.role != Role.Stick) f.role = Role.None; Fire = FirePressed = Main = MainPressed = ActionPressed = NyxPressed = SwapPressed = Beam = BeamPressed = TalkPressed = RestPressed = FrogPressed = BagPressed = PausePressed = ThingPressed = StopPressed = false; gun = item = false; SpinDir = 0; }
            if (gun) { GunHeld = gunDown ? GunHeld + real : 0.0001f; } else if (gunDown) GunReleased = true; else GunHeld = 0f; gunDown = gun; if (item) ItemHeld = itemDown ? ItemHeld + real : 0.0001f; else if (itemDown) ItemReleased = true; else ItemHeld = 0f; itemDown = item;
        }

        /// <summary>The test bot plays with the same controls as a person.</summary>
        public void Drive(Vector2 steer, Vector2 look, bool fire, bool main, bool mainPress, bool action, bool nyx) { Steer = Vector2.ClampMagnitude(steer, 1f); Look = look; Looking = look != Vector2.zero; Fire = fire; FirePressed = fire; Main = main || mainPress; MainPressed = mainPress; ActionPressed = action; NyxPressed = nyx; }
        bool droveItem; public void DriveItem(bool held) { ItemReleased = droveItem && !held; ItemHeld = held ? ItemHeld + Time.unscaledDeltaTime : 0f; droveItem = held; }
        public void DriveTurbo() { Turbo = true; }
        public void DriveStop() { StopPressed = true; }
        public void DriveBeam(bool held, bool press) { Beam = held; BeamPressed = press; }

        void Touch(int id, Vector2 at, bool began)
        {
            if (began || !fingers.TryGetValue(id, out var f))
            {
                if (!began) return;
                fingers[id] = f = new Finger { role = RoleAt(at), from = at, now = at, last = at };
                if (f.role == Role.Bag) BagPressed = true; else if (f.role == Role.Frog) FrogPressed = true; else if (f.role == Role.Fire) FirePressed = true; else if (f.role == Role.Main) MainPressed = true; else if (f.role == Role.Action) ActionPressed = true; else if (f.role == Role.Nyx) NyxPressed = true; else if (f.role == Role.Swap) SwapPressed = true; else if (f.role == Role.Pause) PausePressed = true; else if (f.role == Role.Beam) BeamPressed = true; else if (f.role == Role.Talk) TalkPressed = true; else if (f.role == Role.Rest) RestPressed = true; else if (f.role == Role.Thing) ThingPressed = true; else if (f.role == Role.Stop) StopPressed = true; else if (f.role == Role.Scope) ScopePressed = true;
            }
            f.now = at; f.seen = true;
        }
    }
}
