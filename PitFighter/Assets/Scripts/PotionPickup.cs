using UnityEngine;

public class PotionPickup : MonoBehaviour
{
    public int healAmount = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();

            player.HealDamage(healAmount);

            gameObject.SetActive(false);
        }
    }
}
