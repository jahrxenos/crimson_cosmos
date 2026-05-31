using UnityEngine;

public class HealthSpawnerScript : MonoBehaviour
{
    public GameObject healthPickupPrefab;
    public Transform emitter;
    public float firstSpawnDelay = 10f;
    public float spawnInterval = 10f;

    float nextSpawnTime;
    bool initialized;

    void Update()
    {
        if (!GameControllerScript.instance.isStarted) return;

        if (!initialized)
        {
            initialized = true;
            nextSpawnTime = Time.time + firstSpawnDelay;
        }

        float timeLeft = Mathf.Max(0f, nextSpawnTime - Time.time);
        GameControllerScript.instance.UpdateBonusTimer(timeLeft);

        if (Time.time >= nextSpawnTime && healthPickupPrefab != null && emitter != null)
        {
            float x = Random.Range(-emitter.localScale.x / 2f, emitter.localScale.x / 2f);
            Instantiate(healthPickupPrefab, new Vector3(x, 0f, emitter.position.z), Quaternion.identity);
            nextSpawnTime = Time.time + spawnInterval;
        }
    }
}
