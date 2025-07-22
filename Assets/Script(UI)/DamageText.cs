using TMPro;
using UnityEngine;

public class DamageText : MonoBehaviour
{
    // 변경: TextMeshPro -> TextMeshProUGUI
    private TextMeshProUGUI textMesh;

    private float lifeTime = 1.0f;                 // 텍스트 표시 유지 시간
    private float fadeDuration = 0.5f;             // 페이드 아웃 시간
    private float timer = 0f;
    private Color originalColor;
    private Color criticalColor = Color.red;      // 크리티컬 데미지 컬러
    private float originalFontSize;

    private void Awake()
    {
        // 기존에 자동으로 비활성화 시키는 부분, 문제될 수 있으니 주석 처리
        // gameObject.SetActive(false);

        textMesh = GetComponentInChildren<TextMeshProUGUI>();
        if (textMesh == null)
        {
            //Debug.LogError("DamageText: 자식에 TextMeshProUGUI 컴포넌트가 없습니다.");
        }
        else
        {
            originalColor = textMesh.color;
            originalFontSize = textMesh.fontSize;
        }
    }

    private void OnEnable()
    {
        timer = 0f;
        if (textMesh != null)
            textMesh.color = originalColor;
        textMesh.fontSize = originalFontSize;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer > lifeTime)
        {
            float fadeAmount = 1 - ((timer - lifeTime) / fadeDuration);
            if (textMesh != null)
            {
                Color c = textMesh.color;
                c.a = Mathf.Clamp01(fadeAmount);
                textMesh.color = c;
            }

            if (fadeAmount <= 0)
            {
                // Destroy(gameObject); 대신 비활성화 처리
                gameObject.SetActive(false);
            }
        }
    }

    // 데미지 텍스트 설정 함수
    public void SetDamage(int damage)
    {
        if (textMesh == null)
        {
            textMesh = GetComponentInChildren<TextMeshProUGUI>();
            if (textMesh == null)
            {
                //Debug.LogError("DamageText: SetDamage 호출 시 TextMeshProUGUI 컴포넌트를 찾을 수 없습니다.");
                return;
            }
        }

        textMesh.text = damage.ToString();

        //Debug.Log($"SetDamage 호출됨, 텍스트: {textMesh.text}, 색상: {textMesh.color}, 폰트 크기: {textMesh.fontSize}");
    }

    // 크리티컬 데미지 설정 함수
    public void SetCritical(bool isCritical)
    {
        if (textMesh != null && isCritical)
        {
            textMesh.color = criticalColor;
            textMesh.fontSize += 10f;
        }
    }
}
