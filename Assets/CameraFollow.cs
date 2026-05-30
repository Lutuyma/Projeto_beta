using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Alvo")]
    public Transform target; // O teu Jogador

    [Header("Afinação da Câmara (Muda no Play)")]
    public float distancia = 6f; // Quão atrás do boneco a câmara fica
    public float altura = 4f;    // Quão alta a câmara fica (para passar por cima das carrinhas)
    public float anguloX = 15f;  // A inclinação para olhar para baixo

    [Header("Suavização")]
    public float velocidade = 10f;

    void LateUpdate() // LateUpdate garante que a câmara só se move DEPOIS do jogador se mover (evita tremidelas)
    {
        if (target == null) return;

        // 1. Calcula a posição ideal (sempre a X=0 para ficar centrada, Y=altura, Z=atrás do jogador)
        Vector3 posicaoDesejada = target.position + new Vector3(0, altura, -distancia);

        // Mantém a câmara centrada na estrada mesmo que o jogador mude de faixa (opcional para runners)
        posicaoDesejada.x = 0;

        // 2. Move a câmara suavemente para essa posição
        transform.position = Vector3.Lerp(transform.position, posicaoDesejada, velocidade * Time.deltaTime);

        // 3. Força o ângulo correto para olhar ligeiramente para baixo
        transform.rotation = Quaternion.Euler(anguloX, 0, 0);
    }
}