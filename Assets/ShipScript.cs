using UnityEngine;

public class ShipScript : MonoBehaviour
{
    public GameObject LaserShot;
    public Transform LaserGun;

    public GameObject SideLaserShot;
    public Transform SideGunLeft;
    public Transform SideGunRight;

    public float ShotDelay;
    public float SideShotDelay;
    public float speed;
    public float tilt;

    public float xMin, xMax, zMin, zMax;

    public GameObject shieldAura;
    public GameObject shipExplosionPrefab;

    Rigidbody Ship;
    float nextShotTime;
    float nextSideShotTime;
    int shields = 0;

    void Start()
    {
        Ship = GetComponent<Rigidbody>();
        SideShotDelay = ShotDelay / 2f;
        if (shieldAura != null) shieldAura.SetActive(false);
        GameControllerScript.instance.UpdateShields(0);
    }

    void Update()
    {
        if (!GameControllerScript.instance.isStarted) return;

        float moveVertical = Input.GetAxis("Vertical");
        float moveHorizontal = Input.GetAxis("Horizontal");
        Ship.velocity = new Vector3(moveHorizontal, 0, moveVertical) * speed;

        float restrictedX = Mathf.Clamp(Ship.position.x, xMin, xMax);
        float restrictedZ = Mathf.Clamp(Ship.position.z, zMin, zMax);
        Ship.position = new Vector3(restrictedX, 0, restrictedZ);

        Ship.rotation = Quaternion.Euler(Ship.velocity.z * tilt, 0, -Ship.velocity.x * tilt);

        if (Time.time > nextShotTime && Input.GetButton("Fire1"))
        {
            Instantiate(LaserShot, LaserGun.position, Quaternion.identity);
            nextShotTime = Time.time + ShotDelay;
        }

        if (Time.time > nextSideShotTime && Input.GetButton("Fire2"))
        {
            SpawnSideLaser(SideGunLeft, 45f);
            SpawnSideLaser(SideGunRight, -45f);
            nextSideShotTime = Time.time + SideShotDelay;
        }
    }

    void SpawnSideLaser(Transform spawnPoint, float angle)
    {
        if (spawnPoint == null) return;
        GameObject laser = Instantiate(SideLaserShot, spawnPoint.position, Quaternion.identity);
        LazerScript lazerScript = laser.GetComponent<LazerScript>();
        if (lazerScript != null)
            lazerScript.angleY = angle;
    }

    public void AddShield()
    {
        shields++;
        if (shields == 1 && shieldAura != null) shieldAura.SetActive(true);
        GameControllerScript.instance.UpdateShields(shields);
    }

    public void TakeHit()
    {
        if (shields > 0)
        {
            shields--;
            if (shields == 0 && shieldAura != null) shieldAura.SetActive(false);
            GameControllerScript.instance.UpdateShields(shields);
        }
        else
        {
            Die();
        }
    }

    void Die()
    {
        if (shipExplosionPrefab != null)
            Instantiate(shipExplosionPrefab, transform.position, Quaternion.identity);
        GameControllerScript.instance.OnPlayerDied();
        Destroy(gameObject);
    }
}
