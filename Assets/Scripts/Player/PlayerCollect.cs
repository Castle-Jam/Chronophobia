using UnityEngine;
using Player;

public class CollisionDetector : MonoBehaviour
{
    private BoxCollider2D box;
    public CollisionDetection CollisionDetection { get; set; }
    private PlayerMovement _playerMovement;


    public CollisionDetector()
    {
        CollisionDetection = new CollisionDetection(_playerMovement);
    }


    private void Awake()
    {
        box = GetComponent<BoxCollider2D>();
    }
    void Update()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(box.bounds.center, box.bounds.size, 0f);

        foreach (Collider2D hit in hits)
        {
            // breakableFloor b = hit.GetCom
            collectable c = hit.GetComponent<collectable>();
            if(c != null)
            {
                c.Collect(gameObject);
            }
        }
    }
}
