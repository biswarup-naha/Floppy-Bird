using UnityEngine;


public class BirdyScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Rigidbody2D rb;
    private float velocityFactor = 20;
    public Collider2D birdCollider;

    void Start()
    {
        gameObject.name = "Floppy Bird";
        Debug.Log("Bird is live");

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || (Input.touchCount > 0))
            rb.linearVelocity = Vector2.up * velocityFactor;
        if (birdCollider.isTrigger) Debug.Log("Game Over!!");
    }
}
