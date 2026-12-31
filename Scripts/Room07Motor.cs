// SPDX-License-Identifier: MIT
using UnityEngine;

namespace Room07.Movement
{
    /// <summary>Kinematyczny ruch postaci. Kierunek wejściowy jest lokalny względem gracza.</summary>
    [RequireComponent(typeof(CharacterController))]
    [DisallowMultipleComponent]
    public sealed class Room07Motor : MonoBehaviour
    {
        [Header("Ruch w metrach na sekundę")]
        [SerializeField, Min(0)] private float walkSpeed = 3.4f;
        [SerializeField, Min(0)] private float sprintSpeed = 6.1f;
        [SerializeField, Min(0.1f)] private float acceleration = 28f;
        [SerializeField, Range(0, 1)] private float airControl = 0.35f;

        [Header("Skok")]
        [SerializeField, Min(0)] private float jumpHeight = 1.15f;
        [SerializeField, Min(0.1f)] private float gravity = 22f;
        [SerializeField, Range(0, 0.25f)] private float coyoteTime = 0.1f;
        [SerializeField, Range(0, 0.25f)] private float jumpBuffer = 0.12f;

        private CharacterController body;
        private Vector3 velocity;
        private float verticalSpeed;
        private float groundedFor;
        private float jumpRequestedFor;

        private void Awake() => body = GetComponent<CharacterController>();

        private void OnDisable()
        {
            velocity = Vector3.zero;
            verticalSpeed = groundedFor = jumpRequestedFor = 0f;
        }

        public void Step(Vector2 input, bool sprint, bool jumpPressed, float dt)
        {
            if (!isActiveAndEnabled || !body.enabled || dt <= 0f) return;

            bool grounded = body.isGrounded && verticalSpeed <= 0f;
            groundedFor = grounded ? coyoteTime : Mathf.Max(0f, groundedFor - dt);
            jumpRequestedFor = jumpPressed ? jumpBuffer : Mathf.Max(0f, jumpRequestedFor - dt);

            // Ograniczenie długości wektora usuwa premię do prędkości po skosie.
            Vector2 move = Vector2.ClampMagnitude(input, 1f);
            Vector3 direction = transform.right * move.x + transform.forward * move.y;
            float speed = sprint ? sprintSpeed : walkSpeed;
            float rate = grounded ? acceleration : acceleration * airControl;
            velocity = Vector3.MoveTowards(velocity, direction * speed, rate * dt);

            if (grounded) verticalSpeed = -2f;
            if ((jumpPressed || jumpRequestedFor > 0f) && (grounded || groundedFor > 0f))
            {
                verticalSpeed = Mathf.Sqrt(2f * gravity * jumpHeight);
                groundedFor = jumpRequestedFor = 0f;
            }

            // Jeden Move obejmuje ruch poziomy i pionowy, więc oba trafiają do tych samych flag.
            float dy = verticalSpeed * dt - 0.5f * gravity * dt * dt;
            verticalSpeed -= gravity * dt;
            CollisionFlags flags = body.Move(velocity * dt + Vector3.up * dy);
            if ((flags & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
                verticalSpeed = 0f;
        }
    }
}
