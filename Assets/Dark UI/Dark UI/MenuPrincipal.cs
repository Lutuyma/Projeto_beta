using UnityEngine;
using UnityEngine.SceneManagement; // Muito importante: permite-nos trocar de cenas

public class MenuPrincipal : MonoBehaviour
{
    // Este método vai ser chamado pelo botão JOGAR
    public void Jogar()
    {
        // O número 1 representa a próxima cena (a cena do teu jogo) no Build Settings.
        // Se a tua cena de jogo tiver um nome específico, também podes usar o nome, por exemplo: SceneManager.LoadScene("NomeDaCena");
        SceneManager.LoadScene(1);
    }

    // Este método vai ser chamado pelo botão SAIR
    public void Sair()
    {
        // Esta linha fecha o jogo quando for exportado para PC
        Application.Quit();

        // Como o Application.Quit() não faz nada dentro do Editor do Unity,
        // adicionamos esta mensagem para saberes que o botão está a funcionar.
        Debug.Log("O jogo fechou!");
    }
}