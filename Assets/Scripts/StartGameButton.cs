using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class StartGameButton : MonoBehaviour
{
    [SerializeField] private Button startButton;

    private void Start()
    {
        startButton.gameObject.SetActive(false);
        startButton.onClick.AddListener(() => GameManager.Instance.StartGame());

        NetworkManager.Singleton.OnServerStarted += ShowButton;

        // Agar host pehle se start ho chuka ho
        if (NetworkManager.Singleton.IsServer) ShowButton();
    }

    private void ShowButton()
    {
        startButton.gameObject.SetActive(true);
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnServerStarted -= ShowButton;
    }
}