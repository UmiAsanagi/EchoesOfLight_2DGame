using System.Collections;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using UnityEngine;
using UnityEngine.SceneManagement; // Added for SceneManager
using UnityEngine.UI;


public class PlayerMovement : MonoBehaviour
{
    // --- Configuration / Public Variables ---
    public float speed;
    public float jumpforce;
    public float heightCutter;
    public float radius;
    public LayerMask groundLayers;
    public Transform pos;
    public Rigidbody2D rb;
    public ParticleSystem deathPlayer; // Added for Death Effect
    public int maxHealth = 100;  // Maximum health 
    public int currentHealth;  // Current health 
    public Slider healthBar;  // UI slider for health
    private PlayerShoot playerShoot; 
    private bool facingRight = true; // start facing right



    // --- Health & UI Variables ---
    private float hurtForce = 8f;

    // --- State / Private Variables ---
    float moveInput;
    bool grounded;

    // --- Unity Lifecycle Methods ---

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called before the first frame update
    void Start()
    {
       currentHealth = maxHealth;  // Initialize current health to maximum 
        healthBar.maxValue = maxHealth;  // Set the max value of the healthBar slider 
        healthBar.value = currentHealth;  // Set the current value of the healthBar slider 
        UpdateHealthBarColor();  // Update the color initially 

        playerShoot = GetComponentInChildren<PlayerShoot>(); 

    }

    

    // Update is called once per frame
    void Update()
    {
        // Input Processing
        moveInput = Input.GetAxis("Horizontal");

        // Ground Check
        grounded = Physics2D.OverlapCircle(pos.position, radius, groundLayers);

        // Jump Logic
        if (grounded && Input.GetKeyDown(KeyCode.Space))
        {
            rb.velocity = Vector2.up * jumpforce;
        }

        // Variable Jump Height (Height Cutter)
        if (Input.GetKeyUp(KeyCode.Space))
        {
            if (rb.velocity.y > 0)
            {
                rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * heightCutter);
            }
        }

        if (Input.GetMouseButtonDown(1)) // Right mouse button 
        { 
            playerShoot.SetFacingDirection(facingRight); // Ensure bullet faces the correct direction 
            playerShoot.Shoot();// ***Fireball shoot function call*** 
        } 
    }

    // FixedUpdate is called before Update, at the same rate based on Delta Time
    void FixedUpdate()
    {
        // Physics Movement
        rb.velocity = new Vector2(moveInput * speed, rb.velocity.y);

        // Character Orientation (Flipping)
        if (moveInput > 0f)
        {
            gameObject.transform.rotation = Quaternion.Euler(0, 0, 0);
            facingRight = false; // shoot bullet right
        }
        else if (moveInput < 0f)
        {
            gameObject.transform.rotation = Quaternion.Euler(0, 180, 0);
            facingRight = true; // shoot bullet left
        }
    }

    // --- Physics / Collision Events ---

    /*private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Enemy")
        {
            // Update Health and UI
            life -= 1;
            lifeText.text = "Life: " + life;

            // Apply Knockback
            if (other.gameObject.transform.position.x > transform.position.x)
            {
                // Enemy is to the right, knock player left
                rb.velocity = new Vector2(-hurtForce, rb.velocity.y);
            }
            else
            {
                // Enemy is to the left, knock play er right
                rb.velocity = new Vector2(hurtForce, rb.velocity.y);
            }

            // Check for Death
            if (life == 0)
            {
                Instantiate(deathPlayer, transform.position, Quaternion.identity);
                gameObject.SetActive(false);
                Invoke("LoadLevelGame", 2.0f);
            }
        }
    }
*/
    // --- Helper Methods ---

    void LoadLevelGame()
    {
        SceneManager.LoadScene("SampleScene*");
    }

   void TakeDamage(int damage, Collision2D other) 
    { 
        currentHealth -= damage; 
        healthBar.value = currentHealth;  // Update the health bar 
        UpdateHealthBarColor();  // Update the color based on the current health 
    
        if (currentHealth <= 0) 
        { 
            Instantiate(deathPlayer, transform.position, Quaternion.identity); 
            gameObject.SetActive(false); 
            Invoke("LoadLevelGame", 2.0f); 
        } 
        else 
        { 
            // Determine the direction of the knockback based on the enemy's position 
            if (other.gameObject.transform.position.x > transform.position.x) 
            { 
                rb.velocity = new Vector2(-hurtForce, rb.velocity.y);  // Knockback to the left 
            } 
            else 
            { 
                rb.velocity = new Vector2(hurtForce, rb.velocity.y);  // Knockback to the right 
            } 
        } 
    }

    private void UpdateHealthBarColor() 
    { 
        if (currentHealth > 60) 
            healthBar.fillRect.GetComponent<Image>().color = Color.green; 
        else if (currentHealth > 30) 
            healthBar.fillRect.GetComponent<Image>().color = Color.yellow; 
        else 
            healthBar.fillRect.GetComponent<Image>().color = Color.red; 
    } 

}