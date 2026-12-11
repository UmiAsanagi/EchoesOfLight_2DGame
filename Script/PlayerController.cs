using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Platformer
{
    public class PlayerController : MonoBehaviour
    {
        // --- Movement ---
        public float movingSpeed = 5f;
        public float jumpForce = 10f;
        public float groundCheckRadius = 0.2f;
        public Transform groundCheck;
        public LayerMask groundLayers;

        private Rigidbody2D rb;
        private Animator animator;
        private bool isGrounded;
        private float moveInput;
        private bool facingRight = true;

        // --- Double Jump ---
        public bool canDoubleJump = false;   // unlocked by item
        private int jumpCount = 0;           // track jumps

        // --- Health ---
        public int maxHealth = 100;
        public int currentHealth;
        public Slider healthBar;
        public Text healthText;
        public ParticleSystem deathPlayer;
        public string levelRestart;

        // --- Combat ---
        private SwordAttack swordAttack;
        private PlayerShoot playerShoot;

        // --- Knockback ---
        private float hurtForce = 5f;

        // --- Respawn ---
        private Transform currentCheckpoint;
        private bool diedByLava = false;

        // --- Audio ---
        [SerializeField] private AudioSource jumpSoundEffect;
        [SerializeField] private AudioSource deathSoundEffect;
        [SerializeField] private AudioSource swordAttackSound;
        [SerializeField] private AudioSource shootSoundEffect;



        // --- Unity Lifecycle ---
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();

            // Health setup
            currentHealth = maxHealth;
            if (healthBar != null)
            {
                healthBar.maxValue = maxHealth;
                healthBar.value = currentHealth;
                UpdateHealthBarColor();
            }
            if (healthText != null)
            {
                UpdateHealthText();
            }

            // Combat setup
            swordAttack = GetComponentInChildren<SwordAttack>();
            playerShoot = GetComponentInChildren<PlayerShoot>();

            // Load double jump unlock (persistent across levels)
            PlayerPrefs.SetInt("DoubleJumpUnlocked", 0);
            if (PlayerPrefs.GetInt("DoubleJumpUnlocked", 0) == 1)
            {
                canDoubleJump = true;
            }
        }

        void Update()
        {
            // Ground check
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayers);

            // Movement input
            moveInput = Input.GetAxis("Horizontal");

            // Jump logic
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (isGrounded)
                {
                    if (jumpSoundEffect != null) jumpSoundEffect.Play();
                    rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                    jumpCount = 1; // first jump
                }
                else if (canDoubleJump && jumpCount < 2)
                {
                    if (jumpSoundEffect != null) jumpSoundEffect.Play();
                    rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                    jumpCount = 2; // second jump
                }
            }

            // Reset jump count when grounded
            if (isGrounded) jumpCount = 0;

            // Combat
            if (Input.GetMouseButtonDown(0) && swordAttack != null)
            {
                animator.SetTrigger("Attack");
                swordAttack.Attack();

                if (swordAttackSound != null) 
                swordAttackSound.Play();
            }

            if (Input.GetMouseButtonDown(1) && playerShoot != null)
            {
                playerShoot.SetFacingDirection(!facingRight);
                playerShoot.Shoot();

                if (shootSoundEffect != null) 
                shootSoundEffect.Play();
            }

            // Animation states
            if (Mathf.Abs(moveInput) > 0.01f)
                animator.SetInteger("playerState", 1); // Run
            else if (isGrounded)
                animator.SetInteger("playerState", 0); // Idle

            if (!isGrounded)
                animator.SetInteger("playerState", 2); // Jump

            // Flip
            if (!facingRight && moveInput > 0)
                Flip();
            else if (facingRight && moveInput < 0)
                Flip();
        }

        void FixedUpdate()
        {
            // Base velocity comes from external forces (wind, knockback, etc.)
            float externalX = rb.velocity.x;

            // If player is pressing left/right, override with steady speed
            if (Mathf.Abs(moveInput) > 0.01f)
            {
                rb.velocity = new Vector2(moveInput * movingSpeed, rb.velocity.y);
            }
            else
            {
                // No input → keep whatever external forces are doing
                rb.velocity = new Vector2(externalX, rb.velocity.y);
            }
        }

        private void Flip()
        {
            facingRight = !facingRight;
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.CompareTag("Enemy"))
            {
                ApplyHurtForce(other.transform);
                TakeDamage(10);
            }
        }

        private void ApplyHurtForce(Transform enemyTransform)
        {
            Vector2 forceDirection = (transform.position - enemyTransform.position).normalized * hurtForce;
            rb.AddForce(forceDirection, ForceMode2D.Impulse);
        }

        public void TakeDamage(int damage, bool isLavaDamage = false)
        {
            currentHealth -= damage;
            if (healthBar != null)
            {
                healthBar.value = currentHealth;
                UpdateHealthBarColor();
            }
            if (healthText != null)
            {
                UpdateHealthText();
            }

            if (currentHealth <= 0)
            {
                diedByLava = isLavaDamage;
                Die();
            }
        }

        public void UpdateHealthBarColor()
        {
            if (currentHealth > 60)
                healthBar.fillRect.GetComponent<Image>().color = Color.green;
            else if (currentHealth > 30)
                healthBar.fillRect.GetComponent<Image>().color = Color.yellow;
            else
                healthBar.fillRect.GetComponent<Image>().color = Color.red;
        }

        private void UpdateHealthText()
        {
            healthText.text = "Health: " + currentHealth.ToString();
        }

        public void Die()
        {
            if (deathPlayer != null)
                Instantiate(deathPlayer, transform.position, Quaternion.identity);

                if (deathSoundEffect != null) 
                deathSoundEffect.Play(); // play death sound

            gameObject.SetActive(false);
            Invoke("Respawn", 2.0f);
        }

        private void Respawn()
        {
            if (currentCheckpoint != null)
            {
                transform.position = currentCheckpoint.position;

                if (currentHealth <= 0)
                    currentHealth = maxHealth;

                if (healthBar != null)
                {
                    healthBar.value = currentHealth;
                    UpdateHealthBarColor();
                }
                if (healthText != null)
                {
                    UpdateHealthText();
                }

                gameObject.SetActive(true);
                diedByLava = false;
            }
            else
            {
                SceneManager.LoadScene(levelRestart);
            }
        }

        public void SetCheckpoint(Transform newCheckpoint)
        {
            currentCheckpoint = newCheckpoint;
        }
    }
}
