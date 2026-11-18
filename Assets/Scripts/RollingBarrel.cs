
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class RollingBarrel : MonoBehaviour
{
    public float rollSpeed = 5f;
    public float rollTorque = 10f;
    public float knockbackDistance = 3f;

    public Vector3 rollDirection = Vector3.forward;

    public float minSpawnTime = 1f;
    public float maxSpawnTime = 5f;
    public float respawnDelay = 3f;

    private Rigidbody rb;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private Vector3 worldRollDirection;

    private Collider[] barrelColliders;
    private Renderer[] barrelRenderers;

    private bool isRespawning;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        startPosition = transform.position;
        startRotation = transform.rotation;
        worldRollDirection = transform.TransformDirection(rollDirection).normalized;

        barrelColliders = GetComponentsInChildren<Collider>();
        barrelRenderers = GetComponentsInChildren<Renderer>();

        rb.isKinematic = true;

        StartCoroutine(BarrelLoop());
    }

    IEnumerator BarrelLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(waitTime);

            if (isRespawning || !rb.isKinematic)
                continue;

            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.AddForce(worldRollDirection * rollSpeed, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        if (rb.isKinematic || isRespawning)
            return;

        Vector3 direction = worldRollDirection;
        Vector3 horizontalVelocity =
            Vector3.ProjectOnPlane(rb.linearVelocity, Vector3.up);
        float currentSpeed = Vector3.Dot(horizontalVelocity, direction);
        float speedError = rollSpeed - currentSpeed;

        rb.AddForce(direction * speedError * 2f, ForceMode.Acceleration);

        // Smooth rolling rotation
        Vector3 rotationAxis =
            Vector3.Cross(Vector3.up, direction).normalized;

        rb.AddTorque(
            rotationAxis * rollTorque,
            ForceMode.Acceleration
        );
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isRespawning)
            return;

        PlayerKnockback player =
            collision.gameObject.GetComponentInParent<PlayerKnockback>();

        if (player != null)
        {
            Vector3 direction =
                (player.transform.position - transform.position).normalized;

            player.KnockBack(direction, knockbackDistance);

            StartCoroutine(RespawnBarrel());
        }
    }

    void Update()
    {
        if (!isRespawning && transform.position.y < -10f)
        {
            StartCoroutine(RespawnBarrel());
        }
    }

    IEnumerator RespawnBarrel()
    {
        isRespawning = true;

        // Stop physics while the barrel is hidden
        rb.isKinematic = true;

        SetVisible(false);

        yield return new WaitForSeconds(respawnDelay);

        // Restore original position and rotation
        transform.position = startPosition;
        transform.rotation = startRotation;

        // Reset velocity while still kinematic is not allowed.
        // Switch physics back on first.
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        SetVisible(true);

        rb.WakeUp();

        isRespawning = false;
    }

    void SetVisible(bool visible)
    {
        foreach (Renderer r in barrelRenderers)
            r.enabled = visible;

        foreach (Collider c in barrelColliders)
            c.enabled = visible;
    }
}
