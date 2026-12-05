using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(AudioSource))]
    public class BreakableFloorCheckers : MonoBehaviour
    {
        [Header("Break Timing")]
        [SerializeField] private float breakDelay = 0.25f;

        [Header("Effects")]
        [SerializeField] private ParticleSystem breakParticles;
        [SerializeField] private AudioClip breakSound;
        [SerializeField] [Range(0f, 1f)] private float volume = 1f;

        private SpriteRenderer _spriteRenderer;
        private BoxCollider2D _boxCollider;
        private AudioSource _audioSource;

        private float _breakTimer;
        private bool _triggered;
        private bool _broken;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _boxCollider = GetComponent<BoxCollider2D>();
            _audioSource = GetComponent<AudioSource>();
            _audioSource.playOnAwake = false;
        }

        private void Update()
        {
            if (!_triggered || _broken) return;

            if (_breakTimer > 0f)
            {
                _breakTimer -= Time.deltaTime;
                if (_breakTimer > 0f) return;
                _breakTimer = 0f;
            }

            BreakNow();
        }

        private void FixedUpdate()
        {
            if (_triggered || _broken || _boxCollider == null || !_boxCollider.enabled) return;

            Bounds b = _boxCollider.bounds;
            Collider2D[] hits = Physics2D.OverlapBoxAll(b.center, b.size + Vector3.one * 0.04f, 0f);

            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].CompareTag("Player") || hits[i].GetComponentInParent<PlayerMovement>() != null)
                {
                    StartBreakTimer();
                    break;
                }
            }
        }

        public void StartBreakTimer()
        {
            if (_triggered || _broken) return;

            _triggered = true;
            _breakTimer = Mathf.Max(0f, breakDelay);

            if (_breakTimer <= 0f)
            {
                BreakNow();
            }
        }

        private void BreakNow()
        {
            if (_broken) return;
            _broken = true;

            if (_spriteRenderer != null) _spriteRenderer.enabled = false;
            if (_boxCollider != null) _boxCollider.enabled = false;

            if (breakSound != null)
            {
                _audioSource.PlayOneShot(breakSound, volume);
            }

            if (breakParticles != null)
            {
                breakParticles.transform.SetParent(null);
                breakParticles.Play();

                float lifetime = breakParticles.main.duration + breakParticles.main.startLifetime.constantMax + 0.5f;
                Destroy(breakParticles.gameObject, lifetime);
            }

            float destroyAfter = breakSound != null ? breakSound.length : 0f;
            Destroy(gameObject, destroyAfter);
        }
    }
}