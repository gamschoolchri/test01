using UnityEngine;
using UnityEngine.InputSystem;

public class Test : MonoBehaviour
{
    Vector3 targetPos;
    Camera cam;

    void Start()
    {
        cam = Camera.main;
        targetPos = transform.position;
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        // 1. 마우스 왼쪽 버튼을 '누르고 있는 동안' 계속 실행
        if (Mouse.current.leftButton.isPressed)
        {
            UpdateTargetToMouse();
        }

        // 2. 마우스 방향 바라보기
        LookAtMouse();

        // 3. 목표 지점으로 부드럽게 이동
        // 0.1f 값을 높이면 더 빠르게, 낮추면 더 묵직하게 따라옵니다.
        transform.position = Vector3.Lerp(transform.position, targetPos, 0.1f);
    }

    void UpdateTargetToMouse()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        // Z값 10f는 카메라와의 거리입니다. 2D 환경에 맞춰 조절하세요.
        Vector3 screenPos = new Vector3(mousePosition.x, mousePosition.y, 10f);
        targetPos = cam.ScreenToWorldPoint(screenPos);
    }

    void LookAtMouse()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldMousePos = cam.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, 10f));

        Vector2 direction = new Vector2(
            worldMousePos.x - transform.position.x,
            worldMousePos.y - transform.position.y
        );

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}