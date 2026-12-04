using UnityEngine;

public class BreakFloor : MonoBehaviour
{
    [SerializeField] private float breakDelay = 0.5f;
    [SerializeField] private Color steppedColor = Color.red;

    private SpriteRenderer sr;
    private bool breaking;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void SteppedOn()
    {
        if (breaking) return;
        breaking = true;

        sr.color = steppedColor;
        Invoke(nameof(Break), breakDelay);
    }

    private void Break()
    {
        gameObject.SetActive(false);
    }
}