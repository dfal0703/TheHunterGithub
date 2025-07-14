using UnityEngine;

[RequireComponent(typeof(Collider))]
public class WeaponHitbox : MonoBehaviour
{
    public int damage = 20;
    public string targetTag = "Monster";

    private Collider weaponCollider;
    private bool hasDealtDamage = false;
    private bool isActive = false; // 공격 중 여부

    private void Awake()
    {
        weaponCollider = GetComponent<Collider>();//초기화

        
            weaponCollider.isTrigger = true;
            weaponCollider.enabled = false;
        
    }


    private void OnTriggerEnter(Collider other)
    {
        if (!isActive || hasDealtDamage)
            return;

        if (other.CompareTag(targetTag))
        {
            BossHealth boss = other.GetComponent<BossHealth>();
            if (boss != null)
            {
                boss.TakeDamage(damage);
                hasDealtDamage = true;
                
            }
        }
    }

    public void EnableHitbox()//콜라이더 활성화
    {
        hasDealtDamage = false;
        isActive = true;
        weaponCollider.enabled = true;
        
    }

    public void DisableHitbox()//공격 종료. 콜라이더 비활성화
    {
        isActive = false;
        weaponCollider.enabled = false;
        hasDealtDamage = false;
        
    }
}