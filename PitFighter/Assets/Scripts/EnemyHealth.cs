using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int health = 3;

    private bool dead = false;
    private bool takingDamage = false;
    private Animator animator;
    SpriteRenderer spriteRenderer;

    void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        SetAnimation();
    }

    private void SetAnimation()
    {
        if (dead)
        {
            animator.Play("Enemy_Dead");
        }
        else if (takingDamage)
        {
            animator.Play("Enemy_Hurt");
        }
        else
        {
            animator.Play("Enemy_Idle");
        }
    }

    public void TakeDamage(int amount)
    {
        if (dead) return;
        health -= amount;

        if (health <= 0)
        {
            dead = true;
        }

        StartCoroutine(Flash());
    }

    IEnumerator Flash()
    {
        spriteRenderer.color = Color.red;
        takingDamage = true;
        yield return new WaitForSeconds(0.1f);
        takingDamage = false;
        spriteRenderer.color = Color.white;
    }
}
