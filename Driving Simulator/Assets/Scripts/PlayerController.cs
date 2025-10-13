using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private float speed = 10.0f;
    private float turnSpeed = 25.0f;
    private float horizontalInput;
    private float forwardInput;
    private float drift = 1.0f;

    private enum Scheme { WASD, ARROWS }
    private Scheme scheme;

    void Awake()
    {
        if (CompareTag("Vehicle1"))
        {
            scheme = Scheme.WASD;
            Debug.Log("This is the player (WASD).");
        }
        else if (CompareTag("Vehicle2"))
        {
            scheme = Scheme.ARROWS;
            Debug.Log("This is not the player (Arrows).");
        }
        else
        {
            Debug.LogWarning($"Tag '{tag}' not recognized. Defaulting to WASD.");
            scheme = Scheme.WASD;
        }
    }

    void Update()
    {
        // Read inputs directly from keys (no Input Manager axes needed)
        if (scheme == Scheme.WASD)
        {
            forwardInput = (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f);
            horizontalInput = (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f);
        }
        else // ARROWS
        {
            forwardInput = (Input.GetKey(KeyCode.UpArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);
            horizontalInput = (Input.GetKey(KeyCode.RightArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);
        }

        // Drift logic: handle both schemes
        bool forwardDown = scheme == Scheme.WASD ? Input.GetKey(KeyCode.W) : Input.GetKey(KeyCode.UpArrow);
        bool backDown = scheme == Scheme.WASD ? Input.GetKey(KeyCode.S) : Input.GetKey(KeyCode.DownArrow);

        if (forwardDown && backDown)
        {
            drift += 0.01f;
            speed = 0.0f;
        }
        else
        {
            drift = drift > 1.0f ? drift - 0.1f : 1.0f;
            speed = 10.0f;
        }

        // Move & turn (local space)
        bool isBackingUp = false;

        // Example check — use the same tag logic or a shared flag from your camera script
        if (CompareTag("Vehicle1"))
            isBackingUp = Input.GetKey(KeyCode.S); // player 1 backs up when pressing S
        else if (CompareTag("Vehicle2"))
            isBackingUp = Input.GetKey(KeyCode.DownArrow); // player 2 backs up with down arrow

        float direction = isBackingUp ? -1f : 1f;
        transform.Translate(Vector3.forward * Time.deltaTime * speed * forwardInput * drift);
        if (forwardInput != 0) // only turn when moving forward or backward
            transform.Rotate(Vector3.up, Time.deltaTime * turnSpeed * horizontalInput  * direction);
    }
}
