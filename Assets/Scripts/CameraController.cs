using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    // Lista de modos da câmera
    public enum CameraMode { Solta, Fixa, ContraPeso }

    [Header("Modo Atual")]
    public CameraMode modoAtual = CameraMode.Solta;

    [Header("Alvo da Câmera")]
    public Transform target; // Arraste o Player aqui no Inspector
    public Vector3 offset = new Vector3(-10f, 15f, -10f); // Distância da câmera

    [Header("Câmera Solta (Edge Panning)")]
    public float panSpeed = 20f;
    public float panBorderThickness = 15f;

    [Header("Câmera Contra Peso (Semi-Fixa)")]
    public float weightLimit = 5f; // O quanto a câmera "pesa" para o lado do mouse
    public float smoothSpeed = 5f; // Suavidade do movimento

    void LateUpdate()
    {
        if (Mouse.current == null || Keyboard.current == null) return;

        // Troca de modo ao apertar a tecla Y
        if (Keyboard.current.yKey.wasPressedThisFrame)
        {
            // Se estiver solta, fica fixa. Se não, fica solta.
            modoAtual = (modoAtual == CameraMode.Solta) ? CameraMode.Fixa : CameraMode.Solta;
        }

        // Executa a lógica baseada no modo escolhido
        switch (modoAtual)
        {
            case CameraMode.Solta:
                LidarComCameraSolta();
                break;
            case CameraMode.Fixa:
                LidarComCameraFixa();
                break;
            case CameraMode.ContraPeso:
                LidarComCameraContraPeso();
                break;
        }
    }

    void LidarComCameraSolta()
    {
        Vector3 pos = transform.position;
        Vector2 mousePos = Mouse.current.position.ReadValue();

        if (mousePos.y >= Screen.height - panBorderThickness) pos.z += panSpeed * Time.deltaTime;
        if (mousePos.y <= panBorderThickness) pos.z -= panSpeed * Time.deltaTime;
        if (mousePos.x >= Screen.width - panBorderThickness) pos.x += panSpeed * Time.deltaTime;
        if (mousePos.x <= panBorderThickness) pos.x -= panSpeed * Time.deltaTime;

        transform.position = pos;
    }

    void LidarComCameraFixa()
    {
        if (target != null)
        {
            // Trava a câmera exatamente na posição do alvo + o offset
            transform.position = target.position + offset;
        }
    }

    void LidarComCameraContraPeso()
    {
        if (target != null)
        {
            Vector3 basePos = target.position + offset;

            // Transforma a posição do mouse na tela em um valor de -1 a 1
            Vector2 mousePos = Mouse.current.position.ReadValue();
            float mouseX = (mousePos.x / Screen.width) * 2 - 1;
            float mouseY = (mousePos.y / Screen.height) * 2 - 1;

            // Calcula o quanto a câmera deve ir para a direção do mouse
            Vector3 weightOffset = new Vector3(mouseX * weightLimit, 0, mouseY * weightLimit);

            // Move a câmera suavemente (Lerp) para a posição com o peso
            transform.position = Vector3.Lerp(transform.position, basePos + weightOffset, Time.deltaTime * smoothSpeed);
        }
    }
}