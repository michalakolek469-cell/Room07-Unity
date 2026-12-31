// SPDX-License-Identifier: MIT
using UnityEngine;

namespace Room07.Movement
{
    /// <summary>Obrót gracza w poziomie i kamery w pionie.</summary>
    [DisallowMultipleComponent]
    public sealed class Room07Look : MonoBehaviour
    {
        [SerializeField] private Camera view;
        [SerializeField, Range(0.01f, 0.6f)] private float sensitivity = 0.09f;
        [SerializeField, Range(5f, 89f)] private float pitchLimit = 85f;
        [SerializeField] private bool invertY = false;
        private float pitch;

        private void Awake()
        {
            if (!view) view = GetComponentInChildren<Camera>();
            if (!view || view.transform.parent != transform)
            {
                Debug.LogError("Room 07 wymaga kamery bezpośrednio pod obiektem gracza.", this);
                enabled = false;
                return;
            }
            pitch = Mathf.DeltaAngle(0f, view.transform.localEulerAngles.x);
        }

        public void Rotate(Vector2 mouseDelta)
        {
            if (!isActiveAndEnabled || !view) return;
            // Input System podaje przesunięcie myszy w pikselach za całą klatkę.
            transform.Rotate(0f, mouseDelta.x * sensitivity, 0f, Space.Self);
            float change = mouseDelta.y * sensitivity * (invertY ? 1f : -1f);
            pitch = Mathf.Clamp(pitch + change, -pitchLimit, pitchLimit);
            view.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }
}
