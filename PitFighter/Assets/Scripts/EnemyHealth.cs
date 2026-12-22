using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    //audio
    [SerializeField] private MusicManager musicManager;

    //health
    [SerializeField] private Image healthFill;
    public int maxHealth = 20;
    public int health = 20;

    public bool dead {get; private set;}
    public bool takingDamage {get; private set;}

    SpriteRenderer spriteRenderer;

    void Awake()
    {
        //get components
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void TakeDamage(int amount)
    {
        //checks if the enemy is dead
        if (dead)
        {
            //stops the code from progressing
            return;
        }

        //takes away damage from the health
        health -= amount;
        //updates the healthbar
        healthFill.fillAmount = (float)health / maxHealth;

        //checks if the enemy has no more health and hasn't already died
        if (health <= 0 && !dead)
        {
            //sets the enemy to dead
            dead = true;
            //begins the winning music
            musicManager.PlayVictory();
        }

        //makes the enemy flash
        StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        //makes the enemy red
        spriteRenderer.color = Color.red;
        //sets the enemy to taking damage
        takingDamage = true;
        //lets the game run for a brief moment
        yield return new WaitForSeconds(0.1f);
        //the enemy is no longer taking damage
        takingDamage = false;
        //returns the enemy to normal colours
        spriteRenderer.color = Color.white;
    }
}
