using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    public float lifetime = 1f; // 표시 시간

    void Start()
    {
        Destroy(gameObject, lifetime);
    }
}
