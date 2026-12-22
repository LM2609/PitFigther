using System.Collections;
using System.Diagnostics.Metrics;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    [SerializeField] private Image healthFill;
    [SerializeField] private AudioClip pickUpSound;
    private AudioSource potionSource;

    public int maxhealth = 5;
    public int health = 5;
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float dashSpeed = 20f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 0.5f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    public int extraJumpsValue = 1;
    public float wallSlideSpeed = 2f;
    public float wallCheckDistance = 0.15f;
    public Vector2 wallJumpForce = new Vector2(10f, 14f);
    public float wallJumpDuration = 0.2f;

    public bool dead {get;private set;}
    public bool takingDamage {get;private set;}

    private float moveInput;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private TrailRenderer trailRenderer;
    private PlayerAttack playerAttack;
    private int extraJumps;
    private bool isWallSliding;
    private bool isWallJumping;
    private float facingDiretion;
    private int facingDirection = 1;
    private float defaultGravityScale;
    private bool isDashing;
    private bool canDash = true;

    void Start()
    {
        potionSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        extraJumps = extraJumpsValue;
        spriteRenderer = GetComponent<SpriteRenderer>();
        trailRenderer = GetComponent<TrailRenderer>();
        defaultGravityScale = rb.gravityScale;
        playerAttack = GetComponent<PlayerAttack>();
    }

    void Update()
    {
        if (dead)
        {
            animator.Play("Player_Death");
            return;
        }

        if (IsGrounded())
        {
            extraJumps = extraJumpsValue;
        }

        if (moveInput < 0)
        {
            transform.localScale = new Vector3(-0.3f, 0.3f, 1f);
            facingDiretion = -1f;
        }
        else if (moveInput > 0)
        {
            transform.localScale = new Vector3(0.3f, 0.3f, 1f);
            facingDiretion = 1f;
        }

        ReadInput();
        SetAnimation();
    }

    private void FixedUpdate()
    {
        if (dead)
        {
            return;
        }

        Move();
        wallSlide();
    }

    private void ReadInput()
    {
        Keyboard kb = Keyboard.current;

        moveInput = 0;

        if (kb.aKey.isPressed)
        {
            moveInput = -1f;
        }
        if(kb.dKey.isPressed)
        {
            moveInput = 1f;
        }
        if (moveInput != 0)
        {
            facingDirection = (int)moveInput;
        }

        if (playerAttack.IsAttacking)
        {
            moveInput = 0f;
        }

        if (kb.spaceKey.wasPressedThisFrame)
        {
            Jump();
        }
        if (kb.leftShiftKey.wasPressedThisFrame && canDash)
        {
            StartCoroutine(Dash());
        }
    }

    private void Jump()
    {
        if (isDashing)
        {
            return;
        }

        if (IsGrounded())
        {
            rb.linearVelocityY = jumpForce;
        }
        else if (isWallSliding)
        {
            StartCoroutine(WallJump());
        }
        else if (extraJumps > 0)
        {
            rb.linearVelocityY = jumpForce;
            extraJumps--;
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void Move()
    {
        if (isDashing)
        {
            return;
        }

        rb.linearVelocityX = moveInput * moveSpeed;
    }

    private IEnumerator Dash()
    {
        isDashing = true;
        canDash = false;
        rb.gravityScale = 0;
        rb.linearVelocityX = facingDirection * dashSpeed;
        trailRenderer.emitting = true;

        yield return new WaitForSeconds(dashDuration);

        isDashing = false;
        rb.gravityScale = defaultGravityScale;
        rb.linearVelocityX *= 0.5f;
        trailRenderer.emitting = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    private void SetAnimation()
    {
        spriteRenderer.flipX = false;
        if (takingDamage)
        {
            animator.Play("Player_Hit");
        }
        else if (IsGrounded() && !isDashing && !playerAttack.IsAttacking)
        {
            if (rb.linearVelocityX == 0)
            {
                animator.Play("Player_Idle");
            }
            else
            {
                animator.Play("Player_Run");
            }
        }
        else if (isDashing && !playerAttack.IsAttacking)
        {
            animator.Play("Player_Dash");
        }
        else if (playerAttack.IsAttacking)
        {
            animator.Play("Player_Attack");
        }
        else
        {
            if (isWallSliding)
            {
                spriteRenderer.flipX = true;
                animator.Play("Player_WallSlide");
            }
            else if (rb.linearVelocityY > 0)
            {
                animator.Play("Player_Jump");
            }
            else
            {
                animator.Play("Player_Fall");
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Damage")
        {
            health -= 25;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            StartCoroutine(BlinkRed());
        }
    }

    private IEnumerator BlinkRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;
    }

    private bool isTouchingWall()
    {
        Vector2 checkPos = (Vector2)transform.position + Vector2.right * facingDiretion * wallCheckDistance;
        return Physics2D.OverlapCircle(checkPos, groundCheckRadius, groundLayer);
    }

    private void wallSlide()
    {
        isWallSliding = isTouchingWall() && !IsGrounded() && !isWallJumping;

        if (isWallSliding)
        {
            rb.linearVelocityY = Mathf.Max(rb.linearVelocityY, -wallSlideSpeed);
        }
    }

    private IEnumerator WallJump()
    {
        isWallJumping = true;
        facingDiretion = -facingDiretion;
        rb.linearVelocity = new Vector2(facingDiretion * wallJumpForce.x, wallJumpForce.y);

        yield return new WaitForSeconds(wallJumpDuration);

        isWallJumping = false;
    }

    public void TakeDamage(int amount)
    {
        if (dead)
        {
            return;
        }

        health -= amount;
        healthFill.fillAmount = (float)health / maxhealth;

        if (health <= 0)
        {
            dead = true;
        }

        StartCoroutine(DamageFlash());
    }

    private IEnumerator DamageFlash()
    {
        spriteRenderer.color = Color.red;
        takingDamage = true;
        yield return new WaitForSeconds(0.1f);
        takingDamage = false;
        spriteRenderer.color = Color.white;
    }

    public void HealDamage(int amount)
    {
        PlayPickUpSound();

        if (dead)
        {
            return;
        }
        if (health >= maxhealth)
        {
            return;
        }

        health += amount;
        healthFill.fillAmount = (float)health / maxhealth;

        StartCoroutine(HealFlash());
    }

    private IEnumerator HealFlash()
    {
        spriteRenderer.color = Color.green;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;
    }

    public void PlayPickUpSound()
    {
        potionSource.PlayOneShot(pickUpSound);
    }
}