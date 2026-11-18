
using UnityEngine;
using System.Collections;

public class BombController : MonoBehaviour
{
    public float minTime = 1f;
    public float maxTime = 3f;
    public float explosionRadius = 3f;
    public ParticleSystem explosionEffect;

    private Vector3 startPosition;
    private Quaternion startRotation;

    private Renderer[] bombRenderers;
    private Collider[] bombColliders;

    void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;

        bombRenderers = GetComponentsInChildren<Renderer>();
        bombColliders = GetComponentsInChildren<Collider>();

        StartCoroutine(BombLoop());
    }

    IEnumerator BombLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(minTime, maxTime);
            yield return new WaitForSeconds(waitTime);

            Explode();

            SetBombVisible(false);

            yield return new WaitForSeconds(1f);

            transform.position = startPosition;
            transform.rotation = startRotation;

            SetBombVisible(true);
        }
    }

    void Explode()
    {
        if (explosionEffect != null)
        {
            ParticleSystem effect = Instantiate(
                explosionEffect,
                transform.position,
                Quaternion.identity
            );

            effect.Play();

            Destroy(
                effect.gameObject,
                effect.main.duration + effect.main.startLifetime.constantMax + 1f
            );
        }

        Debug.Log(gameObject.name + " EXPLODED!");

        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            explosionRadius,
            ~0,
            QueryTriggerInteraction.Ignore
        );

        foreach (Collider hit in hits)
        {
            PlayerHealth health =
                hit.GetComponentInParent<PlayerHealth>();

            if (health == null)
                continue;

            // Check whether the player is standing on a platform.
            CharacterController controller =
                health.GetComponent<CharacterController>();

            bool protectedByPlatform = false;

            if (controller != null)
            {
                Vector3 feet = health.transform.position +
                    controller.center -
                    Vector3.up * (controller.height / 2f);

                protectedByPlatform = Physics.Raycast(
                    feet + Vector3.up * 0.1f,
                    Vector3.down,
                    0.25f,
                    ~0,
                    QueryTriggerInteraction.Ignore
                );
            }

            if (protectedByPlatform)
            {
                Debug.Log("Player protected by platform!");
            }
            else
            {
                Debug.Log("Player hit by explosion!");
                health.Die();
            }
        }
    }

    void SetBombVisible(bool visible)
    {
        foreach (Renderer r in bombRenderers)
            r.enabled = visible;

        foreach (Collider c in bombColliders)
            c.enabled = visible;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
