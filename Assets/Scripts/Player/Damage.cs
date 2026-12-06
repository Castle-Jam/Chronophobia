using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.InputSystem;

namespace Player
{
    public class Damage : MonoBehaviour
    {
        [SerializeField] private GameObject _border;
        [SerializeField] private FadeManager _fadeManager;
        [SerializeField] private PlayerMovement _movement;
        [SerializeField] private PlayerMovement _mirroredMovement;
        [SerializeField] private bool _automaticallyFadeInOnSceneLoad;
        [SerializeField] private float _automaticFadeStartAlpha;
        [SerializeField] private float _automaticFadeEndAlpha;
        [SerializeField] private float _automaticFadeDuration;
        [SerializeField] private float _automaticFadeDelayBeforeFade;
        [SerializeField] private AudioClip _deathSound;

        private Coroutine _fadeCoroutine;
        [SerializeField] private AudioSource source;

        void Awake()
        {
            source = GetComponent<AudioSource>();
            if (_movement == null) _movement = GetComponent<PlayerMovement>();
            if (_mirroredMovement == null) _mirroredMovement = GetComponent<PlayerMovement>();
        }
        void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.gameObject.CompareTag("Trap")) return;

            DoRestart();
        }

        private void DoRestart()
        {
            _movement.ChangePlaystate(PlayerMovement.Playerstate.disabled);
            _mirroredMovement.ChangePlaystate(PlayerMovement.Playerstate.disabled);
            source.PlayOneShot(_deathSound);
            if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);

            _fadeCoroutine = StartCoroutine(HandleRestart());
        }
        
        public void OnEscape(InputAction.CallbackContext context)
        {
            DoRestart();
        }

        private IEnumerator HandleRestart()
        {
            BorderChangeAlpha(1);
            _fadeManager.DoFade(_automaticFadeStartAlpha, _automaticFadeEndAlpha, _automaticFadeDuration, _automaticFadeDelayBeforeFade, false);
            yield return new WaitForSeconds(_automaticFadeDelayBeforeFade + _automaticFadeDuration/1.2f);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        void BorderChangeAlpha(float alpha)
        {
            var spriteRenderer = _border.GetComponentsInChildren<SpriteRenderer>();
            foreach (var r in spriteRenderer)
            {
                r.color = new Color(r.color.r, r.color.g, r.color.b, alpha);
            }
        }
    }
}