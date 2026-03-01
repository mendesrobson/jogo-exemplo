using UnityEngine;

public class LobbyManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Este método será chamado pelo botão "Criar Servidor"
    public void StartHost()
    {
        Debug.Log("Iniciando como Host (Servidor + Cliente local)...");

        // TODO: Inserir a lógica de inicialização do SDK de rede aqui.
        // Ex: Se usar Photon Fusion, chamaremos runner.StartGame(...)
    }

    // Este método será chamado pelo botão "Entrar"
    public void StartClient()
    {
        Debug.Log("Buscando sala para conectar como Cliente...");

        // TODO: Inserir a lógica de conexão do SDK de rede aqui.
    }
}
