using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private InputActionReference jump;
        [SerializeField] private InputActionReference dash;
        [SerializeField] private InputActionReference attack;
        [SerializeField] private InputActionReference direction;
        [SerializeField] public LayerMask collisionLayer;
        [SerializeField] public bool mirrored;
        [SerializeField] private float speed;
        [SerializeField] private float gravity;
        [SerializeField] private float jumpForce;
        [SerializeField] private float jumpBufferDuration;
        [SerializeField] private float coyoteTimeDuration;
        [SerializeField] private float maxYVelocity;
        public readonly List<Bounds> _hitBounds = new();
        public BoxCollider2D _boxCollider;
        public Vector2 _movement;
        public float _padding = 0.02f;
        private bool _isGrounded;
        private float _coyoteTimer;
        private float _jumpBufferTimer;
        public float _yVelocity;
        private float _directionX;
        private int moveModifier;
        private Vector2 moveInput;
        private readonly CollisionDetection _collisionDetection;
        
        [Header("Dash Settings")]
        [SerializeField] private float DashCooldown;
        [SerializeField] private float dashSpeed;

        

        public PlayerMovement()
        {
            _collisionDetection = new CollisionDetection(this);
        }

        public CollisionDetection CollisionDetection
        {
            get { return _collisionDetection; }
        }

        private void Start()
        {
            _boxCollider = GetComponent<BoxCollider2D>();
           
            if (mirrored)
            { 
                moveModifier = -1;
            }
            else
            {
                moveModifier = 1;
            }
        }

        private void Update()
        {
            UpdateMovementTimer();
        }

        private void UpdateMovementTimer()
        {
            if (_jumpBufferTimer > 0) _jumpBufferTimer -= Time.deltaTime;
            if (_coyoteTimer <= 0) return;
            _coyoteTimer -= Time.deltaTime;
            if (_coyoteTimer >= 0) return;
            _coyoteTimer = 0;
            _isGrounded = false;
        }
        
        public void SetMirroredCeilingGrounded(bool grounded)
        {
            if (!mirrored) return;

            if (grounded)
            {
                _yVelocity = 0f;
                _isGrounded = true;
                _coyoteTimer = 0f;

                if (_jumpBufferTimer > 0f)
                {
                    _jumpBufferTimer = 0f;
                    Jump();
                }
            }
            else if (_isGrounded)
            {
                _isGrounded = false;
                _coyoteTimer = coyoteTimeDuration;
            }
        }

        public void OnDash(InputAction.CallbackContext context)
        {
            Debug.Log("We Dash?");
            Vector2 dashDirection = calculateDashDirection();
            _movement += dashDirection * dashSpeed * moveModifier;
            
        }
        
        public Vector2 calculateDashDirection()
        {
            Vector2 dashDirection = moveInput;
            
                // Round the Axis to either 1, 0 or -1
                float snapX = MathF.Abs(dashDirection.x) < 0.4f ? 0f : Math.Sign(dashDirection.x);
                float snapY = MathF.Abs(dashDirection.y) < 0.4f ? 0f : Math.Sign(dashDirection.y);

                dashDirection = new Vector2(snapX, snapY);

                float length = MathF.Sqrt(dashDirection.x * dashDirection.x + dashDirection.y * dashDirection.y);
                if (length > 0f)
                {
                    dashDirection = new Vector2(dashDirection.x / length, dashDirection.y / length);
                }

            return dashDirection;
        }
        
        private void FixedUpdate()
        {
            _yVelocity = Math.Min(maxYVelocity, _yVelocity + gravity * Time.deltaTime);
            _movement += new Vector2(_directionX * speed, _yVelocity) * moveModifier;
            
            CollisionDetection.HandleCollisions();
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

        public void OnMovement(InputAction.CallbackContext context)
        {
            moveInput = context.ReadValue<Vector2>();
            _directionX = moveInput.x;
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (!_isGrounded && _coyoteTimer <= 0)
            {
                _jumpBufferTimer = jumpBufferDuration;
                return;
            }

            _coyoteTimer = 0;
            SetGrounded(false, true);
            _yVelocity = jumpForce;
        }

        public void SetGrounded(bool value, bool isJumping = false)
        {
            if (value) _yVelocity = 0;
            if (value == _isGrounded || _coyoteTimer > 0) return;

            var fellOffEdge = !value && !isJumping;
            if (fellOffEdge)
            {
                _coyoteTimer = coyoteTimeDuration;
                return;
            }

            _isGrounded = value;
            _coyoteTimer = 0;

            if (!value || _jumpBufferTimer <= 0) return;
            _jumpBufferTimer = 0;
            Jump();
        }

        private void Jump()
        {
            if (!_isGrounded && _coyoteTimer <= 0)
            {
                _jumpBufferTimer = jumpBufferDuration;
                return;
            }

            _coyoteTimer = 0;
            SetGrounded(false, true);
            _yVelocity = jumpForce;
        }
    }
}
