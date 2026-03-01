using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Configurações da Câmera")]
    public float panSpeed = 20f; // Velocidade que a câmera se move
    public float panBorderThickness = 15f; // Espessura da borda da tela que ativa o movimento

    void Update()
    {
        // Prevenção de segurança para o mouse
        if (Mouse.current == null) return;

        Vector3 pos = transform.position;
        Vector2 mousePos = Mouse.current.position.ReadValue();

        // Move para CIMA se o mouse estiver na borda superior
        if (mousePos.y >= Screen.height - panBorderThickness)
        {
            // Usamos pos.z + pos.x dependendo da rotação isométrica, 
            // mas mover no eixo Z e X global funciona bem para a angulação que configuramos
            pos.z += panSpeed * Time.deltaTime;
        }
        // Move para BAIXO
        if (mousePos.y <= panBorderThickness)
        {
            pos.z -= panSpeed * Time.deltaTime;
        }
        // Move para a DIREITA
        if (mousePos.x >= Screen.width - panBorderThickness)
        {
            pos.x += panSpeed * Time.deltaTime;
        }
        // Move para a ESQUERDA
        if (mousePos.x <= panBorderThickness)
        {
            pos.x -= panSpeed * Time.deltaTime;
        }

        // Aplica a nova posição à câmera
        transform.position = pos;
    }
}