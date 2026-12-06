using Player;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private bool spriteFacesRight = true;

    private Animator animator;

    private PlayerMovement movement;
    private SpriteRenderer sr;
    private float lastX;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        movement = GetComponent<PlayerMovement>();
        sr = GetComponent<SpriteRenderer>();
        lastX = transform.position.x;
        if (movement.mirrored) sr.flipY = true;
    }

    private void OnEnable()
    {
        movement.WalkingChanged += OnWalkingChanged;
        movement.Jumped += OnJumped;
        movement.Dashed += OnDashed;
    }

    private void OnDisable()
    {
        movement.WalkingChanged -= OnWalkingChanged;
        movement.Jumped -= OnJumped;
        movement.Dashed -= OnDashed;
    }

    private void Update()
    {
        float deltaX = transform.position.x - lastX;
        lastX = transform.position.x;

        if (Mathf.Abs(deltaX) > 0.001f)
        {
            bool movingLeft = deltaX < 0f;
            sr.flipX = spriteFacesRight ? movingLeft : !movingLeft;
        }
    }

    private void OnWalkingChanged(bool walking) => animator.SetBool("IsWalking", walking);
    private void OnJumped() => animator.SetTrigger("Jump");
    private void OnDashed() => animator.SetTrigger("Dash");
}