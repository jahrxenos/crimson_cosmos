using UnityEngine;

public class EmitterScript : MonoBehaviour
{
    public GameObject[] Asteroids;
    public GameObject EnemyShipPrefab;
    public GameObject HealthPickupPrefab;
    public float minDelay, maxDelay;
    public float firstPickupDelay = 10f;
    public float pickupInterval = 10f;

    float nextLaunchTime;
    float nextPickupTime;
    bool pickupInitialized;
    bool wasStarted;
    GameObject[] spawnPool;

    void Start()
    {
        if (EnemyShipPrefab != null)
        {
            spawnPool = new GameObject[Asteroids.Length + 1];
            Asteroids.CopyTo(spawnPool, 0);
            spawnPool[Asteroids.Length] = EnemyShipPrefab;
        }
        else
        {
            spawnPool = Asteroids;
        }
    }

    void Update()
    {
        bool isStarted = GameControllerScript.instance.isStarted;

        // Сброс таймеров при каждом новом старте игры
        if (isStarted && !wasStarted)
        {
            pickupInitialized = false;
            nextLaunchTime = 0f;
        }
        wasStarted = isStarted;

        if (!isStarted) return;

        // Спавн астероидов и вражеских кораблей
        if (Time.time > nextLaunchTime)
        {
            Spawn(spawnPool[Random.Range(0, spawnPool.Length)]);
            nextLaunchTime = Time.time + Random.Range(minDelay, maxDelay);
        }

        // Спавн аптечек по отдельному таймеру
        if (HealthPickupPrefab != null)
        {
            if (!pickupInitialized)
            {
                pickupInitialized = true;
                nextPickupTime = Time.time + firstPickupDelay;
            }

            float timeLeft = Mathf.Max(0f, nextPickupTime - Time.time);
            GameControllerScript.instance.UpdateBonusTimer(timeLeft);

            if (Time.time >= nextPickupTime)
            {
                Spawn(HealthPickupPrefab);
                nextPickupTime = Time.time + pickupInterval;
            }
        }
    }

    void Spawn(GameObject prefab)
    {
        float x = Random.Range(-transform.localScale.x / 2f, transform.localScale.x / 2f);
        Instantiate(prefab, new Vector3(x, 0f, transform.position.z), Quaternion.identity);
    }
}
