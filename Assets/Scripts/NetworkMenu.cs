using System;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.UI;

public class NetworkMenu : MonoBehaviour
{
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_InputField joinCodeInput;
    [SerializeField] private TMP_Text joinCodeText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private int maxPlayers = 4;

    private async void Start()
    {
        SetButtons(false);
        hostButton.onClick.AddListener(OnHostClicked);
        clientButton.onClick.AddListener(OnClientClicked);
        joinCodeText.text = "";
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnDisconnected;

        try
        {
            SetStatus("Connecting to services...");
            await UnityServices.InitializeAsync();
            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            SetStatus("Ready");
            SetButtons(true);
        }
        catch (Exception e)
        {
            Debug.LogError("Services error: " + e);
            SetStatus("Service error: " + e.Message);
        }
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnDisconnected;
        }
    }

    private void Update()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null || !nm.IsHost) return;

        // Host ke ilawa koi aur player jur gaya to code chhupa do
        if (nm.ConnectedClientsIds.Count > 1 && joinCodeText.gameObject.activeSelf)
        {
            Debug.Log("Doosra player juda, code hide kar raha hoon");
            joinCodeText.gameObject.SetActive(false);
        }
    }

    private async void OnHostClicked()
    {
        SetButtons(false);
        try
        {
            SetStatus("Creating room...");
            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(maxPlayers - 1);
            string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

            var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            transport.SetHostRelayData(
                allocation.RelayServer.IpV4,
                (ushort)allocation.RelayServer.Port,
                allocation.AllocationIdBytes,
                allocation.Key,
                allocation.ConnectionData);

            if (NetworkManager.Singleton.StartHost())
            {
                joinCodeText.gameObject.SetActive(true);
                joinCodeText.text = "Code: " + joinCode;
                panel.SetActive(false);
            }
            else
            {
                SetStatus("Host start failed");
                SetButtons(true);
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Host error: " + e);
            SetStatus("Host error: " + e.Message);
            SetButtons(true);
        }
    }

    private async void OnClientClicked()
    {
        string code = joinCodeInput.text.Trim().ToUpper();
        if (string.IsNullOrEmpty(code))
        {
            SetStatus("Enter the join code first");
            return;
        }

        SetButtons(false);
        try
        {
            SetStatus("Joining...");
            JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(code);

            var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            transport.SetClientRelayData(
                joinAllocation.RelayServer.IpV4,
                (ushort)joinAllocation.RelayServer.Port,
                joinAllocation.AllocationIdBytes,
                joinAllocation.Key,
                joinAllocation.ConnectionData,
                joinAllocation.HostConnectionData);

            // sirf EK baar StartClient
            if (NetworkManager.Singleton.StartClient())
            {
                joinCodeText.gameObject.SetActive(false);
                panel.SetActive(false);
            }
            else
            {
                SetStatus("Client start failed");
                SetButtons(true);
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Join error: " + e);
            SetStatus("Join error: " + e.Message);
            SetButtons(true);
        }
    }

    private void OnClientConnected(ulong clientId)
    {
        Debug.Log("Client connected: " + clientId);
    }

    private void OnDisconnected(ulong clientId)
    {
        var nm = NetworkManager.Singleton;
        // Sirf client ke apne disconnect par menu wapas lao (host par doosre ke jaane par nahi)
        if (nm != null && !nm.IsServer)
        {
            panel.SetActive(true);
            SetButtons(true);
            SetStatus("Disconnected");
        }
    }

    private void SetButtons(bool on) { hostButton.interactable = on; clientButton.interactable = on; }
    private void SetStatus(string s) { if (statusText != null) statusText.text = s; }
}