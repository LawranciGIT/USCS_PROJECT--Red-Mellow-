using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 7f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody rb;
    private PlayerInputReader inputReader;

    private bool isGrounded;

    private void Awake()
    {
        // Obtém os componentes necessários do próprio Player.
        rb = GetComponent<Rigidbody>();
        inputReader = GetComponent<PlayerInputReader>();
    }

    private void Update()
    {
        // Verifica se existe chão abaixo do Player.
        CheckGround();
    }

    private void FixedUpdate()
    {
        // Movimento e física do Rigidbody são processados no FixedUpdate.
        HandleMovement();
        HandleJump();
    }

    private void CheckGround()
    {
        // Verifica se existe algum collider dentro da pequena esfera do GroundCheck.
        isGrounded = Physics.CheckSphere(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    private void HandleMovement()
    {
        // Mantém a velocidade atual nos eixos X e Y.
        Vector3 velocity = rb.velocity;

        // O movimento do jogador acontece exclusivamente no eixo Z.
        velocity.z = inputReader.MoveInput * moveSpeed;

        // Aplica a nova velocidade ao Rigidbody.
        rb.velocity = velocity;
    }

    private void HandleJump()
    {
        // Não permite pular enquanto o Player estiver no ar.
        if (!isGrounded)
        {
            return;
        }

        // Não faz nada se o jogador não solicitou um pulo.
        if (!inputReader.JumpRequested)
        {
            return;
        }

        // Consome o pedido para que o mesmo pulo não seja processado novamente.
        inputReader.ConsumeJump();

        // Aplica uma força instantânea para cima no eixo Y.
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private void OnDrawGizmosSelected()
    {
        // Desenha uma esfera na Scene View para mostrar visualmente o GroundCheck.
        if (groundCheck == null)
        {
            return;
        }

        Gizmos.DrawWireSphere(
            groundCheck.position,
            groundCheckRadius
        );
    }
}