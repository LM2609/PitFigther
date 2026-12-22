using System.Collections;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;

//makes sure the player has a rigidbody2d
[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    //health bar
    [SerializeField] private Image healthFill;
    public int maxhealth = 5;
    public int health = 5;

    //audio
    [SerializeField] private AudioClip pickUpSound;
    private AudioSource potionSource;

    //general movement and collisions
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
        //get components
        potionSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        trailRenderer = GetComponent<TrailRenderer>();
        playerAttack = GetComponent<PlayerAttack>();

        //set the starting extra jumps value
        extraJumps = extraJumpsValue;

        //get the baseline gravity
        defaultGravityScale = rb.gravityScale;
    }

    void Update()
    {
        //checks if the player is dead
        if (dead)
        {
            //plays the death animation
            animator.Play("Player_Death");
            //stops the code from progressing
            return;
        }

        //checks if the player is on the ground
        if (IsGrounded())
        {
            //resets the extra jump value
            extraJumps = extraJumpsValue;
        }

        //checks if the player is moving left
        if (moveInput < 0)
        {
            //makes the player and their hitboxes face left
            transform.localScale = new Vector3(-0.3f, 0.3f, 1f);
            facingDiretion = -1f;
        }
        //checks if the player is moving right
        else if (moveInput > 0)
        {
            //makes the player and their hitboxes face right
            transform.localScale = new Vector3(0.3f, 0.3f, 1f);
            facingDiretion = 1f;
        }

        //call funtions
        ReadInput();
        SetAnimation();
    }

    private void FixedUpdate()
    {
        //checks if the player is dead
        if (dead)
        {
            //stops the code from progressing
            return;
        }

        //call functions
        Move();
        wallSlide();
    }

    private void ReadInput()
    {
        //gets the current keyboard inputs
        Keyboard kb = Keyboard.current;

        //resets the current movement
        moveInput = 0;

        //checks if "a" is pressed
        if (kb.aKey.isPressed)
        {
            //sets the player to move left
            moveInput = -1f;
        }
        //checks if "d" is pressed
        if(kb.dKey.isPressed)
        {
            //sets the player to move right
            moveInput = 1f;
        }
        //checks if there is an input
        if (moveInput != 0)
        {
            //sets facing direction to the move input
            facingDirection = (int)moveInput;
        }
        //checks if the player is attacking
        if (playerAttack.IsAttacking)
        {
            //stops the player from moving while attacking
            moveInput = 0f;
        }
        //checks if "space" was pressed in this frame
        if (kb.spaceKey.wasPressedThisFrame)
        {
            //begins the jump
            Jump();
        }
        //checks if "left shift" was pressed this frame and if you are able to dash
        if (kb.leftShiftKey.wasPressedThisFrame && canDash)
        {
            //begins dashing
            StartCoroutine(Dash());
        }
    }

    private void Jump()
    {
        //checks if the player is dashing
        if (isDashing)
        {
            //stops the code from progressing
            return;
        }
        //checks if the player is on the ground
        if (IsGrounded())
        {
            //makes the player jump
            rb.linearVelocityY = jumpForce;
        }
        //checks if the player is wall sliding
        else if (isWallSliding)
        {
            //begins the wall jump
            StartCoroutine(WallJump());
        }
        //checks if the player has extra jumps
        else if (extraJumps > 0)
        {
            //makes the player jump
            rb.linearVelocityY = jumpForce;
            //removes an extra jump
            extraJumps--;
        }
    }

    private bool IsGrounded()
    {
        //returns whether the player is within distance of the ground
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void Move()
    {
        //checks if the player is dashing
        if (isDashing)
        {
            //stops the code from progressing
            return;
        }

        //makes the player move in the direction they've input
        rb.linearVelocityX = moveInput * moveSpeed;
    }

    private IEnumerator Dash()
    {
        //the player is now dashing
        isDashing = true;
        //the player can no longer dash
        canDash = false;
        //turns gravity off
        rb.gravityScale = 0;
        //makes the player dash in the direction the are facing
        rb.linearVelocityX = facingDirection * dashSpeed;
        //turns on the trail
        trailRenderer.emitting = true;

        //lets the game run while dashing
        yield return new WaitForSeconds(dashDuration);

        //the player is no longer dashing
        isDashing = false;
        //gravity is put back to normal
        rb.gravityScale = defaultGravityScale;
        //slows the player down
        rb.linearVelocityX *= 0.5f;
        //turns off the trail
        trailRenderer.emitting = false;

        //lets the game run while the dash is on cooldown
        yield return new WaitForSeconds(dashCooldown);
        //the player can now dash
        canDash = true;
    }

    private void SetAnimation()
    {
        //resets the sprite to face the same direction as the player
        spriteRenderer.flipX = false;
        //checks if the player is taking damage
        if (takingDamage)
        {
            //playes the hit animation
            animator.Play("Player_Hit");
        }
        //checks if the player is on the ground and not dashing and not attacking
        else if (IsGrounded() && !isDashing && !playerAttack.IsAttacking)
        {
            //checks if the player is stationary
            if (rb.linearVelocityX == 0)
            {
                //plays the idle animation
                animator.Play("Player_Idle");
            }
            else
            {
                //plays the run animation
                animator.Play("Player_Run");
            }
        }
        //checks if the player is dashing and not attacking
        else if (isDashing && !playerAttack.IsAttacking)
        {
            //plays the dash animation
            animator.Play("Player_Dash");
        }
        //checks if the player is attacking
        else if (playerAttack.IsAttacking)
        {
            //plays the attack animation
            animator.Play("Player_Attack");
        }
        else
        {
            //checks if the player is wall sliding
            if (isWallSliding)
            {
                //flips the player sprite
                spriteRenderer.flipX = true;
                //plays the wall slide animation
                animator.Play("Player_WallSlide");
            }
            //checks if the player is moving up
            else if (rb.linearVelocityY > 0)
            {
                //plays the jump animation
                animator.Play("Player_Jump");
            }
            else
            {
                //plays the fall animation
                animator.Play("Player_Fall");
            }
        }
    }

    private bool isTouchingWall()
    {
        //defines an area to check
        Vector2 checkPos = (Vector2)transform.position + Vector2.right * facingDiretion * wallCheckDistance;
        //returns whether or not a wall is within that area
        return Physics2D.OverlapCircle(checkPos, groundCheckRadius, groundLayer);
    }

    private void wallSlide()
    {
        //sets whether or not the player is wall sliding
        isWallSliding = isTouchingWall() && !IsGrounded() && !isWallJumping;

        //checks if the player is wall sliding
        if (isWallSliding)
        {
            //slows the players decent while on the wall
            rb.linearVelocityY = Mathf.Max(rb.linearVelocityY, -wallSlideSpeed);
        }
    }

    private IEnumerator WallJump()
    {
        //the player is now wall jumping
        isWallJumping = true;
        //reverses the facing direction
        facingDiretion = -facingDiretion;
        //makes the player jump off of the wall
        rb.linearVelocity = new Vector2(facingDiretion * wallJumpForce.x, wallJumpForce.y);

        //lets the game run for the duration of the jump
        yield return new WaitForSeconds(wallJumpDuration);

        //the player is no longer wall jumping
        isWallJumping = false;
    }

    public void TakeDamage(int amount)
    {
        //checks if the player is dead
        if (dead)
        {
            //stops the code from progressing
            return;
        }

        //removes health from the player
        health -= amount;
        //updates the player health bar
        healthFill.fillAmount = (float)health / maxhealth;

        //checks if the player has any life left
        if (health <= 0)
        {
            //sets the player to dead
            dead = true;
        }

        //makes the player flash
        StartCoroutine(DamageFlash());
    }

    private IEnumerator DamageFlash()
    {
        //makes the player red
        spriteRenderer.color = Color.red;
        //sets the player to taking damage
        takingDamage = true;
        //lets the game run for a short time
        yield return new WaitForSeconds(0.1f);
        //the player is no longer taking damage
        takingDamage = false;
        //resets the players colour
        spriteRenderer.color = Color.white;
    }

    public void HealDamage(int amount)
    {
        //plays the sound effect when picking up a potion
        PlayPickUpSound();

        //checks if the player is dead
        if (dead)
        {
            //stops the code from progressing
            return;
        }
        //checks if the health is at max health
        if (health >= maxhealth)
        {
            //stops the code from progressing
            return;
        }

        //heals the player
        health += amount;
        //updates the player health bar
        healthFill.fillAmount = (float)health / maxhealth;

        //makes the player flash green
        StartCoroutine(HealFlash());
    }

    private IEnumerator HealFlash()
    {
        //makes the player green
        spriteRenderer.color = Color.green;
        //lets the game run for a short time
        yield return new WaitForSeconds(0.1f);
        //restes the players colour
        spriteRenderer.color = Color.white;
    }

    //plays the pickup sound
    public void PlayPickUpSound()
    {
        potionSource.PlayOneShot(pickUpSound);
    }
}