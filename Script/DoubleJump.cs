using UnityEngine;

namespace Platformer
{
    public class DoubleJumpItem : MonoBehaviour
    {
        public ParticleSystem pickupEffect;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                PlayerController player = collision.GetComponent<PlayerController>();
                if (player != null)
                {
                    // Unlock double jump
                    player.canDoubleJump = true;

                    // Save unlock so it persists across levels
                    PlayerPrefs.SetInt("DoubleJumpUnlocked", 1);

                    // Optional: play effect
                    if (pickupEffect != null)
                        Instantiate(pickupEffect, transform.position, Quaternion.identity);

                    // Destroy item after pickup
                    Destroy(gameObject);
                }
            }
        }
    }
}
