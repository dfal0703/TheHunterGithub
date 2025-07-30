using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    public float lifetime = 0.6f; // 표시 시간

    void Start()
    {
        Destroy(gameObject, lifetime);
    }
}
