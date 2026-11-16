using UnityEngine;

public class Target : MonoBehaviour
{
    public GameObject hitEffectPrefab; // Optional particle effect

    public void OnHit()
    {
        if (hitEffectPrefab != null)
            Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);

        // Optional: disable the target visually instead of destroying
        gameObject.SetActive(false);
    }
}
