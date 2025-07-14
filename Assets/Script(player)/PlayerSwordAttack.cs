using UnityEngine;

public class PlayerSwordAttack : MonoBehaviour
{
    private WeaponHitbox weaponHitbox;

    private void Start()
    {
        weaponHitbox = GetComponentInChildren<WeaponHitbox>();

       
    }

    // 애니메이션 이벤트로 호출
    public void StartAttack()
    {
        if (weaponHitbox != null)
            weaponHitbox.EnableHitbox();
    }
  

    // 애니메이션 이벤트로 호출
    public void EndAttack()
    {
        if (weaponHitbox != null)
            weaponHitbox.DisableHitbox();
    }
}
