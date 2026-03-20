using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    public TetherGun tetherGun;

    [Header("Movement")]
    public float moveForce = 12f;
    public float maxHorizontalSpeed = 10f;
    public float jumpForce = 10f;
    public float groundCheckRadius = 0.3f;
    public LayerMask groundLayer;
    public Transform groundCheck;

    private Rigidbody2D rb;
    private bool isDead = false;
    private bool isGrounded = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isDead) return;

        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position, groundCheckRadius, groundLayer);

        tetherGun.HandleInput();
        HandleJump();
    }

    void FixedUpdate()
    {
        if (isDead) return;

        tetherGun.ApplyTetherForces(rb);
        HandleMovement();
    }

    void HandleMovement()
    {
        float input = Input.GetAxisRaw("Horizontal");

        if (input != 0)
        {
            rb.AddForce(new Vector2(input * moveForce, 0f));

            float clampedX = Mathf.Clamp(rb.velocity.x,
                                          -maxHorizontalSpeed,
                                           maxHorizontalSpeed);
            rb.velocity = new Vector2(clampedX, rb.velocity.y);
        }
        else
        {
            rb.velocity = new Vector2(rb.velocity.x * 0.92f, rb.velocity.y);
        }
    }

    void HandleJump()
    {
        if (!Input.GetKeyDown(KeyCode.Space)) return;

        if (tetherGun.IsTethered)
        {
            Vector2 launchDir = rb.velocity.normalized;
            tetherGun.ReleaseTether();
            rb.AddForce((launchDir + Vector2.up * 0.5f).normalized * jumpForce, ForceMode2D.Impulse);
        }
        else if (isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        rb.velocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;
        tetherGun.ReleaseTether();

        // Find the GameOverScreen in the scene and show it
        FindObjectOfType<GameOverScreen>().ShowGameOver();
    }

    void Reload()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}