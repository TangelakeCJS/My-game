using UnityEngine;

namespace CityExplorer
{
    [RequireComponent(typeof(CharacterController))]
    public class CityPlayerController : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 4.2f;
        [SerializeField] private float runSpeed = 7.0f;
        [SerializeField] private float jumpHeight = 1.25f;
        [SerializeField] private float gravity = -22f;
        [SerializeField] private float turnSpeed = 12f;

        private CharacterController controller;
        private VirtualJoystick joystick;
        private Transform cameraTransform;
        private Vector3 verticalVelocity;
        private bool runHeld;
        private bool jumpRequested;

        public void Initialize(VirtualJoystick movementJoystick, Transform viewTransform)
        {
            joystick = movementJoystick;
            cameraTransform = viewTransform;
        }

        public void SetRunning(bool held) => runHeld = held;
        public void RequestJump() => jumpRequested = true;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            Vector2 input = joystick != null ? joystick.Value : Vector2.zero;

            // Keyboard fallback makes the same scene easy to test in the Unity Editor.
            input += new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            input = Vector2.ClampMagnitude(input, 1f);

            Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
            Vector3 right = cameraTransform != null ? cameraTransform.right : transform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 move = forward * input.y + right * input.x;
            float speed = (runHeld || Input.GetKey(KeyCode.LeftShift)) ? runSpeed : walkSpeed;

            if (move.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(move.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity.y < 0f)
                verticalVelocity.y = -2f;

            if (jumpRequested && controller.isGrounded)
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            jumpRequested = false;
            verticalVelocity.y += gravity * Time.deltaTime;

            Vector3 velocity = move.normalized * speed;
            velocity.y = verticalVelocity.y;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}
