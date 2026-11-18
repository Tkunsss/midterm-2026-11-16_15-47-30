using UnityEngine;

public class FinishLine : MonoBehaviour
{
    public GameObject victoryMessage;

    private bool finished = false;

    void Start()
    {
        if (victoryMessage != null)
            victoryMessage.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (finished) return;

        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        if (player == null) return;

        finished = true;

        Debug.Log("YOU WIN!");

        GameUIController.EnsureForActiveScene();

        if (GameUIController.Instance != null)
        {
            GameUIController.Instance.ShowVictory();
        }
        else if (victoryMessage != null)
        {
            victoryMessage.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            Debug.LogError("Game UI is unavailable and no victory message is assigned.", this);
        }

        PlayerMovement movement =
            player.GetComponent<PlayerMovement>();

        if (movement != null)
            movement.enabled = false;
    }
}
