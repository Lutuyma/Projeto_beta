using System.Collections.Generic;
using UnityEngine;

public class TrackManager : MonoBehaviour
{
    [Header("Configurações da Pista (O Chão)")]
    [Tooltip("Arrasta os teus modelos de estrada/bairro para aqui")]
    public GameObject[] trackPrefabs; // <-- Transformado em lista para teres vários bairros
    public Transform playerTransform;
    public int pistasNoEcra = 5;

    [Header("Correções do Modelo 3D")]
    public float desvioLateral = 0f;
    public float tamanhoDaPista = 20f; // Lembra-te de ajustar isto para o tamanho real do teu Mega-Bloco

    [Header("Configurações de Obstáculos (Carros)")]
    public GameObject[] obstaclePrefabs;
    public float laneDistance = 2f;
    public float alturaObstaculo = 0.5f;
    public int obstaculosPorPista = 2;

    [Header("Configurações de Sobrevivência (Comida)")]
    public GameObject[] consumiveisPrefabs;
    public float alturaConsumivel = 0.5f;
    [Range(0f, 1f)]
    public float probabilidadeDeComida = 0.5f;

    [Header("Configurações de Cenário (Prédios nas Laterais)")]
    public GameObject[] cenarioPrefabs; // <-- Lista para as casas/prédios
    public float distanciaCenarioX = 15f;
    public float alturaCenario = 0f;
    public int prediosPorPista = 2;

    private float spawnZ = 0.0f;
    private List<GameObject> activeTiles = new List<GameObject>();
    private int ultimoBairroIndex = -1;

    void Start()
    {
        for (int i = 0; i < pistasNoEcra; i++) SpawnTile();
    }

    void Update()
    {
        if (playerTransform.position.z - tamanhoDaPista > (spawnZ - pistasNoEcra * tamanhoDaPista))
        {
            SpawnTile();
            DeleteTile();
        }
    }

    private void SpawnTile()
    {
        // 0. SISTEMA DE SEGURANÇA ANTIBUGS (Evita os erros vermelhos)
        if (trackPrefabs == null || trackPrefabs.Length == 0) return;

        Vector3 posicaoDeSpawn = new Vector3(desvioLateral, 0, spawnZ);

        // 1. GERAÇÃO DO CHÃO (Com Anti-Repetição)
        int randomTrackIndex = Random.Range(0, trackPrefabs.Length);
        if (trackPrefabs.Length > 1)
        {
            while (randomTrackIndex == ultimoBairroIndex)
            {
                randomTrackIndex = Random.Range(0, trackPrefabs.Length);
            }
        }
        ultimoBairroIndex = randomTrackIndex;

        GameObject prefabEscolhido = trackPrefabs[randomTrackIndex];
        GameObject pistaNova = Instantiate(prefabEscolhido, posicaoDeSpawn, prefabEscolhido.transform.rotation);
        activeTiles.Add(pistaNova);

        // 2. GERAÇÃO DE CARROS E COMIDA
        if (spawnZ > 0 && obstaclePrefabs != null && obstaclePrefabs.Length > 0)
        {
            float distanceBetweenObstacles = tamanhoDaPista / obstaculosPorPista;

            for (int i = 0; i < obstaculosPorPista; i++)
            {
                int pistaDoCarro = Random.Range(0, 3);
                float carroX = (pistaDoCarro == 0) ? -laneDistance : (pistaDoCarro == 2) ? laneDistance : 0f;
                float linhaZ = spawnZ + (i * distanceBetweenObstacles) + (tamanhoDaPista * 0.2f);

                int randomCarIndex = Random.Range(0, obstaclePrefabs.Length);
                GameObject carroInstanciado = Instantiate(obstaclePrefabs[randomCarIndex], new Vector3(carroX, alturaObstaculo, linhaZ), obstaclePrefabs[randomCarIndex].transform.rotation);
                carroInstanciado.transform.SetParent(pistaNova.transform); // Cola o carro à rua

                if (consumiveisPrefabs != null && consumiveisPrefabs.Length > 0 && Random.value <= probabilidadeDeComida)
                {
                    int pistaDaMaca = pistaDoCarro;
                    while (pistaDaMaca == pistaDoCarro) pistaDaMaca = Random.Range(0, 3);
                    float macaX = (pistaDaMaca == 0) ? -laneDistance : (pistaDaMaca == 2) ? laneDistance : 0f;

                    int randomFoodIndex = Random.Range(0, consumiveisPrefabs.Length);
                    GameObject comidaInstanciada = Instantiate(consumiveisPrefabs[randomFoodIndex], new Vector3(macaX, alturaConsumivel, linhaZ), consumiveisPrefabs[randomFoodIndex].transform.rotation);
                    comidaInstanciada.transform.SetParent(pistaNova.transform); // Cola a comida à rua
                }
            }
        }

        // 3. GERAÇÃO DO CENÁRIO NAS LATERAIS
        if (cenarioPrefabs != null && cenarioPrefabs.Length > 0)
        {
            float espacamentoPredios = tamanhoDaPista / prediosPorPista;
            for (int i = 0; i < prediosPorPista; i++)
            {
                float predioZ = spawnZ + (i * espacamentoPredios) + (espacamentoPredios / 2f);

                // Prédio na Esquerda
                int randEsq = Random.Range(0, cenarioPrefabs.Length);
                GameObject predioEsq = Instantiate(cenarioPrefabs[randEsq], new Vector3(-distanciaCenarioX, alturaCenario, predioZ), cenarioPrefabs[randEsq].transform.rotation);
                predioEsq.transform.SetParent(pistaNova.transform);

                // Prédio na Direita (Rodado 180 graus para olhar para a estrada)
                int randDir = Random.Range(0, cenarioPrefabs.Length);
                Quaternion rotacaoDir = cenarioPrefabs[randDir].transform.rotation * Quaternion.Euler(0, 180, 0);
                GameObject predioDir = Instantiate(cenarioPrefabs[randDir], new Vector3(distanciaCenarioX, alturaCenario, predioZ), rotacaoDir);
                predioDir.transform.SetParent(pistaNova.transform);
            }
        }

        spawnZ += tamanhoDaPista;
    }

    private void DeleteTile()
    {
        Destroy(activeTiles[0]);
        activeTiles.RemoveAt(0);
    }
}