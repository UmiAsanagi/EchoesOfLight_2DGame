using UnityEngine; 
using System.Collections; 
 
namespace Platformer 
{ 
    public class SpikeBehavior : MonoBehaviour 
    { 
        public Vector2 detectionBoxSize = new Vector2(5f, 1f); // Size of the detection box 
        public Vector2 detectionBoxOffset = new Vector2(0f, -1f); // Offset of the detection box 
        public LayerMask playerLayer; // Layer to detect the player 
        public float fallSpeed = 5f; // Speed at which the spike falls 
        public int damage = 20; // Damage caused by the spike 
        public float respawnDelay = 2.0f; // Delay before respawn 
        public float selfDestructTime = 5f; // Time after which the spike will destroy itself 
 
        private bool isActivated = false; 
        private Rigidbody2D rb; 
        private Vector3 originalPosition; 
        public GameObject spikePrefab; // Reference to the spike prefab 
 
        void Start() 
        { 
            rb = GetComponent<Rigidbody2D>(); 
            rb.isKinematic = true; // Ensure the spike is initially stationary 
            originalPosition = transform.position; // Save the original position for respawn 
        } 
 
        void Update() 
        { 
            // Check if the player is within the detection box 
            Vector2 detectionBoxPosition = (Vector2)transform.position + detectionBoxOffset; 
            Collider2D player = Physics2D.OverlapBox(detectionBoxPosition, detectionBoxSize, 0f, playerLayer); 
            if (player != null && !isActivated) 
            { 
                Debug.Log("Player detected within spike detection box."); 
                isActivated = true; 
                rb.isKinematic = false; // Make the spike fall 
                rb.velocity = new Vector2(0, -fallSpeed); // Set the fall speed 
                StartCoroutine(SelfDestructAfterTime()); // Start the self-destruct timer 
            } 
        } 
 
        private void OnCollisionEnter2D(Collision2D collision) 
        { 
 
            if (collision.gameObject.CompareTag("Player")) 
            { 
                PlayerController playerController = collision.gameObject.GetComponent<PlayerController>(); 
                if (playerController != null) 
                { 
                    Debug.Log("Player hit by spike. Dealing damage: " + damage); 
                    playerController.TakeDamage(damage, true); // Call the TakeDamage method on the player 
                } 
 
                // Destroy the spike immediately if it hits the player 
                StartCoroutine(HandleDestructionAndRespawn()); 
            } 
        } 
 
        private IEnumerator SelfDestructAfterTime() 
        { 
            // Wait for the self-destruct time 
            yield return new WaitForSeconds(selfDestructTime); 
 
            // Destroy the spike and respawn a new one 
            StartCoroutine(HandleDestructionAndRespawn()); 
        } 
 
        private IEnumerator HandleDestructionAndRespawn() 
        { 
            rb.isKinematic = true; // Make the spike stationary again 
            rb.velocity = Vector2.zero; // Reset velocity 
            isActivated = false; // Reset activation 
 
            // Wait for the respawn delay 
            yield return new WaitForSeconds(respawnDelay); 
 
            // Instantiate a new spike at the original position 
            Instantiate(spikePrefab, originalPosition, Quaternion.identity); 
 
            // Destroy the current spike 
            Destroy(gameObject); 
        } 
 
        private void OnDrawGizmosSelected() 
        { 
            Gizmos.color = Color.red; 
            Vector2 detectionBoxPosition = (Vector2)transform.position + detectionBoxOffset; 
            Gizmos.DrawWireCube(detectionBoxPosition, detectionBoxSize); 
        } 
    } 
}