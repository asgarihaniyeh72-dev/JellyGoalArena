    using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Controls")]
    public KeyCode moveLeftKey = KeyCode.A;
    public KeyCode moveRightKey = KeyCode.D;
    public KeyCode jumpKey = KeyCode.W;
    public KeyCode kickKey = KeyCode.Space;

    [Header("Movement")]
    public float moveSpeed = 7f;
    public float jumpForce = 11f;

    [Header("Kick / Shoot")]
    public float kickRadius = 1.4f;
    public float kickForce = 14f;
    public float upwardKickBias = 0.35f;
    public LayerMask ballLayer;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        float moveInput = 0f;
        if (Input.GetKey(moveLeftKey)) moveInput -= 1f;
        if (Input.GetKey(moveRightKey)) moveInput += 1f;

        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        if (sr != null && Mathf.Abs(moveInput) > 0.01f)
        {
            sr.flipX = moveInput < 0f;
        }

        if (Input.GetKeyDown(jumpKey) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }

        if (Input.GetKeyDown(kickKey))
        {
            KickBall();
        }
    }

    private void KickBall()
    {
        Collider2D[] hits = ballLayer.value != 0
            ? Physics2D.OverlapCircleAll(transform.position, kickRadius, ballLayer)
            : Physics2D.OverlapCircleAll(transform.position, kickRadius);

        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == gameObject) continue;

            Rigidbody2D ballRb = hit.attachedRigidbody;
            if (ballRb != null && hit.CompareTag("Ball"))
            {
                Vector2 dir = (hit.transform.position - transform.position).normalized;
                dir.y = Mathf.Max(dir.y, upwardKickBias);
                dir.Normalize();

                ballRb.AddForce(dir * kickForce, ForceMode2D.Impulse);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts.Length > 0 && collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, kickRadius);
    }
}