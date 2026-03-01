using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem; // Adicionamos a biblioteca do novo sistema

public class PlayerMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    private Camera mainCamera;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        // Prevenção de segurança: verifica se há um mouse conectado
        if (Mouse.current == null) return;

        // Verifica o clique do botão DIREITO do mouse no novo sistema
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            // Pega a posição exata do ponteiro do mouse na tela
            Vector2 mousePos = Mouse.current.position.ReadValue();

            // Cria o raio da câmera até o ponto clicado
            Ray ray = mainCamera.ScreenPointToRay(mousePos);
            RaycastHit hit;

            // Se o raio atingir o chão (ou qualquer objeto com colisão)
            if (Physics.Raycast(ray, out hit))
            {
                // Manda o boneco caminhar até lá
                agent.SetDestination(hit.point);
            }
        }
    }
}