using UnityEngine;

public class GameBGM : MonoBehaviour
{
    public AudioClip gameBGM;      // 게임 BGM
    public AudioClip titleBGM;     // 타이틀 BGM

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
        PlayBgmClip(gameBGM, 0.17f);
    }

    public void PlayTitleBgm()
    {
        PlayBgmClip(titleBGM, 0.65f);
    }

    private void PlayBgmClip(AudioClip clip, float volume)
    {
        if (clip == null)
        {
            Debug.LogError("BGM AudioClip이 할당되어 있지 않습니다!");
            return;
        }

        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.Play();
    }

    public void Stop()
    {
        if (audioSource.isPlaying)
            audioSource.Stop();
    }

    public AudioSource GetAudioSource() => audioSource;
}
