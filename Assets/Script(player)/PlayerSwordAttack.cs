using UnityEngine;

public class PlayerSwordAttack : MonoBehaviour
{
    public int attackDamage = 20;    // 공격 데미지

    private bool canDealDamage = false;    // 공격 중 데미지 가능 여부
    private bool hasDealtDamage = false;   // 이번 공격 중 데미지 한 번만

    private void Start()
    {
        canDealDamage = false;
        hasDealtDamage = false;
    }

    // 애니메이션 이벤트로 호출: 공격 시작 시
    public void StartAttack()
    {
        canDealDamage = true;
        hasDealtDamage = false;
    }

    // 애니메이션 이벤트로 호출: 공격 끝나면
    public void EndAttack()
    {
        canDealDamage = false;
        hasDealtDamage = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canDealDamage || hasDealtDamage)
            return;

        if (other.CompareTag("Monster")) // 태그를 "Monster"로 변경
        {
            BossHealth bossHealth = other.GetComponent<BossHealth>();
            if (bossHealth != null)
            {
                bossHealth.TakeDamage(attackDamage);
                hasDealtDamage = true;  // 이번 공격에서 딜 한 번만 허용
            }
        }
    }
}