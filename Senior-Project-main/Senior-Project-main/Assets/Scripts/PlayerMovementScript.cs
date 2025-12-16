using System;
using System.Collections;
using System.Numerics;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Quaternion = UnityEngine.Quaternion;
using Vector2 = UnityEngine.Vector2;

public class PlayerMovementScript : MonoBehaviour
{
    float moveSpeed = 20f;
    float jumpSpeed = 35f;
    bool jumped;
    bool isGrounded;
    [SerializeField] float jumpCooldown = 0.1f;
    float jumpCooldownTimer = 0f;
    bool facingRight = true;
    private Rigidbody2D rb;
    
     float dashDuration = 0.3f;
    float dashSpeed = 40f;
    float dashCooldown = 1f;
    bool isDashing = false;
    bool canDash = true;
    
    public Transform groundCheck;
    public LayerMask groundLayer;
    
    [SerializeField] float fallMultiplier = 5f;
    [SerializeField] float lowJumpMultiplier = 8f;
    [SerializeField] float maxFallSpeed = -40f;

    public Animator anim;

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float input = Input.GetAxisRaw("Horizontal");
    
        CheckIfGrounded();

        //reset jump timer
        if (jumpCooldownTimer > 0)
            jumpCooldownTimer -= Time.deltaTime;
        
        Jump();

        //checks dash input
        if (canDash && Input.GetKeyDown(KeyCode.LeftShift) && input != 0)
        {
            StartCoroutine(Dash(input));
        }
    }

    void FixedUpdate()
    {
        JumpPhysics();
        Movement();
    }

    void Movement()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");

        //checks character orientation and changes which side is "front" 
        if (moveInput > 0)
        {
            transform.localRotation = Quaternion.Euler(0, 0, 0);
            facingRight = true;
        }
        else if (moveInput < 0)
        {
            transform.localRotation = Quaternion.Euler(0, 180, 0);
            facingRight = false;
        }
        else
        {
            if (facingRight)
                transform.localRotation = Quaternion.Euler(0, 0, 0);
            else
                transform.localRotation = Quaternion.Euler(0, 180, 0);
        }

        //checks if character dashes so as to not override velocity
        if (!isDashing)
        {
            rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
            //anim.SetFloat("Speed", Mathf.Abs(moveInput));
        }
    }

    void CheckIfGrounded()
    {
        //checks to see if character is on the ground to allow for jump 
        bool wasGrounded = isGrounded;

        isGrounded = Physics2D.Raycast(groundCheck.position, Vector2.down, 0.2f, groundLayer);

        if (!wasGrounded && isGrounded)
        {
            jumpCooldownTimer = jumpCooldown;
            anim.SetBool("IsJumping", false);
        }

        if (!isGrounded && jumped)
            {
                jumped = false;
            }
    }

    void Jump()
    {
        //checks if grounded and also cooldown timer is reset to allow for jump
        //might change for double jump later down the road
        if (isGrounded /*&& jumpCooldownTimer <= 0*/)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                print("HELP");
                jumped = true;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
                anim.SetBool("IsJumping", true);
            }
        }
    }

    void JumpPhysics()
    {
        //jump physics to allow for different heights between holding space and just tapping it
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetKey(KeyCode.Space))
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
        }

        if (rb.linearVelocity.y < maxFallSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxFallSpeed);
        }
        Debug.Log(rb.linearVelocityY);
    }

    IEnumerator Dash(float direction)
    {
        isDashing = true;
        canDash = false;

        //checks if the dash is in the air or not, to decide whether or not to remove gravity 
        // to keep vertical velocity from being lost in air
        bool isAir = !isGrounded;
        float originalGrav = rb.gravityScale;

        if (isAir)
            rb.gravityScale = 0f;

        rb.linearVelocity = new Vector2(direction * dashSpeed, rb.linearVelocity.y);

        //duration of dash, before resetting character speed to normal
        yield return new WaitForSeconds(dashDuration);

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        if (isAir)
            rb.gravityScale = originalGrav;
 
        isDashing = false;

        //cooldown period before allowing dash again
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}
