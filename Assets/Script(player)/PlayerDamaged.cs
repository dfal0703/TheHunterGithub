using UnityEngine;

public class PlayerDamaged : MonoBehaviour
{
    public int hp = 5;               // 플레이어의 체력
    public bool isAttacked = false; // 피격 플래그
    private float damageCooldown = 1.0f; // 무적 시간
    private float currentCooldown = 0f;

    void Update()
    {
        // 피격 상태 감지
        if (isAttacked && currentCooldown <= 0f)
        {
            TakeDamage(1); // 1만큼 데미지
            currentCooldown = damageCooldown;
            isAttacked = false;
        }

        // 쿨다운 시간 감소
        if (currentCooldown > 0f)
        {
            currentCooldown -= Time.deltaTime;
        }
    }

    void TakeDamage(int amount)
    {
        hp -= amount;
        Debug.Log($"플레이어 피격! 현재 HP: {hp}");

        if (hp <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("플레이어 사망!");
        // 여기에 게임 오버 처리, 애니메이션, 비활성화 등 추가 가능
    }
}