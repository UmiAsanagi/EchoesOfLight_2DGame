using UnityEngine;

namespace Platformer
{
    public class HealthRestoreItem : MonoBehaviour
    {
        public int restoreAmount = 50;              // how much HP to restore
        public ParticleSystem pickupEffect;         // optional effect
        public AudioSource pickupSound;             // optional sound

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                PlayerController player = collision.GetComponent<PlayerController>();
                if (player != null)
                {
                    // Restore health
                    player.currentHealth += restoreAmount;

                    // Clamp so it never exceeds maxHealth
                    if (player.currentHealth > player.maxHealth)
                        player.currentHealth = player.maxHealth;

                    // Update UI
                    if (player.healthBar != null)
                    {
                        player.healthBar.value = player.currentHealth;
                        player.UpdateHealthBarColor();
                    }
                    if (player.healthText != null)
                    {
                        player.healthText.text = "Health: " + player.currentHealth.ToString();
                    }

                    // Play effects
                    if (pickupEffect != null)
                        Instantiate(pickupEffect, transform.position, Quaternion.identity);

                    if (pickupSound != null)
                        pickupSound.Play();

                    // Destroy item after pickup
                    Destroy(gameObject);
                }
            }
        }
    }
}
