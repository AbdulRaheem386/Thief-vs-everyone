using Unity.Netcode;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance;
    [SerializeField] private int minPlayers = 2;

    private void Awake() => Instance = this;

    // Host ke "Start Game" button se call hoga
    public void StartGame()
    {
        if (!IsServer) return;

        var clients = NetworkManager.Singleton.ConnectedClientsList;
        if (clients.Count < minPlayers)
        {
            Debug.Log($"Kam az kam {minPlayers} players chahiye");
            return;
        }

        int enemyIndex = Random.Range(0, clients.Count);

        for (int i = 0; i < clients.Count; i++)
        {
            var playerObj = clients[i].PlayerObject;
            if (playerObj == null) continue;

            var role = playerObj.GetComponent<PlayerRole>();
            role.CurrentRole.Value = (i == enemyIndex) ? Role.Enemy : Role.Player;
        }
    }
}