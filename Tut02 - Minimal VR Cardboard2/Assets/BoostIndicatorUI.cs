using UnityEngine;
using UnityEngine.UI;

public class BoostIndicatorUI : MonoBehaviour
{
    [Header("References")]
    public RobotFreeAnim playerMovement;

    [Header("Settings")]
    public Color boostedColor = new Color(0f, 1f, 1f, 0.7f);
    public Color normalColor = new Color(1f, 1f, 1f, 0f);
    public float fadeSpeed = 3f;

    private Image panelImage;
    private Text boostText;
    private CanvasGroup canvasGroup;

    void Start()
    {
        panelImage = GetComponent<Image>();
        boostText = GetComponentInChildren<Text>();
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (playerMovement == null)
            playerMovement = GameObject.FindWithTag("Player")
                                       .GetComponent<RobotFreeAnim>();

        canvasGroup.alpha = 0f;
    }

    void Update()
    {
        if (playerMovement == null) return;

        float targetAlpha = playerMovement.IsBoosted() ? 1f : 0f;
        canvasGroup.alpha = Mathf.Lerp(
            canvasGroup.alpha, targetAlpha, Time.deltaTime * fadeSpeed);
    }
}
