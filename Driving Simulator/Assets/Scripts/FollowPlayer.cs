using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    //This is where we get the player object then set  the camaras postion  off of it.
    // gameobjects are any object in the scene
    public GameObject player;
    private Vector3 offset = new Vector3(0, 5, -7);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    //to get rid of the choppyness of the camera following the player
    // we use late update
    // which will move the camera after the player has moved
    void LateUpdate()
    {
        // have to do a vector3 because (x,y,z) would just be ints and the computer would not know what to do with it
        //but bad to have hard coded values
        // this is good but not for a camera and player
        // would be chopy as they are updating at different times
        transform.position = player.transform.position + offset;
    }


}
