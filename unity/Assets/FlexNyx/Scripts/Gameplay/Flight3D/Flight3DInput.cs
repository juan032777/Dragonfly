using UnityEngine;
using UnityEngine.InputSystem;

namespace FlexNyx.Gameplay.Flight3D
{
    /// <summary>
    /// 3D controls (P, Dec 22): a visible joystick on the left steers Nyx, FIRE at the bottom right (hold for rapid fire, it
    /// overheats). The further the stick is pushed the faster she moves across; let go and she holds her place, the same as a
    /// controller's left stick. A thumb that lands elsewhere on the left side brings the joystick to it.
    /// Controller: left stick, X / Square or right trigger. Keyboard (editor): arrows or WASD, F or X.
    /// </summary>
    public class Flight3DInput
    {
        public Flight3DTuning tuning;
        public NyxFlight3D sim;
        public System.Func<float> UiScale = () => 1f;
        public System.Func<Vector2, bool> IsOnButton = _ => false;
        public System.Func<Vector2, bool> IsOnFireButton = _ => false;
        public bool FirePressed { get; private set; }
        public bool FireHeld { get; private set; }
        public bool AnyPress { get; private set; }

        /// <summary>Where the joystick is pushed, -1..1, y up. Follows a controller or the keyboard too.</summary>
        public Vector2 Stick { get; private set; }
        public bool StickHeld => stickId >= 0 || mouseStick;
        /// <summary>The joystick's centre in screen pixels.</summary>
        public Vector2 StickOrigin => StickHeld ? origin : Home;

        Vector2 Home => new Vector2(tuning.stickLeft, tuning.stickBottom) * UiScale();
        Vector2 origin, touchStick;
        int stickId = -1, fireId = -1;
        bool mouseStick, mouseFire;

        public void Poll(float dt)
        {
            AnyPress = false;
            bool fireHeld = false;
            touchStick = Vector2.zero;
            var ts = Touchscreen.current;
            if (ts != null)
            {
                bool still = false, fireStill = false;
                foreach (var touch in ts.touches)
                {
                    int id = touch.touchId.ReadValue();
                    var pos = touch.position.ReadValue();
                    if (touch.press.wasPressedThisFrame)
                    {
                        AnyPress = true;
                        if (fireId < 0 && IsOnFireButton(pos)) { fireId = id; FirePressed = true; }
                        else if (stickId < 0 && InStickZone(pos)) { stickId = id; Grab(pos); }
                    }
                    if (!touch.press.isPressed) continue;
                    if (id == stickId) { still = true; Push(pos); }
                    if (id == fireId) fireStill = true;
                }
                if (!still) stickId = -1;
                if (!fireStill) fireId = -1;
                fireHeld |= fireId >= 0;
            }

            var mouse = Mouse.current;
            if (mouse != null && ts == null)
            {
                var pos = mouse.position.ReadValue();
                if (mouse.leftButton.wasPressedThisFrame)
                {
                    AnyPress = true;
                    if (IsOnFireButton(pos)) { mouseFire = true; FirePressed = true; }
                    else if (InStickZone(pos)) { mouseStick = true; Grab(pos); }
                }
                if (!mouse.leftButton.isPressed) mouseStick = mouseFire = false;
                if (mouseStick) Push(pos);
                fireHeld |= mouseFire;
            }

            Vector2 stick = touchStick;
            var pad = Gamepad.current;
            if (pad != null)
            {
                if (!StickHeld) stick = pad.leftStick.ReadValue();
                if (pad.buttonSouth.wasPressedThisFrame) AnyPress = true;
                if (pad.buttonWest.wasPressedThisFrame || pad.rightTrigger.wasPressedThisFrame) FirePressed = true;
                fireHeld |= pad.buttonWest.isPressed || pad.rightTrigger.isPressed;
            }
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) stick.x = 1f;
                if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) stick.x = -1f;
                if (kb.upArrowKey.isPressed || kb.wKey.isPressed) stick.y = 1f;
                if (kb.downArrowKey.isPressed || kb.sKey.isPressed) stick.y = -1f;
                if (kb.spaceKey.wasPressedThisFrame) AnyPress = true;
                if (kb.fKey.wasPressedThisFrame || kb.xKey.wasPressedThisFrame) FirePressed = true;
                fireHeld |= kb.fKey.isPressed || kb.xKey.isPressed;
            }
            Stick = Vector2.ClampMagnitude(stick, 1f);
            FireHeld = fireHeld;
            float m = Stick.magnitude;
            if (m <= tuning.stickDeadzone) return;
            // Gentle near the middle for lining up a ring, full speed at the edge. The game's y is down.
            float k = Mathf.Pow((m - tuning.stickDeadzone) / (1f - tuning.stickDeadzone), 1.3f) * tuning.stickSteerSpeed * dt / m;
            sim.SetOffset(sim.OX + Stick.x * k, sim.OY - Stick.y * k);
        }

        /// <summary>Clear one-shot events after a sim step used them.</summary>
        public void ConsumeEvents() { FirePressed = false; }

        bool InStickZone(Vector2 pos) => !IsOnButton(pos) && pos.x < Screen.width * tuning.stickZoneFraction && pos.y < Screen.height - 130f * UiScale();

        void Grab(Vector2 pos)
        {
            // On the drawn joystick the push counts from its centre; elsewhere the joystick comes to the thumb.
            origin = Vector2.Distance(pos, Home) < tuning.stickRadius * 1.3f * UiScale() ? Home : pos;
        }

        void Push(Vector2 pos) => touchStick = Vector2.ClampMagnitude((pos - origin) / (tuning.stickRadius * UiScale()), 1f);
    }
}
