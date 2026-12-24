
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public InputActionAsset InputActions;

    private InputAction moveAction;
    private InputAction jumpAction;

    private Vector2 moveAmount;
    private Rigidbody2D playerRigidbody;

    [Header("Movement")]
    public float walkSpeed = 10f;

    [Header("Jump")]
    public float jumpSpeed = 12f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private bool isGrounded;

    public bool playerIsAlive = true;

    void Awake()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();

        moveAction = InputActions.FindActionMap("Player").FindAction("Move");
        jumpAction = InputActions.FindActionMap("Player").FindAction("Jump");
    }

    void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }

    void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }

    void Update()
    {
        if (!playerIsAlive)
            return;

        moveAmount = moveAction.ReadValue<Vector2>();

        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        if (jumpAction.WasPressedThisFrame() && isGrounded)
        {
            Jump();
        }
    }

    void FixedUpdate()
    {
        if (!playerIsAlive)
            return;

        Walking();
    }

    private void Walking()
    {
        playerRigidbody.linearVelocity = new Vector2(
            moveAmount.x * walkSpeed,
            playerRigidbody.linearVelocity.y
        );
    }

    private void Jump()
    {
        playerRigidbody.linearVelocity = new Vector2(
            playerRigidbody.linearVelocity.x,
            jumpSpeed
        );
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(
                groundCheck.position,
                groundCheckRadius
            );
        }
    }
}

