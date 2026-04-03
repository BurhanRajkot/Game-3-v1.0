using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float jumpSpeed = 5f;
    [SerializeField] float climbSpeed = 5f;

    Vector2 movementInput;
    Rigidbody2D rb;
    Animator animator;
    CapsuleCollider2D CapsuleCollider2D;
    float gravityScaleAtStart;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        CapsuleCollider2D = GetComponent<CapsuleCollider2D>();
        gravityScaleAtStart = rb.gravityScale;
    }

    void Update()
    {
        Run();
        FlipSprite();
    }

    void OnMove(InputValue value)
    {
        movementInput = value.Get<Vector2>();
    }

    void Run()
    {
        PlayerMovementUpdate();
        PlayerAnimation();
        ClimbLadder();
    }

    void FlipSprite()
    {
        bool hasHorizontalSpeed = Mathf.Abs(rb.linearVelocity.x) > Mathf.Epsilon;
        if (hasHorizontalSpeed)
        {
            transform.localScale = new Vector2(Mathf.Sign(rb.linearVelocity.x), 1f);
        }
    }

    //This shit caused me soo many fucking problems no jump animations still fked up the game .
    void OnJump(InputValue value)
    {
        if (!CapsuleCollider2D.IsTouchingLayers(LayerMask.GetMask("Ground", "Climbing")))
        {
            return;
        }

        if (value.isPressed)
        {
            rb.linearVelocity += new Vector2(0f, jumpSpeed);
        }
    }


    //This Mathf.Epsilon conding is to check if the given no is +1 or -1 .  
    void PlayerAnimation()
    {
        bool hasHorizontalSpeed = Mathf.Abs(rb.linearVelocity.x) > Mathf.Epsilon;
        animator.SetBool("isRunning", hasHorizontalSpeed);
    }

    void PlayerMovementUpdate()
    {
        Vector2 playerVelocity = new Vector2(movementInput.x * moveSpeed, rb.linearVelocity.y);
        rb.linearVelocity = playerVelocity;
    }

    void ClimbLadder()
    {
        if (!CapsuleCollider2D.IsTouchingLayers(LayerMask.GetMask("Climbing")))
        {
            rb.gravityScale = gravityScaleAtStart;
            animator.SetBool("isClimbing", false); // ← stops climb animation when off ladder
            return;
        }

        rb.gravityScale = 0f;
        Vector2 climbVelocity = new Vector2(rb.linearVelocity.x, movementInput.y * climbSpeed);
        rb.linearVelocity = climbVelocity;

        bool hasVerticalSpeed = Mathf.Abs(movementInput.y) > Mathf.Epsilon;
        animator.SetBool("isClimbing", hasVerticalSpeed); // ← plays climb animation when moving on ladder
    }
}