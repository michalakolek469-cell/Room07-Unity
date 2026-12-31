// SPDX-License-Identifier: MIT
using UnityEngine;
using UnityEngine.InputSystem;

namespace Room07.Movement
{
    /// <summary>Łączy klawiaturę i mysz z komponentami ruchu i kamery.</summary>
    [RequireComponent(typeof(CharacterController), typeof(Room07Motor), typeof(Room07Look))]
    [DisallowMultipleComponent]
    public sealed class Room07Player : MonoBehaviour
    {
        [SerializeField] private bool captureOnStart = true;
        private Room07Motor motor;
        private Room07Look look;
        private bool captured;

        private void Reset()
        {
            var body = GetComponent<CharacterController>();
            body.height = 1.8f;
            body.radius = 0.33f;
            body.center = new Vector3(0f, 0.9f, 0f);
            body.stepOffset = 0.3f;
        }

        private void Awake()
        {
            motor = GetComponent<Room07Motor>();
            look = GetComponent<Room07Look>();
        }

        private void Start()
        {
            if (captureOnStart && Application.isFocused && look.enabled) Capture(true);
        }

        private void Update()
        {
            var keys = Keyboard.current;
            var mouse = Mouse.current;
            bool lostFocus = !Application.isFocused || Cursor.lockState != CursorLockMode.Locked;
            bool escape = keys != null && keys.escapeKey.wasPressedThisFrame;
            if (captured && (lostFocus || escape || !look.enabled)) Capture(false);

            if (!captured)
            {
                if (!escape && Application.isFocused && look.enabled && mouse != null &&
                    mouse.leftButton.wasPressedThisFrame) Capture(true);
                motor.Step(Vector2.zero, false, false, Time.deltaTime);
                return;
            }

            if (mouse != null) look.Rotate(mouse.delta.ReadValue());

            Vector2 input = Vector2.zero;
            bool sprint = false;
            bool jump = false;
            if (keys != null)
            {
                input.x = keys.dKey.ReadValue() - keys.aKey.ReadValue();
                input.y = keys.wKey.ReadValue() - keys.sKey.ReadValue();
                sprint = keys.leftShiftKey.isPressed || keys.rightShiftKey.isPressed;
                jump = keys.spaceKey.wasPressedThisFrame;
            }

            motor.Step(input, sprint, jump, Time.deltaTime);
        }

        private void Capture(bool value)
        {
            captured = value;
            Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !value;
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused && captured) Capture(false);
        }

        private void OnDisable()
        {
            if (captured) Capture(false);
        }
    }
}
