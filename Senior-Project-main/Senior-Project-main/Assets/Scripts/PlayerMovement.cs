using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    Vector2 moveInput;
    Rigidbody2D myRigidBody;
    Animator myAnimator;
    CapsuleCollider2D myCapsuleCollider;

    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float jumpSpeed = 40f;
     [SerializeField] float fallMultiplier = 2f;
    [SerializeField] float lowJumpMultiplier = 3f;
    [SerializeField] float maxFallSpeed = -30f;

    float dashDuration = 0.1f;
    float dashSpeed = 40f;
    float dashCooldown = 1f;
    bool isDashing = false;
    bool canDash = true;

    bool isGrounded;

    float knockbackForce = 20f;
    float knockbackUpwardForce = 7f;
    float knockbackDuration = 0.5f;
    bool isHit = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigidBody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        myCapsuleCollider = GetComponent<CapsuleCollider2D>();
    }

    void Update()
    {
        CheckGrounded();

        if (!isDashing && !isHit)
        {
            Run();
            FlipSprite();
        }

/*
        // Dash input
        float input = Input.GetAxisRaw("Horizontal");
        if (canDash && Input.GetKeyDown(KeyCode.LeftShift) && input != 0)
        {
            StartCoroutine(Dash(input));
        }
*/
    }

    void FixedUpdate()
    {
        if (!isDashing)
            JumpPhysics();
    }

    
    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void OnJump(InputValue value)
    {
        if (!isGrounded) return;

        if (value.isPressed)
        {
            myRigidBody.linearVelocity = new Vector2(myRigidBody.linearVelocity.x, jumpSpeed);
            isGrounded = false;
        }
    }

    void OnDash(InputValue value)
    {
        if (!canDash || isDashing || isHit) return;

        float direction = 0;

        if (Mathf.Abs(moveInput.x) > 0.01f)
            direction = Mathf.Sign(moveInput.x);
        else
            direction = Mathf.Sign(transform.localScale.x);

        StartCoroutine(Dash(direction));
        
    }
    

    void Run()
    {
        if (isDashing || isHit) return;

        float move = moveInput.x;
        myRigidBody.linearVelocity = new Vector2(move * moveSpeed, myRigidBody.linearVelocity.y);

        bool hasHorizontalSpeed = Mathf.Abs(myRigidBody.linearVelocity.x) > Mathf.Epsilon;
        myAnimator.SetBool("isRunning", hasHorizontalSpeed);
    }

    void FlipSprite()
    {
        bool hasHorizontalSpeed = Mathf.Abs(myRigidBody.linearVelocity.x) > Mathf.Epsilon;
        if (hasHorizontalSpeed)
        {
            transform.localScale = new Vector2(Mathf.Sign(myRigidBody.linearVelocity.x), 1f);
        }
    }

    void JumpPhysics()
    {
        if (myRigidBody.linearVelocity.y < 0)
        {
            myRigidBody.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
        else if (myRigidBody.linearVelocity.y > 0 && !Input.GetKey(KeyCode.Space))
        {
            myRigidBody.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
        }

        if (myRigidBody.linearVelocity.y < maxFallSpeed)
        {
            myRigidBody.linearVelocity = new Vector2(myRigidBody.linearVelocity.x, maxFallSpeed);
        }
    }

    IEnumerator Dash(float direction)
    {
        isDashing = true;
        canDash = false;

        bool isAir = !isGrounded;
        float originalGrav = myRigidBody.gravityScale;

        if (isAir)
            myRigidBody.gravityScale = 0f;

        myRigidBody.linearVelocity = new Vector2(direction * dashSpeed, 0f);

        yield return new WaitForSeconds(dashDuration);

        if (isAir)
            myRigidBody.gravityScale = originalGrav;

        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    void CheckGrounded()
    {
        isGrounded = myCapsuleCollider.IsTouchingLayers(LayerMask.GetMask("Ground"));
    }

    public void Knockback(Vector2 hitDirection)
    {
        if (!gameObject.activeInHierarchy) return;

        StartCoroutine(DoKnockback(hitDirection));
    }

    public IEnumerator DoKnockback(Vector2 hitDirection)
    {
        isHit = true;
        isDashing = false;

        hitDirection.Normalize();

        myRigidBody.linearVelocity = new Vector2(hitDirection.x * knockbackForce, knockbackUpwardForce);

        yield return new WaitForSeconds(knockbackDuration);

        isHit = false;
    }
}
