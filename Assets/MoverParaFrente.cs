using UnityEngine;

public class MoverParaFrente : MonoBehaviour
{
    [SerializeField] float velocidade;

    // Update is called once per frame
    void Update()
    {
        if(CanvasGameMng.Instance.estaPausado == true) return;
        gameObject.transform.position += velocidade * Vector3.up * Time.deltaTime;
    }
}
