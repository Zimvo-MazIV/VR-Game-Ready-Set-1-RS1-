using UnityEngine;
using System.Collections;

public class RobotSphereMovement : MonoBehaviour
{
    [Header("Movement")]
    public float baseSpeed = 5f;
    public float currentSpeed;

    [Header("Boost UI Feedback")]
    public UnityEngine.UI.Image boostIndicator;
    public Color boostedColor = Color.cyan;
    public Color normalColor = Color.white;

    private Rigidbody rb;
    private bool isBoosted = false;
    private Coroutine boostCoroutine;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentSpeed = baseSpeed;
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(h, 0f, v).normalized * currentSpeed;
        move.y = rb.linearVelocity.y;
        rb.linearVelocity = move;
    }

    public void ApplySpeedBoost(float multiplier, float duration)
    {
        if (boostCoroutine != null)
            StopCoroutine(boostCoroutine);

        boostCoroutine = StartCoroutine(BoostRoutine(multiplier, duration));
    }

    IEnumerator BoostRoutine(float multiplier, float duration)
    {
        isBoosted = true;
        currentSpeed = baseSpeed * multiplier;

        if (boostIndicator != null)
            boostIndicator.color = boostedColor;

        Debug.Log("Boost active! Speed: " + currentSpeed);

        yield return new WaitForSeconds(duration);

        currentSpeed = baseSpeed;
        isBoosted = false;

        if (boostIndicator != null)
            boostIndicator.color = normalColor;

        Debug.Log("Boost worn off. Speed back to: " + currentSpeed);
    }

    public bool IsBoosted() { return isBoosted; }
}
