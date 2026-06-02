using UnityEngine;

public class CalcularDistanciaParaInimigo : MonoBehaviour
{
    [SerializeField] GameObject inimigo;
    [SerializeField] float distanciaMinima;

    // Update is called once per frame
    void Update()
    {
        float distancia = Vector3.Distance(transform.position, inimigo.transform.position);
        CanvasGameMng.Instance.AtualizarDistanciaUI(distancia);
        if(distancia <= distanciaMinima)
        {
            distancia = distanciaMinima;
            CanvasGameMng.Instance.AtualizarDistanciaUI(distancia);
            InimigoMng.Movimentacao.PararMovimentoVertical();
            Destroy(this);
        }
    }
}
