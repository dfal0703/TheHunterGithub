using UnityEngine;

public class PlayerDamaged : MonoBehaviour
{
    public bool isAttacked = false;

    void Update()
    {
        if (isAttacked)
        {
            Debug.Log("플레이어 피격 상태 감지!");
            // 여기서 피격 처리(넉백, HP감소 등) 추가 가능

            isAttacked = false; // 처리 후 초기화
        }
    }
}