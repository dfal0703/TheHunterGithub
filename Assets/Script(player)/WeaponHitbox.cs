using UnityEngine;

[RequireComponent(typeof(Collider))]
public class WeaponHitbox : MonoBehaviour
{
    public int damage = 20;                          // 데미지 양
    public string targetTag = "Monster";             // 타겟 태그

    private Collider weaponCollider;                 // 무기 콜라이더
    private bool hasDealtDamage = false;             // 한 번 데미지 처리 여부 체크
    private bool isActive = false;                   // 공격 중 활성 상태

    // 추가: 타격 이펙트 프리팹
    public GameObject hitEffectPrefab;

    // 추가: 타격 사운드
    public AudioClip hitSoundClip;
    private AudioSource audioSource;                 // 사운드 재생용 AudioSource

    // 씬에 비활성화 상태로 존재하는 데미지 텍스트 오브젝트를 연결
    // 프리팹이 아닌 씬 오브젝트를 직접 연결하는 방식
    public GameObject damageTextObject;

    private void Awake()
    {
        weaponCollider = GetComponent<Collider>();
        weaponCollider.isTrigger = true;
        weaponCollider.enabled = false;

        // 추가: AudioSource 가져오기 (없으면 자동 추가)
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }

    private void Start()
    {
        //Debug.Log($"WeaponHitbox Start 호출됨. damageTextObject: {(damageTextObject == null ? "NULL" : damageTextObject.name)}");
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
                // 10% 확률로 크리티컬 공격 적용
                bool isCritical = Random.value <= 0.15f;
                int appliedDamage = isCritical ? 30 : damage;
                boss.TakeDamage(appliedDamage);
                hasDealtDamage = true;

                // 타격 이펙트 생성
                if (hitEffectPrefab != null)
                {
                    Vector3 hitPoint = other.ClosestPoint(transform.position);
                    Vector3 direction = (hitPoint - transform.position).normalized;

                    // 거리 보정: 콜라이더 표면에서 더 멀리 떨어뜨림
                    Vector3 offsetPoint = hitPoint + direction * 0.3f;

                    // 방향 보정: 슬래시 텍스처의 Y축이 앞이라면 Z축 보정
                    Quaternion hitRotation = Quaternion.LookRotation(direction) * Quaternion.Euler(90f, 0f, 0f);

                    GameObject effect = Instantiate(hitEffectPrefab, offsetPoint, hitRotation);
                    Destroy(effect, 1.5f);

                    // 디버그 시각화
                    Debug.DrawRay(hitPoint, direction * 0.3f, Color.green, 1.5f);
                    Debug.Log($"[이펙트 생성] hitPoint: {hitPoint}, direction: {direction}, offsetPoint: {offsetPoint}");
                }


                // 타격 사운드 재생
                if (hitSoundClip != null && audioSource != null)
                {
                    audioSource.PlayOneShot(hitSoundClip);
                }

                if (damageTextObject != null)
                {
                    Transform parentTransform = damageTextObject.transform.parent;
                    if (parentTransform == null)
                    {
                        //Debug.LogError("damageTextObject의 부모가 없습니다!");
                        return;
                    }
                    if (!parentTransform.gameObject.activeInHierarchy)
                    {
                        //Debug.LogError("damageTextObject 부모 오브젝트가 비활성 상태입니다!");
                        return;
                    }

                    //Debug.LogWarning("데미지 출력중");

                    GameObject textInstance = Instantiate(damageTextObject, parentTransform);
                    textInstance.transform.localPosition = new Vector3(170f, 170f, 0f);  // 중앙에서 오른쪽 위로 이동
                    textInstance.transform.localScale = Vector3.one;

                    DamageText dmgText = textInstance.GetComponent<DamageText>();
                    if (dmgText != null)
                    {
                        dmgText.SetDamage(appliedDamage);
                        if (isCritical)
                        {
                            dmgText.SetCritical(true); // 크리티컬 설정 메서드 호출
                        }
                    }
                    else
                    {
                        //Debug.LogWarning("복제한 데미지 텍스트에 DamageText 컴포넌트가 없습니다!");
                    }

                    //Debug.Log($"텍스트 인스턴스 활성화 전 상태: {textInstance.activeSelf}");
                    textInstance.SetActive(true);
                    //Debug.Log($"텍스트 인스턴스 활성화 후 상태: {textInstance.activeSelf}");

                    // 1.5초 후 자동 파괴
                    Destroy(textInstance, 1.5f);
                }
                else
                {
                    //Debug.LogWarning("damageTextObject가 할당되어 있지 않습니다!");
                }
            }
        }
    }

    // 공격 시작 시 콜라이더 활성화
    public void EnableHitbox()
    {
        hasDealtDamage = false;
        isActive = true;
        weaponCollider.enabled = true;
        //Debug.Log("WeaponHitbox 활성화됨.");
    }

    // 공격 종료 시 콜라이더 비활성화
    public void DisableHitbox()
    {
        isActive = false;
        weaponCollider.enabled = false;
        hasDealtDamage = false;
        //Debug.Log("WeaponHitbox 비활성화됨.");
    }
}
