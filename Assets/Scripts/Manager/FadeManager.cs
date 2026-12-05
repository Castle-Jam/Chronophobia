using UnityEngine.UI;
using UnityEngine;
using System.Collections;
using System;

public class FadeManager : MonoBehaviour
{
    [SerializeField] private Image _fadeImage;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private bool _automaticallyFadeInOnSceneLoad;
    [SerializeField] private float _automaticFadeStartAlpha;
    [SerializeField] private float _automaticFadeEndAlpha;
    [SerializeField] private float _automaticFadeDuration;
    [SerializeField] private float _automaticFadeDelayBeforeFade;

    private Coroutine _fadeCoroutine;

    private void Awake()
    {
        if(_automaticallyFadeInOnSceneLoad) DoFade(_automaticFadeStartAlpha, _automaticFadeEndAlpha, _automaticFadeDuration, _automaticFadeDelayBeforeFade);
        
    }

    public void DoFade(float startAlpha, float endAlpha, float duration, float delayBeforeFade)
    {
        if (_fadeCoroutine != null)
        {
            StopCoroutine(_fadeCoroutine);
        }
        _fadeCoroutine = StartCoroutine(AnimateFade(startAlpha, endAlpha, duration, delayBeforeFade));
    }

    private IEnumerator AnimateFade(float startAlpha, float endAlpha, float duration, float delayBeforeFade)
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
            yield return null;
        }
        _canvasGroup.alpha = endAlpha;

        if (endAlpha <= 0)
        {
            _fadeImage.enabled = false;
        }
    }
}
