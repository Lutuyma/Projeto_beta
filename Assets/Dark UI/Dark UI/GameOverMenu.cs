using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    // Método para o botão Reiniciar
    public void Reiniciar()
    {
        // Faz reset ao nível atual
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Método para o botão Sair
    public void SairDoJogo()
    {
        SceneManager.LoadScene("Menu_Jogo");
    }
}