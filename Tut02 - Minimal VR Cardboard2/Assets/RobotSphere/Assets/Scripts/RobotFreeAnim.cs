using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RobotFreeAnim : MonoBehaviour
{
    [Header("Movement")]
    float rotSpeed = 120f;
    float moveSpeed = 4f;
    float baseSpeed = 4f;
    bool isBoosted = false;
    Coroutine boostCoroutine;

    [Header("Box Push Sound")]
    public AudioClip boxSlideSound;
    private AudioSource pushAudioSource;
    private bool isPushingBox = false;

    [Header("Camera Settings")]
    public float pitchSpeed = 60f;
    public float minPitch = -30f;
    public float maxPitch = 60f;
    public Vector3 cameraOffset = new Vector3(0f, 2f, -3f);

    [Header("Deadzone")]
    public float deadzone = 0.1f;

    float cameraPitch = 0f;
    Vector3 rot = Vector3.zero;

    Animator anim;
    CharacterController controller;
    Transform cameraTransform;
    Transform robotTransform;

    private Vector2 moveInput;
    private Vector2 lookInput;
    private bool jumpPressed = false;

    // Called by PlayerInput via Send Messages
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
        //Debug.Log("RobotFreeAnim OnMove: " + moveInput);
    }

    public void OnLook(InputValue value)
    {
        lookInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed) jumpPressed = true;
    }

    void Start()
    {
        anim = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
        robotTransform = transform;
        cameraTransform = Camera.main.transform;

        rot = transform.eulerAngles;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        pushAudioSource = gameObject.AddComponent<AudioSource>();
        pushAudioSource.clip = boxSlideSound;
        pushAudioSource.loop = true;
        pushAudioSource.volume = 0.5f;
        pushAudioSource.playOnAwake = false;
    }

    void Update()
    {
        if (controller == null || !controller.enabled || !gameObject.activeInHierarchy)
            return;

        MovePlayer();
        HandleCameraInput();

        transform.eulerAngles = rot;
    }

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 targetPos = robotTransform.position +
                            robotTransform.TransformDirection(cameraOffset);

        cameraTransform.position = Vector3.Lerp(
            cameraTransform.position,
            targetPos,
            Time.deltaTime * 10f
        );

        cameraTransform.rotation = Quaternion.Euler(
            cameraPitch,
            robotTransform.eulerAngles.y,
            0f
        );
    }

    void MovePlayer()
    {
        float moveZ = Mathf.Clamp(moveInput.y, 0f, 1f);
        float moveX = moveInput.x;

        Vector3 move = transform.forward * moveZ * moveSpeed;

        anim.SetBool("Walk_Anim", moveZ > 0.2f);
        controller.Move(move * Time.deltaTime);

        rot.y += moveX * rotSpeed * Time.deltaTime;

        if (jumpPressed)
        {
            jumpPressed = false;
            anim.SetBool("Roll_Anim", !anim.GetBool("Roll_Anim"));
        }
    }

    void HandleCameraInput()
    {
        if (cameraTransform == null) return;

        float pitchInput = -lookInput.y;

        if (Mathf.Abs(pitchInput) < deadzone)
            pitchInput = 0f;

        cameraPitch += pitchInput * pitchSpeed * Time.deltaTime;
        cameraPitch = Mathf.Clamp(cameraPitch, minPitch, maxPitch);
    }

    public float GetCameraPitch() { return cameraPitch; }

    public void ApplySpeedBoost(float multiplier, float duration)
    {
        if (boostCoroutine != null)
            StopCoroutine(boostCoroutine);
        boostCoroutine = StartCoroutine(BoostRoutine(multiplier, duration));
    }

    IEnumerator BoostRoutine(float multiplier, float duration)
    {
        isBoosted = true;
        moveSpeed = baseSpeed * multiplier;
        //Debug.Log("Speed boost active! Speed: " + moveSpeed);
        yield return new WaitForSecondsRealtime(duration);
        moveSpeed = baseSpeed;
        isBoosted = false;
        //Debug.Log("Speed boost ended. Speed: " + moveSpeed);
    }

    public bool IsBoosted() { return isBoosted; }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("SpeedBoost"))
        {
            SpeedBoostPickup boost = hit.gameObject.GetComponent<SpeedBoostPickup>();
            if (boost != null)
            {
                boost.CollectFromPlayer(this);
            }
        }
    }

    void StopPushSound()
    {
        if (isPushingBox)
        {
            isPushingBox = false;
            pushAudioSource.Stop();
        }
    }


}