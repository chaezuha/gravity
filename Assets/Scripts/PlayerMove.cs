using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public InputActionReference move;
    public InputActionReference ability;
    public Camera cam;
    
    private Vector3 _moveDirection;
    private float _walkSpeed = 10.0f;
    private float _invertGravity;
    private bool _pressed = false;
    private float _gravityTracker = 1.0f;
    Rigidbody _rb;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        move.action.Enable();
        ability.action.Enable();
    }

    void OnMove(InputValue movementValue)
    {
    }

    private void FixedUpdate()
    {
        float forward = _moveDirection.z * _walkSpeed;
        float side = _moveDirection.x * _walkSpeed; 
        
        Vector3 camForward = cam.transform.forward;
        Vector3 camRight = cam.transform.right;

        Vector3 forwardRelative = forward * camForward;
        Vector3 sideRelative = side * camRight;
        
        Vector3 moveDir = forwardRelative + sideRelative;

        _rb.linearVelocity = new Vector3(moveDir.x, _rb.linearVelocity.y, moveDir.z);
        
        if (!_pressed && _moveDirection.y != 0.0)
        {
            _rb.AddForce(0.0f, _moveDirection.y * 500.0f * _gravityTracker, 0.0f);
        }
        _pressed = _moveDirection.y != 0.0f;
    }

    // Update is called once per frame
    void Update()
    {
        _moveDirection = move.action.ReadValue<Vector3>();
        
    }

    private void OnEnable()
    {
        ability.action.started += FlipGravity;
    }

    private void OnDisable()
    {
        ability.action.started -= FlipGravity;
    }

    void FlipGravity(InputAction.CallbackContext obj)
    {
        Debug.Log("hi");
        Physics.gravity = -Physics.gravity;
        _gravityTracker *= -1.0f;
    }
}
