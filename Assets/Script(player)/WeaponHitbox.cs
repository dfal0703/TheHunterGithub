using UnityEngine;

public class WeaponHitbox : MonoBehaviour
{
    public int damage = 20;
    public string targetTag = "Monster";
    public bool isActive = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!isActive) return;

        if (other.CompareTag(targetTag))
        {
            BossHealth boss = other.GetComponent<BossHealth>();
            if (boss != null)
            {
                boss.TakeDamage(damage);
            }

            isActive = false; // 한 번만 데미지 주기
        }
    }

    public void EnableHitbox()
    {
        isActive = true;
    }

    public void DisableHitbox()
    {
        isActive = false;
    }
}