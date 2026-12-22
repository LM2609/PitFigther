using UnityEngine;
using System.Collections;
using UnityEditor.Tilemaps;
using UnityEngine.InputSystem.Processors;

public class EnemyMelee : MonoBehaviour
{
    [SerializeField] private AudioClip walkSound;
    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip deathHowl;
    private AudioSource enemySource;

    public Transform pointA;
    public Transform pointB;
    public float patrolSpeed = 2f;
    public float chaseSpeed = 3.5f;
    public float detectRange = 5f;
    public float maxYDifference = 1f;
    public float giveUpTime = 2f;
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
        enemySource = GetComponent<AudioSource>();
        health = GetComponent<EnemyHealth>();
        player = GameObject.FindWithTag("Player").transform;
        playerscript = player.GetComponent<Player>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        target = pointB;
    }

    void Update()
    {
        SetAnimation();



        if (health.dead)
        {
            return;
        }
        if (attacking)
        {
            return;
        }
        
        float distanceX = Mathf.Abs(player.position.x - transform.position.x);
        bool sameLevel = Mathf.Abs(player.position.y - transform.position.y) <= maxYDifference;

        offLevelTimer = sameLevel ? 0 : offLevelTimer + Time.deltaTime;

        if (distanceX <= detectRange && sameLevel)
        {
            chasing = true;
        }

        if (offLevelTimer >= giveUpTime || distanceX > detectRange * 1.5f)
        {
            chasing = false;
        }

        if (!chasing)
        {
            MoveTo(target.position.x, patrolSpeed);

            if (Mathf.Abs(transform.position.x - target.position.x) < 0.05f)
            {
                target = target == pointA ? pointB : pointA;
            }
        }
        else if (distanceX > attackRange)
        {
            float x = Mathf.Clamp(player.position.x, pointA.position.x, pointB.position.x);
            MoveTo(x, chaseSpeed);
        }
        else
        {
            PlayAnim("Enemy_Idle");
            spriteRenderer.flipX = player.position.x < transform.position.x;

            if (sameLevel && Time.time >= nextAttackTime)
            {
                StartCoroutine(Attack());
            }
        }
    }

    private void SetAnimation()
    {
        if (health.dead)
        {
            PlayAnim("Enemy_Dead");
        }
        else if (health.takingDamage)
        {
            PlayAnim("Enemy_Hurt");
        }
    }

    private void MoveTo(float x, float speed)
    {
        Vector2 oldPos = transform.position;
        transform.position = Vector2.MoveTowards(oldPos, new Vector2(x, oldPos.y), speed * Time.deltaTime);

        if (x == oldPos.x)
        {
            PlayAnim("Enemy_Idle");
            return;
        }

        spriteRenderer.flipX = x < oldPos.x;
        PlayAnim("Enemy_Walk");
    }

    private IEnumerator Attack()
    {
        if (!playerscript.dead)
        {
            attacking = true;

            yield return new WaitForSeconds(pauseBeforeAttack);
            PlayAnim("Enemy_Attack");
            yield return new WaitForSeconds(hitDelay);
            Vector2 diff = player.position - transform.position;
            if (Mathf.Abs(diff.x) <= attackRange + 0.2f && Mathf.Abs(diff.y) <= maxYDifference)
            {
                player.GetComponent<Player>().TakeDamage(damage);
            }

            yield return new WaitForSeconds(attackDuration - hitDelay);

            attacking = false;
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    public void PlayAnim(string animName)
    {
        if (currentAnim == animName)
        {
            return;
        }

        animator.Play(animName);
        currentAnim = animName;
    }

    public void PlayFootStep()
    {
        enemySource.PlayOneShot(walkSound);
    }

    public void PlayAttack()
    {
        enemySource.PlayOneShot(attackSound);
    }

    public void PlayDeathHowl()
    {
        enemySource.PlayOneShot(deathHowl);
    }
}
