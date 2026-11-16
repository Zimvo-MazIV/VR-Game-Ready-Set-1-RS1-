using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;

public class InstructionUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject instructionPanel;
    public TextMeshProUGUI instructionText;
    public TextMeshProUGUI continuePromptText;

    [Header("Settings")]
    public float typewriterSpeed = 0.04f;
    public float distanceFromCamera = 2f; // how far in front of camera

    private bool isShowing = false;
    private bool finishedTyping = false;
    private string currentMessage = "";
    private System.Action onDismissed;
    private Canvas canvas;
    private Transform cameraTransform;

    void Start()
    {
        if (instructionPanel != null)
            instructionPanel.SetActive(false);
        if (continuePromptText != null)
            continuePromptText.text = "Press A or X (controller) or Enter to continue...";

        StartCoroutine(ShowAfterDelay());
    }

    IEnumerator ShowAfterDelay()
    {
        yield return null; // wait one frame for everything to initialise
        ShowInstruction(
            "CHALLENGE 1: PATTERN MATCH\n\n" +
            "Find the box that matches the color of the door.\n" +
            "Push the matching box close to the door to open it."
        );
    }

    void PositionCanvasInFrontOfCamera()
    {
        if (cameraTransform == null || canvas == null) return;

        canvas.transform.position = cameraTransform.position +
                                    cameraTransform.forward * distanceFromCamera;
        canvas.transform.rotation = cameraTransform.rotation;
        canvas.transform.localScale = Vector3.one * 0.002f; // scale down for world space
    }

    void Update()
    {
        if (!isShowing) return;

        // Keep canvas facing camera while showing
        PositionCanvasInFrontOfCamera();

        bool dismissed = false;

        if (Keyboard.current != null)
            dismissed |= Keyboard.current.enterKey.wasPressedThisFrame ||
                         Keyboard.current.xKey.wasPressedThisFrame ||
                         Keyboard.current.spaceKey.wasPressedThisFrame;

        if (Gamepad.current != null)
            dismissed |= Gamepad.current.buttonSouth.wasPressedThisFrame ||
                         Gamepad.current.buttonWest.wasPressedThisFrame ||
                         Gamepad.current.buttonEast.wasPressedThisFrame;

        if (dismissed)
        {
            if (!finishedTyping)
            {
                StopAllCoroutines();
                instructionText.text = currentMessage;
                finishedTyping = true;
                Debug.Log("Typewriter skipped.");
            }
            else
            {
                Dismiss();
            }
        }
    }

    public void ShowInstruction(string message, System.Action onComplete = null)
    {
        currentMessage = message;
        onDismissed = onComplete;
        finishedTyping = false;
        isShowing = false;
        instructionPanel.SetActive(true);
        PositionCanvasInFrontOfCamera(); // position before showing
        Time.timeScale = 0f;
        Debug.Log("Instruction shown. TimeScale set to 0.");
        StartCoroutine(TypewriterEffect());
    }

    IEnumerator TypewriterEffect()
    {
        isShowing = true;
        instructionText.text = "";
        foreach (char c in currentMessage)
        {
            instructionText.text += c;
            yield return new WaitForSecondsRealtime(typewriterSpeed);
        }
        finishedTyping = true;
        Debug.Log("Typewriter finished. Ready to dismiss.");
    }

    void Dismiss()
    {
        isShowing = false;
        instructionPanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Debug.Log("Instruction dismissed. TimeScale restored to 1.");
        onDismissed?.Invoke();
    }

}