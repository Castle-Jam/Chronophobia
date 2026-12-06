using System;
using UnityEngine;
using UnityEngine.Events;

public class collectable : MonoBehaviour
{
    [SerializeField] private UnityEvent onCollected;
    [SerializeField] private float amplitude = 0.25f;
    [SerializeField] private float frequency = 2f;
    private Vector2 _startPosition;
    private AudioSource _source;
    private bool _collected;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
        _startPosition = GetComponent<Transform>().position;
    }

    public void Collect()
    {
        if (_collected) return;
        _source.Play();
        onCollected.Invoke();
        GetComponent<SpriteRenderer>().enabled = false;
        _collected = true;
    }

    void Update()
    {
        if (_collected) return;
        float offset = (float)Math.Sin(Time.time * frequency) * amplitude;
        transform.position = _startPosition + new Vector2(0, offset);
    }
}
