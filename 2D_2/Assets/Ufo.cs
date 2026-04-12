using UnityEngine;
using UnityEngine.InputSystem; // 최신 입력 시스템을 위해 추가

public class Ufo : MonoBehaviour
{
    [Header("이동 설정")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float gravityScale = 1.5f;

    private Rigidbody2D rb;
    private Vector2 screenBounds;
    private float objectWidth;
    private float objectHeight;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityScale;

        screenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));

        if (TryGetComponent<SpriteRenderer>(out var spriteRenderer))
        {
            objectWidth = spriteRenderer.bounds.extents.x;
            objectHeight = spriteRenderer.bounds.extents.y;
        }
    }

    void Update()
    {
        // 1. 좌우 이동 (New Input System 방식)
        float moveInput = 0;
        if (Keyboard.current.aKey.isPressed) moveInput = -1f;
        else if (Keyboard.current.dKey.isPressed) moveInput = 1f;

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        // 2. 점프 (Space)
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    void LateUpdate()
    {
        LimitArea();
    }

    void LimitArea()
    {
        Vector3 viewPos = transform.position;
        viewPos.x = Mathf.Clamp(viewPos.x, screenBounds.x * -1 + objectWidth, screenBounds.x - objectWidth);
        viewPos.y = Mathf.Min(viewPos.y, screenBounds.y - objectHeight);
        transform.position = viewPos;
    }
}