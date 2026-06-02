using UnityEngine;

public class MovimentacaoInimigo : MonoBehaviour
{
    [SerializeField] float velocidadeH;
    [SerializeField] float velocidadeV;

    private float tempoEsperaMoverH;
    private float tempoParaMoverH = 0.3f;
    private float direcaoMovimentoH = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tempoEsperaMoverH = tempoParaMoverH + Time.timeSinceLevelLoad;
    }

    // Update is called once per frame
    void Update()
    {
        if (CanvasGameMng.Instance.estaPausado == true) return;

        MovimentarHorizontalmente();
        MovimentarVerticalmente();
    }

    private void MovimentarHorizontalmente()
    {
        if(tempoEsperaMoverH < Time.timeSinceLevelLoad)
        {
            tempoEsperaMoverH = tempoParaMoverH + Time.timeSinceLevelLoad;
            direcaoMovimentoH = new System.Random().Next(0, 2) == 0 ? -1 : 1;
        }

        transform.Translate(new Vector3(direcaoMovimentoH, 0, 0) * velocidadeH * Time.deltaTime * 0.5f);
        if(transform.position.x < -2.3f)
        {
            transform.position = new Vector3(-2.3f, transform.position.y, transform.position.z);
        }
        else if (transform.position.x > 2.3f)
        {
            transform.position = new Vector3(2.3f, transform.position.y, transform.position.z);
        }
    }

    private void MovimentarVerticalmente()
    {
        transform.Translate(Vector3.down * velocidadeV * Time.deltaTime);
    }

    public void PararMovimentoVertical()
    {
        velocidadeV = 0;
    }

    public void InverterMovimnetoVertical()
    {
        velocidadeV *= -1;
    }
}
