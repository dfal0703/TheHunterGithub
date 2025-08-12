using UnityEngine;

public class GameBGM : MonoBehaviour
{
    public AudioClip gameBGM; // 게임 BGM 오디오 클립을 인스펙터에서 할당하세요

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.loop = true;
        audioSource.playOnAwake = false;
    }

    public void PlayGameBgm()
    {
        //Debug.LogError("PlayGameBgm() 호출됨"); // 무조건 보이도록 Error 로그로

        if (gameBGM == null)
        {
            Debug.LogError("Game BGM AudioClip이 할당되어 있지 않습니다!");
            return;
        }

        audioSource.clip = gameBGM;
        audioSource.volume = 0.25f;
        audioSource.Play();

        //Debug.LogError("게임 BGM 재생 시작");
    }

    public void Stop()
    {
        if (audioSource.isPlaying)
            audioSource.Stop();
    }
}
