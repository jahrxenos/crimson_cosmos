using UnityEngine;

public class ScrollerScript : MonoBehaviour
{
    Vector3 startPosition;
    public float speed;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        startPosition.z = -Mathf.Repeat(speed * Time.time, 200);
        transform.position = startPosition;
    }
}
