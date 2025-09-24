using UnityEngine;

public class BirdScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Rigidbody2D myRigidbody;
    public float flapStrenght = 8;
    
    void Start()
    {
        //gameObject.name = "Bod Birdington";
    }

    // Update is called once per frame
    void Update()
    {
        if ( Input.GetKeyDown(KeyCode.Space) == true)
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrenght;
        }
        //myRigidbody.linearVelocity = Vector2.up * 10;

        
    }
}
