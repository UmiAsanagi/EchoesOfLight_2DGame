using UnityEngine; 
 
namespace Platformer 
{ 
    public class Lava : MonoBehaviour 
    { 
        public int damage = 30; 
 
        private void OnCollisionEnter2D(Collision2D collision) 
        { 
            if (collision.gameObject.CompareTag("Player")) 
            { 
                PlayerController playerController = collision.gameObject.GetComponent<PlayerController>(); 
                if (playerController != null) 
                { 
                    playerController.TakeDamage(damage, true);  
                    playerController.Die(); // Destroy and respawn the player 
                } 
            } 
        } 
    } 
} 