using UnityEngine;

public class PlayerCollect : MonoBehaviour
{
    private BoxCollider2D box;

    private void Awake()
    {
        box = GetComponent<BoxCollider2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(box.bounds.center, box.bounds.size, 0f);

        foreach (Collider2D hit in hits)
        {
            collectable c = hit.GetComponent<collectable>();
            if(c != null)
            {
                c.Collect(gameObject);
            }
        }
    }
}
