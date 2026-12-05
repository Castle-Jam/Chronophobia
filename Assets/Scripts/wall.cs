using System.Collections;
using UnityEngine;

public class wall : MonoBehaviour
{
    [SerializeField] private int requiredCollectable = 2;
    [SerializeField] private float delay = 0.5f;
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
        yield return new WaitForSeconds(delay);
        _source.Play();
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<BoxCollider2D>().enabled = false;
    }

}
