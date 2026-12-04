using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
  public class CollisionDetection
  {
    private PlayerMovement _playerMovement;

        public CollisionDetection(PlayerMovement playerMovement)
        {
            _playerMovement = playerMovement;
        }

        public void HandleCollisions()
        {
            if (_playerMovement._movement.SqrMagnitude() == 0) return;
            HandleXCollisions();
            HandleYCollisions();
        }

        private void HandleYCollisions()
        {
            if (_playerMovement._movement.y == 0)
            {
                _playerMovement.SetGrounded(false);
                return;
            }

            var collisionRect = _playerMovement._boxCollider.bounds;
            collisionRect.center += new Vector3(0, _playerMovement._movement.y, 0);
            var collisions = Physics2D.OverlapBoxAll(
                collisionRect.center,
                collisionRect.size, _playerMovement._boxCollider.transform.eulerAngles.z, _playerMovement.collisionLayer
            );
            if (collisions.Length == 0)
            {
                _playerMovement.SetGrounded(false);
                return;
            }

            var boxColliderTop = _playerMovement._boxCollider.bounds.max.y;
            var boxColliderBottom = _playerMovement._boxCollider.bounds.min.y;
            var isGrounded = false;
            foreach (var collision in collisions)
            {
                var collidedBottom = collision.bounds.min.y;
                var collidedTop = collision.bounds.max.y;
                if (_playerMovement._movement.y > 0 && boxColliderTop <= collidedBottom)
                {
                    var movementToCollider = collidedBottom - boxColliderTop;
                    if (movementToCollider < _playerMovement._movement.y) _playerMovement._movement.y = movementToCollider;
                    _playerMovement._yVelocity = 0;
                }
                else if (_playerMovement._movement.y < 0 && boxColliderBottom >= collidedTop)
                {
                    var movementToCollider = collidedTop - boxColliderBottom;
                    if (movementToCollider > _playerMovement._movement.y) _playerMovement._movement.y = movementToCollider;
                    isGrounded = true;
                }
            }

            _playerMovement.SetGrounded(isGrounded);
        }

        private void HandleXCollisions()
        {
            if (_playerMovement._movement.x == 0) return;
            var collisionRect = _playerMovement._boxCollider.bounds;
            collisionRect.center += new Vector3(_playerMovement._movement.x, 0, 0);
            var collisions = Physics2D.OverlapBoxAll(
                collisionRect.center,
                collisionRect.size, _playerMovement._boxCollider.transform.eulerAngles.z, _playerMovement.collisionLayer
            );
            var boxColliderRight = _playerMovement._boxCollider.bounds.max.x;
            var boxColliderLeft = _playerMovement._boxCollider.bounds.min.x;
            foreach (var collision in collisions)
            {
                var collidedLeft = collision.bounds.min.x;
                var collidedRight = collision.bounds.max.x;
                if (_playerMovement._movement.x > 0 && boxColliderRight <= collidedLeft)
                {
                    var movementToCollider = collidedLeft - boxColliderRight;
                    if (movementToCollider < _playerMovement._movement.x) _playerMovement._movement.x = movementToCollider;
                }
                else if (_playerMovement._movement.x < 0 && boxColliderLeft >= collidedRight)
                {
                    var movementToCollider = collidedRight - boxColliderLeft;
                    if (movementToCollider > _playerMovement._movement.x) _playerMovement._movement.x = movementToCollider;
                }
            }
        }
  }
}