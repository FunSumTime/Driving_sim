using System.Diagnostics;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    //public anyone can see
    // private only the class can see
    private float speed = 10.0f;
    private float turnSpeed = 25.0f;
    private float horizontalInput;
    private float fowardInput;
    private float drift = 1.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string gameObjectTag = gameObject.tag;
        UnityEngine.Debug.Log(gameObjectTag);
    }

    // Update is called once per frame
    void Update()
    {
        //Degbug.Log("Nope");
        //how to conosole log 

        if (Input.GetKey(KeyCode.UpArrow) && Input.GetKey(KeyCode.DownArrow))
        {

            drift += .01f;
            speed = 0.0f;
        }
        else
        {
            if(drift > 1.0f)
            {
                drift -= .1f;
            }
            else
            {
                drift = 1.0f;
            }
            speed = 10.0f;
        }
            //this is  where we get player input and move the car
            //input also works with controllers 
            // get the horizontal input
            //input is a input manager class get axis is a function that get the axis of the input then we name which one
            horizontalInput = Input.GetAxis("Horizontal");
        // get the vertical input (foward and back)
        fowardInput = Input.GetAxis("Vertical");
        // Move the vehicle forward
        //transform.Translate(0, 0, 1);
        // customize the vehicles speed with the times of the foward
        transform.Translate(Vector3.forward * Time.deltaTime * speed * fowardInput* drift);
        //transform.Translate(Vector3.right * Time.deltaTime * turnSpeed * horizontalInput);
        transform.Rotate(Vector3.up, Time.deltaTime * turnSpeed * horizontalInput);
        //log what drift is
        //Debug.Log(drift);

    }
}
