using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("References")]
    public RobotSphereHealth playerHealth;
    public Slider healthSlider;
    public Image fillImage;

    [Header("Colors")]
    public Color fullHealthColor = Color.green;
    public Color lowHealthColor = Color.red;

    void Start()
    {
        if (playerHealth == null)
            playerHealth = GameObject.FindWithTag("Player")
                                     .GetComponent<RobotSphereHealth>();

        if (healthSlider != null)
            healthSlider.maxValue = playerHealth.maxHealth;
    }

    void Update()
    {
        if (healthSlider != null)
        {
            healthSlider.value = playerHealth.GetCurrentHealth();
            if (fillImage != null)
                fillImage.color = Color.Lerp(lowHealthColor,
                    fullHealthColor, playerHealth.GetHealthPercent());
        }
    }
}