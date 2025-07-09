using UnityEngine;

public class AttackEventHandler : MonoBehaviour
{
    public WeaponHitbox weaponHitbox;

    public void StartAttack() // Animation Event¿ë
    {
        if (weaponHitbox != null)
        {
            weaponHitbox.EnableHitbox();
        }
    }

    public void EndAttack() // Animation Event¿ë
    {
        if (weaponHitbox != null)
        {
            weaponHitbox.DisableHitbox();
        }
    }
}