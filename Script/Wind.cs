using UnityEngine;
using System.Collections;

public class CustomWindZone : MonoBehaviour
{
    // --- Configuration ---
    public Vector2 windDirection = Vector2.left;     // Wind direction (left)
    public float windStrength = 20f;                 // Wind strength
    public float windActiveTime = 10f;               // Active duration
    public float windInactiveTime = 5f;              // Inactive duration
    public ParticleSystem windParticles;             // Wind visual effect

    // --- State ---
    private bool isWindActive = true;

    // --- Unity Lifecycle ---
    private void Start()
    {
        StartCoroutine(ControlWind());
    }

    // --- Trigger Events ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isWindActive && !windParticles.isPlaying)
        {
            windParticles.Play();
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!isWindActive) return;

        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Vector2 windForce = windDirection.normalized * windStrength * Time.deltaTime;
            rb.velocity += windForce;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (windParticles.isPlaying)
        {
            windParticles.Stop();
        }
    }

    // --- Wind Control ---
    private IEnumerator ControlWind()
    {
        while (true)
        {
            isWindActive = true;
            PlayWindParticles();
            yield return new WaitForSeconds(windActiveTime);

            isWindActive = false;
            StopWindParticles();
            yield return new WaitForSeconds(windInactiveTime);
        }
    }

    // --- Helpers ---
    private void PlayWindParticles()
    {
        if (!windParticles.isPlaying)
        {
            windParticles.Play();
        }
    }

    private void StopWindParticles()
    {
        if (windParticles.isPlaying)
        {
            windParticles.Stop();
        }
    }
}
