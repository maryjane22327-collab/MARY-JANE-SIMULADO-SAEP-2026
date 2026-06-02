using UnityEngine;

public class AudioMng : MonoBehaviour
{
    public static AudioMng Instance;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            return;
        }
        Destroy(gameObject);
    }

    [SerializeField] AudioSource audioVFX;
    [SerializeField] AudioClip[] audios; // 0 - morte, 1 - tiro, 2 - dano player

    public void PlayMusicaJogo()
    {
        audioVFX.Play();
    }

    public void PlayAudioMorte()
    {
        audioVFX.PlayOneShot(audios[0]);
    }

    public void PlayAudioTiro()
    {
        audioVFX.PlayOneShot(audios[1]);
    }

    public void PlayAudioDano()
    {
        audioVFX.PlayOneShot(audios[2]);
    }
}
