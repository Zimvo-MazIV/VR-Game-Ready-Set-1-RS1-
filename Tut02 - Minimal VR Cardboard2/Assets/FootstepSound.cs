using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class FootstepSound : MonoBehaviour
{
    public AudioClip footstepClip;
    public float footstepInterval = 0.4f;
    public float footstepVolume = 0.6f;
    private float footstepTimer = 0f;
    private Vector2 moveInput;

    // Called by PlayerInput via Send Messages — same component on robotSphere
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void Update()
    {
        bool isMoving = moveInput.magnitude > 0.1f;
        if (isMoving)
        {
            footstepTimer -= Time.deltaTime;
            if (footstepTimer <= 0f)
            {
                footstepTimer = footstepInterval;
                if (SoundManager.Instance != null && footstepClip != null)
                {
                    SoundManager.Instance.sfxSource.PlayOneShot(
                        footstepClip, footstepVolume);
                    //Debug.Log("Footstep played via SoundManager!");
                }
            }
        }
        else
        {
            footstepTimer = 0f;
        }
    }
}