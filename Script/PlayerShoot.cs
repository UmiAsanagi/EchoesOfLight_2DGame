using UnityEngine; 
public class PlayerShoot : MonoBehaviour 
{ 
    [SerializeField] private GameObject bulletPrefab; // Bullet prefab 
    [SerializeField] private Transform firePoint; // Bullet spawn position 
    [SerializeField] private float bulletSpeed = 10f; // Speed of the bullet 
    private bool facingRight = true; 
 
    public void Shoot() 
    { 
        // Instantiate the bullet at the fire point position 
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity); 
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>(); 
 
        // Calculate bullet direction based on player's facing direction 
        Vector2 bulletVelocity = facingRight ? Vector2.left * bulletSpeed : Vector2.right * bulletSpeed; 
 
        // Set the bullet's velocity directly 
        bulletRb.velocity = bulletVelocity; 
 
        // Rotate the bullet if the player is facing left 
        if (!facingRight) 
        { 
            // Flip the bullet's local scale on the x-axis 
            Vector3 bulletScale = bullet.transform.localScale; 
            bulletScale.x *= 1; 
            bullet.transform.localScale = bulletScale; 
        } 
        if (facingRight) 
        { 
            // Flip the bullet's local scale on the x-axis 
            Vector3 bulletScale = bullet.transform.localScale; 
            bulletScale.x *= -1; 
            bullet.transform.localScale = bulletScale; 
        } 
    } 
 
    public void SetFacingDirection(bool isFacingRight) 
    { 
        facingRight = isFacingRight; 
 
    } 
}