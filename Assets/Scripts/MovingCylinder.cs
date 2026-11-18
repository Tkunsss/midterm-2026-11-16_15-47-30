
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class MovingCylinder : MonoBehaviour
{
    [Header("Movement")]
    public Vector3 movementDirection = Vector3.right;
    public float travelDistance = 5f;
    public float dashSpeed = 20f;

    [Header("Random Timing")]
    public float minWaitTime = 1f;
    public float maxWaitTime = 5f;

    private Rigidbody rb;
    private Vector3 startPosition;
    private Vector3 endPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        startPosition = rb.position;

        Vector3 direction = movementDirection.normalized;

        endPosition = startPosition + direction * travelDistance;

        StartCoroutine(DashLoop());
    }

    IEnumerator DashLoop()
    {
        while (true)
        {
            // Stay at the starting position
            yield return new WaitForSeconds(
                Random.Range(minWaitTime, maxWaitTime)
            );

            // Dash to the other side
            yield return MoveToPosition(endPosition);

            // Return to the original position
            yield return MoveToPosition(startPosition);
        }
    }

    IEnumerator MoveToPosition(Vector3 target)
    {
        while (Vector3.Distance(rb.position, target) > 0.02f)
        {
            Vector3 nextPosition = Vector3.MoveTowards(
                rb.position,
                target,
                dashSpeed * Time.fixedDeltaTime
            );

            rb.MovePosition(nextPosition);

            yield return new WaitForFixedUpdate();
        }

        rb.MovePosition(target);
    }

    void OnCollisionEnter(Collision collision)
    {
        PlayerKnockback player =
            collision.gameObject.GetComponentInParent<PlayerKnockback>();

        if (player != null)
        {
            Vector3 direction =
                (player.transform.position - transform.position).normalized;

            player.KnockBack(direction, 3f);
        }
    }
}
