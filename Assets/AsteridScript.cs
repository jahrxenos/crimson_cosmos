using UnityEngine;

public class AsteridScript : MonoBehaviour
{
    public float rotationSpeed;
    public float minSpeed, maxSpeed;
    public GameObject asteroidExplotion;

    float size;

    void Start()
    {
        size = Random.Range(0.6f, 1.5f);
        Rigidbody Asteroid = GetComponent<Rigidbody>();
        Asteroid.angularVelocity = Random.insideUnitSphere * rotationSpeed;
        Asteroid.velocity = new Vector3(0, 0, -Random.Range(minSpeed, maxSpeed));
        transform.localScale *= size;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "GameBoundary") return;

        if (other.tag == "Player")
        {
            other.GetComponent<ShipScript>()?.TakeHit();
            Destroy(gameObject);
            GameObject expl = Instantiate(asteroidExplotion, transform.position, Quaternion.identity);
            expl.transform.localScale *= size;
            return;
        }

        Destroy(other.gameObject);
        Destroy(gameObject);
        GameObject explosion = Instantiate(asteroidExplotion, transform.position, Quaternion.identity);
        explosion.transform.localScale *= size;
        if (other.tag == "Laser")
            GameControllerScript.instance.increaseScore(10);
    }
}
