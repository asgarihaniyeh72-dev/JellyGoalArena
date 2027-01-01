using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class SimpleBotAI : MonoBehaviour
{
    [Header("Targets")]
    public Transform ball;
    public LayerMask ballLayer;

    [Header("Movement")]
    public float moveSpeed = 5.5f;
    public float jumpForce = 10.5f;
    public float deadZone = 0.6f;
    public float decisionCooldown = 0.15f;

    [Header("Kick")]
    public float kickRadius = 1.4f;
    public float kickForce = 12f;
    public float upwardKickBias = 0.35f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool isGrounded;
    private float nextDecisionTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (ball == null)
        {
            GameObject ballObj = GameObject.FindGameObjectWithTag("Ball");
            if (ballObj != null) ball = ballObj.transform;
        }
    }

    private void Update()
    {
        if (ball == null) return;

        float dx = ball.position.x - transform.position.x;
        float moveInput = 0f;

        if (Mathf.Abs(dx) > deadZone)
        {
            moveInput = Mathf.Sign(dx);
        }

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
#else
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
#endif

        if (sr != null && Mathf.Abs(moveInput) > 0.01f)
        {
            sr.flipX = moveInput < 0f;
        }

        if (Time.time >= nextDecisionTime)
        {
            nextDecisionTime = Time.time + decisionCooldown;

            // پرش وقتی توپ بالاست و نزدیکه
            if (isGrounded && ball.position.y > transform.position.y + 1.2f && Mathf.Abs(dx) < 3.5f)
            {
#if UNITY_6000_0_OR_NEWER
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
#else
                rb.velocity = new Vector2(rb.velocity.x, 0f);
#endif
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                isGrounded = false;
            }

            // شوت وقتی توپ توی شعاع ضربه است
            if (Vector2.Distance(transform.position, ball.position) <= kickRadius)
            {
                KickBall();
            }
        }
    }

    private void KickBall()
    {
        Rigidbody2D ballRb = ball.GetComponent<Rigidbody2D>();
        if (ballRb == null) return;

        Vector2 dir = (ball.position - transform.position).normalized;
        dir.y = Mathf.Max(dir.y, upwardKickBias);
        dir.Normalize();

        ballRb.AddForce(dir * kickForce, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts.Length > 0 && collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
        }
    }
}