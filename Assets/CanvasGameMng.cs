using System;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CanvasGameMng : MonoBehaviour
{
    public static CanvasGameMng Instance;

    private void Awake()
    {
       if(Instance == null)
       {
           Instance = this;
           return;
       }
       Destroy(gameObject);
    }

    [SerializeField] GameObject[] paineis; //0 - GP, 1 - Pause, 2 - Vitoria, 3 - Derrota

    public bool estaPausado;
    public bool comecouJogo;

    [Header("Config Player")]
    [SerializeField] Slider sldVidaPlayer;
    private float vidaPlayerMaxima = 150;
    private float vidaPlayerAtual;

    [Header("Config Inimigo")]
    [SerializeField] Slider sldVidaInimigo;
    [SerializeField] TextMeshProUGUI txtDistancia;
    private float vidaInimigoMaxima = 600;
    private float vidaInimigoAtual;

    private void Start()
    {
        ExibirPainel(0);

        estaPausado = false;
        comecouJogo = true;

        sldVidaPlayer.maxValue = vidaPlayerMaxima;
        sldVidaPlayer.value = vidaPlayerMaxima;
        vidaPlayerAtual = vidaPlayerMaxima;

        sldVidaInimigo.maxValue = vidaInimigoMaxima;
        sldVidaInimigo.value = vidaInimigoMaxima;
        vidaInimigoAtual = vidaInimigoMaxima;

        AudioMng.Instance.PlayMusicaJogo();
    }

    private void Update()
    {
        if (comecouJogo == false) return;
        if (Input.GetKeyDown(KeyCode.P))
        {
            estaPausado = !estaPausado;
            if(estaPausado == true)
            {
                ExibirPainel(1);
            }
            else
            {
                ExibirPainel(0);
            }
        }
    }

    public void ExibirPainel(int index)
    {
        foreach(GameObject painel in paineis)
        {
            painel.SetActive(false);
        }
        paineis[index].SetActive(true);
    }

    public void VoltarMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void ContinuarJogo()
    {
        estaPausado = false;
        ExibirPainel(0);
    }

    private void GameOver()
    {
        PlayerMng.Dano.AtivarMorte();
        ExibirPainel(3);
        estaPausado = true;
        comecouJogo = false;
    }

    private void FimDeJogo()
    {
        ExibirPainel(2);
        estaPausado = true;
        comecouJogo = false;
    }

    public void AtualizarVidaPlayer(float valorDano)
    {
        vidaPlayerAtual -= valorDano;
        if(vidaPlayerAtual <= 0)
        {
            vidaPlayerAtual = 0;
            GameOver();
            AudioMng.Instance.PlayAudioMorte();
        }
        else
        {
            sldVidaPlayer.value = vidaPlayerAtual;
        }
    }

    public void AtualizarVidaInimigo(float dano)
    {
        vidaInimigoAtual -= dano;
        if(vidaInimigoAtual <= 0)
        {
            InimigoMng.Instance.AtivarEfeitoMorte();
            FimDeJogo();
        }
        else
        {
            sldVidaInimigo.value = vidaInimigoAtual;
        }
    }

    public void AtualizarDistanciaUI(float distancia)
    {
        if(distancia > 1200)
        {
            GameOver();
        }
        else if (distancia >= 1000)
        {
            txtDistancia.text = $"{Math.Round(distancia / 1000, 2)}km";
        }
        else
        {
            txtDistancia.text = $"{(int)distancia}m";
        }
    }
}
