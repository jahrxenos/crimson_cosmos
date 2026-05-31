using UnityEngine;

public class LazerScript : MonoBehaviour
{
    public float speed;
    public float angleY = 0f;

    void Start()
    {
        Vector3 direction = Quaternion.Euler(0f, angleY, 0f) * Vector3.forward;
        GetComponent<Rigidbody>().velocity = direction * speed;
    }

}