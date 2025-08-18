using UnityEngine;
using System.Collections;

public class CameraShaking : MonoBehaviour
{
    private Transform camTransform;            // 실제 카메라 트랜스폼
    private Vector3 originalPos;               // 원래 위치 저장
    private Coroutine shakeCoroutine;          // 중복 방지용

    private void Awake()
    {
        camTransform = Camera.main.transform; // 기본 카메라 찾기
    }

    // 외부에서 호출할 수 있는 흔들림 함수
    public void Shake(float duration = 0.2f, float magnitude = 0.2f)
    {
        // 이미 흔들림 중이면 초기화 후 새로 실행
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            camTransform.localPosition = originalPos;
        }
        shakeCoroutine = StartCoroutine(DoShake(duration, magnitude));
    }

    private IEnumerator DoShake(float duration, float magnitude)
    {
        originalPos = camTransform.localPosition;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            float offsetX = Random.Range(-1f, 1f) * magnitude;
            float offsetY = Random.Range(-1f, 1f) * magnitude;

            camTransform.localPosition = originalPos + new Vector3(offsetX, offsetY, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // 끝나면 원위치 복구
        camTransform.localPosition = originalPos;
        shakeCoroutine = null;
    }
}
