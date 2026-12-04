using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class TrapDetection : MonoBehaviour
{
    [SerializeField] private GameObject border;


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Trap"))
        {
            BorderChangeAlpha(1);

            SceneManager.LoadSceneAsync("TrapTester");
        }
    }

    void BorderChangeAlpha(float alpha)
    {
        var spriteRenderer = border.GetComponentsInChildren<SpriteRenderer>();
        foreach(var r in spriteRenderer)
        {
            r.color = new Color(r.color.r, r.color.g, r.color.b, alpha);
        }
    }
}
