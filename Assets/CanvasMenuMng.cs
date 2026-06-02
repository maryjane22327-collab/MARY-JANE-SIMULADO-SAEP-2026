using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasMenuMng : MonoBehaviour
{
    public void IniciarJogo()
    {
        SceneManager.LoadScene(1);
    }

    public void Sair()
    {
        Application.Quit();
    }
}
