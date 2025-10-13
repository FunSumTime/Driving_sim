using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    [Header("Target")]
    public Transform player; // drag your car root transform here

    [Header("Offsets in PLAYER local space")]
    public Vector3 thirdPersonOffset = new Vector3(0f, 5f, -7f);
    public Vector3 hoodOffset = new Vector3(0f, 1.8f, 0.3f);
    public Vector3 backupOffset = new Vector3(0f, 3.5f, 7f); // in front of the car because we'll look backward

    [Header("Smoothing")]
    [Range(0.01f, 0.5f)] public float positionSmoothTime = 0.12f;
    [Range(1f, 20f)] public float rotationLerpSpeed = 12f;

    [Header("Controls")]
    public KeyCode backupKey = KeyCode.DownArrow;
    public bool backupIsToggle = false; // false = hold key to back-up view, true = toggle

    private Vector3 _currentOffset;
    private Vector3 _vel;
    private int _viewIndex;         // 0 = third-person, 1 = hood
    private bool _backupToggledOn;  // used only if backupIsToggle = true
    private string camaeraTag;

    void Start()
    {
        if (!player) Debug.LogWarning("FollowPlayer: Player transform not set.");
        _currentOffset = thirdPersonOffset;
        _viewIndex = 0;
        camaeraTag = gameObject.tag;
    }

    void LateUpdate()
    {
        bool useBackup = false;
        if (!player) return;

        // Toggle main view (V)
        if (Input.GetKeyDown(KeyCode.V))
        {
            _viewIndex = 1 - _viewIndex;
            _currentOffset = (_viewIndex == 0) ? thirdPersonOffset : hoodOffset;
        }

        // Backup view handling
        bool backupHeld1 = (Input.GetKey(backupKey) && camaeraTag == "Vehicle2");
        bool backupHeld2 = (Input.GetKey(KeyCode.S) && camaeraTag == "Vehicle1");

        if (backupIsToggle)
        {
            if (Input.GetKeyDown(backupKey) || Input.GetKeyDown(KeyCode.S))
                _backupToggledOn = !_backupToggledOn;
        }
        if (camaeraTag == "Vehicle2")
        {
             useBackup = backupIsToggle ? _backupToggledOn : backupHeld1;

        }else  if (camaeraTag == "Vehicle1")
        {
            useBackup = backupIsToggle ? _backupToggledOn : backupHeld2;
        }



            // Choose offset and orientation
            Vector3 targetOffset = useBackup ? backupOffset : _currentOffset;
        Vector3 desiredPos = player.TransformPoint(targetOffset);

        // Move
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref _vel,0f);

        // Rotate (look opposite when backing up)
        Quaternion desiredRot = useBackup
            ? Quaternion.LookRotation(-player.forward, player.up)
            : Quaternion.LookRotation(player.forward, player.up);

        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, rotationLerpSpeed*Time.deltaTime);
    }
}
