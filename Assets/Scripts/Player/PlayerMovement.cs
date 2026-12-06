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
        private Playerstate _playerstate;

        public enum Playerstate
        {
            moving,
            dashing,
            disabled
        }

        [Header("Dash Settings")]
        [SerializeField] private float dashCooldown = 0.5f;
        [SerializeField] private float dashSpeed = 12f;
        [SerializeField] private float dashDuration = 0.15f;
        [SerializeField] private float afterimageInterval = 0.03f;
        [SerializeField] private float afterimageLifetime = 0.25f;
        [SerializeField] private Color afterimageColor = new Color(1f, 1f, 1f, 0.55f);
        [SerializeField] private SpriteRenderer playerSpriteRenderer;

        private float _dashCooldownTimer;
        private float _dashTimeRemaining;
        private float _afterimageSpawnTimer;
        private Vector2 _activeDashDirection;

        public PlayerMovement()
        {
            CollisionDetection = new CollisionDetection(this);
        }

        public bool IsPlayerWalking()
        {
            return IsGrounded && _directionX != 0;
        }

        public CollisionDetection CollisionDetection { get; }

        public event Action Jumped;
        public event Action Dashed;
        public event Action<bool> WalkingChanged;

        private bool _wasWalking;
        public bool IsGrounded => _isGrounded; //für sounds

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

            bool walking = IsPlayerWalking();

            if (walking != _wasWalking)
            {
                _wasWalking = walking;
                WalkingChanged?.Invoke(walking);
            }
        }

        private void UpdateMovementTimer()
        {
            if (_dashCooldownTimer > 0f)
                _dashCooldownTimer = Mathf.Max(0f, _dashCooldownTimer - Time.deltaTime);

            if (_dashTimeRemaining > 0f)
            {
                _afterimageSpawnTimer -= Time.deltaTime;
                if (_afterimageSpawnTimer <= 0f)
                {
                    SpawnAfterimage();
                    _afterimageSpawnTimer = afterimageInterval;
                }
            }

            if (_jumpBufferTimer > 0f) _jumpBufferTimer -= Time.deltaTime;
            if (_coyoteTimer <= 0f) return;
            _coyoteTimer -= Time.deltaTime;
            if (_coyoteTimer >= 0f) return;
            _coyoteTimer = 0f;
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
            if (_playerstate == Playerstate.disabled || !context.performed || _dashCooldownTimer > 0f || _dashTimeRemaining > 0f) return;

            Vector2 dashDir = calculateDashDirection();
            if (dashDir == Vector2.zero) return;

            // Mirror X just like movement; keep Y as input
            _activeDashDirection = (new Vector2(dashDir.x, dashDir.y)* moveModifier).normalized;
            _dashTimeRemaining = dashDuration;
            _dashCooldownTimer = dashCooldown;
            _afterimageSpawnTimer = 0f; // Spawn first afterimage immediately
            _yVelocity = 0f;
            _playerstate = Playerstate.dashing;

            Dashed?.Invoke();

            SpawnAfterimage();

            Debug.Log("dash");
        }

        private void SpawnAfterimage()
        {
            if (!playerSpriteRenderer || !playerSpriteRenderer.sprite) return;

            GameObject ghostObj = new GameObject("DashAfterimage");
            DashAfterimage ghost = ghostObj.AddComponent<DashAfterimage>();

            ghost.Initialize(
                playerSpriteRenderer.sprite,
                playerSpriteRenderer.flipX,
                transform.position,
                transform.localScale,
                afterimageColor,
                afterimageLifetime,
                playerSpriteRenderer.sortingOrder - 1
            );

            SpriteRenderer ghostSr = ghostObj.GetComponent<SpriteRenderer>();
            if (ghostSr != null) ghostSr.flipY = playerSpriteRenderer.flipY;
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
            if (_playerstate != Playerstate.dashing)
                _yVelocity = Math.Min(maxYVelocity, _yVelocity + gravity * Time.deltaTime);

            DashUpdate();

            _movement += new Vector2(_directionX * speed, _yVelocity) * moveModifier;
            CollisionDetection.HandleCollisions();
            UpdatePosition();
            ResetMovement();
        }

        private void DashUpdate()
        {
            if (_dashTimeRemaining <= 0f) return;

            float stepDt = Mathf.Min(Time.fixedDeltaTime, _dashTimeRemaining);
            _dashTimeRemaining -= stepDt;

            _movement = _activeDashDirection * dashSpeed * stepDt;
            CollisionDetection.HandleCollisions();
            UpdatePosition();
            Physics2D.SyncTransforms();
            ResetMovement();

            if (_dashTimeRemaining <= 0f)
            {
                _dashTimeRemaining = 0f;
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
            if (!context.performed || _playerstate == Playerstate.disabled || _playerstate == Playerstate.dashing) return;
            if (!_isGrounded && _coyoteTimer <= 0)
            {
                _jumpBufferTimer = jumpBufferDuration;
                return;
            }

            _coyoteTimer = 0;
            SetGrounded(false, true);
            _yVelocity = jumpForce;

            Jumped?.Invoke();

            Debug.Log("Jump");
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

            Jumped?.Invoke();
        }

        public void ChangePlaystate(Playerstate state)
        {
            _playerstate = state;
        }
    }
}
