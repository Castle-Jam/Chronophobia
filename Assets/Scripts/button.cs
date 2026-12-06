using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class button : MonoBehaviour
{
    [SerializeField] private GameObject target;
    [SerializeField] private GameObject buttonobj;
    [SerializeField] private float range = 2f;
    [SerializeField] private Color switchColor = Color.red;
    [SerializeField] private Color recolor = Color.white;
    [SerializeField] private float spawnLength = 5;

    private AudioSource source;
    private SpriteRenderer spriteRenderer;
    private Coroutine coroutine;

    private bool coroutineActive;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        spriteRenderer = buttonobj.GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        if (coroutineActive)
        {
            return;
        }

        if (PlayerInRange() && Keyboard.current.eKey.wasPressedThisFrame)
        {
            source.Play();
            if (target.gameObject.CompareTag("Platform")) coroutine = StartCoroutine(spawnAndDespawn());
            if (target.gameObject.CompareTag("Door")) coroutine = StartCoroutine(despawnAndSpawn());
        }
    }

    private bool PlayerInRange()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);

        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponentInParent<Player.PlayerMovement>() != null)
            {
                return true;
            }
        }
        return false;
    }

    private IEnumerator spawnAndDespawn()
    {
        coroutineActive = true;
        target.SetActive(true);
        spriteRenderer.color = switchColor;
        yield return new WaitForSeconds(spawnLength);
        target.SetActive(false);
        spriteRenderer.color = recolor;
        coroutineActive = false;
    }

    private IEnumerator despawnAndSpawn()
    {
        coroutineActive = true;
        target.SetActive(false);
        spriteRenderer.color = switchColor;
        yield return new WaitForSeconds(spawnLength);
        spriteRenderer.color = recolor;
        coroutineActive = false;
        target.SetActive(true);
        StopCoroutine(coroutine);
    }
}
