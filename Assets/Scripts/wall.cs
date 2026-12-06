using System.Collections;
using UnityEngine;

public class wall : MonoBehaviour
{
    [SerializeField] private int requiredCollectable = 2;
    private AudioSource _source;
    private int collected;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
    }

    public void AddCollected()
    {
        collected++;

        if(collected >= requiredCollectable)
        {
            StartCoroutine(OpenWall());
        }
    }

    public IEnumerator OpenWall()
    {
        yield return null;
        _source.Play();
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;
    }
}
