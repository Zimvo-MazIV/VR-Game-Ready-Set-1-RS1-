using UnityEngine;
using UnityEngine.InputSystem;

public class VRControllerMovement : MonoBehaviour
{
    [Header("Input Actions")]
    public InputActionAsset inputActionsAsset;

    private InputAction moveAction;

    [Header("Movement Settings")]
    public float moveSpeed = 2f;

    private void OnEnable()
    {
        // Find the Player/Move action
        moveAction = inputActionsAsset.FindAction("Player/Move");
        if (moveAction != null)
        {
            moveAction.Enable();
        }
        else
        {
            Debug.LogError("Move action not found in Input Action Asset.");
        }
    }

    private void OnDisable()
    {
        if (moveAction != null)
            moveAction.Disable();
    }

    void Update()
    {
        if (moveAction != null)
        {
            // Read the Vector2 input from the controller
            Vector2 input = moveAction.ReadValue<Vector2>();

            // Move the object in the XZ plane (horizontal)
            Vector3 move = new Vector3(input.x, 0, input.y) * moveSpeed * Time.deltaTime;
            transform.Translate(move, Space.Self);

            // Debug log to see input values
            if (input != Vector2.zero)
                Debug.Log("Move Input: " + input);
        }
    }
}
