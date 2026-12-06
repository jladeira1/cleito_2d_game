using System.Collections;
using UnityEngine;

public class FinalBossController : MonoBehaviour
{
    [Header("Vida do Chefe")]
    [SerializeField] private int maxHealth = 5;
    private int currentHealth;

    [Header("Recompensa / Saída da Fase")]
    [SerializeField] private GameObject trophyObject;

    [Header("Movimento Flutuante")]
    [SerializeField] private float hoverAmplitude = 0.25f;
    [SerializeField] private float hoverSpeed = 2f;
    private Vector3 basePosition;

    [Header("Animações")]
    [SerializeField] private Animator animator;
    [SerializeField] private string blinkTrigger = "Blink";
    [SerializeField] private string hitTrigger = "Hit";
    [SerializeField] private string slamTrigger = "SlamAttack";
    [SerializeField] private string horizontalSlamTrigger = "SlamAttack";
    [SerializeField] private float minBlinkInterval = 2.5f;
    [SerializeField] private float maxBlinkInterval = 5.5f;

    [Header("Loop Aleatório de Ataques")]
    [SerializeField] private float minTimeBetweenAttacks = 1.8f;
    [SerializeField] private float maxTimeBetweenAttacks = 3.5f;

    [Header("Ataque 1 - Queda da Parede Vertical (Só desce)")]
    [SerializeField] private Transform verticalSpikeWall;
    [SerializeField] private Transform verticalWallStartPoint;
    [SerializeField] private Transform verticalWallEndPoint;
    [SerializeField] private float slamImpactDelay = 0.22f;
    [SerializeField] private float verticalWallFallSpeed = 12f;

    [Header("Ataque 2 - Batida no Ponto A ou B + Parede Horizontal")]
    [SerializeField] private Transform horizontalSpikeWall;
    [SerializeField] private Transform horizontalPointA;
    [SerializeField] private Transform horizontalPointB;
    [SerializeField] private Transform horizontalSpawnPoint;
    [SerializeField] private Transform horizontalEndPoint;
    [SerializeField] private float horizontalSlamDelay = 0.22f;
    [SerializeField] private float horizontalMoveSpeed = 13f;

    [Header("Slam / Camera Shake")]
    [SerializeField] private Transform slamLandingPoint;
    [SerializeField] private float slamRecoverDelay = 0.15f;
    [SerializeField] private float slamRiseDuration = 0.45f;
    [SerializeField] private float shakeDuration = 0.25f;
    [SerializeField] private float shakeMagnitude = 0.22f;

    private Vector3 slamOffset = Vector3.zero;
    private float hoverWeight = 1f;

    private float blinkTimer;
    private float attackTimer;
    private int lastAttackIndex = -1;
    private bool nextIsPointA;
    private bool isAttacking = false;
    private bool isDead = false;

    void Awake()
    {
        currentHealth = maxHealth;
        basePosition = transform.position;
        nextIsPointA = Random.Range(0, 2) == 0;

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        if (verticalSpikeWall != null)
        {
            verticalSpikeWall.gameObject.SetActive(false);
        }

        if (horizontalSpikeWall != null)
        {
            horizontalSpikeWall.gameObject.SetActive(false);
        }

        if (trophyObject != null)
        {
            trophyObject.SetActive(false);
        }
    }

    void Start()
    {
        blinkTimer = Random.Range(minBlinkInterval, maxBlinkInterval);
        attackTimer = Random.Range(minTimeBetweenAttacks, maxTimeBetweenAttacks);
    }

    void Update()
    {
        if (isDead) return;

        float offsetY = Mathf.Sin(Time.time * hoverSpeed) * hoverAmplitude * hoverWeight;
        transform.position = basePosition + new Vector3(0f, offsetY, 0f) + slamOffset;

        if (isAttacking) return;

        blinkTimer -= Time.deltaTime;
        if (blinkTimer <= 0f)
        {
            TriggerBlink();
            blinkTimer = Random.Range(minBlinkInterval, maxBlinkInterval);
        }

        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            int chosenAttack = ChooseRandomAttack();
            StartCoroutine(ExecuteAttack(chosenAttack));
        }
    }

    private int ChooseRandomAttack()
    {
        int next = Random.Range(0, 2);
        if (next == lastAttackIndex && Random.value < 0.75f)
        {
            next = (next == 0) ? 1 : 0;
        }
        lastAttackIndex = next;
        return next;
    }

    private IEnumerator ExecuteAttack(int attackIndex)
    {
        isAttacking = true;

        if (attackIndex == 0)
        {
            yield return StartCoroutine(VerticalSpikeWallAttack());
        }
        else
        {
            yield return StartCoroutine(HorizontalSpikeWallAttack());
        }

        attackTimer = Random.Range(minTimeBetweenAttacks, maxTimeBetweenAttacks);
        isAttacking = false;
    }

    private void TriggerBlink()
    {
        if (animator != null && !string.IsNullOrEmpty(blinkTrigger))
        {
            animator.SetTrigger(blinkTrigger);
        }
    }

    public void TakeDamage(int damage)
    {
        ReceiveHit(damage);
    }

    public void ApplyDamage(int damage)
    {
        ReceiveHit(damage);
    }

    public void OnHit(int damage = 1)
    {
        ReceiveHit(damage);
    }

    private void ReceiveHit(int damage)
    {
        if (isDead) return;

        int amount = Mathf.Max(1, damage);
        currentHealth -= amount;
        Debug.Log($"[Boss] Dano recebido: {amount} | Vida restante: {currentHealth}/{maxHealth}");

        if (animator != null && !string.IsNullOrEmpty(hitTrigger))
        {
            animator.SetTrigger(hitTrigger);
        }

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    // Ataque 1: Bate no chão, solta a parede vertical rapidamente e sobe de volta
    private IEnumerator VerticalSpikeWallAttack()
    {
        if (animator != null && !string.IsNullOrEmpty(slamTrigger))
        {
            animator.SetTrigger(slamTrigger);
        }

        Vector3 targetDelta = (slamLandingPoint != null)
            ? slamLandingPoint.position - basePosition
            : Vector3.zero;

        yield return StartCoroutine(SlamDropAndShake(targetDelta, slamImpactDelay));

        Coroutine riseRoutine = StartCoroutine(RecoverToHover(targetDelta));

        if (verticalSpikeWall != null && verticalWallStartPoint != null && verticalWallEndPoint != null)
        {
            Vector3 startPos = new Vector3(
                verticalSpikeWall.position.x,
                verticalWallStartPoint.position.y,
                verticalSpikeWall.position.z
            );
            Vector3 endPos = new Vector3(
                verticalSpikeWall.position.x,
                verticalWallEndPoint.position.y,
                verticalSpikeWall.position.z
            );

            verticalSpikeWall.position = startPos;
            verticalSpikeWall.gameObject.SetActive(true);

            while (Vector3.Distance(verticalSpikeWall.position, endPos) > 0.02f)
            {
                verticalSpikeWall.position = Vector3.MoveTowards(
                    verticalSpikeWall.position,
                    endPos,
                    verticalWallFallSpeed * Time.deltaTime
                );
                yield return null;
            }

            verticalSpikeWall.position = endPos;
            verticalSpikeWall.gameObject.SetActive(false);
        }

        yield return riseRoutine;
    }

    // Ataque 2: Alterna de forma equilibrada entre Ponto A e Ponto B, bate e dispara a parede horizontal logo em seguida
    private IEnumerator HorizontalSpikeWallAttack()
    {
        if (horizontalSpikeWall == null || horizontalSpawnPoint == null || horizontalEndPoint == null)
            yield break;

        Transform chosenHitPoint = null;
        if (horizontalPointA != null && horizontalPointB != null)
        {
            chosenHitPoint = nextIsPointA ? horizontalPointA : horizontalPointB;
            nextIsPointA = !nextIsPointA;
        }
        else if (horizontalPointA != null)
        {
            chosenHitPoint = horizontalPointA;
        }
        else if (horizontalPointB != null)
        {
            chosenHitPoint = horizontalPointB;
        }

        if (animator != null && !string.IsNullOrEmpty(horizontalSlamTrigger))
        {
            animator.SetTrigger(horizontalSlamTrigger);
        }

        Vector3 slamDelta = (chosenHitPoint != null)
            ? chosenHitPoint.position - basePosition
            : Vector3.zero;

        yield return StartCoroutine(SlamDropAndShake(slamDelta, horizontalSlamDelay));

        Coroutine riseRoutine = StartCoroutine(RecoverToHover(slamDelta));

        Vector3 startPos = new Vector3(
            horizontalSpawnPoint.position.x,
            horizontalSpawnPoint.position.y,
            horizontalSpikeWall.position.z
        );
        Vector3 endPos = new Vector3(
            horizontalEndPoint.position.x,
            horizontalSpawnPoint.position.y,
            horizontalSpikeWall.position.z
        );

        horizontalSpikeWall.position = startPos;
        horizontalSpikeWall.gameObject.SetActive(true);

        while (Vector3.Distance(horizontalSpikeWall.position, endPos) > 0.02f)
        {
            horizontalSpikeWall.position = Vector3.MoveTowards(
                horizontalSpikeWall.position,
                endPos,
                horizontalMoveSpeed * Time.deltaTime
            );
            yield return null;
        }

        horizontalSpikeWall.position = endPos;
        horizontalSpikeWall.gameObject.SetActive(false);

        yield return riseRoutine;
    }

    private IEnumerator SlamDropAndShake(Vector3 targetDelta, float impactDelay)
    {
        float dropDuration = Mathf.Max(0.01f, impactDelay);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / dropDuration;
            float k = Mathf.Clamp01(t);
            slamOffset = Vector3.Lerp(Vector3.zero, targetDelta, k * k);
            hoverWeight = 1f - k;
            yield return null;
        }

        slamOffset = targetDelta;
        hoverWeight = 0f;

        if (CameraShake.instance != null)
        {
            CameraShake.instance.Shake(shakeDuration, shakeMagnitude);
        }
    }

    private IEnumerator RecoverToHover(Vector3 fromDelta)
    {
        if (slamRecoverDelay > 0f)
        {
            yield return new WaitForSeconds(slamRecoverDelay);
        }

        float t = 0f;
        float duration = Mathf.Max(0.01f, slamRiseDuration);

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
            slamOffset = Vector3.Lerp(fromDelta, Vector3.zero, k);
            hoverWeight = k;
            yield return null;
        }

        slamOffset = Vector3.zero;
        hoverWeight = 1f;
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;
        Debug.Log("[Boss] Vida zerada -> Morrendo e ativando Troféu.");

        StopAllCoroutines();

        if (verticalSpikeWall != null)
            verticalSpikeWall.gameObject.SetActive(false);

        if (horizontalSpikeWall != null)
            horizontalSpikeWall.gameObject.SetActive(false);

        if (trophyObject != null)
        {
            trophyObject.SetActive(true);
        }

        if (GameManager1.instance != null)
        {
            GameManager1.instance.OnEnemyDefeated();
        }

        Destroy(gameObject);
    }
}