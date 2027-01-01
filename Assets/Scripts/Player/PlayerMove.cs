using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class PlayerMove : MonoBehaviour
{
    public float speed = 2.5f;   // 초당 움직이는 칸 수

    Rigidbody2D rb;
    Vector2 dir;
    PlayerHide hide;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;        // 탑뷰라서 중력 없음
        rb.freezeRotation = true;    // 부딪혀도 안 돌게
        hide = GetComponent<PlayerHide>();
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;

        dir = Vector2.zero;
        if (k.leftArrowKey.isPressed || k.aKey.isPressed) dir.x -= 1;
        if (k.rightArrowKey.isPressed || k.dKey.isPressed) dir.x += 1;
        if (k.downArrowKey.isPressed || k.sKey.isPressed) dir.y -= 1;
        if (k.upArrowKey.isPressed || k.wKey.isPressed) dir.y += 1;
        dir = dir.normalized;        // 대각선도 같은 속도
    }

    void FixedUpdate()
    {
        if (hide.IsHiding)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = dir * speed;
    }
}