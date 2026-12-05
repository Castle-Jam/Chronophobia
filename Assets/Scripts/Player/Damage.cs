using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class TrapDetection : MonoBehaviour
{
    [SerializeField] private GameObject _border;
    [SerializeField] private FadeManager _fadeManager;
    [SerializeField] private bool _automaticallyFadeInOnSceneLoad;
    [SerializeField] private float _automaticFadeStartAlpha;
    [SerializeField] private float _automaticFadeEndAlpha;
    [SerializeField] private float _automaticFadeDuration;
    [SerializeField] private float _automaticFadeDelayBeforeFade;

    private Coroutine _fadeCoroutine;


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Trap"))
        {
            if(_fadeCoroutine != null)  StopCoroutine(_fadeCoroutine);

            _fadeCoroutine = StartCoroutine(HandleRestart());
        }
    }

    private IEnumerator HandleRestart()
    {
        BorderChangeAlpha(1);
        _fadeManager.DoFade(_automaticFadeStartAlpha, _automaticFadeEndAlpha, _automaticFadeDuration, _automaticFadeDelayBeforeFade);
        yield return new WaitForSeconds(_automaticFadeDelayBeforeFade + _automaticFadeDuration);
        SceneManager.LoadScene("TrapTester");
        
    }
    void BorderChangeAlpha(float alpha)
    {
        var spriteRenderer = _border.GetComponentsInChildren<SpriteRenderer>();
        foreach(var r in spriteRenderer)
        {
            r.color = new Color(r.color.r, r.color.g, r.color.b, alpha);
        }
    }
}
