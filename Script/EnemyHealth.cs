using UnityEngine; 
using UnityEngine.UI; 
 
public class EnemyHealth : MonoBehaviour 
{ 
    public float maxHealth = 100f; 
    private float currentHealth; 
    public GameObject healthBarPrefab; // Reference to the health bar prefab 
    private Slider healthBarSlider; 
    private GameObject healthBarUI; // To hold the instantiated health bar 
    public Transform healthBarPosition; // Set this to an empty GameObject positioned above the enemy 
    public float bounce = 10f; 
    public float force = 5f; 
    public ParticleSystem deathEnemy; 
    [SerializeField] private AudioSource enemyDie; 
    public float damage = 25f; // Configurable damage amount 
 
    void Start() 
    { 
        currentHealth = maxHealth; 
 
        // Instantiate the health bar UI from the prefab and parent it to the Canvas 
        if (healthBarPrefab) 
        { 
            healthBarUI = Instantiate(healthBarPrefab, GameObject.Find("Canvas").transform); 
            healthBarSlider = healthBarUI.GetComponent<Slider>(); 
            healthBarSlider.maxValue = maxHealth; 
            healthBarSlider.value = currentHealth; 
            UpdateHealthBarColor(); // Initial color setting 
        } 
    } 
    void Update() 
    { 
        // Update the position of the health bar to follow the enemy 
        if (healthBarSlider && Camera.main) 
            healthBarSlider.transform.position = 
Camera.main.WorldToScreenPoint(healthBarPosition.position + new Vector3(0, 1.5f, 0)); 
    } 
    private void OnTriggerEnter2D(Collider2D trigger) 
{ 
// Assuming player does not have a tag and collides with enemy 
if (trigger.CompareTag("Player")) 
{ 
TakeDamage(damage); 
Rigidbody2D playerRb = trigger.GetComponent<Rigidbody2D>(); 
playerRb.velocity = new Vector2(playerRb.velocity.x, bounce); 
playerRb.AddForce(Vector2.up * force, ForceMode2D.Impulse); 
} 
}
    void UpdateHealthBarColor() 
    { 
        // Adjust the color based on health thresholds 
        if (currentHealth > 60) 
            healthBarSlider.fillRect.GetComponent<Image>().color = Color.green; 
        else if (currentHealth > 30) 
            healthBarSlider.fillRect.GetComponent<Image>().color = Color.yellow; 
        else 
            healthBarSlider.fillRect.GetComponent<Image>().color = Color.red; 
    } 

    public void TakeDamage(float damageAmount) 
    { 
    Debug.Log("Damage taken: " + damageAmount); 
    currentHealth -= damageAmount; 
    Debug.Log("Current health: " + currentHealth); 
    if (healthBarSlider) 
    { 
    healthBarSlider.value = currentHealth; 
    UpdateHealthBarColor(); // Update color based on current health 
    } 
    if (currentHealth <= 0) 
    { 
    if (deathEnemy) Instantiate(deathEnemy, transform.position, 
    Quaternion.identity); 
    if (enemyDie) enemyDie.Play(); 
    Debug.Log("Enemy died."); 
    Destroy(transform.parent.gameObject); 
    Destroy(healthBarSlider.gameObject); // Destroy the health bar UI 
    } 
    } 

    
} 
