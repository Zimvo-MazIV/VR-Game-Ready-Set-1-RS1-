using UnityEngine;
public class DoorWalkTrigger : MonoBehaviour
{
    public InstructionUI instructionUI;
    [TextArea(3, 6)]
    public string nextChallengeMessage =
        "CHALLENGE 2: SHOOT THE TARGET\n\n" +
        "This is to help you understand looking up and down\n" +
        "Right Stick for up & down, B - Fire \n" +
        "The door to the next challenge will open on hit";
    private bool triggered = false;

    void Start()
    {
        if (instructionUI == null)
            instructionUI = FindAnyObjectByType<InstructionUI>(FindObjectsInactive.Include);

        Debug.Log("DoorWalkTrigger instructionUI found: " + (instructionUI != null));
    }

    void Update()
    {
        if (triggered || instructionUI == null) return;
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            Debug.Log("DoorWalkTrigger: Player tag not found!");
            return;
        }
        float dist = Vector3.Distance(transform.position, player.transform.position);
        
        if (dist <= 2f)
        {
            triggered = true;
            Debug.Log("Trigger fired - showing instruction!");
            instructionUI.ShowInstruction(nextChallengeMessage);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 2f);
    }
}