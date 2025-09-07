using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{

    public float moveSpeed = 4;
    public float deadZone = -15;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
        if(transform.position.x < -15)
        {
            Debug.Log("Pipe Destroyed\n");
            Destroy(gameObject);
        }
    }
}
