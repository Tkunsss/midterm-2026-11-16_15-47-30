
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollowMouse : MonoBehaviour
{
    public Transform player;

    public float targetHeight = 1.2f;
    public float distance = 6f;

    public float mouseSensitivity = 0.15f;
    public float minPitch = -20f;
    public float maxPitch = 65f;

    public float minDistance = 2f;
    public float maxDistance = 12f;
    public float zoomSpeed = 2f;

    public float smoothness = 15f;

    private float yaw;
    private float pitch = 15f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (Time.timeScale == 0f)
            return;

        if (player == null || Mouse.current == null)
            return;

        // Read mouse movement
        Vector2 mouse = Mouse.current.delta.ReadValue();

        yaw += mouse.x * mouseSensitivity;
        pitch -= mouse.y * mouseSensitivity;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // Zoom
        float scroll = Mouse.current.scroll.ReadValue().y;
        distance -= scroll * zoomSpeed * Time.deltaTime;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        // Camera position
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);

        Vector3 target = player.position + Vector3.up * targetHeight;

        Vector3 offset = rotation * new Vector3(0, 0, -distance);

        Vector3 desiredPosition = target + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothness * Time.deltaTime
        );

        transform.rotation = Quaternion.LookRotation(
            target - transform.position
        );

        // Unlock cursor with Escape
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Lock cursor again with left click
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
