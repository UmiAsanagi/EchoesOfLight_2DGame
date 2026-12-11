using UnityEngine;

public class EnemyFromBullet : MonoBehaviour
{
    public float bulletDamage = 20f;   // Configurable damage amount for the bullet
    public float swordDamage = 25f;    // Configurable damage amount for the sword

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            Debug.Log("Bullet hit the detector");
            ApplyDamage(bulletDamage);
            Destroy(collision.gameObject); // Destroy the bullet on impact
        }
    }

    // --- Called by SwordAttack script ---
    public void ApplySwordDamage()
    {
        Debug.Log("Sword hit detected, applying sword damage.");
        ApplyDamage(swordDamage);
    }

    // --- Shared damage logic ---
    private void ApplyDamage(float damage)
    {
        EnemyHealth enemyHealth = null;

        // Search parent GameObject for EnemyHealth script
        Transform parentTransform = transform.parent;
        if (parentTransform != null)
        {
            enemyHealth = parentTransform.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                Debug.Log("Found script on parent: " + parentTransform.name);
            }
        }

        // If not found on parent, search all children of the parent
        if (enemyHealth == null && parentTransform != null)
        {
            enemyHealth = parentTransform.GetComponentInChildren<EnemyHealth>();
            if (enemyHealth != null)
            {
                Debug.Log("Found script on a child of parent: " + parentTransform.name);
            }
        }

        // If still not found, log an error and return
        if (enemyHealth == null)
        {
            Debug.LogError("Script not found on parent or its children.");
            return;
        }

        // Apply damage to the enemy's health script
        enemyHealth.TakeDamage(damage);
    }
}
