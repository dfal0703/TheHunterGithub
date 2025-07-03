using UnityEngine;
using UnityEngine.UI;  // UI 컴포넌트 사용 위해 필요

public class PlayerDamaged : MonoBehaviour
{
    public int maxHp = 5;               // 플레이어 최대 체력
    public int hp = 5;                  // 플레이어의 체력
    public bool isAttacked = false;     // 피격 플래그
    private float damageCooldown = 1.0f; // 무적 시간
    private float currentCooldown = 0f;  // 현재 무적 쿨다운 시간

    public Slider hpBar;                // HP바 슬라이더 연결용

    void Start()
    {
        hp = maxHp;
        if (hpBar != null)
        {
            hpBar.maxValue = maxHp;    // 슬라이더 최대값 설정
            hpBar.value = hp;          // 슬라이더 현재값 설정
        }
    }

    void Update()
    {
        // 피격 상태 감지
        if (isAttacked && currentCooldown <= 0f)
        {
            TakeDamage(1);              // 1만큼 데미지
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
        if (hp < 0) hp = 0;

        if (hpBar != null)
        {
            hpBar.value = hp;          // 슬라이더 값 업데이트
        }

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
