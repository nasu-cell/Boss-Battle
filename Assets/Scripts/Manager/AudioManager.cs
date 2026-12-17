using UnityEngine;

public class AudioManager : MonoBehaviour
{

    [SerializeField]
    private AudioSource bgmSource;

    [SerializeField]
    private AudioSource seSource;

    [SerializeField]
    private AudioClip sceneBGM;

    void Start()
    {
        PlayBGM(sceneBGM);
    }

    public void PlayBGM(AudioClip bgmClip)
    {
        bgmSource.clip = bgmClip;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    public void PlaySE(AudioClip seClip)
    {
        seSource.PlayOneShot(seClip);
    }

}
