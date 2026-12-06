using UnityEngine;

public class BossHazardDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float hitCooldown = 0.75f;

    private float nextDamageTime = 0f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDamagePlayer(other.gameObject);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamagePlayer(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    private void TryDamagePlayer(GameObject target)
    {
        if (Time.time < nextDamageTime) return;
        if (!target.CompareTag("Player")) return;

        nextDamageTime = Time.time + hitCooldown;

        // Tenta métodos comuns de dano no Player ou em componentes filhos/pais
        target.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
        target.SendMessage("DamagePlayer", damage, SendMessageOptions.DontRequireReceiver);
        target.SendMessage("TakeHit", damage, SendMessageOptions.DontRequireReceiver);

        Debug.Log($"[BossHazardDamage] Acertou o Player em {gameObject.name} (-{damage}).");
    }
}