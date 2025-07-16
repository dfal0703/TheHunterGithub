using UnityEngine;
using UnityEngine.UI;    // UI 컴포넌트 사용 위해 필요
using TMPro;             // TMP 텍스트 사용 위해 필요
using System.Collections;

public class PlayerDamaged : MonoBehaviour
    //실제로는 hp 관련 코드가 모두 들어가 있습니다. 포션 포함.
{
    public int maxHp = 100;               // 플레이어 최대 체력
    public int hp = 100;                  // 플레이어의 체력
    public bool isAttacked = false;       // 피격 플래그
    private float damageCooldown = 1.0f;  // 무적 시간
    private float currentCooldown = 0f;   // 현재 무적 쿨다운 시간

    public Slider hpBar;                  // HP바 슬라이더 연결용

    public int potionCount = 5;           // 포션 총 개수
    public TextMeshProUGUI potionText;   // UI에 표시할 포션 개수 텍스트
    private int healAmount = 20;          // 포션 1개당 회복량
    public bool isHealing = false;       // 회복 중인지 여부

    public string currentItemName = "Potion";  // 현재 선택된 아이템 이름
    public TextMeshProUGUI itemNameText;       // 현재 아이템 이름 표시 UI

    public AnimatorManager animatorManager;    // AnimatorManager 참조 (애니메이션 강제 제어용)
    private PlayerLocomotion playerLocomotion; // 추가

    void Start()
    {
        hp = maxHp;

        playerLocomotion = GetComponent<PlayerLocomotion>(); // 할당

        if (hpBar != null)
        {
            hpBar.maxValue = maxHp;
            hpBar.value = hp;
        }
        UpdatePotionUI();
        UpdateItemNameUI();
    }
    void Update()
    {
        // 피격 상태 감지
        if (isAttacked && currentCooldown <= 0f)
        {
            TakeDamage(10);             // 10만큼 데미지
            currentCooldown = damageCooldown;
            isAttacked = false;
        }//의미없는 코드. 일단 유지

        // 쿨다운 시간 감소
        if (currentCooldown > 0f)
            currentCooldown -= Time.deltaTime;

        // E키로 포션 사용
        if (Input.GetKeyDown(KeyCode.E))
            UsePotion();
    }

    public void TakeDamage(int amount)
    {
        hp -= amount;
        if (hp < 0) hp = 0;

        if (hpBar != null)
            hpBar.value = hp;          // 슬라이더 값 업데이트

        Debug.Log($"플레이어 피격! 현재 HP: {hp}");

        if (hp <= 0)
            Die();
    }

    void UsePotion()
    {
        if (potionCount > 0 && hp < maxHp && !isHealing)
        {
            potionCount--;
            UpdatePotionUI();

            Debug.Log($"포션 사용 시작! 남은 포션: {potionCount}");

            // 포션 사용 중 강제 걷기 애니메이션 적용 시,
            if (animatorManager != null && playerLocomotion != null)
            {
                // walkingspeed 값 출력해보거나 애니메이션 파라미터로 사용할 수 있음
                Debug.Log($"walkingspeed: {playerLocomotion.walkingspeed}");

                // 강제 걷기 애니메이션 활성화
                animatorManager.UpdateAnimatorValues(0f, 1f, false, true);
            }

            StartCoroutine(HealOverTime(healAmount, 5f));
        }
    }

    IEnumerator HealOverTime(int amount, float duration)
    {
        isHealing = true;

        int healed = 0;
        float timePerHeal = duration / amount;

        while (healed < amount && hp < maxHp)
        {
            hp++;
            healed++;

            if (hp > maxHp)
                hp = maxHp;

            if (hpBar != null)
                hpBar.value = hp;

            Debug.Log($"HP 회복 중... 현재 HP: {hp}");

            yield return new WaitForSeconds(timePerHeal);
        }

        isHealing = false;
    }

    void UpdatePotionUI()
    {
        if (potionText != null)
            potionText.text = $"{potionCount}";  // 포션 개수 UI 업데이트
    }

    void UpdateItemNameUI()
    {
        if (itemNameText != null)
            itemNameText.text = currentItemName; // 현재 아이템 이름 UI 업데이트
    }

    void Die()
    {
        Debug.Log("플레이어 사망!");
        // 게임 오버 처리 등 추가 가능
    }
}