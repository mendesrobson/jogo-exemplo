using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // O alvo que a câmera vai seguir (o Player)
    public Vector3 offset = new Vector3(-10f, 15f, -10f); // A distância da câmera

    void LateUpdate()
    {
        if (target != null)
        {
            // Mantém a câmera na posição do alvo + a distância (offset) definida
            transform.position = target.position + offset;
        }
    }
}