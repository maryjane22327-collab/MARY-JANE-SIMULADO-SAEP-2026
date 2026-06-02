using UnityEngine;

public class RolarFundo : MonoBehaviour
{
    private Material material;
    private float offsetY;
    [SerializeField] float velocidade;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        material = GetComponent<MeshRenderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        if(CanvasGameMng.Instance.comecouJogo == false ||
            CanvasGameMng.Instance.estaPausado == true) return;

        offsetY += velocidade * Time.deltaTime * PlayerMng.Movimentacao.Velocidade;

        material.SetTextureOffset("_MainTex", new Vector2(0, offsetY));
    }
}
