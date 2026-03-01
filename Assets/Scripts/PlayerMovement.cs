using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    private Camera mainCamera;

    [Header("Efeitos Visuais")]
    public GameObject clickEffectPrefab; // Arraste o prefab aqui na Unity

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = mainCamera.ScreenPointToRay(mousePos);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (agent.isOnNavMesh)
                {
                    agent.SetDestination(hit.point);

                    // Cria o efeito visual no ponto exato do clique
                    // Somamos 0.1f no eixo Y para o efeito não "brigar" com a textura do chão
                    if (clickEffectPrefab != null)
                    {
                        Instantiate(clickEffectPrefab, hit.point + new Vector3(0, 0.1f, 0), Quaternion.identity);
                    }
                }
            }
        }
    }
}