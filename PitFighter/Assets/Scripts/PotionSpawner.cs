using UnityEngine;

public class PotionSpawner : MonoBehaviour
{
    public float spawnCooldown = 10f;

    private float spawnTimer;

    [SerializeField] private GameObject potion;
    [SerializeField] private Transform[] spawnPoints;

    void Update()
    {
        //check if the potion is active
        if (potion.activeInHierarchy)
        {
            //set the timer to the cooldown
            spawnTimer = spawnCooldown;
            //stop the code from progressing
            return;
        }

        //countdown the timer
        spawnTimer -= Time.deltaTime;

        //check if the timer is still going
        if (spawnTimer > 0)
        {
            //stop the code from progressing
            return;
        }

        //declare a new random integer
        int randomSpawn = UnityEngine.Random.Range(0, spawnPoints.Length);

        //teleport the potion to a spawn point dictated by the random integer
        potion.transform.position = spawnPoints[randomSpawn].position;

        //reactivate the potion
        potion.SetActive(true);
    }
}
