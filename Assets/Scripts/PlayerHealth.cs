
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class PlayerHealth : MonoBehaviour
{
    public Transform spawnPoint;
    public float fallLimit = -10f;
    public float respawnDelay = 1.5f;

    private CharacterController controller;
    private bool isDead = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (!isDead && transform.position.y < fallLimit)
        {
            Die();
        }
    }

    public void SetCheckpoint(Vector3 position, Quaternion rotation)
    {
        spawnPoint.position = position;
        spawnPoint.rotation = rotation;

        Debug.Log("Checkpoint updated!");
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        Debug.Log("Player died!");

        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnDelay);

        if (spawnPoint == null)
        {
            Debug.LogError("SpawnPoint is missing!");
            isDead = false;
            yield break;
        }

        controller.enabled = false;

        transform.position = spawnPoint.position;
        transform.rotation = spawnPoint.rotation;

        controller.enabled = true;

        PlayerMovement movement = GetComponent<PlayerMovement>();

        if (movement != null)
        {
            movement.ResetMovement();
        }

        isDead = false;

        Debug.Log("Player respawned!");
    }
}
