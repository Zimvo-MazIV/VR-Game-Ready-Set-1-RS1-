using UnityEngine;
using System.Collections;

public class RobotSphereHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Checkpoint")]
    public Transform checkpoint;
    public float respawnDelay = 2f;

    [Header("Death UI")]
    public GameObject deathScreen;

    private RobotFreeAnim movement;
    private CharacterController controller;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        movement = GetComponent<RobotFreeAnim>();
        controller = GetComponent<CharacterController>();

        if (deathScreen != null)
            deathScreen.SetActive(false);
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // Play damage sound
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayDamage();

        Debug.Log("RobotSphere health: " + currentHealth + " / " + maxHealth);
        if (currentHealth <= 0f) Die();
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
    }

    public float GetCurrentHealth() { return currentHealth; }
    public float GetHealthPercent() { return currentHealth / maxHealth; }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        // Play death sound
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayDeath();

        Debug.Log("RobotSphere died! Respawning...");
        if (deathScreen != null)
            deathScreen.SetActive(true);
        StartCoroutine(RespawnRoutine());
    }

    IEnumerator RespawnRoutine()
    {
        // Disable movement input but keep controller active
        if (movement != null)
            movement.enabled = false;

        yield return new WaitForSeconds(respawnDelay);

        // CharacterController must be disabled before teleporting
        // otherwise it blocks the position change
        if (controller != null)
            controller.enabled = false;

        if (checkpoint != null)
        {
            transform.position = checkpoint.position;
            Debug.Log("Teleported to checkpoint: " + checkpoint.position);
        }
        else
        {
            Debug.LogWarning("No checkpoint assigned!");
        }

        // Small delay then re-enable controller
        yield return new WaitForEndOfFrame();

        if (controller != null)
            controller.enabled = true;

        // Reset state
        currentHealth = maxHealth;
        isDead = false;

        if (movement != null)
            movement.enabled = true;

        if (deathScreen != null)
            deathScreen.SetActive(false);

        Debug.Log("RobotSphere respawned successfully!");
    }
}