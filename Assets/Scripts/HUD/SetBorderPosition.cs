using UnityEngine;

public class SetBorderPosition : MonoBehaviour
{
    [SerializeField] private float thickness;

    private Camera targetCamera;
    private SpriteRenderer leftBorder;
    private SpriteRenderer rightBorder;
    private SpriteRenderer topBorder;
    private SpriteRenderer bottomBorder;

    private void Awake()
    {
        targetCamera = GetComponentInParent<Camera>();

        leftBorder = FindBorder("LeftBorder");
        rightBorder = FindBorder("RightBorder");
        topBorder = FindBorder("TopBorder");
        bottomBorder = FindBorder("BottomBorder");

        if (targetCamera == null)
            Debug.LogError("No parent Camera found.", this);
    }

    private SpriteRenderer FindBorder(string childName)
    {
        Transform child = transform.Find(childName);

        if (child == null)
        {
            Debug.LogError($"Missing child named '{childName}'.", this);
            return null;
        }

        SpriteRenderer renderer = child.GetComponent<SpriteRenderer>();

        if (renderer == null)
            Debug.LogError($"'{childName}' has no SpriteRenderer.", child);

        return renderer;
    }

    private void Start()
    {
        if (targetCamera == null || !targetCamera.orthographic) return;

        float height = targetCamera.orthographicSize * 2f;
        float width = height * targetCamera.aspect;

        SetBorder(leftBorder, new Vector3(-width / 2f, 0f), thickness, height);
        SetBorder(rightBorder, new Vector3(width / 2f, 0f), thickness, height);
        SetBorder(topBorder, new Vector3(0f, height / 2f), width, thickness);
        SetBorder(bottomBorder, new Vector3(0f, -height / 2f), width, thickness);
    }

    private void SetBorder(SpriteRenderer border, Vector3 localPosition, float width, float height)
    {
        if (border == null || border.sprite == null) return;

        border.sortingOrder = 1000;
        border.transform.localRotation = Quaternion.identity;
        border.transform.localPosition = localPosition;

        Vector2 spriteSize = border.sprite.bounds.size;
        border.transform.localScale = new Vector3(
            width / spriteSize.x,
            height / spriteSize.y,
            1f
        );
    }
}
