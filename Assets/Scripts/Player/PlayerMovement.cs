using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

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
        private Playerstate _playerstate;
        public enum Playerstate
        {
            moving,
            dashing,
            disabled
        }
        
        [Header("Dash Settings")]
        [SerializeField] private float dashCooldown;
        [SerializeField] private float dashSpeed;
        [SerializeField] private float dashSteps;
        private int _remainingDashSteps;
        private Vector2 _dashStepDelta;
        private float _dashTimer;

        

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
            _playerstate = Playerstate.disabled;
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
            if (_dashTimer > 0)
            {
                _dashTimer -= Time.deltaTime;
                if (_dashTimer < 0) _dashTimer = 0;
            }
            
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
            if (_playerstate == Playerstate.disabled) return;
            if (!context.performed) return;
            if (_dashTimer > 0) return;
            if (_remainingDashSteps > 0) return;

            Vector2 dashDir = calculateDashDirection();
            if (dashDir == Vector2.zero) return;

            // Mirror horizontal input if needed, keep vertical input as pressed
            Vector2 directed = new Vector2(dashDir.x * moveModifier, dashDir.y).normalized;

            int steps = Mathf.Max(1, Mathf.RoundToInt(dashSteps));
            Vector2 totalDash = directed * dashSpeed;

            _dashStepDelta = totalDash / steps;
            _dashTimer = dashCooldown;
            _yVelocity = 0f;
            _remainingDashSteps = steps;
            _playerstate = Playerstate.dashing;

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
            if (_playerstate == Playerstate.disabled) return;
            bool wasDashing = _playerstate == Playerstate.dashing && _remainingDashSteps > 0;
            if (!(_playerstate == Playerstate.dashing))
            {
                _yVelocity = Math.Min(maxYVelocity, _yVelocity + gravity * Time.deltaTime);
            }
    
            if (wasDashing)
            {
                DashUpdate();
                return;
            }

            _movement += new Vector2(_directionX * speed, _yVelocity) * moveModifier;
            CollisionDetection.HandleCollisions();
            UpdatePosition();
            ResetMovement();
        }

        private void DashUpdate()
        {
            if (_remainingDashSteps > 0)
            {
                for (int i = 0; i < _remainingDashSteps; i++)
                {
                    _movement = _dashStepDelta;
                    CollisionDetection.HandleCollisions();
                    UpdatePosition();
                    Physics2D.SyncTransforms();
                    ResetMovement();
                }

                _remainingDashSteps = 0;
                _playerstate = Playerstate.moving;
            }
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
            if (_playerstate == Playerstate.disabled) return;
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

        public void ChangePlaystate(Playerstate state)
        {
            _playerstate = state;
        }
    }
}
