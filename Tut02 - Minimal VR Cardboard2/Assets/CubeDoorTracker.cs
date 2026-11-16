using UnityEngine;

public class CubeDoorTracker : MonoBehaviour
{
    Vector3 startPosition;
    bool unlocked = false;
    public float openThreshold = 0.5f;

    [Header("Next Challenge")]
    public InstructionUI instructionUI;
    public GameObject doorWalkTrigger;

    void Start()
    {
        startPosition = transform.position;

        // Keep trigger disabled until door opens
        if (doorWalkTrigger != null)
            doorWalkTrigger.SetActive(false);
    }

    void Update()
    {
        if (unlocked) return;

        float distanceMoved = Vector3.Distance(transform.position, startPosition);
        if (distanceMoved > openThreshold)
        {
            unlocked = true;
            ProjectileShoot.canShoot = true;

            // Play door sound
            if (SoundManager.Instance != null)
                SoundManager.Instance.PlayDoorOpen();

            Debug.Log("CubeDoor opened - shooting unlocked!");
            if (doorWalkTrigger != null)
                doorWalkTrigger.SetActive(true);
        }
    }
}