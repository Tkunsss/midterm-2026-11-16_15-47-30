
using UnityEngine;
using System.Collections;

public class SwingingHammer : MonoBehaviour
{
    public float leftAngle = -60f;
    public float rightAngle = 60f;

    public float minSpeed = 1f;
    public float maxSpeed = 3f;

    public float minDelay = 0f;
    public float maxDelay = 2f;

    private float swingSpeed;
    private Quaternion startRotation;

    void Start()
    {
        startRotation = transform.localRotation;

        // Each hammer gets its own random speed
        swingSpeed = Random.Range(minSpeed, maxSpeed);

        // Start at the left position
        transform.localRotation =
            startRotation * Quaternion.Euler(0f, 0f, leftAngle);

        StartCoroutine(SwingLoop());
    }

    IEnumerator SwingLoop()
    {
        // Random starting delay for each hammer
        yield return new WaitForSeconds(
            Random.Range(minDelay, maxDelay)
        );

        while (true)
        {
            // Move from left to right
            yield return RotateTo(rightAngle);

            // Move from right to left
            yield return RotateTo(leftAngle);
        }
    }

    IEnumerator RotateTo(float targetAngle)
    {
        Quaternion targetRotation =
            startRotation * Quaternion.Euler(0f, 0f, targetAngle);

        while (Quaternion.Angle(
            transform.localRotation, targetRotation) > 0.5f)
        {
            transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation,
                targetRotation,
                swingSpeed * 90f * Time.deltaTime
            );

            yield return null;
        }

        transform.localRotation = targetRotation;
    }
}
