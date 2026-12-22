using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private MusicManager musicManager;
    [SerializeField] private Image healthFill;
    public int maxHealth = 20;
    public int health = 20;

    public bool dead {get; private set;}
    public bool takingDamage {get; private set;}

    private EnemyMelee melee;
    private Animator animator;
    SpriteRenderer spriteRenderer;

    void Awake()
    {
        melee = GetComponent<EnemyMelee>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void TakeDamage(int amount)
    {
        if (dead)
        {
            return;
        }

        health -= amount;
        healthFill.fillAmount = (float)health / maxHealth;

        if (health <= 0 && !dead)
        {
            dead = true;
            musicManager.PlayVictory();
        }

        StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        spriteRenderer.color = Color.red;
        takingDamage = true;
        yield return new WaitForSeconds(0.1f);
        takingDamage = false;
        spriteRenderer.color = Color.white;
    }
}
