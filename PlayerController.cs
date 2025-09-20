using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private float speed = 20; 
    private float turnSpeed;

    private float horizontalInput;

    private float forwardInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        forwardInput = Input.GetAxis("Vertical");

        transform.Translate(Vector3.forward * Time.deltaTime * speed * forwardInput); // Move the vehicle forward
        if (forwardInput == 0) // Check if vehicle is moving or not
        {
            turnSpeed = 0;
        }
        else // Allows the vehicle to turn if moving
        {
            turnSpeed = 20;
            transform.Rotate(Vector3.up, Time.deltaTime * turnSpeed * horizontalInput); // Rotate the vehicle
        }
    }
}
