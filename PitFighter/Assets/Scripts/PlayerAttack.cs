using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    //audio
    [SerializeField] private AudioClip swordSwing;
    [SerializeField] private AudioClip footStep;
    [SerializeField] private AudioClip jumpSound;
    private AudioSource playerSource;

    //attacking
    public int damage = 1;
    public Vector2 attackOffset = new Vector2(0.8f, 0.0f);
    public float attackRange = 0.6f;
    public LayerMask enemyLayer;
    public float hitDelay = 0.1f;
    public float attackDuration = 0.3f;
    public float cooldown = 0.2f;
    public bool IsAttacking {get; private set;}
    private bool canAttack = true;

    private Player player;
    private SpriteRenderer spriteRenderer;
   
    private void Awake()
    {
        //get components
        playerSource = GetComponent<AudioSource>();
        player = GetComponent<Player>();
    }

    void Update()
    {
        //stop if the player is dead
        if (player.dead)
        {
            return;
        }

        //check for attack input and whether you can attack
        if (canAttack && Mouse.current.leftButton.wasPressedThisFrame)
        {
            //begin attacking
            StartCoroutine(Attack());
        }
    }

    private IEnumerator Attack()
    {
        //you can no longer attack
        canAttack = false;
        //you are attacking
        IsAttacking = true;
        //play attack sound
        playerSource.PlayOneShot(swordSwing);

        //let the game run until the hit is to be dealt
        yield return new WaitForSeconds(hitDelay);

        //deal damage to the enemy
        DealDamage();

        //let the game run until the attack is supposed to end
        yield return new WaitForSeconds(attackDuration - hitDelay);
        //you are no longer attacking
        IsAttacking = false;

        //let the game run until you can attack again
        yield return new WaitForSeconds(cooldown);
        //you can now attack
        canAttack = true;
    }

    private void DealDamage()
    {
        //check the area infront of you for enemies and store any found
        Collider2D[] hits = Physics2D.OverlapCircleAll(AttackPosition(), attackRange, enemyLayer);

        //loop through each enemy
        foreach (Collider2D hit in hits)
        {
            //get each enemies instance
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();

            //check that each enemy has an enemyhealth script
            if (enemy != null)
            {
                //activate the enemies damage function
                enemy.TakeDamage(damage);
            }
        }
    }

    private Vector2 AttackPosition()
    {
        //gets the direction the player is facing
        float facing = Mathf.Sign(transform.lossyScale.x);
        //checks if the sprite renderer exists and whether or not the player is facing the opposite way
        if (spriteRenderer != null && spriteRenderer.flipX)
        {
            //makes the attack face the same way as the player
            facing = -facing;
        }

        //returns the calculated attack position
        return (Vector2)transform.position + new Vector2(attackOffset.x * facing, attackOffset.y);
    }

    private void OnDrawGizmosSelected()
    {
        //draws the hitbox of the attack
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(AttackPosition(), attackRange);
    }

    //plays the footstep sounds
    public void PlayFootStep()
    {
        playerSource.PlayOneShot(footStep);
    }

    //plays the jump sounds
    public void PlayJumpSound()
    {
        playerSource.PlayOneShot(jumpSound);
    }
}
