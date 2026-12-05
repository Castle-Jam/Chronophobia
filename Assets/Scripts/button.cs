using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class button : MonoBehaviour
{
    [SerializeField] private GameObject platform;
    [SerializeField] private GameObject buttonobj;
    [SerializeField] private float range = 2f;
    [SerializeField] private Color switchColor = Color.red;
    [SerializeField] private Color recolor = Color.white;

    [SerializeField] private float spawnLength = 5;
    private SpriteRenderer sr;

    private bool activated;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    private void Awake()
    {
        sr = buttonobj.GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        if (activated)
        {
            return;
        }

        if(PlayerInRange() && Keyboard.current.eKey.wasPressedThisFrame)
        {
            StartCoroutine(spawnAndDespawn());
        }
    }

    private bool PlayerInRange()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);

        foreach(Collider2D hit in hits)
        {
            if(hit.GetComponentInParent<Player.PlayerMovement>() != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        return false;
    }

    private IEnumerator spawnAndDespawn()
    {
            activated = true;
            platform.SetActive(true);
            sr.color = switchColor;

            yield return new WaitForSeconds(spawnLength);

            platform.SetActive(false);
            sr.color = recolor;
            activated = false;
    }


}
