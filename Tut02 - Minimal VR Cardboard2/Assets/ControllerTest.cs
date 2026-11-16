using UnityEngine;
using UnityEngine.InputSystem;

public class ControllerTest : MonoBehaviour
{
    void Update()
    {
        if (Gamepad.current == null)
            return;

        if (Gamepad.current.xButton.wasPressedThisFrame)
            Debug.Log("X button pressed");

        if (Gamepad.current.yButton.wasPressedThisFrame)
            Debug.Log("Y button pressed");

        if (Gamepad.current.dpad.down.wasPressedThisFrame)
            Debug.Log("Dpad Down");

        if (Gamepad.current.leftStickButton.wasPressedThisFrame)
            Debug.Log("Left Stick Pressed");

        if (Gamepad.current.rightStickButton.wasPressedThisFrame)
            Debug.Log("Right Stick Pressed");
    }
}