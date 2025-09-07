using UnityEngine;

public class PipeMiddleScript : MonoBehaviour
{
    public LogicScript logic;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // since the Logic Script is a component of the LogicManager object, and the current script belongs to the Pipe Object (which is instantiated only at runtime), the script can't be drag-and-dropped in the Inspector.
        // Hence, the LogicManager object is given a custom tag ("Logic") and is then searched by this script at runtime instantiation.
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == 3)
        {
            Debug.Log("Score!\n");
            logic.addScore();   
        }
    }
}
