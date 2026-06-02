using UnityEngine;

public class AtirarObstaculoInimigo : MonoBehaviour
{
    [SerializeField] GameObject obstaculo;
    [SerializeField] GameObject areaObstaculo;
    private float tempoEspera;
    private float tempoTiro = 3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tempoEspera = tempoTiro * Time.timeSinceLevelLoad;
    }

    // Update is called once per frame
    void Update()
    {
        if (CanvasGameMng.Instance.estaPausado == true) return;
        if (Time.timeSinceLevelLoad > tempoEspera)
        {
            tempoEspera = Time.timeSinceLevelLoad + tempoTiro;
            GameObject novoObstaculo = Instantiate(obstaculo);
            if(transform.position.y > areaObstaculo.transform.position.y)
            {
                novoObstaculo.transform.position = new Vector3(
                    transform.position.x,
                    areaObstaculo.transform.position.y,
                    transform.position.z);
            }
            else
            {
                novoObstaculo.transform.position = transform.position;
            }
            Destroy(novoObstaculo, 7f);
        }
    }
}
