
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class PlayerKnockback : MonoBehaviour
{
    public float knockbackDistance = 3f;
    public float knockbackDuration = 0.25f;

    private CharacterController controller;
    private bool isKnockedBack;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    public void KnockBack(Vector3 direction, float distance)
    {
        if (isKnockedBack)
            return;

        StartCoroutine(KnockBackRoutine(direction, distance));
    }

    IEnumerator KnockBackRoutine(Vector3 direction, float distance)
    {
        isKnockedBack = true;

        direction.y = 0f;
        direction.Normalize();

        Vector3 movement = direction * distance;
        float elapsed = 0f;

        while (elapsed < knockbackDuration)
        {
            float step = Time.deltaTime / knockbackDuration;

            controller.Move(movement * step);

            elapsed += Time.deltaTime;
            yield return null;
        }

        isKnockedBack = false;
    }
}
