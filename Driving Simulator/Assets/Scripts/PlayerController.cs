using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    //public anyone can see
    // private only the class can see
    public float speed = 5.0f;
    public float turnSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Move the vehicle forward
        //transform.Translate(0, 0, 1);
        // customize the vehicles speed with the times of the foward
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
        transform.Translate(Vector3.right * Time.deltaTime * turnSpeed);
    }
}
