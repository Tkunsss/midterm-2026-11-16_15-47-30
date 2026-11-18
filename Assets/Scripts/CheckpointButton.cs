using UnityEngine;

public class CheckpointButton : MonoBehaviour
{
    public Transform respawnLocation;

    public Color inactiveColor = Color.red;
    public Color activatedColor = Color.green;

    private Renderer buttonRenderer;
    private bool activated = false;

    void Start()
    {
        buttonRenderer = GetComponent<Renderer>();

        if (buttonRenderer != null)
            buttonRenderer.material.color = inactiveColor;
    }

    void OnTriggerEnter(Collider other)
    {
        if (activated) return;

        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        if (player == null) return;

        if (respawnLocation == null)
        {
            Debug.LogError("CheckpointSpawn is not assigned!");
            return;
        }

        player.SetCheckpoint(
            respawnLocation.position,
            respawnLocation.rotation
        );

        activated = true;

        if (buttonRenderer != null)
            buttonRenderer.material.color = activatedColor;

        Debug.Log("CHECKPOINT ACTIVATED!");
    }
}
