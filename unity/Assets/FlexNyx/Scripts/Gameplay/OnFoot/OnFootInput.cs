using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>
    /// On-foot controls, as in index8.html: a floating joystick under the left thumb (left 45% of
    /// the screen), jump anywhere on the right (tap = hop, hold = high jump, tap again in the air =
    /// double jump), FIRE button when the skin has a weapon.
    /// Controller: left stick, A / Cross jump, X / Square or right trigger fire.
    /// Keyboard: arrows or WASD, Space jump, F fire. Mouse: left side drags the stick, right side jumps.
    /// Stick Y follows the HTML game: positive = down.
    /// </summary>
    public class OnFootInput
    {
        public OnFootTuning tuning;
        public Func<Vector2, bool> IsOnFireButton = _ => false;
        public Func<float> UiScale = () => 1f;

        /// <summary>Jump presses (true) and releases (false) in the order they happened.</summary>
        public readonly List<bool> JumpEvents = new List<bool>();
        public bool FirePressed { get; private set; }
        public bool FireHeld { get; private set; }
        public Vector2 Stick { get; private set; }

        // Touch joystick state, exposed for drawing.
        public bool StickActive => stickId >= 0 || mouseStick;
        public Vector2 StickOrigin { get; private set; }
        public Vector2 StickKnob { get; private set; }

        int stickId = -1, jumpId = -1, fireId = -1;
        bool mouseStick, mouseJump, mouseFire, padJump, keyJump;

        public void Poll()
        {
            float s = UiScale();
            Vector2 stick = Vector2.zero;
            bool fireHeld = false;

            var ts = Touchscreen.current;
            if (ts != null)
            {
                bool stickDown = false, jumpDown = false, fireDown = false;
                foreach (var touch in ts.touches)
                {
                    int id = touch.touchId.ReadValue();
                    var pos = touch.position.ReadValue();
                    if (touch.press.wasPressedThisFrame) Began(id, pos, s);
                    if (touch.press.isPressed)
                    {
                        if (id == stickId) { stickDown = true; MoveStick(pos, s); }
                        if (id == jumpId) jumpDown = true;
                        if (id == fireId) fireDown = true;
                    }
                }
                if (!stickDown) stickId = -1;
                if (!jumpDown && jumpId >= 0) { jumpId = -1; JumpEvents.Add(false); }
                if (!fireDown) fireId = -1;
                if (stickId >= 0) stick = StickValue(s);
                fireHeld |= fireId >= 0;
            }

            var mouse = Mouse.current;
            if (mouse != null && ts == null)
            {
                var pos = mouse.position.ReadValue();
                if (mouse.leftButton.wasPressedThisFrame)
                {
                    if (IsOnFireButton(pos)) { mouseFire = true; FirePressed = true; }
                    else if (pos.y > Screen.height - tuning.topDeadZone * s) { }
                    else if (pos.x < Screen.width * tuning.stickZoneFraction) { mouseStick = true; StickOrigin = pos; StickKnob = pos; }
                    else { mouseJump = true; JumpEvents.Add(true); }
                }
                if (mouse.leftButton.isPressed && mouseStick) { MoveStick(pos, s); stick = StickValue(s); }
                if (!mouse.leftButton.isPressed)
                {
                    if (mouseJump) JumpEvents.Add(false);
                    mouseStick = mouseJump = mouseFire = false;
                }
                fireHeld |= mouseFire;
            }

            var pad = Gamepad.current;
            if (pad != null)
            {
                var ls = pad.leftStick.ReadValue();
                if (ls.sqrMagnitude > stick.sqrMagnitude) stick = new Vector2(ls.x, -ls.y);
                bool a = pad.buttonSouth.isPressed;
                if (a && !padJump) JumpEvents.Add(true);
                if (!a && padJump) JumpEvents.Add(false);
                padJump = a;
                if (pad.buttonWest.wasPressedThisFrame || pad.rightTrigger.wasPressedThisFrame) FirePressed = true;
                fireHeld |= pad.buttonWest.isPressed || pad.rightTrigger.isPressed;
            }

            var kb = Keyboard.current;
            if (kb != null)
            {
                float kx = 0f, ky = 0f;
                if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) kx = 1f;
                if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) kx = -1f;
                if (kb.upArrowKey.isPressed || kb.wKey.isPressed) ky = -1f;
                if (kb.downArrowKey.isPressed || kb.sKey.isPressed) ky = 1f;
                if (kx != 0f) stick.x = kx;
                if (ky != 0f) stick.y = ky;
                bool sp = kb.spaceKey.isPressed;
                if (sp && !keyJump) JumpEvents.Add(true);
                if (!sp && keyJump) JumpEvents.Add(false);
                keyJump = sp;
                if (kb.fKey.wasPressedThisFrame) FirePressed = true;
                fireHeld |= kb.fKey.isPressed;
            }

            Stick = stick;
            FireHeld = fireHeld;
        }

        void Began(int id, Vector2 pos, float s)
        {
            if (IsOnFireButton(pos) && fireId < 0) { fireId = id; FirePressed = true; return; }
            if (pos.y > Screen.height - tuning.topDeadZone * s) return; // HUD strip at the top
            if (pos.x < Screen.width * tuning.stickZoneFraction && stickId < 0)
            {
                stickId = id; StickOrigin = pos; StickKnob = pos;
            }
            else if (jumpId < 0)
            {
                jumpId = id; JumpEvents.Add(true);
            }
        }

        void MoveStick(Vector2 pos, float s)
        {
            float r = tuning.stickRadius * s;
            var d = pos - StickOrigin;
            if (d.magnitude > r) d = d.normalized * r;
            StickKnob = StickOrigin + d;
        }

        Vector2 StickValue(float s)
        {
            float r = tuning.stickRadius * s;
            var d = (StickKnob - StickOrigin) / r;
            return new Vector2(d.x, -d.y); // screen y is up; the game's y is down
        }

        public void ConsumeEvents()
        {
            JumpEvents.Clear();
            FirePressed = false;
        }
    }
}
