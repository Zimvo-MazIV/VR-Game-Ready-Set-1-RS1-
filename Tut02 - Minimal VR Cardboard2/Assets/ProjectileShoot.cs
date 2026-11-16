using UnityEngine;
using UnityEngine.InputSystem;

public class ProjectileShoot : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float projectileSpeed = 20f;
    public static bool canShoot = false;
    public float rayLength = 20f;
    public Color rayColor = Color.red;

    RobotFreeAnim robotAnim;
    LineRenderer lineRenderer;
    private bool shootPressed = false;

    void Start()
    {
        robotAnim = GetComponent<RobotFreeAnim>();
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.material = new Material(Shader.Find("Unlit/Color"));
        lineRenderer.material.color = rayColor;
        lineRenderer.enabled = false;
    }

    // Called by PlayerInput via Send Messages
    public void OnAttack(InputValue value)
    {
        shootPressed = value.isPressed;
    }

    void Update()
    {
        if (firePoint != null && robotAnim != null)
            firePoint.localRotation = Quaternion.Euler(robotAnim.GetCameraPitch(), 0f, 0f);

        if (canShoot && firePoint != null)
        {
            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, firePoint.position);
            lineRenderer.SetPosition(1, firePoint.position + firePoint.forward * rayLength);
        }
        else
        {
            lineRenderer.enabled = false;
        }

        if (!canShoot) return;

        if (shootPressed)
        {
            shootPressed = false; // consume the press so it fires once per press
            Shoot();
        }
    }

    void Shoot()
    {
        if (projectilePrefab == null || firePoint == null) return;
        GameObject p = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = p.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 direction = (firePoint.position + firePoint.forward * rayLength
                                - firePoint.position).normalized;
            rb.linearVelocity = direction * projectileSpeed;
        }
        Destroy(p, rayLength / projectileSpeed + 0.5f);
    }
}