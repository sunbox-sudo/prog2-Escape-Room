using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;


public class PlayerMovment : MonoBehaviour
{
    [Header("Ref")]
    [SerializeField] private InputActionReference moveControl;
    [SerializeField] private InputActionReference lookControl;
    [SerializeField] private Transform cameraTransform;

    [Header("Settings")]
    [Range(0, 15)]
    [SerializeField] private float moveSpeed;
    [Range(0, 15)]
    [SerializeField] private float rotationSpeed;

    private float xRotation = 0;
    private float yRotation = 0;

    void Start(){
        Cursor.lockState = CursorLockMode.Locked;
    }
    void MovePlayer(){
        Vector2 moveInput = moveControl.action.ReadValue<Vector2>();
        moveInput *= moveSpeed * Time.deltaTime;
        transform.Translate(new Vector3(moveInput.x, 0, moveInput.y), Space.Self);
    }

    void RotatePlayer()
    {
        Vector2 lookInput = lookControl.action.ReadValue<Vector2>();

        yRotation += lookInput.x * rotationSpeed;
        xRotation -= lookInput.y * rotationSpeed;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.rotation = Quaternion.Euler(0f, yRotation, 0f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    void Update(){
        MovePlayer();
        RotatePlayer();
    }
    
}
