using UnityEngine;
using UnityEngine.AI;

public class MinionAI : MonoBehaviour
{
    private NavMeshAgent agent;

    [Header("Alvo do Minion")]
    public Transform targetBase; // A base inimiga que ele deve atacar

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // Se o alvo foi definido, manda o minion andar até lá logo que nascer
        if (targetBase != null)
        {
            agent.SetDestination(targetBase.position);
        }
        else
        {
            Debug.LogWarning("Minion sem alvo definido!");
        }
    }
}