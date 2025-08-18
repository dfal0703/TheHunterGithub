using UnityEngine;

public class DamageAnimationBehaviour : StateMachineBehaviour
{
    // 애니메이션 진입 시 실행
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Debug.Log(">> Damage 애니메이션 진입 성공");

        // 카메라 흔들림 실행
        CameraShaking shaker = Object.FindObjectOfType<CameraShaking>();
        if (shaker != null)
        {
            shaker.Shake(0.5f, 0.5f); // 흔들림 지속시간, 강도
        }
    }

    // 애니메이션 종료 시 실행
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // animator를 통해 PlayerDamaged 컴포넌트를 가져옴
        PlayerDamaged damaged = animator.GetComponent<PlayerDamaged>();
        if (damaged != null)
        {
            damaged.OnDamageAnimationEnd();  // 올바른 함수 호출 방식
        }
    }
}
