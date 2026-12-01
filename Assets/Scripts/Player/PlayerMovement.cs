using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference jump;
    [SerializeField] private InputActionReference dash;
    [SerializeField] private InputActionReference attack;
    [SerializeField] private InputActionReference direction;
    [SerializeField] private LayerMask collisionLayer;
    [SerializeField] private float speed;
    [SerializeField] private float gravity;
    [SerializeField] private float jumpForce;
    [SerializeField] private float jumpBufferDuration;
    [SerializeField] private float coyoteTimeDuration;
    [SerializeField] private float maxYVelocity;
    [SerializeField] private Rect playerHitBox;
    

    private Vector2 _movement;
    private bool _isGrounded;
    private float _koyoteTimer;
    private float _jumpBufferTimer;
    private float _yVelocity;
    private float _directionX;
    
    // Update is called once per frame
    void Update()
    {
        _yVelocity = Math.Min(maxYVelocity, _yVelocity + gravity * Time.deltaTime);
        _movement += new Vector2(_directionX * speed, _yVelocity) * Time.deltaTime;
        HandleCollisions();
        UpdatePosition();
        ResetMovement();
    }

    private void ResetMovement()
    {
        _movement = new Vector2(0, 0);
    }

    private void UpdatePosition()
    {
        if (_movement.SqrMagnitude() == 0) return;
        transform.position += new Vector3(_movement.x, _movement.y, 0.0f);
    }

    private void HandleCollisions()
    {
        if (_movement.SqrMagnitude() == 0) return;
        HandleXCollisions();
        HandleYCollisions();
    }

    private void HandleYCollisions()
    {
        if (_movement.y == 0) return;
    }

    private void HandleXCollisions()
    {
        if (_movement.x == 0) return;
        var collisionRect = playerHitBox;
        collisionRect.position = playerHitBox.position + new Vector2(_movement.x, 0.0f);
    }

    public void OnMovement(InputAction.CallbackContext context)
    {
        Vector2 moveInput = context.ReadValue<Vector2>();
        _directionX = moveInput.x;
    }
}
