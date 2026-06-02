using System.Collections;
using UnityEngine;

public class DanoPlayer : MonoBehaviour
{
    [SerializeField] GameObject efeitoDano;
    [SerializeField] GameObject efeitoMorte;
    private bool imunidade;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        imunidade = false;
    }

    private IEnumerator TempoImunidadePlayer()
    {
        yield return new WaitForSeconds(3f);
        InimigoMng.Movimentacao.InverterMovimnetoVertical();
        imunidade = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag.Equals("Obstaculo"))
        {
            if(imunidade == true) return;
            imunidade = true;
            CanvasGameMng.Instance.AtualizarVidaPlayer(25);
            PlayerMng.Movimentacao.ZerarVelocidade();
            PlayerMng.Animacao.PlayDano();
            efeitoDano.SetActive(true);
            AudioMng.Instance.PlayAudioDano();
            InimigoMng.Movimentacao.InverterMovimnetoVertical();
            Destroy(collision.gameObject);
            StartCoroutine(TempoImunidadePlayer());
        }
    }

    public void AtivarMorte()
    {
        efeitoMorte.SetActive(true);
    }
}
