using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    public Animator animator;
    public float smooth = 5f;

    private PlayerInputHandler input;
    private Vector2 animValues;
    private float moveSpeed;

    void Start()
    {
        input = GetComponent<PlayerInputHandler>();
    }

    void Update()
    {
        float targetX = Mathf.Abs(input.MoveInput.x) > 0.1f ? (input.RunPressed ? 2f : 1f) * input.MoveInput.x : 0f;
        float targetY = Mathf.Abs(input.MoveInput.y) > 0.1f ? (input.RunPressed ? 2f : 1f) * input.MoveInput.y : 0f;

        animValues.x = Mathf.Lerp(animValues.x, targetX, Time.deltaTime * smooth);
        animValues.y = Mathf.Lerp(animValues.y, targetY, Time.deltaTime * smooth);

        float targetMoveSpeed = Mathf.Abs(input.MoveInput.magnitude) > 0.1f ? (input.RunPressed ? 2f : 1f) * input.MoveInput.magnitude : 0f;
        moveSpeed = Mathf.Lerp(moveSpeed, targetMoveSpeed, Time.deltaTime * smooth);

        animator.SetFloat("x", animValues.x);
        animator.SetFloat("y", animValues.y);
        animator.SetFloat("moveSpeed", moveSpeed);

        if (animValues.x < 0.01f && animValues.x > -0.01f) animValues.x = 0f;
        if (animValues.y < 0.01f && animValues.y > -0.01f) animValues.y = 0f;
        if (moveSpeed < 0.01f && moveSpeed > -0.01f) moveSpeed = 0f;
    }

    public void SetIsDead()
    {
        animator.SetBool("isDead", true);
        Destroy(gameObject, 5f);
    }
}
