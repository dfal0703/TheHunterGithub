using UnityEngine;
using System.Collections;

public class BossAi : MonoBehaviour
{
    public Transform player;
    private BossDash bossDash;
    private BossBasicAttack bossBasicAttack;
    private BossTailAttack tailAttack;
    private BossAerialAttack aerialAttack;

    public float rotationDuration = 0.75f;             // 회전 시간
    public float waitBeforeStart = 2.5f;               // 시작 대기 시간
    public float waitAfterRotate = 0.1f;               // 회전 후 대기 시간
    public float waitAfterBasicAttack = 3.5f;          // 기본 공격 후 대기 시간
    public float waitAfterDash = 4.5f;                 // 돌진 후 대기 시간
    public float waitAfterTailAttack = 3.5f;           // 꼬리 공격 후 대기 시간

    private bool isAttacking = false;
    private int basicAttackCount = 0;                  // 기본 공격 누적 카운트
    private int tailAttackCount = 0;                   // 꼬리 공격 누적 카운트
    private bool flyAttackTriggered = false;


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
        StartCoroutine(AttackLoop());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            flyAttackTriggered = true;
        }
    }

    private IEnumerator AttackLoop()
    {
        yield return new WaitForSeconds(waitBeforeStart);

        Animator animator = GetComponent<Animator>();
        animator.SetTrigger("Scream");
        Debug.Log("Scream 애니메이션 실행");
        Debug.Log("포효 피격. 경직 판정 추가 예정");

        yield return new WaitForSeconds(4f);

        yield return StartCoroutine(SmoothRotateToPlayer());
        yield return new WaitForSeconds(waitAfterRotate);

        // 초기 돌진
        Debug.Log("초기 돌진 실행");
        isAttacking = true;
        bossDash.TriggerDashFromAI();
        yield return new WaitUntil(() => !isAttacking);
        yield return new WaitForSeconds(waitAfterDash);

        while (true)
        {
            yield return new WaitForSeconds(waitAfterRotate);
            yield return StartCoroutine(SmoothRotateToPlayer());

            float timer = 3f;
            while (timer > 0f)
            {
                timer -= Time.deltaTime;
                if (player == null) break;

                // 테스트용: 스페이스바를 누르면 공중 착지 공격 발동
                if (flyAttackTriggered)
                {
                    flyAttackTriggered = false;
                    Debug.Log("스페이스바 눌림 → 점프 착지 공격 시도");
                    isAttacking = true;
                    aerialAttack.TriggerAerialPattern();

                    // 점프 공격이 완료될 때까지 대기
                    yield return new WaitUntil(() => !isAttacking);
                    break;
                }
                
                // 이하 기본 공격, 꼬리 공격 등 원래 로직 계속...


                Vector3 toPlayer = player.position - transform.position;
                float distance = toPlayer.magnitude;

                // 수평 벡터 계산
                Vector3 toPlayerFlat = new Vector3(toPlayer.x, 0f, toPlayer.z).normalized;
                Vector3 forward = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
                float angle = Vector3.Angle(forward, toPlayerFlat);

                // 뒤쪽 방향 관련 계산
                Vector3 back = -forward;
                float signedBackAngle = Vector3.SignedAngle(back, toPlayerFlat, Vector3.up);

                Debug.Log($"[꼬리검사] 거리: {distance:F2}, 각도: {signedBackAngle:F1}");

                // 꼬리 공격 조건: 뒤쪽 9m, 좌우 각도 내
                if (distance <= 9f && signedBackAngle >= -15f && signedBackAngle <= 75f)
                {
                    Debug.Log("꼬리 공격 조건 충족 → 꼬리 공격 시작");
                    yield return null; // 한 프레임 대기

                    isAttacking = true;
                    tailAttackCount++;
                    tailAttack.TriggerTailAttack();
                    yield return new WaitUntil(() => !isAttacking);
                    yield return new WaitForSeconds(waitAfterTailAttack);

                    if (tailAttackCount >= 3)
                    {
                        Debug.Log("꼬리 공격 3회 → 강제 돌진");
                        yield return StartCoroutine(ForceDash());
                    }
                    break;
                }

                // 기본 공격 조건: 전방 6m, 시야 56도
                if (distance <= 6f && angle <= 56f)
                {
                    Debug.Log("기본 공격 실행");
                    isAttacking = true;
                    basicAttackCount++;
                    bossBasicAttack.TriggerBasicAttack();
                    yield return new WaitUntil(() => !isAttacking);
                    yield return new WaitForSeconds(waitAfterBasicAttack);

                    if (basicAttackCount >= 3)
                    {
                        Debug.Log("기본 공격 3회 → 강제 돌진");
                        yield return StartCoroutine(ForceDash());
                    }
                    break;
                }

                // 강제 돌진 조건: 20m 이상
                if (distance >= 20f)
                {
                    Debug.Log("20미터 이상 거리 → 강제 돌진");
                    yield return StartCoroutine(ForceDash());
                    break;
                }

                // 일반 돌진 루틴
                yield return StartCoroutine(SmoothRotateToPlayer());
                yield return new WaitForSeconds(waitAfterRotate);

                Debug.Log("정상 돌진 실행");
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
        Debug.Log("돌진 종료");
    }

    private void OnBasicAttackEnd()
    {
        isAttacking = false;
        Debug.Log("기본 공격 종료");
    }

    private void OnTailAttackEnd()
    {
        isAttacking = false;
        Debug.Log("꼬리 공격 종료");
    }

    private IEnumerator HandleAerialAttackEnd()
    {
        Debug.Log("점프 착지 공격 종료. 8초 대기 시작");
        yield return new WaitForSeconds(8f);
        isAttacking = false;
        Debug.Log("착지 후 8초 대기 완료, isAttacking = false");
    }

    // Gizmos를 이용한 꼬리 공격 범위 시각화 (뒤쪽 9m, 좌 -15도 ~ 우 75도)
    private void OnDrawGizmos()
    {
        if (player == null)
            return;

        Vector3 pos = transform.position;
        Vector3 forward = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
        Vector3 back = -forward;
        float radius = 9f;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(pos, radius);

        float leftAngle = -15f;
        float rightAngle = 75f;

        Vector3 leftDir = Quaternion.Euler(0, leftAngle, 0) * back;
        Vector3 rightDir = Quaternion.Euler(0, rightAngle, 0) * back;

        Gizmos.DrawLine(pos, pos + leftDir * radius);
        Gizmos.DrawLine(pos, pos + rightDir * radius);

        int segments = 30;
        Vector3 prev = pos + leftDir * radius;
        for (int i = 1; i <= segments; i++)
        {
            float t = i / (float)segments;
            float angle = Mathf.Lerp(leftAngle, rightAngle, t);
            Vector3 dir = Quaternion.Euler(0, angle, 0) * back;
            Vector3 point = pos + dir * radius;
            Gizmos.DrawLine(prev, point);
            prev = point;
        }
    }
}
