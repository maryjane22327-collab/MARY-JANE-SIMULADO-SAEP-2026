using UnityEngine;

public class AtirarProjetilPlayer : MonoBehaviour
{
    [SerializeField] GameObject tiroJogador;
    private float tempoEspera = 0.2f;
    private float tempoProximoTiro;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tempoProximoTiro = tempoEspera + Time.timeSinceLevelLoad;
    }

    // Update is called once per frame
    void Update()
    {
        if (CanvasGameMng.Instance.estaPausado == true) return;

        if(Input.GetKey(KeyCode.Space))
        {
            if(Time.timeSinceLevelLoad > tempoProximoTiro)
            {
                tempoProximoTiro = tempoEspera + Time.timeSinceLevelLoad;
                GameObject novoProjetil = Instantiate(tiroJogador);
                novoProjetil.transform.position = transform.position;
                AudioMng.Instance.PlayAudioTiro();
            }
        }
    }
}
