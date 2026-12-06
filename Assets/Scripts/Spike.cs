using UnityEngine;

public class Spike : MonoBehaviour
{
    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered) return;

        if (other.CompareTag("Player"))
        {
            hasTriggered = true;

            // Se o seu script Player tiver um método de tomar dano ou morrer,
            // você pode chamar aqui (ex.: other.GetComponent<Player>()?.Die();)
            // e garantir que a HUD e o Game Over sejam atualizados:
            if (GameManager1.instance != null)
            {
                GameManager1.instance.UpdateHealth(0);
            }
            else if (HUD.instance != null)
            {
                HUD.instance.UpdateHearts(0);
            }
        }
    }
}