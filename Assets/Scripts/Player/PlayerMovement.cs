using System;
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
        [SerializeField] private LayerMask collisionLayer;
        [SerializeField] private float speed;
        [SerializeField] private float gravity;
        [SerializeField] private float jumpForce;
        [SerializeField] private float jumpBufferDuration;
        [SerializeField] private float coyoteTimeDuration;
        [SerializeField] private float maxYVelocity;
        [SerializeField] private bool mirrored;
        private BoxCollider2D _boxCollider;
        private Vector2 _movement;
        private bool _isGrounded;
        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private float _yVelocity;
        private float _directionX;
        private int moveModifier;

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

        private void FixedUpdate()
        {
            _yVelocity = Math.Min(maxYVelocity, _yVelocity + gravity * Time.deltaTime);
            _movement += new Vector2(_directionX * speed, _yVelocity) * moveModifier;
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
            if (_movement.y == 0)
            {
                SetGrounded(false);
                return;
            }

            var collisionRect = _boxCollider.bounds;
            collisionRect.center += new Vector3(0, _movement.y, 0);
            var collisions = Physics2D.OverlapBoxAll(
                collisionRect.center,
                collisionRect.size,
                _boxCollider.transform.eulerAngles.z,
                collisionLayer
            );
            if (collisions.Length == 0)
            {
                SetGrounded(false);
                return;
            }

            var boxColliderTop = _boxCollider.bounds.max.y;
            var boxColliderBottom = _boxCollider.bounds.min.y;
            var isGrounded = false;
            foreach (var collision in collisions)
            {
                var collidedBottom = collision.bounds.min.y;
                var collidedTop = collision.bounds.max.y;
                if (_movement.y > 0 && boxColliderTop <= collidedBottom)
                {
                    var movementToCollider = collidedBottom - boxColliderTop;
                    if (movementToCollider < _movement.y) _movement.y = movementToCollider;
                    _yVelocity = 0;
                }
                else if (_movement.y < 0 && boxColliderBottom >= collidedTop)
                {
                    var movementToCollider = collidedTop - boxColliderBottom;
                    if (movementToCollider > _movement.y) _movement.y = movementToCollider;
                    isGrounded = true;
                }
            }

            SetGrounded(isGrounded);
        }

        private void HandleXCollisions()
        {
            if (_movement.x == 0) return;
            var collisionRect = _boxCollider.bounds;
            collisionRect.center += new Vector3(_movement.x, 0, 0);
            var collisions = Physics2D.OverlapBoxAll(
                collisionRect.center,
                collisionRect.size,
                _boxCollider.transform.eulerAngles.z,
                collisionLayer
            );
            var boxColliderRight = _boxCollider.bounds.max.x;
            var boxColliderLeft = _boxCollider.bounds.min.x;
            foreach (var collision in collisions)
            {
                var collidedLeft = collision.bounds.min.x;
                var collidedRight = collision.bounds.max.x;
                if (_movement.x > 0 && boxColliderRight <= collidedLeft)
                {
                    var movementToCollider = collidedLeft - boxColliderRight;
                    if (movementToCollider < _movement.x) _movement.x = movementToCollider;
                }
                else if (_movement.x < 0 && boxColliderLeft >= collidedRight)
                {
                    var movementToCollider = collidedRight - boxColliderLeft;
                    if (movementToCollider > _movement.x) _movement.x = movementToCollider;
                }
            }
        }

        public void OnMovement(InputAction.CallbackContext context)
        {
            var moveInput = context.ReadValue<Vector2>();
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

        private void SetGrounded(bool value, bool isJumping = false)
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
