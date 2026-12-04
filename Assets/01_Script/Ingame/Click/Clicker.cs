using UnityEngine;
using UnityEngine.InputSystem;

// 클릭을 하면 카피바라를 때리는 클리커
public class Clicker : MonoBehaviour
{
    private void Update()
    {
        // 포인터를 뗀 프레임에만 처리
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasReleasedThisFrame)
        {
            return;
        }

        // 누른 위치의 카피바라를 찾아 때리기
        HitCapybara(pointer);
    }

    // 포인터 위치에 카피바라가 있으면 때린다
    private void HitCapybara(Pointer pointer)
    {
        // 스크린 좌표계를 월드 좌표계로~
        Vector2 screenPosition = pointer.position.ReadValue();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        // 콜라이더 감지
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider == null)
        {
            return;
        }

        // 카피바라 확인 및 클릭 파워, 누른 자리, 수동 클릭으로 때리기
        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            capybara.Hit(new ClickInfo(UpgradeManager.Instance.ClickPower, worldPosition, ClickType.Manual));
        }
    }
}