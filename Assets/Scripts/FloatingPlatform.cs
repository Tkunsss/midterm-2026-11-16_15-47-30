
using UnityEngine;

public class FloatingPlatform : MonoBehaviour
{
    public enum MovementType
    {
        UpDown,
        LeftRight,
        ForwardBackward
    }

    public MovementType movementType;

    public float moveDistance = 2f;
    public float speed = 1.5f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float movement = Mathf.Sin(Time.time * speed) * moveDistance;

        Vector3 offset = Vector3.zero;

        switch (movementType)
        {
            case MovementType.UpDown:
                offset.y = movement;
                break;

            case MovementType.LeftRight:
                offset.x = movement;
                break;

            case MovementType.ForwardBackward:
                offset.z = movement;
                break;
        }

        transform.position = startPosition + offset;
    }
}
