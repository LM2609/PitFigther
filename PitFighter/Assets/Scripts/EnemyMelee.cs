using UnityEngine;
using System.Collections;

public class EnemyMelee : MonoBehaviour
{
    //audio
    [SerializeField] private AudioClip walkSound;
    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip deathHowl;
    private AudioSource enemySource;

    //patrolling
    public Transform pointA;
    public Transform pointB;
    public float patrolSpeed = 2f;

    //chasing
    public float chaseSpeed = 3.5f;
    public float detectRange = 5f;
    public float maxYDifference = 1f;
    public float giveUpTime = 2f;

    //attacking
    public float attackRange = 1f;
    public int damage = 1;
    public float pauseBeforeAttack = 0.25f;
    public float hitDelay = 0.1f;
    public float attackDuration = 0.6f;
    public float attackCooldown = 1f;

    private EnemyHealth health;
    private Transform player;
    private Transform target;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private string currentAnim;
    private bool chasing;
    private bool attacking;
    private float offLevelTimer;
    private float nextAttackTime;
    private Player playerscript;

    void Start()
    {
        //sets gets the transform of the player
        player = GameObject.FindWithTag("Player").transform;

        //get components
        enemySource = GetComponent<AudioSource>();
        health = GetComponent<EnemyHealth>();
        playerscript = player.GetComponent<Player>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        //sets innitial target
        target = pointB;
    }

    void Update()
    {
        //activates the animation function
        SetAnimation();

        //checks if the enemy is dead
        if (health.dead)
        {
            //stops the code from progressing
            return;
        }
        //checks if it is attacking
        if (attacking)
        {
            //stops the code from progressing
            return;
        }
        
        //gets the current distance from the player
        float distanceX = Mathf.Abs(player.position.x - transform.position.x);
        //checks whether the player is on a close enough y level
        bool sameLevel = Mathf.Abs(player.position.y - transform.position.y) <= maxYDifference;

        //tracks how long the player has been on a different y level
        offLevelTimer = sameLevel ? 0 : offLevelTimer + Time.deltaTime;

        //checks whether the player is within distance
        if (distanceX <= detectRange && sameLevel)
        {
            //the enemy is now chasing
            chasing = true;
        }

        //checks if the player has been gone long enough to give up chasing or if the player is too far away
        if (offLevelTimer >= giveUpTime || distanceX > detectRange * 1.5f)
        {
            //stops chasing
            chasing = false;
        }

        //checks if its not chasing
        if (!chasing)
        {
            //moves the enemy towards the target postition
            MoveTo(target.position.x, patrolSpeed);

            //checks if the enemy has reached the target
            if (Mathf.Abs(transform.position.x - target.position.x) < 0.05f)
            {
                //switches the target back to the other side
                target = target == pointA ? pointB : pointA;
            }
        }
        //checks if the enemy is too far to attack
        else if (distanceX > attackRange)
        {
            //makes sure the enemy cannot go anyfurther than its boundries
            float x = Mathf.Clamp(player.position.x, pointA.position.x, pointB.position.x);
            MoveTo(x, chaseSpeed);
        }
        else
        {
            //start the idle animation
            PlayAnim("Enemy_Idle");

            //makes the enemy face the player
            spriteRenderer.flipX = player.position.x < transform.position.x;

            //makes sure the player is on the same y level still and whether enough time has passed to attack again
            if (sameLevel && Time.time >= nextAttackTime)
            {
                //begins the attack
                StartCoroutine(Attack());
            }
        }
    }

    private void SetAnimation()
    {
        //checks if the enemy is dead
        if (health.dead)
        {
            //plays the dead animation
            PlayAnim("Enemy_Dead");
        }
        //checks if the enemy is taking damage
        else if (health.takingDamage)
        {
            //plays the hurt animation
            PlayAnim("Enemy_Hurt");
        }
    }

    private void MoveTo(float x, float speed)
    {
        //gets the position when the function is called
        Vector2 oldPos = transform.position;
        //maves the enemy
        transform.position = Vector2.MoveTowards(oldPos, new Vector2(x, oldPos.y), speed * Time.deltaTime);

        //checks if the enemy is still in the same position
        if (x == oldPos.x)
        {
            //plays the idle animation
            PlayAnim("Enemy_Idle");
            //stops the code from progressing
            return;
        }

        //flips the sprite to face the correct way
        spriteRenderer.flipX = x < oldPos.x;
        //plays the walk animation
        PlayAnim("Enemy_Walk");
    }

    private IEnumerator Attack()
    {
        //checks if the player is dead
        if (!playerscript.dead)
        {
            //the enemy is now attacking
            attacking = true;

            //lets the game run until the attack starts
            yield return new WaitForSeconds(pauseBeforeAttack);
            //starts the attack animation
            PlayAnim("Enemy_Attack");
            //lets the game run untill the hit lands
            yield return new WaitForSeconds(hitDelay);
            //gets the distance from the player
            Vector2 diff = player.position - transform.position;
            //checks if the player is within the attack range and on the within the correct y postion
            if (Mathf.Abs(diff.x) <= attackRange + 0.2f && Mathf.Abs(diff.y) <= maxYDifference)
            {
                //makes the player take damage
                player.GetComponent<Player>().TakeDamage(damage);
            }

            //let game run until the attack ends
            yield return new WaitForSeconds(attackDuration - hitDelay);

            //the enemy is no longer attacking
            attacking = false;
            //resets the attack cooldown
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    public void PlayAnim(string animName)
    {
        //checks whether the animation is the same as the current one
        if (currentAnim == animName)
        {
            //stops the code from progressing
            return;
        }

        //plays the animation
        animator.Play(animName);
        //sets the current animation to the new one
        currentAnim = animName;
    }

    //play the walking sound
    public void PlayFootStep()
    {
        enemySource.PlayOneShot(walkSound);
    }

    //play the attack sound
    public void PlayAttack()
    {
        enemySource.PlayOneShot(attackSound);
    }

    //play the death sound
    public void PlayDeathHowl()
    {
        enemySource.PlayOneShot(deathHowl);
    }
}
