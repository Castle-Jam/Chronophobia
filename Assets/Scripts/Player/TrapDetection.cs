using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class TrapDetection : MonoBehaviour
{
    [SerializeField] private GameObject _border;
    [SerializeField] private FadeManager _fadeManager;
    [SerializeField] private bool _automaticallyFadeInOnSceneLoad;
    [SerializeField] private float _automaticFadeStartAlpha;
    [SerializeField] private float _automaticFadeEndAlpha;
    [SerializeField] private float _automaticFadeDuration;
    [SerializeField] private float _automaticFadeDelayBeforeFade;


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Trap"))
        {
            BorderChangeAlpha(1); 
            _fadeManager.DoFade(_automaticFadeStartAlpha, _automaticFadeEndAlpha, _automaticFadeDuration, _automaticFadeDelayBeforeFade);
            SceneManager.LoadScene("TrapTester");
        }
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
