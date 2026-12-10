using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

[RequireComponent(typeof(CharacterController), typeof(AudioSource))]
public class Script_0 : MonoBehaviour
{
    [Header("InputSystem")]
    [SerializeField] InputActionReference moveValues;
    [SerializeField] InputActionReference mLook;

    [Header("Camera")]
    [FormerlySerializedAs("camera")]
    [SerializeField] Transform cameraTransform;

    [Header("Speeds")]
    [SerializeField] float moveSpeed = 2f;
    [SerializeField] float rotSpeed = 0.15f;
    [SerializeField] float gravity = -9.81f;

    [Header("AudioClips")]
    [SerializeField] AudioClip steps;

    CharacterController characterController;
    AudioSource audioPasos;

    float cameraRot = 0f;
    float verticalVelocity;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        audioPasos = GetComponent<AudioSource>();
        audioPasos.playOnAwake = false;
        audioPasos.loop = true;
        audioPasos.clip = steps;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnEnable()
    {
        moveValues.action.Enable();
        mLook.action.Enable();
    }

    void OnDisable()
    {
        moveValues.action.Disable();
        mLook.action.Disable();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        RotatePlayer();
        MovePlayer();
    }

    void RotatePlayer()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;

        Vector2 look = mLook.action.ReadValue<Vector2>();

        transform.Rotate(Vector3.up * look.x * rotSpeed);

        cameraRot -= look.y * rotSpeed;
        cameraRot = Mathf.Clamp(cameraRot, -75f, 75f);
        cameraTransform.localRotation = Quaternion.Euler(cameraRot, 0, 0);
    }

    void MovePlayer()
    {
        Vector2 moveTo = moveValues.action.ReadValue<Vector2>();

        if (characterController.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;
        else
            verticalVelocity += gravity * Time.deltaTime;

        Vector3 direction = transform.forward * moveTo.y + transform.right * moveTo.x;
        Vector3 finalMove = direction * moveSpeed + Vector3.up * verticalVelocity;
        characterController.Move(finalMove * Time.deltaTime);

        ActualizarPasos(moveTo.sqrMagnitude > 0.01f);
    }

    void ActualizarPasos(bool caminando)
    {
        if (steps == null) return;

        if (caminando && !audioPasos.isPlaying)
            audioPasos.Play();
        else if (!caminando && audioPasos.isPlaying)
            audioPasos.Stop();
    }
}
