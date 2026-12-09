
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerController : MonoBehaviour
{
    public float jumpForce = 13.6f;
    public float walkForce = 30f;
    public float maxWalkSpeed = 3.5f;

    Rigidbody2D rb;
    SpriteRenderer sprite;
    Animator animator;

    int key = 0;
    bool jumpRequested = false;

    ContactPoint2D[] contacts = new ContactPoint2D[16];

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        key = 0;

#if ENABLE_INPUT_SYSTEM

        if (Keyboard.current != null)
        {
            if (Keyboard.current.rightArrowKey.isPressed ||
                Keyboard.current.dKey.isPressed)
                key = 1;

            if (Keyboard.current.leftArrowKey.isPressed ||
                Keyboard.current.aKey.isPressed)
                key = -1;

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
                jumpRequested = true;
        }

#else

        if (Input.GetKey(KeyCode.RightArrow) ||
            Input.GetKey(KeyCode.D))
            key = 1;

        if (Input.GetKey(KeyCode.LeftArrow) ||
            Input.GetKey(KeyCode.A))
            key = -1;

        if (Input.GetKeyDown(KeyCode.Space))
            jumpRequested = true;

#endif

        // 企鵝左右轉身
        if (key != 0)
        {
            sprite.flipX = key < 0;
        }

        // 控制動畫切換
        if (animator != null)
        {
            animator.SetBool("IsMoving",
                Mathf.Abs(rb.linearVelocity.x) > 0.1f);

            animator.SetBool("IsGrounded",
                IsGrounded());
        }
    }

    void FixedUpdate()
    {
        // 左右移動
        rb.AddForce(Vector2.right * key * walkForce);

        Vector2 speed = rb.linearVelocity;

        speed.x = Mathf.Clamp(
            speed.x,
            -maxWalkSpeed,
            maxWalkSpeed
        );

        if (key == 0)
        {
            speed.x = 0f;
        }

        rb.linearVelocity = speed;

        if (jumpRequested && IsGrounded())
        {
            rb.AddForce(
                Vector2.up * jumpForce,
                ForceMode2D.Impulse
            );
        }

        jumpRequested = false;
    }

    // 判斷是否站在雲朵上
    bool IsGrounded()
    {
        int count = rb.GetContacts(contacts);

        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y > 0.5f)
                return true;
        }

        return false;
    }
}
