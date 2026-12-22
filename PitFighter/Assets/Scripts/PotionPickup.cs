using UnityEngine;

public class PotionPickup : MonoBehaviour
{
    public int healAmount = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //check if the collision is the player
        if (collision.CompareTag("Player"))
        {
            //get the player instance component
            Player player = collision.GetComponent<Player>();

            //activate the player's healing function
            player.HealDamage(healAmount);

            //deactivate the potion so that spawner can activate later
            gameObject.SetActive(false);
        }
    }
}
