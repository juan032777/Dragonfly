using UnityEngine;
using UnityEngine.InputSystem;

namespace FlexNyx.Gameplay.Flight3D
{
    /// <summary>
    /// 3D steering, as in index8.html: touch and drag anywhere; Nyx's offset from the tunnel path
    /// follows your finger's movement and stays put when you let go (a floating joystick).
    /// Controller left stick / arrow keys nudge the offset instead (not in the HTML game).
    /// FIRE button bottom right (hold for rapid fire, it overheats); controller X / right trigger, keys F or X.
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
        int fireId = -1;
        bool mouseFire;

        public bool Dragging { get; private set; }
        public Vector2 DragOrigin { get; private set; }
        public Vector2 DragNow { get; private set; }
        public bool AnyPress { get; private set; }

        int touchId = -1;
        bool mouseDrag;
        float startOX, startOY;

        public void Poll(float dt)
        {
            AnyPress = false;
            bool fireHeld = false;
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
                        else if (touchId < 0 && !IsOnButton(pos)) Begin(id, pos);
                    }
                    if (touch.press.isPressed && id == touchId) { still = true; Move(pos); }
                    if (touch.press.isPressed && id == fireId) fireStill = true;
                }
                if (!still) { touchId = -1; Dragging = false; }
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
                    else if (!IsOnButton(pos)) { mouseDrag = true; Begin(-9, pos); }
                }
                if (mouse.leftButton.isPressed && mouseDrag) Move(pos);
                if (!mouse.leftButton.isPressed) { mouseDrag = false; mouseFire = false; if (touchId == -9) { touchId = -1; Dragging = false; } }
                fireHeld |= mouseFire;
            }

            // Controller / keyboard: nudge the offset (y down, like the HTML game).
            Vector2 stick = Vector2.zero;
            var pad = Gamepad.current;
            if (pad != null)
            {
                stick = pad.leftStick.ReadValue();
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
            FireHeld = fireHeld;
            if (!Dragging && stick.sqrMagnitude > 0.02f)
                sim.SetOffset(sim.OX + stick.x * tuning.stickSteerSpeed * dt, sim.OY - stick.y * tuning.stickSteerSpeed * dt);
        }

        /// <summary>Clear one-shot events after a sim step used them.</summary>
        public void ConsumeEvents() { FirePressed = false; }

        void Begin(int id, Vector2 pos)
        {
            touchId = id; Dragging = true;
            DragOrigin = pos; DragNow = pos;
            startOX = sim.OX; startOY = sim.OY;
        }

        void Move(Vector2 pos)
        {
            DragNow = pos;
            float s = UiScale();
            float screenW = Screen.width / s;                 // width in HTML pixels
            float k = tuning.dragGain / (screenW * 0.85f);
            float dx = (pos.x - DragOrigin.x) / s;
            float dy = -(pos.y - DragOrigin.y) / s;            // screen y is up; the game's y is down
            sim.SetOffset(startOX + dx * k, startOY + dy * k * tuning.dragYScale);
        }
    }
}
