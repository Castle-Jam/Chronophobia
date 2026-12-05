using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Events;

public class collectable : MonoBehaviour
{
    [SerializeField] private UnityEvent onCollected;
    private AudioSource _source;

    private bool collected;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
    }

    public void Collect(GameObject player)
    {
        collected = true;
        _source.Play();
        onCollected.Invoke();
        GetComponent<SpriteRenderer>().enabled = false;     
    }
}
