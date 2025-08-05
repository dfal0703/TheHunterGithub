using UnityEngine;
public class PlayerEffectsController : MonoBehaviour
{
    public WeaponHitbox weaponHitbox;  // 인스펙터에 대검(자식)의 WeaponHitbox 할당

    // 애니메이션 이벤트에서 호출
    public void PlayChargeEffect()
    {
        if (weaponHitbox != null)
        {
            weaponHitbox.PlayChargeEffect();
        }
    }

    public void StopChargeEffect()
    {
        if (weaponHitbox != null)
        {
            weaponHitbox.StopChargeEffect();
        }
    }
}