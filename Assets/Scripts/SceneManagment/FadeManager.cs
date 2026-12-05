using UnityEngine.UI;
using UnityEngine;
using System.Collections;

namespace Player
{
    public class FadeManager : MonoBehaviour
    {
        [SerializeField] private Image _fadeImage;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private PlayerMovement _movement;
        [SerializeField] private PlayerMovement _mirroredMovement;
        [SerializeField] private bool _automaticallyFadeInOnSceneLoad;
        [SerializeField] private float _automaticFadeStartAlpha;
        [SerializeField] private float _automaticFadeEndAlpha;
        [SerializeField] private float _automaticFadeDuration;
        [SerializeField] private float _automaticFadeDelayBeforeFade;

        private Coroutine _fadeCoroutine;
        private bool _oneTime = true; 

        private void Awake()
        {
            if (_automaticallyFadeInOnSceneLoad) DoFade(_automaticFadeStartAlpha, _automaticFadeEndAlpha, _automaticFadeDuration, _automaticFadeDelayBeforeFade, true);
        }

        public void DoFade(float startAlpha, float endAlpha, float duration, float delayBeforeFade, bool onSceneLoad)
        {
            if (_fadeCoroutine != null)
            {
                StopCoroutine(_fadeCoroutine);
            }
            _fadeCoroutine = StartCoroutine(AnimateFade(startAlpha, endAlpha, duration, delayBeforeFade, onSceneLoad));
        }

        private IEnumerator AnimateFade(float startAlpha, float endAlpha, float duration, float delayBeforeFade, bool onSceneLoad)
        {
            _fadeImage.enabled = true;
            _canvasGroup.alpha = startAlpha;
            yield return null;
            yield return new WaitForSeconds(delayBeforeFade);
            float timeElapsed = 0;

            while (timeElapsed < duration)
            {
                timeElapsed += Time.deltaTime;
                float fadePercentage = timeElapsed / duration;
                fadePercentage = Mathf.Clamp01(fadePercentage);
                _canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, fadePercentage);
                
                if (onSceneLoad && _canvasGroup.alpha < 0.5f && _oneTime)
                {
                    _oneTime = false;
                    _movement.ChangePlaystate(PlayerMovement.Playerstate.moving);
                    _mirroredMovement.ChangePlaystate(PlayerMovement.Playerstate.moving);
                }
                yield return null;
            }
            _canvasGroup.alpha = endAlpha;


            if (endAlpha <= 0)
            {
                _fadeImage.enabled = false;
            }
        }
    }
}