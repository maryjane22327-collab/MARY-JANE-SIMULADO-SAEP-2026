using UnityEngine;

public class MovimentacaoPlayer : MonoBehaviour
{
    private float velocidade = 0;
    private float forca = 3;
    private bool limiteDireita;
    private bool limiteEsquerda;
    private bool limiteCima;
    private bool limiteBaixo;
    private float velocidadeMaxima = 1;
    private bool ativarReducaoVelocidade;

    public float Velocidade
    {
        get { return velocidade; }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (CanvasGameMng.Instance.estaPausado == true) return;
        ControleVelocidade();
        Movimentar();
    }

    private void Movimentar()
    {
        if(Input.GetKey(KeyCode.A) && limiteEsquerda == false)
        {
            transform.Translate(Vector3.left * velocidade * forca * Time.deltaTime);
            limiteDireita = false;
        }
        if(Input.GetKey(KeyCode.D) && limiteDireita == false)
        {
            transform.Translate(Vector3.right * velocidade * forca * Time.deltaTime);
            limiteEsquerda = false;
        }
        if(Input.GetKey(KeyCode.W) && limiteCima == false)
        {
            transform.Translate(Vector3.up * velocidade * forca * Time.deltaTime);
            limiteBaixo = false;
        }
        if(Input.GetKey(KeyCode.S) && limiteBaixo == false)
        {
            transform.Translate(Vector3.down * velocidade * forca * Time.deltaTime);
            limiteCima = false;
        }
    }

    public void AcionarLimite(int id)
    {
        switch (id) 
        { 
            case 0:
                limiteDireita = true;
                break;
            case 1:
                limiteCima = true;
                break;
            case 2:
                limiteEsquerda = true;
                break;
            case 3:
                limiteBaixo = true;
                break;
        }
    }

    private void ControleVelocidade()
    {
        if(ativarReducaoVelocidade == true)
        {
            DiminuirVelocidadePara30Porcento();
        }
        else
        {
            AumentarVelocidadeGradualmente();
        }
    }

    private void AumentarVelocidadeGradualmente()
    {
        if(velocidade < velocidadeMaxima)
        {
            velocidade += Time.deltaTime * 0.5f;
        }
        else
        {
            velocidade = velocidadeMaxima;
        }
    }

    private void DiminuirVelocidadePara30Porcento()
    {
        if (velocidade > velocidadeMaxima * 0.35f)
        {
            velocidade -= Time.deltaTime * 0.5f;
        }
        else
        {
            velocidade = velocidadeMaxima * 0.35f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag.Equals("Acostamento"))
        {
            ativarReducaoVelocidade = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag.Equals("Acostamento"))
        {
            ativarReducaoVelocidade = false;
        }
    }

    public void ZerarVelocidade()
    {
        velocidade = 0;
    }
}
