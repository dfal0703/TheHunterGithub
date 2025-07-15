using UnityEngine;
using System.Collections;

public class BossAi : MonoBehaviour
{
    public Transform player;
    private BossDash bossDash;
    private BossBasicAttack bossBasicAttack;

    public float rotationDuration = 0.5f;       // 부드러운 회전 시간
    public float waitBeforeRotate = 3f;         // 초기 대기 시간 (Idle)
    public float waitAfterRotate = 0.1f;        // 회전 후 대기 시간
    public float waitAfterDash = 4f;            // 돌진 후 대기 시간
    public float waitAfterBasicAttack = 2f;     // 기본 공격 후 대기 시간

    private bool isAttacking = false;            // 공격 중인지 상태 플래그

    private void Awake()
    {
        // 플레이어 Transform 찾기 (자식 객체 경로 맞춰서)
        GameObject root = GameObject.Find("Player");
        if (root != null)
        {
            Transform dummy = root.transform.Find("HumanM_Dummy_Red - Greatsword");
            if (dummy != null)
                player = dummy;
        }

        // BossDash 컴포넌트 연결 및 콜백 등록
        bossDash = GetComponent<BossDash>();
        if (bossDash == null)
            Debug.LogError("BossDash 컴포넌트를 찾을 수 없습니다.");
        else
            bossDash.onDashEnd = OnDashEnd;

        // BossBasicAttack 컴포넌트 연결 및 콜백 등록
        bossBasicAttack = GetComponent<BossBasicAttack>();
        if (bossBasicAttack == null)
            Debug.LogError("BossBasicAttack 컴포넌트를 찾을 수 없습니다.");
        else
            bossBasicAttack.onAttackEnd = OnBasicAttackEnd;
    }

    private void Start()
    {
        StartCoroutine(BossAttackLoop());
        StartCoroutine(LogDistanceToPlayer());
    }

    // 메인 공격 루프 (무한 루프)
    private IEnumerator BossAttackLoop()
    {
        while (true)
        {
            // 1. Idle 상태에서 기본 대기
            yield return new WaitForSeconds(waitBeforeRotate);

            if (player == null)
            {
                Debug.LogWarning("플레이어가 없습니다.");
                yield break;
            }

            float distance = Vector3.Distance(transform.position, player.position);

            // 전방 범위 체크용 코드
            Vector3 toPlayer = (player.position - transform.position).normalized;
            toPlayer.y = 0f;
            Vector3 forward = transform.forward;
            forward.y = 0f;
            float attackAngle = 70f; // 전방 60도 범위

            float angleToPlayer = Vector3.Angle(forward, toPlayer);

            // 2. 플레이어가 6.5미터 이내이고, 전방 60도 이내면 기본 공격 실행
            if (distance <= 6.5f && angleToPlayer <= attackAngle / 2f)
            {
                Debug.Log($"기본 공격 실행 (거리: {distance:F2}, 각도: {angleToPlayer:F1}도)");
                isAttacking = true;
                bossBasicAttack.TriggerBasicAttack();
                yield return new WaitForSeconds(waitAfterBasicAttack);
                continue;  // 루프 처음으로 돌아가 회전 대기
            }
            else
            {
                Debug.Log($"기본 공격 불가 (거리: {distance:F2}, 각도: {angleToPlayer:F1}도)");
            }

            // 3. 플레이어가 20미터 이상 멀면 강제 돌진 실행 (회전 -> Defend -> Dash)
            if (distance >= 20f)
            {
                Debug.Log("플레이어와 20미터 이상 떨어짐. 강제 돌진 실행!");
                isAttacking = true;

                // 부드럽게 플레이어 쪽으로 회전
                yield return StartCoroutine(SmoothRotateToPlayer());

                Debug.Log("Defend 애니메이션 실행 (강제 돌진 준비)");
                bossDash.TriggerDashFromAI();  // Defend 시작 (애니메이션 이벤트에서 돌진 시작)
                yield return new WaitUntil(() => isAttacking == false);  // 돌진 종료까지 대기

                Debug.Log("돌진 후 대기 시작");
                yield return new WaitForSeconds(waitAfterDash);
                continue;
            }

            // 4. 정상 회전 및 돌진 공격 프로세스
            Debug.Log("회전 및 돌진 공격 프로세스 시작");
            yield return StartCoroutine(SmoothRotateToPlayer());
            yield return new WaitForSeconds(waitAfterRotate);

            bossDash.TriggerDashFromAI();  // Defend 시작
            yield return new WaitUntil(() => isAttacking == false);

            yield return new WaitForSeconds(waitAfterDash);
        }
    }

    // 플레이어 방향으로 부드럽게 회전하는 코루틴
    private IEnumerator SmoothRotateToPlayer()
    {
        if (player == null) yield break;

        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0f;
        if (direction == Vector3.zero) yield break;

        Quaternion startRot = transform.rotation;
        Quaternion targetRot = Quaternion.LookRotation(direction);

        float t = 0f;
        while (t < rotationDuration)
        {
            t += Time.deltaTime;
            transform.rotation = Quaternion.Slerp(startRot, targetRot, t / rotationDuration);
            yield return null;
        }

        transform.rotation = targetRot;
    }

    // 돌진 종료 시 콜백
    public void OnDashEnd()
    {
        Debug.Log("돌진 종료");
        isAttacking = false;
    }

    // 기본 공격 종료 시 콜백
    public void OnBasicAttackEnd()
    {
        Debug.Log("기본 공격 종료");
        isAttacking = false;
    }

    // 1초마다 플레이어와의 거리 출력 (디버깅용)
    private IEnumerator LogDistanceToPlayer()
    {
        while (true)
        {
            if (player != null)
            {
                float dist = Vector3.Distance(transform.position, player.position);
                Debug.Log($"플레이어와 거리: {dist:F2} 미터");
            }
            yield return new WaitForSeconds(1f);
        }
    }
}
