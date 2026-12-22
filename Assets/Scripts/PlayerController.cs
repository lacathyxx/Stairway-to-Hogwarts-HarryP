using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Transform cameraTransform;
    public float moveSpeed = 4f;
    public float mouseSensitivity = 0.1f;
    public float gravity = -9.81f;

    [Header("Jump and bunny hop")]
    [Min(0.1f)] public float jumpHeight = 1.15f;
    [Min(0f)] public float airAcceleration = 12f;
    [Min(0f)] public float hopBoost = 0.75f;
    [Min(0f)] public float maxHopSpeed = 8f;

    const float JumpBuffer = 0.12f;
    CharacterController controller;
    float pitch;
    Vector3 horizontalVelocity;
    float verticalVelocity;
    float jumpBufferRemaining;
    bool jumping;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;

        if (Cursor.lockState != CursorLockMode.Locked && mouse.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 look = mouse.delta.ReadValue() * mouseSensitivity;
            transform.Rotate(0f, look.x, 0f);
            pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
            cameraTransform.localEulerAngles = new Vector3(pitch, 0f, 0f);
        }

        Vector2 input = Vector2.zero;
        if (keyboard.wKey.isPressed) input.y += 1;
        if (keyboard.sKey.isPressed) input.y -= 1;
        if (keyboard.dKey.isPressed) input.x += 1;
        if (keyboard.aKey.isPressed) input.x -= 1;
        input = Vector2.ClampMagnitude(input, 1f);

        if (keyboard.spaceKey.wasPressedThisFrame) jumpBufferRemaining = JumpBuffer;
        Vector3 direction = transform.right * input.x + transform.forward * input.y;
        Move(direction, keyboard.spaceKey.isPressed || jumpBufferRemaining > 0f, Time.deltaTime);
        jumpBufferRemaining = Mathf.Max(0f, jumpBufferRemaining - Time.deltaTime);

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void ResetMotion()
    {
        horizontalVelocity = Vector3.zero;
        verticalVelocity = 0f;
        jumping = false;
    }

    void Move(Vector3 direction, bool wantsJump, float dt)
    {
        if (controller.isGrounded && verticalVelocity <= 0f)
        {
            // Only a chained jump skips the normal ground stop and keeps momentum.
            if (jumping && wantsJump)
                horizontalVelocity += direction * hopBoost;
            else
                horizontalVelocity = direction * moveSpeed;

            jumping = wantsJump;
            if (jumping)
            {
                verticalVelocity = Mathf.Sqrt(-2f * gravity * jumpHeight);
                jumpBufferRemaining = 0f;
            }
            else
            {
                verticalVelocity = -2f; // Stay in contact with stair ramps.
            }
        }
        else
        {
            // Limit acceleration along the input, not across it, so strafing preserves speed.
            float speedAlongInput = Vector3.Dot(horizontalVelocity, direction);
            float gain = Mathf.Clamp(moveSpeed - speedAlongInput, 0f, airAcceleration * dt);
            horizontalVelocity += direction * gain;
        }

        horizontalVelocity = Vector3.ClampMagnitude(horizontalVelocity, Mathf.Max(moveSpeed, maxHopSpeed));
        Vector3 displacement = horizontalVelocity * dt;
        displacement.y = (verticalVelocity + 0.5f * gravity * dt) * dt;
        verticalVelocity += gravity * dt;

        CollisionFlags hits = controller.Move(displacement);
        if ((hits & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
            verticalVelocity = 0f;
        if ((hits & CollisionFlags.Sides) != 0)
        {
            // Don't carry blocked momentum away from a wall.
            horizontalVelocity = controller.velocity;
            horizontalVelocity.y = 0f;
        }
    }
}