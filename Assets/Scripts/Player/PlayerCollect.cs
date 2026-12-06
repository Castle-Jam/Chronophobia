using UnityEngine;

namespace Player
{
    public class PlayerCollect : MonoBehaviour
    {
        private BoxCollider2D _boxCollider;

        private void Awake()
        {
            _boxCollider = GetComponent<BoxCollider2D>();
        }

        void Update()
        {
            var hits = Physics2D.OverlapBoxAll(_boxCollider.bounds.center, _boxCollider.bounds.size, 0f);

            foreach (var hit in hits)
            {
                var collectableHit = hit.GetComponent<collectable>();
                if (collectableHit != null) collectableHit.Collect();
            }
        }
    }
}
