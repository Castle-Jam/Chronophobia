using NUnit.Framework;
using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float checkDistance = 0.05f;

    private BoxCollider2D box;

    public bool IsGrounded {get; private set;} 
    public Collider2D CurrentBlock {get; private set;}

    private void Awake()
    {
        box = GetComponent<BoxCollider2D>();
        groundLayer = LayerMask.GetMask("Collidable");
    }

    public void Update()
    {
        Vector2 feet = new Vector2(box.bounds.center.x, box.bounds.min.y - checkDistance / 2f);
        Vector2 size = new Vector2(box.size.x * 0.9f, checkDistance);

        CurrentBlock = Physics2D.OverlapBox(feet, size, 0f, groundLayer);
        IsGrounded = CurrentBlock != null;

        if (CurrentBlock != null)
        {
            BreakFloor breakFloor = CurrentBlock.GetComponent<BreakFloor>();
            if (breakFloor != null) breakFloor.SteppedOn();
        }
    }
}
