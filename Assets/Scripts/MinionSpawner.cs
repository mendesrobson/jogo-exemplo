using UnityEngine;

public class MinionSpawner : MonoBehaviour
{
    [Header("Configurações da Tropa")]
    public GameObject minionPrefab; // O molde do minion que criamos
    public Transform enemyBase;     // Para onde eles vão marchar
    public Transform spawnPoint;    // De onde eles vão nascer (na frente do Nexus)

    [Header("Tempo (Segundos)")]
    public float tempoParaPrimeiraOnda = 2f;
    public float intervaloEntreMinions = 5f; // Nasce um a cada 5 segundos (só para testar)

    void Start()
    {
        // O comando InvokeRepeating repete uma função infinitamente
        InvokeRepeating("SpawnMinion", tempoParaPrimeiraOnda, intervaloEntreMinions);
    }

    void SpawnMinion()
    {
        if (minionPrefab != null && spawnPoint != null)
        {
            // 1. Cria o minion no mapa
            GameObject novoMinion = Instantiate(minionPrefab, spawnPoint.position, spawnPoint.rotation);

            // 2. Avisa ao minion criado qual é a base inimiga que ele deve atacar
            MinionAI ia = novoMinion.GetComponent<MinionAI>();
            if (ia != null)
            {
                ia.targetBase = enemyBase;
            }
        }
    }
}