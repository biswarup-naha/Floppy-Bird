using UnityEngine;


public class PipeSpawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject pipe;
    public float spawnRate = 4.5f;
    private float timer = 0;

    private float heightOffset = 20 ;
    void Start()
    {
        SpawnPipes();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            SpawnPipes();
            timer = 0;
        }
    }
    void SpawnPipes()
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;

        // Instantiate(pipe, transform.position, transform.rotation);

        var randomPosition = Random.Range(lowestPoint, highestPoint);
        Instantiate(pipe, new Vector3(transform.position.x, randomPosition, 0), transform.rotation);
    }
}
