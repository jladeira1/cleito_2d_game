using System.Collections;
using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    [Header("Tempos")]
    [SerializeField] private float delayBeforeShake = 0.2f; // Pausa curta antes de começar a tremer
    [SerializeField] private float shakeDuration = 1.3f;    // Tempo total tremendo antes de cair

    [Header("Tremedeira Progressiva")]
    [SerializeField] private float minShake = 0.01f;        // Tremor inicial bem leve
    [SerializeField] private float maxShake = 0.12f;        // Tremor forte no final

    [Header("Queda Infinita")]
    [SerializeField] private float initialFallSpeed = 2f;   // Velocidade inicial ao ceder
    [SerializeField] private float fallAcceleration = 25f;  // Aceleração para despencar rápido

    private BoxCollider2D boxCollider;
    private bool isTriggered = false;

    void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();

        // Garante que a plataforma comece sólida para suportar o Player
        if (boxCollider != null)
        {
            boxCollider.enabled = true;
            boxCollider.isTrigger = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isTriggered) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            // Verifica se o Player encostou por cima da plataforma
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y < -0.5f)
                {
                    isTriggered = true;
                    StartCoroutine(FallSequence());
                    break;
                }
            }
        }
    }

    private IEnumerator FallSequence()
    {
        Vector3 originalPosition = transform.position;

        // 1. Suporta o Player por alguns instantes antes de começar a tremer
        yield return new WaitForSeconds(delayBeforeShake);

        // 2. Tremedeira progressiva (começa fraca e vai aumentando até cair)
        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            // Progresso de 0.0 (início) até 1.0 (fim da tremedeira)
            float progress = elapsed / shakeDuration;

            // Interpola a força do tremor do mínimo ao máximo conforme o tempo passa
            float currentIntensity = Mathf.Lerp(minShake, maxShake, progress);

            float offsetX = Random.Range(-currentIntensity, currentIntensity);
            float offsetY = Random.Range(-currentIntensity * 0.3f, currentIntensity * 0.3f);

            transform.position = originalPosition + new Vector3(offsetX, offsetY, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Volta ao centro exato antes de despencar
        transform.position = originalPosition;

        // 3. Desativa o collider da plataforma:
        //    - O Player deixa de ter apoio e cai normalmente, parando nas outras plataformas/chão
        //    - A plataforma ignora absolutamente todas as colisões, bordas e objetos
        if (boxCollider != null)
        {
            boxCollider.enabled = false;
        }

        // 4. Cai infinitamente para baixo acelerando
        float currentSpeed = initialFallSpeed;
        while (true)
        {
            currentSpeed += fallAcceleration * Time.deltaTime;
            transform.position += Vector3.down * currentSpeed * Time.deltaTime;
            yield return null;
        }
    }
}