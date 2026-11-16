using UnityEngine;
using System.Collections;

public class SpeedBoostPickup : MonoBehaviour
{
    [Header("Boost Settings")]
    public float speedMultiplier = 1.9f;
    public float boostDuration = 4.1f;

    [Header("Visuals")]
    public ParticleSystem glowParticles;
    public Light glowLight;
    public float bobSpeed = 2f;
    public float bobHeight = 0.35f;

    private Vector3 startPosition;
    private bool collected = false;
    private RobotFreeAnim playerMovement;

    void Start()
    {
        startPosition = transform.position;

        if (glowParticles == null)
            glowParticles = GetComponentInChildren<ParticleSystem>();

        if (glowLight == null)
            glowLight = GetComponentInChildren<Light>();

        // Cache player reference at start instead of on trigger
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
            playerMovement = player.GetComponent<RobotFreeAnim>();
    }

    void Update()
    {
        if (collected) return;

        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        transform.Rotate(0f, 90f * Time.deltaTime, 0f);

    }

    public void CollectFromPlayer(RobotFreeAnim player)
    {
        if (collected) return;

        collected = true;

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayBoost();

        player.ApplySpeedBoost(speedMultiplier, boostDuration);

        StartCoroutine(CollectEffect());
    }

    IEnumerator CollectEffect()
    {
        if (glowParticles != null) glowParticles.Stop();
        if (glowLight != null) glowLight.enabled = false;

        MeshRenderer mesh = GetComponent<MeshRenderer>();
        if (mesh != null) mesh.enabled = false;

        yield return new WaitForSeconds(1f);
        gameObject.SetActive(false);
    }
}