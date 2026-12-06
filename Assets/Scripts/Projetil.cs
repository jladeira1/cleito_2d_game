using UnityEngine;

public class Projetil : MonoBehaviour
{
    public float speed = 5f;
    public float tempoVida = 3f;

    private Rigidbody2D rig;
    public bool hasHit = false;

    void Start()
    {
        rig = GetComponent<Rigidbody2D>();

        if (rig != null)
        {
            rig.linearVelocity = transform.right * speed;
        }

        Destroy(gameObject, tempoVida);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;

        // 1. Tenta acertar o FinalBossController (no objeto ou no pai)
        FinalBossController boss = other.GetComponent<FinalBossController>();
        if (boss == null)
        {
            boss = other.GetComponentInParent<FinalBossController>();
        }

        if (boss != null)
        {
            hasHit = true;
            boss.TakeDamage(1);
            Destroy(gameObject);
            return;
        }

        // 2. Mantém o comportamento normal para inimigos comuns
        if (other.CompareTag("Enemy"))
        {
            hasHit = true;

            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.EnermyTakeDamage(1);
            }

            Destroy(gameObject);
        }
        else if (other.gameObject.layer == 8)
        {
            hasHit = true;
            Destroy(gameObject);
        }
    }
}