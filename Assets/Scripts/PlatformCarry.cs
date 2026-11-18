
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlatformCarry : MonoBehaviour
{
    private CharacterController controller;
    private Transform currentPlatform;
    private Vector3 lastPlatformPosition;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Detect when the player stands on a platform
        if (hit.normal.y > 0.5f)
        {
            if (currentPlatform != hit.transform)
            {
                currentPlatform = hit.transform;
                lastPlatformPosition = currentPlatform.position;
            }
        }
    }

    void LateUpdate()
    {
        if (currentPlatform == null)
            return;

        if (!controller.isGrounded)
        {
            currentPlatform = null;
            return;
        }

        Vector3 movement =
            currentPlatform.position - lastPlatformPosition;

        controller.Move(movement);

        lastPlatformPosition = currentPlatform.position;
    }
}
