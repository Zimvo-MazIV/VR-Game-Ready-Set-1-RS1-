using UnityEngine;

public class Projectile : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) return;

        if (other.CompareTag("Target"))
        {
            Debug.Log("TARGET HIT!");
            TargetDoor.instance.OpenDoor();

            Target target = other.GetComponent<Target>();
            if (target != null) target.OnHit();

            ProjectileShoot.canShoot = false; // disables the red raycast ray
        }

        Destroy(gameObject);
    }
}
