using UnityEngine;

public class PlayerMng : MonoBehaviour
{
    public static PlayerMng Instance;
    public static MovimentacaoPlayer Movimentacao;
    public static DanoPlayer Dano;
    public static AnimacaoPlayer Animacao;

    private void Awake()
    {
        if(Instance == null)
        {
            Movimentacao = GetComponent<MovimentacaoPlayer>();
            Dano = GetComponent<DanoPlayer>();
            Animacao = GetComponent<AnimacaoPlayer>();
            Instance = this;
            return;
        }
        Destroy(gameObject);
    }

    private AudioSource audioPlayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioPlayer = GetComponent<AudioSource>();
    }

    public void PlayAudioPlayer()
    {
        audioPlayer.Play();
    }

    public void StopAudioPlayer()
    {
        audioPlayer.Stop();
    }
}
