using UnityEngine;

public class MovingPlatformVertical : MonoBehaviour
{
    [Header("Limites Vertical")]
    [SerializeField] private Transform bottomPoint;
    [SerializeField] private Transform topPoint;

    [Header("Movimento")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float waitAtEnds = 0.3f;
    [SerializeField] private bool startGoingUp = true;

    private Rigidbody2D rb;
    private Rigidbody2D playerRb;
    private bool goingUp;
    private float waitTimer = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.simulated = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        goingUp = startGoingUp;
    }

    void FixedUpdate()
    {
        if (rb == null || bottomPoint == null || topPoint == null) return;

        if (waitTimer > 0f)
        {
            waitTimer -= Time.fixedDeltaTime;
            return;
        }

        Vector2 currentPos = rb.position;
        float targetY = goingUp ? topPoint.position.y : bottomPoint.position.y;
        Vector2 targetPos = new Vector2(currentPos.x, targetY);

        Vector2 nextPos = Vector2.MoveTowards(currentPos, targetPos, moveSpeed * Time.fixedDeltaTime);
        float deltaY = nextPos.y - currentPos.y;

        rb.MovePosition(nextPos);

        // Move o Player junto na vertical enquanto ele estiver em cima da plataforma
        if (playerRb != null && Mathf.Abs(deltaY) > 0.0001f)
        {
            playerRb.position = new Vector2(playerRb.position.x, playerRb.position.y + deltaY);
        }

        if (Mathf.Abs(nextPos.y - targetY) <= 0.001f)
        {
            goingUp = !goingUp;
            waitTimer = waitAtEnds;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                // Player encostou por cima da plataforma
                if (contact.normal.y < -0.5f)
                {
                    playerRb = collision.rigidbody;
                    break;
                }
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (playerRb == null && collision.gameObject.CompareTag("Player"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y < -0.5f)
                {
                    playerRb = collision.rigidbody;
                    break;
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && collision.rigidbody == playerRb)
        {
            playerRb = null;
        }
    }

    void OnDrawGizmos()
    {
        if (bottomPoint != null && topPoint != null)
        {
            Gizmos.color = Color.cyan;
            Vector3 p1 = new Vector3(transform.position.x, bottomPoint.position.y, transform.position.z);
            Vector3 p2 = new Vector3(transform.position.x, topPoint.position.y, transform.position.z);
            Gizmos.DrawLine(p1, p2);
            Gizmos.DrawSphere(p1, 0.12f);
            Gizmos.DrawSphere(p2, 0.12f);
        }
    }
}