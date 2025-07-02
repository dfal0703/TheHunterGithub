using UnityEngine;

public class BossController : MonoBehaviour
{
    private Rigidbody rb;
    public Transform player;
    public float dashSpeed = 20f;
    public float dashDuration = 0.5f;

    public bool isDashing = false; // public으로 변경해서 상태 확인 가능
    private float dashTimer = 0f;
    private Vector3 dashDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isDashing) // 테스트용 돌진 시작
        {
            StartDash();
        }

        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f)
            {
                EndDash();
            }
        }
    }

    void FixedUpdate()
    {
        if (isDashing)
        {
            rb.linearVelocity = dashDirection * dashSpeed;
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
        }
    }

    void StartDash()
    {
        //Debug.Log("StartDash 호출");
        isDashing = true;
        dashTimer = dashDuration;
        dashDirection = (player.position - transform.position).normalized;
        //Debug.Log($"돌진 방향: {dashDirection}");
    }

    void EndDash()
    {
        //Debug.Log("EndDash 호출");
        isDashing = false;
        rb.linearVelocity = Vector3.zero;
    }

    // 충돌 감지 함수
    void OnCollisionEnter(Collision collision)
    {
        //Debug.Log($"충돌 오브젝트: {collision.gameObject.name}, isDashing: {isDashing}");

        if (!isDashing)
        {
            //Debug.Log("아직 돌진 중이 아님");
            return;
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            //Debug.Log("Player 태그 감지됨");

            // PlayerDamaged 컴포넌트를 찾기 위해 안전하게 탐색
            PlayerDamaged pd = collision.gameObject.GetComponent<PlayerDamaged>();
            if (pd == null)
            {
                pd = collision.gameObject.GetComponentInParent<PlayerDamaged>();
            }
            if (pd == null)
            {
                pd = collision.gameObject.GetComponentInChildren<PlayerDamaged>();
            }

            if (pd != null)
            {
                pd.isAttacked = true;
                //Debug.Log("isAttacked true 세팅 완료");
            }
            else
            {
                //Debug.LogWarning("PlayerDamaged 컴포넌트를 찾을 수 없습니다!");
            }
        }
    }
}