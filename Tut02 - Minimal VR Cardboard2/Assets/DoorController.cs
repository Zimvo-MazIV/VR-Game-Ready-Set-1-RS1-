using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Transform door;        // Door object
    public float openHeight = 3f; // How far it opens
    public float openSpeed = 2f;

    private bool isOpening = false;
    private Vector3 closedPos;
    private Vector3 openPos;

    Collider doorCollider;

    void Start()
    {
        doorCollider = door.GetComponent<Collider>();

        closedPos = door.position;
        openPos = closedPos + Vector3.up * openHeight;
    }



    void Update()
    {
        if (isOpening)
        {
            door.position = Vector3.Lerp(door.position, openPos, Time.deltaTime * openSpeed);

            if (doorCollider != null)
            {
                doorCollider.enabled = false; // disables blocking
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Key"))
        {
            isOpening = true;
        }
    }
}
