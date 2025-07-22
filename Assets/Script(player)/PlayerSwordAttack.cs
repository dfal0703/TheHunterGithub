using UnityEngine;

public class PlayerSwordAttack : MonoBehaviour
{
    private WeaponHitbox weaponHitbox;

    private void Start()
    {
        // 자식에서 WeaponHitbox 컴포넌트 찾기
        weaponHitbox = GetComponentInChildren<WeaponHitbox>();
    }

    // 애니메이션 이벤트에서 호출하여 공격 시작 시 히트박스 활성화
    public void StartAttack()
    {
        if (weaponHitbox != null)
            weaponHitbox.EnableHitbox();
    }

    // 애니메이션 이벤트에서 호출하여 공격 종료 시 히트박스 비활성화
    public void EndAttack()
    {
        if (weaponHitbox != null)
            weaponHitbox.DisableHitbox();
    }
}
