using UnityEngine;

public class InimigoMng : MonoBehaviour
{
    public static InimigoMng Instance;
    public static MovimentacaoInimigo Movimentacao;

    private void Awake()
    {
        if(Instance == null)
        {
            Movimentacao = GetComponent<MovimentacaoInimigo>();
            Instance = this;
            return;
        }
        Destroy(gameObject);
    }

    [SerializeField] GameObject efeitoDano;
    [SerializeField] GameObject efeitoMorte;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag.Equals("Projetil"))
        {
            CanvasGameMng.Instance.AtualizarVidaInimigo(30);
            AudioMng.Instance.PlayAudioDano();
            efeitoDano.SetActive(true);
            Destroy(collision.gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AtivarEfeitoMorte()
    {
        efeitoMorte.SetActive(true);
    }
}
