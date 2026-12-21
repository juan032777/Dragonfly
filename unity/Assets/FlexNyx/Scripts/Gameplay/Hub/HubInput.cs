using UnityEngine;
using UnityEngine.InputSystem;

namespace FlexNyx.Gameplay.Hub
{
    /// <summary>
    /// Hub controls. Touch: a floating joystick on the left half (up = climb), drag on the right half to look
    /// around, hold BOOST (bottom right). Controller: left stick fly, right stick look, right trigger boost.
    /// Keys: WASD / arrows fly, Shift boost, Q/E look. Mouse: same as touch.
    /// </summary>
    public class HubInput
    {
        public HubTuning tuning;
        public System.Func<float> UiScale = () => 1f;
        public System.Func<Vector2, bool> IsOnBoostButton = _ => false;   // BOOST in flight, JUMP on foot
        public System.Func<Vector2, bool> IsOnActionButton = _ => false;  // LAND / FLY
        public System.Func<Vector2, bool> IsOnButton = _ => false;

        public Vector2 Steer { get; private set; }
        public float LookDelta { get; private set; }  // degrees to turn the camera this frame
        public bool Looking { get; private set; }
        public bool Boost { get; private set; }        // held: BOOST button, Shift, right trigger
        public bool JumpPressed { get; private set; }  // tapped: BOOST/JUMP button, Space, controller A
        public bool ActionPressed { get; private set; } // tapped: LAND/FLY button, L or Enter, controller Y

        // For drawing the stick.
        public bool StickActive => stickId != NoId;
        public Vector2 StickOrigin { get; private set; }
        public Vector2 StickNow { get; private set; }

        const int NoId = int.MinValue, MouseId = -9;
        int stickId = NoId, lookId = NoId, boostId = NoId;
        Vector2 lookLast;

        public void Poll(float dt)
        {
            float s = UiScale();
            Vector2 steer = Vector2.zero;
            float look = 0f;
            JumpPressed = false;
            ActionPressed = false;
            bool boost = false, stillStick = false, stillLook = false, stillBoost = false;

            var ts = Touchscreen.current;
            if (ts != null)
            {
                foreach (var touch in ts.touches)
                {
                    if (!touch.press.isPressed && !touch.press.wasPressedThisFrame) continue;
                    int id = touch.touchId.ReadValue();
                    Press(id, touch.position.ReadValue(), touch.press.wasPressedThisFrame,
                          ref stillStick, ref stillLook, ref stillBoost, ref look, s);
                }
            }
            var mouse = Mouse.current;
            if (mouse != null && ts == null && mouse.leftButton.isPressed)
                Press(MouseId, mouse.position.ReadValue(), mouse.leftButton.wasPressedThisFrame,
                      ref stillStick, ref stillLook, ref stillBoost, ref look, s);
            if (!stillStick) stickId = NoId;
            if (!stillLook) lookId = NoId;
            if (!stillBoost) boostId = NoId;

            if (StickActive)
            {
                Vector2 d = (StickNow - StickOrigin) / (tuning.stickRadius * s);
                steer = Vector2.ClampMagnitude(d, 1f);
            }
            boost = boostId != NoId;
            bool looking = lookId != NoId;

            var pad = Gamepad.current;
            if (pad != null)
            {
                Vector2 ls = pad.leftStick.ReadValue();
                if (ls.sqrMagnitude > 0.02f) steer = ls;
                float rx = pad.rightStick.ReadValue().x;
                if (Mathf.Abs(rx) > 0.15f) { look += rx * tuning.camLookSpeed * dt; looking = true; }
                boost |= pad.rightTrigger.isPressed || pad.buttonEast.isPressed;
                if (pad.buttonSouth.wasPressedThisFrame) JumpPressed = true;
                if (pad.buttonNorth.wasPressedThisFrame) ActionPressed = true;
            }
            var kb = Keyboard.current;
            if (kb != null)
            {
                Vector2 k = Vector2.zero;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) k.x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) k.x += 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) k.y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) k.y -= 1f;
                if (k != Vector2.zero) steer = k;
                if (kb.qKey.isPressed) { look -= tuning.camLookSpeed * dt; looking = true; }
                if (kb.eKey.isPressed) { look += tuning.camLookSpeed * dt; looking = true; }
                boost |= kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
                if (kb.spaceKey.wasPressedThisFrame) JumpPressed = true;
                if (kb.lKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame) ActionPressed = true;
            }

            Steer = steer;
            LookDelta = look;
            Looking = looking;
            Boost = boost;
        }

        void Press(int id, Vector2 pos, bool began, ref bool stillStick, ref bool stillLook, ref bool stillBoost, ref float look, float s)
        {
            if (began)
            {
                if (boostId == NoId && IsOnBoostButton(pos)) { boostId = id; JumpPressed = true; }
                else if (IsOnActionButton(pos)) { ActionPressed = true; }
                else if (IsOnButton(pos)) { }
                else if (stickId == NoId && pos.x < Screen.width * 0.5f) { stickId = id; StickOrigin = pos; StickNow = pos; }
                else if (lookId == NoId && pos.x >= Screen.width * 0.5f) { lookId = id; lookLast = pos; }
            }
            if (id == stickId)
            {
                stillStick = true;
                StickNow = pos;
                // Floating stick: the origin follows the finger past the rim, so reversing is instant.
                float max = tuning.stickRadius * s;
                Vector2 d = pos - StickOrigin;
                if (d.magnitude > max) StickOrigin = pos - d.normalized * max;
            }
            if (id == lookId)
            {
                stillLook = true;
                look += (pos.x - lookLast.x) / s * tuning.lookDragDegreesPerPx;
                lookLast = pos;
            }
            if (id == boostId) stillBoost = true;
        }
    }
}
