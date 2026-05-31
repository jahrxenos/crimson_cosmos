using UnityEngine;

public class HealthPickupScript : MonoBehaviour
{
    public float speed = 4f;
    public float rotationSpeed = 90f;

    void Start()
    {
        GetComponent<Rigidbody>().velocity = Vector3.back * speed;
    }

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime, 0f, rotationSpeed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "GameBoundary") return;
        if (other.tag == "Player")
        {
            other.GetComponent<ShipScript>()?.AddShield();
            Destroy(gameObject);
        }
    }
}
