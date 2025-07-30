using UnityEngine;

public class SlashFadeOut : MonoBehaviour
{
    public float fadeDuration = 1.5f; // 사라지는 시간
    private Material material;
    private Color originalColor;
    private float timer;

    private void Start()
    {
        // 머티리얼 복제본을 사용해야 이펙트마다 독립적으로 페이드됨
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            material = renderer.material; // 복제본
            originalColor = material.color;
        }
    }

    private void Update()
    {
        if (material == null)
            return;

        timer += Time.deltaTime;
        float alpha = Mathf.Lerp(originalColor.a, 0f, timer / fadeDuration);

        Color fadedColor = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
        material.color = fadedColor;

        if (timer >= fadeDuration)
        {
            Destroy(gameObject);
        }
    }
}
