using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ChandelierGravity : MonoBehaviour
{
    [SerializeField] private float gravity;
    [SerializeField] private float maxYVelocity;
    [SerializeField] private Tilemap shatteredChandelierTilemapLayer;
    private float _yVelocity;
    private bool _falling;
    private bool _disabled;
    private BoxCollider2D _boxCollider;

    void Start()
    {
        _boxCollider = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        if (_disabled) return;
        if (!_falling)
        {
            var playerDetectionHit = Physics2D.Raycast(
                new Vector2(
                    _boxCollider.bounds.center.x, _boxCollider.bounds.max.y + 1f),
                Vector2.up,
                1000f
            );
            if (!playerDetectionHit.collider || !playerDetectionHit.collider.CompareTag("Player")) return;
            _falling = true;
        }
        else
        {
            var floorHit = Physics2D.Raycast(
                new Vector2(
                    _boxCollider.bounds.center.x, _boxCollider.bounds.max.y + 1f),
                Vector2.up,
                0.1f
            );
            if (floorHit.collider && !floorHit.collider.CompareTag("Player"))
            {
                gameObject.SetActive(false);
                shatteredChandelierTilemapLayer.gameObject.SetActive(true);
            }

            _yVelocity = Math.Min(maxYVelocity, _yVelocity + gravity * Time.deltaTime);
            transform.position += new Vector3(0.0f, _yVelocity, 0.0f);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) _disabled = true;
    }
}
