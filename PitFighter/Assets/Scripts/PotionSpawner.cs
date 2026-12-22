using UnityEngine;

public class PotionSpawner : MonoBehaviour
{
    public float spawnCooldown = 10f;

    private float spawnTimer;

    [SerializeField] private GameObject potion;
    [SerializeField] private Transform[] spawnPoints;

    void Start()
    {
        
    }

    void Update()
    {
        if (potion.activeInHierarchy)
        {
            spawnTimer = spawnCooldown;
            return;
        }

        spawnTimer -= Time.deltaTime;

        if (spawnTimer > 0)
        {
            return;
        }

        int randomSpawn = UnityEngine.Random.Range(0, spawnPoints.Length);

        potion.transform.position = spawnPoints[randomSpawn].position;

        potion.SetActive(true);
    }
}
