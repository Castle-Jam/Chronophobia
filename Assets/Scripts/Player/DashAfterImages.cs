using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(SpriteRenderer))]
public class DashAfterimage : MonoBehaviour
{
    private SpriteRenderer _sr;
    private float _lifetime;
    private float _age;
    private Color _startColor;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
    }

    public void Initialize(Sprite sprite, bool flipX, Vector3 position, Vector3 scale, Color color, float lifetime, int sortingOrder)
    {
        _sr.sprite = sprite;
        _sr.flipX = flipX;
        _sr.sortingOrder = sortingOrder;
        _startColor = color;
        _sr.color = color;

        transform.position = position;
        transform.localScale = scale;

        _lifetime = Mathf.Max(0.01f, lifetime);
        _age = 0f;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        _age += Time.deltaTime;
        float t = Mathf.Clamp01(_age / _lifetime);

        Color c = _startColor;
        c.a = Mathf.Lerp(_startColor.a, 0f, t);
        _sr.color = c;

        if (t >= 1f)
        {
            Destroy(gameObject);
        }
    }
}
