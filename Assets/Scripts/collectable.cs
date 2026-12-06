using System;
using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Events;

public class collectable : MonoBehaviour
{
    [SerializeField] private UnityEvent onCollected;
    [SerializeField] private float amplitude = 0.25f;
    [SerializeField] private float frequency = 2f;
    private Vector2 startPos;
    private AudioSource _source;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
        startPos = GetComponent<Transform>().position;
    }

    public void Collect(GameObject player)
    {
        _source.Play();
        onCollected.Invoke();
        GetComponent<SpriteRenderer>().enabled = false;     
    }
    

    void Update()
    {
        float offset = (float)Math.Sin(Time.time * frequency) * amplitude;
        transform.position = startPos + new Vector2(0, offset);
    }
}
