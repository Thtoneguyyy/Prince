using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class Player_Controller : MonoBehaviour
{
    public Rigidbody rb;
    public Transform cameraTransform;
    private Vector2 moveInput;
    private Vector2 lookInput;

    public float speed;
    public float sprintSpeed;
    public float jumpPower;
    public float maxForce;
    public float turnSpeed;
  


    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        
    }

    public void OnLook(InputAction.CallbackContext context)
    {
       lookInput = context.ReadValue<Vector2>();
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Jump();
        }
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            speed = sprintSpeed;
            Debug.Log("Sprinting!");
        }
        else
        {
            speed = 5f; 
        }
    }

    public void Jump()
    {
        rb.AddForce(jumpPower * Vector3.up, ForceMode.Impulse); 
        Debug.Log("Jump!");
    }

    void Move()
    {
        Vector3 moveDir = transform.forward * moveInput.y + transform.right * moveInput.x;
        rb.MovePosition(rb.position + moveDir.normalized * speed * Time.deltaTime);

    }

    void Rotating()
    {
        if (moveInput.y != 0)
        {
            float rotationAmount = lookInput.x * turnSpeed * Time.deltaTime;
            Quaternion targetRotation = Quaternion.Euler(0f, rotationAmount, 0f);
            rb.MoveRotation(rb.rotation * targetRotation);
        }
    }

   void Look()
    {

    }

    private void FixedUpdate()
    {
        Move();
        Rotating();
    }

    private void LateUpdate()
    {
        Look();
    }
}





