
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpHeight = 3f;
    public float gravity = -25f;

    public Transform cameraTransform;
    public float rotationSpeed = 12f;

    public LayerMask groundLayer = ~0;
    public float groundCheckDistance = 0.15f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool canJump = true;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) input.y++;
            if (Keyboard.current.sKey.isPressed) input.y--;
            if (Keyboard.current.aKey.isPressed) input.x--;
            if (Keyboard.current.dKey.isPressed) input.x++;
        }

        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        if (cameraTransform != null)
        {
            forward = cameraTransform.forward;
            right = cameraTransform.right;
        }

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        Vector3 move = forward * input.y + right * input.x;

        if (move.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        controller.Move(
            move.normalized * moveSpeed * Time.deltaTime
        );

        // Ground detection
        Vector3 feet = transform.TransformPoint(
            controller.center -
            Vector3.up * (controller.height / 2f)
        );

        bool grounded = Physics.Raycast(
            feet + Vector3.up * 0.05f,
            Vector3.down,
            groundCheckDistance + 0.05f,
            groundLayer,
            QueryTriggerInteraction.Ignore
        );

        if (grounded && velocity.y <= 0)
        {
            velocity.y = -2f;
            canJump = true;
        }

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame &&
            canJump && grounded)
        {
            velocity.y = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );

            canJump = false;
        }

        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }

    public void ResetMovement()
    {
        velocity = Vector3.zero;
        canJump = true;
    }

}
