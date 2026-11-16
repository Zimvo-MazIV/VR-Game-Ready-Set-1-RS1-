using UnityEngine;

public class TargetDoor : MonoBehaviour
{
    public static TargetDoor instance;
    public float slideDistance = 5f;
    public float slideSpeed = 2f;

    Vector3 closedPosition;
    Vector3 openPosition;
    bool isOpening = false;
    bool isFullyOpen = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + Vector3.up * slideDistance;
    }

    public void OpenDoor()
    {
        if (!isOpening)
        {
            isOpening = true;
            //Debug.Log("Target hit — TargetDoor opening!");
        }
    }

    void Update()
    {
        if (isOpening && !isFullyOpen)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                openPosition,
                slideSpeed * Time.deltaTime
            );

            // Check if the door has reached the open position
            if (transform.position == openPosition)
            {
                isFullyOpen = true;
                GetComponent<Collider>().enabled = false; //ensures that the colider is disabled so that the player does not get stuck by hitting an invisible wall
                //Debug.Log("Door fully open — collider disabled!");
            }
        }
    }
}