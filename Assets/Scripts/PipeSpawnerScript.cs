using UnityEngine;

public class PipeSpawnerScript : MonoBehaviour
{

    public GameObject pipe; // public means it'll be accessible in the editor
    public float spawnDelay = 2.4f;
    private float timer = 0; // since its private, this variable won't be accessible in the editor
    public float heightOffset = 3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        // Below is a software timer that updates after every frame by delta units.
        // It resets when it reaches spawnDelay
        if (timer < spawnDelay)
        {
            timer += Time.deltaTime;
        }
        else
        {
            // runs at timeout
            spawnPipe();
            timer = 0;
        }
    }

    void spawnPipe()
    {
        float lowestHeight = transform.position.y - heightOffset;
        float highestHeight = transform.position.y + heightOffset;

        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestHeight, highestHeight), transform.position.z), transform.rotation);
    }
}
