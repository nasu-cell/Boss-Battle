using UnityEngine;

public class AudioManager : MonoBehaviour
{ 

    [SerializeField]
    private AudioSource bgmSource;

    [SerializeField]
    private AudioSource seSource;

    [SerializeField]
    private AudioClip countBGM;

    [SerializeField]
    private AudioClip sceneBGM;

    void Start()
    {
        if(countBGM == null)
        {
            PlayBGM();
        }
    }

    public void PlayCount()
    {
        bgmSource.clip = countBGM;
        bgmSource.Play();
    }
    public void PlayBGM()
    {
        bgmSource.clip = sceneBGM;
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
