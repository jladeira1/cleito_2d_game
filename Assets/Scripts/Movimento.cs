
using UnityEngine;
using UnityEngine.InputSystem;

public class Movimento : MonoBehaviour
{
    [Header("Movimentação")]
    [SerializeField] private float speed = 5f;

    [Header("Pulo")]
    [SerializeField] private float jumpForce = 7f;

    private InputAction moveAction;
    private InputAction jumpAction;

    private Rigidbody2D rb;
    private bool grounded;
    private SpriteRenderer sr;

    private void Awake()
    {
        // Obtém o Rigidbody2D e o SpriteRenderer do personagem.
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        // Localiza as ações de movimento e pulo.
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
    }

    private void OnEnable()
    {
        // Ativa as ações de entrada.
        moveAction?.Enable();
        jumpAction?.Enable();
    }

    private void OnDisable()
    {
        // Desativa as ações de entrada.
        moveAction?.Disable();
        jumpAction?.Disable();
    }

    private void Update()
    {
        // Pula somente quando está no chão.
        if (jumpAction != null &&
            jumpAction.WasPressedThisFrame() &&
            grounded)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            grounded = false;
        }
    }

    private void FixedUpdate()
    {
        // Lê apenas o eixo horizontal.
        float horizontal = moveAction != null
            ? moveAction.ReadValue<Vector2>().x
            : 0f;

        // Altera a velocidade horizontal,
        // preservando a velocidade vertical da física.
        rb.linearVelocity = new Vector2(
            horizontal * speed,
            rb.linearVelocity.y
        );

        // Espelha o sprite conforme a direção.
        // flipX verdadeiro = personagem olhando para a esquerda.
        // Se horizontal for 0, mantém a última direção.
        if (horizontal > 0)
            sr.flipX = false;
        else if (horizontal < 0)
            sr.flipX = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Permite pular ao tocar no chão.
        if (collision.gameObject.CompareTag("Ground"))
            grounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        // Impede pulo quando o personagem deixa o chão.
        if (collision.gameObject.CompareTag("Ground"))
            grounded = false;
    }
}