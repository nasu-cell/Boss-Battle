using UnityEngine;

public class DeleteMagicEffect : MonoBehaviour
{
    [SerializeField]
    private AudioSource seSource;

    [SerializeField]
    private AudioClip seClip;

    void Start()
    {
        seSource.PlayOneShot(seClip);
    }
    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}
