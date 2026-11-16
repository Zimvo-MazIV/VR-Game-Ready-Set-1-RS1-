using UnityEngine;

public class PushObjects : MonoBehaviour
{
    public float pushForce = 3f;

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody rb = hit.collider.attachedRigidbody;

        // Only push objects with Rigidbody
        if (rb == null || rb.isKinematic)
            return;

        // Prevent pushing objects downward
        if (hit.moveDirection.y < -0.3f)
            return;

        // Push direction
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

        rb.AddForce(pushDir * pushForce, ForceMode.Impulse);
    }
}
