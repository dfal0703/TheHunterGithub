using UnityEngine;
using System.Collections;

public class BossAi : MonoBehaviour
{
    public Transform player;
    private BossDash bossDash;
    private BossBasicAttack bossBasicAttack;
    private BossTailAttack tailAttack;
    private BossAerialAttack aerialAttack;

    public float rotationDuration = 0.65f;             // 회전 시간
    public float waitBeforeStart = 2.5f;               // 시작 대기 시간
    public float waitAfterRotate = 0.1f;               // 회전 후 대기 시간
    public float waitAfterBasicAttack = 3.5f;          // 기본 공격 후 대기 시간
    public float waitAfterDash = 6f;                 // 돌진 후 대기 시간
    public float waitAfterTailAttack = 4.0f;           // 꼬리 공격 후 대기 시간

    private bool isAttacking = false;
    private int basicAttackCount = 0;                  // 기본 공격 누적 카운트
    private int tailAttackCount = 0;                   // 꼬리 공격 누적 카운트

    public AudioClip roarSound;                // 피격 시 재생될 사운드
    private AudioSource roarAudioSource;         // 오디오 소스


    private void Awake()
    {
        // 플레이어 위치 찾기 (HumanM_Dummy_Red - Greatsword 자식 포함)
        GameObject root = GameObject.Find("Player");
        if (root != null)
        {
            Transform dummy = root.transform.Find("HumanM_Dummy_Red - Greatsword");
            if (dummy != null)
                player = dummy;
        }

        // 컴포넌트 연결
        bossDash = GetComponent<BossDash>();
        if (bossDash == null)
            Debug.LogError("BossDash 컴포넌트를 찾을 수 없습니다.");
        else
            bossDash.onDashEnd = OnDashEnd;

        bossBasicAttack = GetComponent<BossBasicAttack>();
        if (bossBasicAttack == null)
            Debug.LogError("BossBasicAttack 컴포넌트를 찾을 수 없습니다.");
        else
            bossBasicAttack.onAttackEnd = OnBasicAttackEnd;

        tailAttack = GetComponent<BossTailAttack>();
        if (tailAttack == null)
            Debug.LogError("BossTailAttack 컴포넌트를 찾을 수 없습니다.");
        else
            tailAttack.onTailAttackEnd = OnTailAttackEnd;

        aerialAttack = GetComponent<BossAerialAttack>();
        if (aerialAttack == null)
            Debug.LogError("BossAerialAttack 컴포넌트를 찾을 수 없습니다.");

        aerialAttack.onAerialAttackEnd = () =>
        {
            StartCoroutine(HandleAerialAttackEnd());
        };
    }

    private void Start()
    {
        // 오디오 소스 초기화
        roarAudioSource = GetComponent<AudioSource>();
        if (roarAudioSource == null)
            roarAudioSource = gameObject.AddComponent<AudioSource>();
        StartCoroutine(AttackLoop());
    }

    private IEnumerator AttackLoop()
    {
        yield return new WaitForSeconds(waitBeforeStart);

        Animator animator = GetComponent<Animator>();
        animator.SetTrigger("Scream");
        //Debug.Log("Scream 애니메이션 실행");
        if (player != null)
        {
            PlayerDamaged pd = player.GetComponent<PlayerDamaged>();
            if (pd == null) pd = player.GetComponentInParent<PlayerDamaged>();
            if (pd == null) pd = player.GetComponentInChildren<PlayerDamaged>();

            if (pd != null)
            {
                yield return new WaitForSeconds(0.5f);
                if (roarSound != null && roarAudioSource != null)
                    roarAudioSource.PlayOneShot(roarSound);
                pd.TakeDamage(0);
               // Debug.Log("보스 포효 - 플레이어에게 0 데미지 피격 판정");
            }
        }

        yield return new WaitForSeconds(4f);

        yield return StartCoroutine(SmoothRotateToPlayer());
        yield return new WaitForSeconds(waitAfterRotate);

        // 초기 돌진
        //Debug.Log("초기 돌진 실행");
        isAttacking = true;
        bossDash.TriggerDashFromAI();
        yield return new WaitUntil(() => !isAttacking);
        yield return new WaitForSeconds(waitAfterDash);

        while (true)
        {
            yield return new WaitForSeconds(waitAfterRotate);
            yield return StartCoroutine(SmoothRotateToPlayer());

            float timer = 3f;

            // 15% 확률로 공중 착지 공격 실행
            if (Random.value < 0.15f)
            {
                //Debug.Log("공중 공격 확률 성공. 점프 착지 공격 실행");
                isAttacking = true;
                if (player != null)
                {
                    PlayerDamaged pd = player.GetComponent<PlayerDamaged>();
                    if (pd == null) pd = player.GetComponentInParent<PlayerDamaged>();
                    if (pd == null) pd = player.GetComponentInChildren<PlayerDamaged>();

                    if (pd != null)
                    {
                        yield return new WaitForSeconds(4.0f);
                        if (roarSound != null && roarAudioSource != null)
                            roarAudioSource.PlayOneShot(roarSound);
                        pd.TakeDamage(0);
                        //Debug.Log("보스 포효 - 플레이어에게 0 데미지 피격 판정");
                    }
                }
                aerialAttack.TriggerAerialPattern();

                // 점프 공격 종료까지 대기
                yield return new WaitUntil(() => !isAttacking);
                continue; // 다음 루프로 이동
            }

            while (timer > 0f)
            {
                timer -= Time.deltaTime;
                if (player == null) break;

                Vector3 toPlayer = player.position - transform.position;
                float distance = toPlayer.magnitude;

                Vector3 toPlayerFlat = new Vector3(toPlayer.x, 0f, toPlayer.z).normalized;
                Vector3 forward = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;

                float signedAngle = Vector3.SignedAngle(forward, toPlayerFlat, Vector3.up);
                float angleFromBack = Mathf.DeltaAngle(signedAngle, 180f);

                //Debug.Log("꼬리 검사: 거리 = " + distance.ToString("F2") +
                          //", signedAngle = " + signedAngle.ToString("F1") +
                          //", 뒤쪽 기준 오차 = " + angleFromBack.ToString("F1"));

                // 후방 기준 좌측 15도 ~ 우측 90도 범위 판정
                if (distance <= 9f && angleFromBack >= -170f && angleFromBack <= 15f)
                {
                    //Debug.Log("꼬리 공격 조건 충족. 꼬리 공격 실행");

                    isAttacking = true;
                    tailAttackCount++;
                    tailAttack.TriggerTailAttack();
                    yield return new WaitUntil(() => !isAttacking);
                    yield return new WaitForSeconds(waitAfterTailAttack);

                    if (tailAttackCount >= 3)
                    {
                        //Debug.Log("꼬리 공격 3회. 강제 돌진 실행");
                        yield return StartCoroutine(ForceDash());
                    }
                    break;
                }



                // 기본 공격 조건
                float angle = Vector3.Angle(forward, toPlayerFlat);
                if (distance <= 6f && angle <= 56f)
                {
                    //Debug.Log("기본 공격 실행");
                    isAttacking = true;
                    basicAttackCount++;
                    bossBasicAttack.TriggerBasicAttack();
                    yield return new WaitUntil(() => !isAttacking);
                    yield return new WaitForSeconds(waitAfterBasicAttack);

                    if (basicAttackCount >= 3)
                    {
                        //Debug.Log("기본 공격 3회. 강제 돌진 실행");
                        yield return StartCoroutine(ForceDash());
                    }
                    break;
                }

                // 강제 돌진 조건: 거리 20 이상
                if (distance >= 20f)
                {
                    //Debug.Log("플레이어와 거리 20 이상. 강제 돌진 실행");
                    yield return StartCoroutine(ForceDash());
                    break;
                }

                // 일반 돌진
                yield return StartCoroutine(SmoothRotateToPlayer());
                yield return new WaitForSeconds(waitAfterRotate);

                //Debug.Log("정상 돌진 실행");
                isAttacking = true;
                bossDash.TriggerDashFromAI();
                yield return new WaitUntil(() => !isAttacking);
                yield return new WaitForSeconds(waitAfterDash);
            }
        }
    }

    // 강제 돌진 처리 (카운터 초기화 포함)
    private IEnumerator ForceDash()
    {
        yield return StartCoroutine(SmoothRotateToPlayer());
        yield return new WaitForSeconds(waitAfterRotate);

        isAttacking = true;
        bossDash.TriggerDashFromAI();

        // 모든 카운터 초기화
        basicAttackCount = 0;
        tailAttackCount = 0;

        yield return new WaitUntil(() => !isAttacking);
        yield return new WaitForSeconds(waitAfterDash);
    }

    // 플레이어를 향해 부드럽게 회전
    private IEnumerator SmoothRotateToPlayer()
    {
        if (player == null) yield break;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        if (direction == Vector3.zero) yield break;

        Quaternion startRot = transform.rotation;
        Quaternion targetRot = Quaternion.LookRotation(direction.normalized);

        float t = 0f;
        Animator animator = GetComponent<Animator>();
        animator.SetFloat("Speed", 0.5f); // walk 애니메이션

        while (t < rotationDuration)
        {
            t += Time.deltaTime;
            transform.rotation = Quaternion.Slerp(startRot, targetRot, t / rotationDuration);
            yield return null;
        }

        animator.SetFloat("Speed", 0f); // idle 애니메이션
        transform.rotation = targetRot;
    }

    private void OnDashEnd()
    {
        isAttacking = false;
        //Debug.Log("돌진 종료");
    }

    private void OnBasicAttackEnd()
    {
        isAttacking = false;
        //Debug.Log("기본 공격 종료");
    }

    private void OnTailAttackEnd()
    {
        isAttacking = false;
        //Debug.Log("꼬리 공격 종료");
    }

    private IEnumerator HandleAerialAttackEnd()
    {
        //Debug.Log("점프 착지 공격 종료. 8초 대기 시작");
        yield return new WaitForSeconds(8f);
        isAttacking = false;
        //Debug.Log("착지 후 8초 대기 완료, isAttacking = false");
    }
}
