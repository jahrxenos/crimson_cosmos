using UnityEngine;

public class EnemyLaserScript : MonoBehaviour
{
    public float speed = 15f;

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        Vector3 dir = player != null
            ? (player.transform.position - transform.position).normalized
            : Vector3.back;
        GetComponent<Rigidbody>().velocity = dir * speed;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "GameBoundary") return;
        if (other.tag == "Player")
            other.GetComponent<ShipScript>()?.TakeHit();
        Destroy(gameObject);
    }
}
