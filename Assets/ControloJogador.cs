using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
// Se usares TextMeshPro, descomenta a linha abaixo:
// using TMPro; 

public class ControloJogador : MonoBehaviour
{
    [Header("Sobrevivência")]
    public Slider barraDeVida;
    public float vidaMaxima = 100f;
    public float taxaFome = 5f;
    public float valorComida = 25f;

    [Header("Interface e Pontuação (NOVO)")]
    public TextMeshProUGUI textoPontuacao;
    public GameObject painelGameOver;
    public TextMeshProUGUI textoPontuacaoFinal;

    [Header("Movimento")]
    public float velocidadeCorrida = 10f;
    public float distanciaEntrePistas = 2f;
    public float forcaPulo = 12f;
    public float gravidade = -30f;

    [Header("Correção do Modelo")]
    public float alturaDoChao = 0.5f;

    private int pistaAtual = 1;
    private float velocidadeVertical = 0f;
    private bool estaNoChao = true;
    private bool estaVivo = true;
    private bool estaADeslizar = false;
    private float vidaAtual;
    private int pontuacao; // Variável que guarda a distância

    private Vector3 escalaOriginal;
    private Animator anim;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        escalaOriginal = transform.localScale;

        vidaAtual = vidaMaxima;
        if (barraDeVida != null)
        {
            barraDeVida.maxValue = vidaMaxima;
            barraDeVida.value = vidaAtual;
        }
    }

    void Update()
    {
        if (!estaVivo) return;

        // 1. Atualizar a Pontuação em tempo real (posição Z)
        pontuacao = Mathf.FloorToInt(transform.position.z);
        if (textoPontuacao != null)
        {
            textoPontuacao.text = pontuacao.ToString() + " m";
        }

        vidaAtual -= taxaFome * Time.deltaTime;
        if (barraDeVida != null) barraDeVida.value = vidaAtual;

        // Se morrer de fome
        if (vidaAtual <= 0)
        {
            TerminarJogo("Ficaste sem água e comida!");
            return;
        }

        // --- (O TEU CÓDIGO DE MOVIMENTO CONTINUA EXATAMENTE IGUAL AQUI) ---
        float novoZ = transform.position.z + (velocidadeCorrida * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (pistaAtual < 2) pistaAtual++;
        }
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (pistaAtual > 0) pistaAtual--;
        }

        Vector3 posicaoAlvo = transform.position;
        if (pistaAtual == 0) posicaoAlvo.x = -distanciaEntrePistas;
        else if (pistaAtual == 1) posicaoAlvo.x = 0;
        else if (pistaAtual == 2) posicaoAlvo.x = distanciaEntrePistas;

        if (estaNoChao && !estaADeslizar)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                velocidadeVertical = forcaPulo;
                estaNoChao = false;
                if (anim != null) anim.SetTrigger("pulou");
            }
        }

        if (!estaNoChao)
        {
            velocidadeVertical += gravidade * Time.deltaTime;
            posicaoAlvo.y += velocidadeVertical * Time.deltaTime;

            if (posicaoAlvo.y <= alturaDoChao)
            {
                posicaoAlvo.y = alturaDoChao;
                estaNoChao = true;
                velocidadeVertical = 0f;
            }
        }
        else
        {
            posicaoAlvo.y = alturaDoChao;
        }

        if (estaNoChao && !estaADeslizar)
        {
            if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            {
                StartCoroutine(Deslizar());
            }
        }

        float novoX = Mathf.Lerp(transform.position.x, posicaoAlvo.x, 10f * Time.deltaTime);
        transform.position = new Vector3(novoX, posicaoAlvo.y, novoZ);
    }

    private IEnumerator Deslizar()
    {
        estaADeslizar = true;
        if (anim != null) anim.SetTrigger("deslizou");
        transform.localScale = new Vector3(escalaOriginal.x, escalaOriginal.y / 2, escalaOriginal.z);
        yield return new WaitForSeconds(1f);
        transform.localScale = escalaOriginal;
        estaADeslizar = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstaculo") && estaVivo)
        {
            TerminarJogo("Bateu no carro!");
        }
        else if (other.CompareTag("Consumivel") && estaVivo)
        {
            vidaAtual += valorComida;
            if (vidaAtual > vidaMaxima) vidaAtual = vidaMaxima;
            Destroy(other.gameObject);
        }
    }

    // 2. Método centralizado para quando o jogo acaba
    private void TerminarJogo(string motivo)
    {
        Debug.Log(motivo);
        estaVivo = false;
        if (anim != null) anim.SetTrigger("morreu");

        // Ativa o ecrã do teu colega
        if (painelGameOver != null)
        {
            painelGameOver.SetActive(true);
        }

        // Escreve a pontuação final no ecrã do teu colega (se ele tiver criado um texto para isso)
        if (textoPontuacaoFinal != null)
        {
            textoPontuacaoFinal.text = "Distância Percorrida: " + pontuacao + " m";
        }
    }
}