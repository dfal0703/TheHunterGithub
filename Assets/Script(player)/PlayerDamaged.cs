using UnityEngine;
using UnityEngine.UI;    // UI 컴포넌트 사용 위해 필요
using TMPro;             // TMP 텍스트 사용 위해 필요
using System.Collections;

public class PlayerDamaged : MonoBehaviour
//실제로는 hp 관련 코드가 모두 들어가 있습니다. 포션 포함.
{
    public int maxHp = 100;               // 플레이어 최대 체력
    public int hp = 100;                  // 플레이어의 체력
    public bool isDamaged = false;       // 피격 플래그(거의 사용 안하니. 사용시 주의)
    public bool canBeDamaged = true;       // 무적 시간 체크용
    private float damageCooldown = 2f;  // 무적 시간
    private float currentCooldown = 0f;   // 현재 무적 쿨다운 시간

    public Slider hpBar;                  // HP바 슬라이더 연결용
    public Image hpFillImage;              // 슬라이더 Fill 이미지 연결 (인스펙터에서 drag)
    private Color originalFillColor;       // 원래 색 저장

    public int potionCount = 3;           // 포션 총 개수
    public TextMeshProUGUI potionText;   // UI에 표시할 포션 개수 텍스트
    private int healAmount = 30;          // 포션 1개당 회복량
    public bool isHealing = false;       // 회복 중인지 여부


    public string currentItemName = "Potion";  // 현재 선택된 아이템 이름
    public TextMeshProUGUI itemNameText;       // 현재 아이템 이름 표시 UI

    [SerializeField] private AnimatorManager animatorManager;
    private PlayerLocomotion playerLocomotion; // 추가

    public AudioClip hitSound;                // 피격 시 재생될 사운드
    private AudioSource audioSource;         // 오디오 소스

    public AudioClip healSound;           // 회복 시작 시 재생할 사운드
    private AudioSource healaudioSource;      // 오디오 소스

    public RectTransform hpRect;        // 체력바 RectTransform
    private Vector3 originalPos;        // 원래 위치 저장
    private Coroutine shakeRoutine;     // 흔들림 코루틴 중복 방지용

    void Start()
    {
        hp = maxHp;

        playerLocomotion = GetComponent<PlayerLocomotion>(); // 할당
      
        // 오디오 소스 초기화
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
      

        if (hpBar != null)
        {
            hpBar.maxValue = maxHp;
            hpBar.value = hp;
        }
        if (hpFillImage != null)
            originalFillColor = hpFillImage.color; // 원래 색 저장
        if (hpRect != null)
            originalPos = hpRect.localPosition;
        UpdatePotionUI();
        UpdateItemNameUI();
    }


    void Update()
    {
        // 피격 상태 감지
        if (isDamaged && currentCooldown <= 0f)
        {
            TakeDamage(10);             // 10만큼 데미지
            currentCooldown = damageCooldown;
            isDamaged = false;
        }//의미없는 코드. 일단 유지

        // 쿨다운 시간 감소
        if (currentCooldown > 0f)
            currentCooldown -= Time.deltaTime;

        // 피격 상태면 행동 제한
        if (isDamaged)
        {
            // 포션 사용, 공격, 이동 모두 차단
            return;
        }

        // E키로 포션 사용
        if (Input.GetKeyDown(KeyCode.E))
            UsePotion();
    }

    public void TakeDamage(int amount)
    {

        if (playerLocomotion != null && playerLocomotion.IsInvincible)
        {
            Debug.Log("[TakeDamage] 구르기 무적 상태, 데미지 무시");
            return;
        }

        if (!canBeDamaged)
        {
            Debug.Log("기본 무적 시간 중 - 데미지 무시됨");
            return;
        }
        canBeDamaged = false; // 무적 시간 진입

        hp -= amount;
        if (hp < 0) hp = 0;

        if (hpBar != null)
            hpBar.value = hp;          // 슬라이더 값 업데이트

        Debug.Log($"플레이어 피격! 현재 HP: {hp}");

        // 피격 시 HP바 깜빡임 효과
        if (hpFillImage != null)
            StartCoroutine(FlashHpBar());
        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);
        shakeRoutine = StartCoroutine(ShakeRoutine());

        playerLocomotion.CancelRollDueToDamage();

        // 애니메이션 트리거 실행
        if (animatorManager != null)
        {
            animatorManager.PlayDamageAnimation(); // 여기를 새로 추가
        }
        // 사운드 재생
        if (hitSound != null && audioSource != null)
            audioSource.PlayOneShot(hitSound);


        if (hp <= 0)
            Die();

        StartCoroutine(DamageCooldown());
    }


    private IEnumerator ShakeRoutine()
    {
        float duration = 0.5f;      // 흔들림 시간
        float magnitude = 5f;       // 흔들림 강도
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-magnitude, magnitude);
            float y = Random.Range(-magnitude, magnitude);
            hpRect.localPosition = originalPos + new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // 원래 위치로 복구
        hpRect.localPosition = originalPos;
        shakeRoutine = null;
    }

    IEnumerator FlashHpBar()
    {
        hpFillImage.color = Color.red;   // 빨간색으로 변경
        yield return new WaitForSeconds(0.5f); // 0.5초 유지
        hpFillImage.color = originalFillColor; // 원래 색으로 복구
    }
    IEnumerator DamageCooldown()
    {
        yield return new WaitForSeconds(damageCooldown);
        canBeDamaged = true;
    }
    // UsePotion 함수
    void UsePotion()
    {
        if (potionCount > 0 && hp < maxHp && !isHealing)
        {
            potionCount--;
            UpdatePotionUI();

            Debug.Log($"포션 사용 시작! 남은 포션: {potionCount}");

            if (healSound != null && audioSource != null)
            {
                audioSource.clip = healSound;
                audioSource.loop = true;  // 회복 동안 반복 재생
                audioSource.Play();
            }

            // 체력바 색 연두색으로 변경
            if (hpFillImage != null)
                hpFillImage.color = Color.green;

            // 포션 사용 중 강제 걷기 애니메이션 적용
            if (animatorManager != null && playerLocomotion != null)
            {
                Debug.Log($"walkingspeed: {playerLocomotion.walkingspeed}");
                animatorManager.UpdateAnimatorValues(0f, 1f, false, true);
            }

            StartCoroutine(HealOverTime(healAmount, 5f));
        }
    }

    // HealOverTime 코루틴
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

            yield return new WaitForSeconds(timePerHeal);
        }

        isHealing = false;

        // 체력바 색 원래 색으로 복귀
        if (hpFillImage != null)
            hpFillImage.color = originalFillColor;

        // 회복 사운드 종료
        if (audioSource != null && audioSource.clip == healSound)
        {
            audioSource.Stop();
            audioSource.loop = false;
            audioSource.clip = null;
        }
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
        // 게임 오버 매니저 호출
        GameOverManager.Instance.ShowGameOver();
    }


    // 애니메이션 이벤트에서 호출 (피격 애니메이션 시작 시점)
    public void OnDamageAnimationStart()
    {
        isDamaged = true;
        //Debug.Log("피격 애니메이션 시작, 동작 제한 시작");

        if (animatorManager != null)
            animatorManager.OnDamageStart(); // UpperBodyLayer 끄기
    }

    // 애니메이션 이벤트에서 호출 (피격 애니메이션 종료 시점)
    public void OnDamageAnimationEnd()
    {
        isDamaged = false;
        //Debug.Log("피격 애니메이션 종료, 동작 제한 해제");

        if (animatorManager != null)
            animatorManager.OnDamageEnd(); // UpperBodyLayer 복구
    }

}