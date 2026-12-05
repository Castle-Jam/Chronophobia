using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.Tilemaps;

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

        private List<Bounds> GetHitBounds(Collider2D[] colliders, Bounds queryBox)
        {
            _playerMovement._hitBounds.Clear();
            foreach (var col in colliders)
            {
                if (col.TryGetComponent(out Tilemap tilemap))
                    AddTileBounds(tilemap, queryBox);
                else
                    _playerMovement._hitBounds.Add(col.bounds);
            }
            return _playerMovement._hitBounds;
        }

        private void AddTileBounds(Tilemap tilemap, Bounds queryBox)
        {
            var minCell = tilemap.WorldToCell(queryBox.min + new Vector3(_playerMovement._padding, _playerMovement._padding, 0));
            var maxCell = tilemap.WorldToCell(queryBox.max - new Vector3(_playerMovement._padding, _playerMovement._padding, 0));
            var size = Vector3.Scale(tilemap.cellSize, tilemap.transform.lossyScale);

            for (var x = minCell.x; x <= maxCell.x; x++)
            {
                for (var y = minCell.y; y <= maxCell.y; y++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    if (!tilemap.HasTile(cell)) continue;
                    if (tilemap.GetColliderType(cell) == Tile.ColliderType.None) continue;

                    _playerMovement._hitBounds.Add(new Bounds(tilemap.GetCellCenterWorld(cell), size));
                }
            }
        }

        private void HandleYCollisions()
        {
            if (!_playerMovement.mirrored) HandleYCollisionsNormal();
            if (_playerMovement.mirrored) HandleYCollisionsMirrored();
        }
        
        private void CheckBreakableCollisions(Collider2D[] colliders)
        {
            if (colliders == null) return;

            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i] != null && colliders[i].TryGetComponent(out BreakableFloorCheckers breakable))
                {
                    breakable.StartBreakTimer();
                }
            }
        }
        


        private void HandleYCollisionsMirrored()
        {
            if (!_playerMovement.mirrored) return;

            if (_playerMovement._movement.y == 0)
            {
                _playerMovement.SetMirroredCeilingGrounded(false);
                return;
            }

            var collisionRect = _playerMovement._boxCollider.bounds;
            collisionRect.center += new Vector3(0, _playerMovement._movement.y, 0);
            var collisions = Physics2D.OverlapBoxAll(
                collisionRect.center,
                collisionRect.size,
                _playerMovement._boxCollider.transform.eulerAngles.z,
                _playerMovement.collisionLayer
            );
            
            CheckBreakableCollisions(collisions);

            if (collisions.Length == 0)
            {
                _playerMovement.SetMirroredCeilingGrounded(false);
                return;
            }

            var boxColliderTop = _playerMovement._boxCollider.bounds.max.y;
            var boxColliderBottom = _playerMovement._boxCollider.bounds.min.y;
            var isCeilingGrounded = false;
            var hits = GetHitBounds(collisions, collisionRect);

            foreach (var collision in hits)
            {
                var collidedBottom = collision.min.y;
                var collidedTop = collision.max.y;

                // Ceiling check (moving upward into underside of collider) -> sets grounded
                if (_playerMovement._movement.y > 0 && boxColliderTop <= collidedBottom + _playerMovement._padding)
                {
                    var movementToCollider = Mathf.Max(0f, collidedBottom - boxColliderTop);
                    if (movementToCollider < _playerMovement._movement.y)
                        _playerMovement._movement.y = movementToCollider;
                    isCeilingGrounded = true;
                }
                // Floor check (moving downward into top of collider) -> stops fall only
                else if (_playerMovement._movement.y < 0 && boxColliderBottom >= collidedTop - _playerMovement._padding)
                {
                    var movementToCollider = Mathf.Min(0f, collidedTop - boxColliderBottom);
                    if (movementToCollider > _playerMovement._movement.y)
                        _playerMovement._movement.y = movementToCollider;
                    _playerMovement._yVelocity = 0;
                }
            }

            _playerMovement.SetMirroredCeilingGrounded(isCeilingGrounded);
        }

        private void HandleYCollisionsNormal()
        {
            if (_playerMovement.mirrored) return;  
            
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
            
            CheckBreakableCollisions(collisions);

            var boxColliderTop = _playerMovement._boxCollider.bounds.max.y;
            var boxColliderBottom = _playerMovement._boxCollider.bounds.min.y;
            var isGrounded = false;
            var hits = GetHitBounds(collisions, collisionRect);
            
            foreach (var collision in hits)
            {
                var collidedBottom = collision.min.y;
                var collidedTop = collision.max.y;
                if (_playerMovement._movement.y > 0 && boxColliderTop <= collidedBottom + _playerMovement._padding)
                {
                    var movementToCollider = Mathf.Max(0f, collidedBottom - boxColliderTop);
                    if (movementToCollider < _playerMovement._movement.y) _playerMovement._movement.y = movementToCollider;
                    _playerMovement._yVelocity = 0;
                }
                else if (_playerMovement._movement.y < 0 && boxColliderBottom >= collidedTop - _playerMovement._padding)
                {
                    var movementToCollider = Mathf.Min(0f, collidedTop - boxColliderBottom);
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
            var hits = GetHitBounds(collisions, collisionRect);
            
            CheckBreakableCollisions(collisions);
            
            foreach (var collision in hits)
            {
                var collidedLeft = collision.min.x;
                var collidedRight = collision.max.x;
                if (_playerMovement._movement.x > 0 && boxColliderRight <= collidedLeft + _playerMovement._padding)
                {
                    var movementToCollider = Mathf.Max(0f, collidedLeft - boxColliderRight);
                    if (movementToCollider < _playerMovement._movement.x) _playerMovement._movement.x = movementToCollider;
                }
                else if (_playerMovement._movement.x < 0 && boxColliderLeft >= collidedRight - _playerMovement._padding)
                {
                    var movementToCollider = Mathf.Min(0f, collidedRight - boxColliderLeft);
                    if (movementToCollider > _playerMovement._movement.x) _playerMovement._movement.x = movementToCollider;
                }
            }
        }
    }
}