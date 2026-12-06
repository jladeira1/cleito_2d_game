using UnityEngine;

// ZonaDeMorte.cs
// Atribuído a uma área invisível posicionada abaixo da fase.
// Quando o jogador cai nela: perde uma vida e volta ao ponto de respawn.
// Versão: Unity 6.3 LTS (6000.3)

public class ZonaDeMorte : MonoBehaviour
{
    [Header("Configurações")]
    public Vector3 posicaoRespawn;         // ponto onde o jogador reaparece

    [Header("Efeitos (opcional)")]
    public AudioClip somMorte;             // som tocado ao cair

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Player"))
        {
            if (somMorte != null)
            {
                AudioSource.PlayClipAtPoint(somMorte, transform.position);
            }

            // Leva o personagem de volta ao ponto seguro.
            outro.transform.position = posicaoRespawn;

            // Zera a velocidade para ele não continuar caindo.
            Rigidbody2D rb = outro.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }

            GameManager.PerderVida();
        }
    }
}
