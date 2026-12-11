using UnityEngine;

public class SwordAttack : MonoBehaviour
{
    // --- Attack Settings ---
    public float attackRadius = 0.5f;   // Radius to detect enemies
    public LayerMask enemyLayers;       // LayerMask to filter enemies

    // --- Public Methods ---
    public void Attack()
    {
        // Detect enemies within radius
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, attackRadius, enemyLayers);

        if (hitEnemies.Length == 0)
        {
            Debug.Log("No enemies hit.");
            return;
        }

        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log("Sword hit the enemy: " + enemy.name);

            // Try to get EnemyFromBullet script directly
            EnemyFromBullet enemyBulletHandler = enemy.GetComponent<EnemyFromBullet>();

            // If not found, check parent
            if (enemyBulletHandler == null && enemy.transform.parent != null)
            {
                Debug.Log("Searching parent for EnemyFromBullet script.");
                enemyBulletHandler = enemy.transform.parent.GetComponent<EnemyFromBullet>();
            }

            // If still not found, check children of parent
            if (enemyBulletHandler == null && enemy.transform.parent != null)
            {
                Debug.Log("Searching children of parent for EnemyFromBullet script.");
                enemyBulletHandler = enemy.transform.parent.GetComponentInChildren<EnemyFromBullet>();
            }

            // Apply damage if script found
            if (enemyBulletHandler != null)
            {
                Debug.Log("Enemy has EnemyFromBullet script attached. Applying sword damage.");
                enemyBulletHandler.ApplySwordDamage();
            }
            else
            {
                Debug.LogWarning("Enemy does not have EnemyFromBullet script attached.");
            }
        }
    }

    // --- Debug Gizmos ---
    private void OnDrawGizmosSelected()
    {
        if (transform == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}
