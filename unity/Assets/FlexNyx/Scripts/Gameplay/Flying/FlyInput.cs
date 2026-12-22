using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// Side-scroll controls. Touch: tap anywhere to flap, hold to dive, FIRE button bottom right.
    /// Controller: A / Cross flaps (hold to dive), X / Square or right trigger fires.
    /// Keyboard (editor): Space flaps, F or X fires. Mouse (editor): click works like a touch.
    /// Call Poll() every rendered frame; the level reads and clears the events each sim step.
    /// </summary>
    public class FlyInput
    {
        /// <summary>Screen position (pixels, origin bottom-left) is on the FIRE button.</summary>
        public Func<Vector2, bool> IsOnFireButton = _ => false;
        /// <summary>Screen points over on-screen buttons (pause, power-up bar): a touch there neither flaps nor fires.</summary>
        public Func<Vector2, bool> IsOnUi = _ => false;

        public int FlapPresses { get; private set; }
        public bool FlapHeld { get; private set; }
        public bool FirePressed { get; private set; }
        public bool FireHeld { get; private set; }

        readonly HashSet<int> flapTouches = new HashSet<int>();
        readonly HashSet<int> stillDown = new HashSet<int>();
        const int None = int.MinValue;   // phones may hand out any number as a finger id
        int fireTouch = None;
        bool mouseFlap, mouseFire;

        public void Poll()
        {
            bool flapHeld = false, fireHeld = false;

            // Touch: every new finger flaps (as in the HTML game); the FIRE finger never flaps.
            var ts = Touchscreen.current;
            if (ts != null)
            {
                bool fireStillDown = false;
                stillDown.Clear();
                foreach (var touch in ts.touches)
                {
                    int id = touch.touchId.ReadValue();
                    if (touch.press.wasPressedThisFrame)
                    {
                        var pos = touch.position.ReadValue();
                        if (IsOnUi(pos)) { }
                        else if (fireTouch == None && IsOnFireButton(pos)) { fireTouch = id; FirePressed = true; }
                        else if (id != fireTouch) { flapTouches.Add(id); FlapPresses++; }
                    }
                    if (touch.press.isPressed)
                    {
                        if (id == fireTouch) fireStillDown = true;
                        else if (flapTouches.Contains(id)) stillDown.Add(id);
                    }
                }
                if (!fireStillDown) fireTouch = None;
                flapTouches.IntersectWith(stillDown);
                flapHeld |= flapTouches.Count > 0;
                fireHeld |= fireTouch != None;
            }

            // Mouse, for testing in the editor without a phone.
            var mouse = Mouse.current;
            if (mouse != null && ts == null)
            {
                if (mouse.leftButton.wasPressedThisFrame)
                {
                    if (IsOnUi(mouse.position.ReadValue())) { }
                    else if (IsOnFireButton(mouse.position.ReadValue())) { mouseFire = true; FirePressed = true; }
                    else { mouseFlap = true; FlapPresses++; }
                }
                if (!mouse.leftButton.isPressed) { mouseFlap = false; mouseFire = false; }
                flapHeld |= mouseFlap;
                fireHeld |= mouseFire;
            }

            var pad = Gamepad.current;
            if (pad != null)
            {
                if (pad.buttonSouth.wasPressedThisFrame) FlapPresses++;
                flapHeld |= pad.buttonSouth.isPressed;
                if (pad.buttonWest.wasPressedThisFrame || pad.rightTrigger.wasPressedThisFrame) FirePressed = true;
                fireHeld |= pad.buttonWest.isPressed || pad.rightTrigger.isPressed;
            }

            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.spaceKey.wasPressedThisFrame) FlapPresses++;
                flapHeld |= kb.spaceKey.isPressed;
                if (kb.fKey.wasPressedThisFrame || kb.xKey.wasPressedThisFrame) FirePressed = true;
                fireHeld |= kb.fKey.isPressed || kb.xKey.isPressed;
            }

            FlapHeld = flapHeld;
            FireHeld = fireHeld;
        }

        /// <summary>Clear one-shot events after a sim step used them.</summary>
        public void ConsumeEvents()
        {
            FlapPresses = 0;
            FirePressed = false;
        }
    }
}
