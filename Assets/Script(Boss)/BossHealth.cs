using UnityEngine;

public class BossHealth : MonoBehaviour
{
    public int maxHealth = 1000;
    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"보스가 {damage} 데미지를 입었습니다. 현재 체력: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("보스가 사망했습니다!");

        // 게임 클리어 화면 띄우기
        if (GameClearManager.Instance != null)
        {
            GameClearManager.Instance.ShowGameClear();
        }
        else
        {
            Debug.LogError("GameClearManager Instance가 없습니다!");
        }
    }
}