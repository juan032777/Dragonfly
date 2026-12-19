using UnityEngine;
using UnityEngine.InputSystem;

namespace FlexNyx.Gameplay.Flight3D
{
    /// <summary>
    /// 3D steering, as in index8.html: touch and drag anywhere; Nyx's offset from the tunnel path
    /// follows your finger's movement and stays put when you let go (a floating joystick).
    /// Controller left stick / arrow keys nudge the offset instead (not in the HTML game).
    /// </summary>
    public class Flight3DInput
    {
        public Flight3DTuning tuning;
        public NyxFlight3D sim;
        public System.Func<float> UiScale = () => 1f;
        public System.Func<Vector2, bool> IsOnButton = _ => false;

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
            var ts = Touchscreen.current;
            if (ts != null)
            {
                bool still = false;
                foreach (var touch in ts.touches)
                {
                    int id = touch.touchId.ReadValue();
                    var pos = touch.position.ReadValue();
                    if (touch.press.wasPressedThisFrame)
                    {
                        AnyPress = true;
                        if (touchId < 0 && !IsOnButton(pos)) Begin(id, pos);
                    }
                    if (touch.press.isPressed && id == touchId) { still = true; Move(pos); }
                }
                if (!still) { touchId = -1; Dragging = false; }
            }

            var mouse = Mouse.current;
            if (mouse != null && ts == null)
            {
                var pos = mouse.position.ReadValue();
                if (mouse.leftButton.wasPressedThisFrame)
                {
                    AnyPress = true;
                    if (!IsOnButton(pos)) { mouseDrag = true; Begin(-9, pos); }
                }
                if (mouse.leftButton.isPressed && mouseDrag) Move(pos);
                if (!mouse.leftButton.isPressed) { mouseDrag = false; if (touchId == -9) { touchId = -1; Dragging = false; } }
            }

            // Controller / keyboard: nudge the offset (y down, like the HTML game).
            Vector2 stick = Vector2.zero;
            var pad = Gamepad.current;
            if (pad != null)
            {
                stick = pad.leftStick.ReadValue();
                if (pad.buttonSouth.wasPressedThisFrame) AnyPress = true;
            }
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) stick.x = 1f;
                if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) stick.x = -1f;
                if (kb.upArrowKey.isPressed || kb.wKey.isPressed) stick.y = 1f;
                if (kb.downArrowKey.isPressed || kb.sKey.isPressed) stick.y = -1f;
                if (kb.spaceKey.wasPressedThisFrame) AnyPress = true;
            }
            if (!Dragging && stick.sqrMagnitude > 0.02f)
                sim.SetOffset(sim.OX + stick.x * tuning.stickSteerSpeed * dt, sim.OY - stick.y * tuning.stickSteerSpeed * dt);
        }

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
