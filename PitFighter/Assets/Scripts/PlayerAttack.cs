using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private AudioClip swordSwing;
    [SerializeField] private AudioClip footStep;
    [SerializeField] private AudioClip jumpSound;

    private AudioSource playerSource;

    public int counter = 0;
    public int damage = 1;
    public Vector2 attackOffset = new Vector2(0.8f, 0.0f);
    public float attackRange = 0.6f;
    public LayerMask enemyLayer;

    public float hitDelay = 0.1f;
    public float attackDuration = 0.3f;
    public float cooldown = 0.2f;

    public bool IsAttacking {get; private set;}

    private Player player;
    private SpriteRenderer spriteRenderer;
    private bool canAttack = true;

    private void Awake()
    {
        playerSource = GetComponent<AudioSource>();
        player = GetComponent<Player>();
    }

    void Update()
    {
        if (player.dead)
        {
            return;
        }

        if (canAttack && Mouse.current.leftButton.wasPressedThisFrame)
        {
            StartCoroutine(Attack());
        }
    }

    private IEnumerator Attack()
    {
        canAttack = false;
        IsAttacking = true;
        playerSource.PlayOneShot(swordSwing);

        yield return new WaitForSeconds(hitDelay);

        DealDamage();

        yield return new WaitForSeconds(attackDuration - hitDelay);
        IsAttacking = false;

        yield return new WaitForSeconds(cooldown);
        canAttack = true;
    }

    private void DealDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(AttackPosition(), attackRange, enemyLayer);

        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
    }

    private Vector2 AttackPosition()
    {
        float facing = Mathf.Sign(transform.lossyScale.x);
        if (spriteRenderer != null && spriteRenderer.flipX)
        {
            facing = -facing;
        }

        return (Vector2)transform.position + new Vector2(attackOffset.x * facing, attackOffset.y);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(AttackPosition(), attackRange);
    }

    public void PlayFootStep()
    {
        playerSource.PlayOneShot(footStep);
    }

    public void PlayJumpSound()
    {
        playerSource.PlayOneShot(jumpSound);
    }
}
