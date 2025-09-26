using UnityEngine;

public class PipeScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float moveSpeed = 40;
    private float deadZone = -205;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < deadZone) Destroy(gameObject);
        transform.position = transform.position + (Vector3.left * moveSpeed * Time.deltaTime);
    }
}
