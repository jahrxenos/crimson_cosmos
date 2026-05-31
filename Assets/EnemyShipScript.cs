using UnityEngine;

public class EnemyShipScript : MonoBehaviour
{
    public float forwardSpeed = 4f;   // постоянное движение вперёд
    public float maneuverSpeed = 3f;  // скорость манёвра (любое направление)
    public float minManeuverTime = 0.5f;
    public float maxManeuverTime = 2f;
    public float xMin = -7f, xMax = 7f;

    public int scoreValue = 15;

    public float shotDelay = 2f;
    public GameObject enemyLaserPrefab;
    public Transform gunPoint;

    public GameObject explosionPrefab;

    Vector3 moveDirection = Vector3.back;
    float nextManeuverTime;
    float nextShotTime;
    Collider shipCol;

    void Start()
    {
        GetComponent<Rigidbody>().isKinematic = true;
        shipCol = GetComponent<Collider>();
        transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        nextShotTime = Time.time + shotDelay;
        PickDirection();
    }

    void PickDirection()
    {
        Vector2 r = Random.insideUnitCircle.normalized;
        moveDirection = new Vector3(r.x, 0f, r.y);
        nextManeuverTime = Time.time + Random.Range(minManeuverTime, maxManeuverTime);
    }

    void Update()
    {
        if (!GameControllerScript.instance.isStarted) return;

        if (Time.time > nextManeuverTime)
            PickDirection();

        Vector3 move = Vector3.back * forwardSpeed + moveDirection * maneuverSpeed;
        transform.position += move * Time.deltaTime;

        Vector3 pos = transform.position;
        if (pos.x <= xMin || pos.x >= xMax)
        {
            moveDirection.x = -moveDirection.x;
            pos.x = Mathf.Clamp(pos.x, xMin, xMax);
        }
        transform.position = pos;

        if (Time.time > nextShotTime && enemyLaserPrefab != null && gunPoint != null)
        {
            GameObject laser = Instantiate(enemyLaserPrefab, gunPoint.position, Quaternion.identity);
            Collider laserCol = laser.GetComponent<Collider>();
            if (laserCol != null && shipCol != null)
                Physics.IgnoreCollision(laserCol, shipCol);
            nextShotTime = Time.time + shotDelay;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "GameBoundary") return;

        if (other.tag == "Laser")
        {
            Destroy(other.gameObject);
            Die();
            return;
        }

        if (other.tag == "Player")
        {
            other.GetComponent<ShipScript>()?.TakeHit();
            Die();
            return;
        }

        Die();
    }

    void Die()
    {
        GameControllerScript.instance.increaseScore(scoreValue);
        if (explosionPrefab != null)
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
