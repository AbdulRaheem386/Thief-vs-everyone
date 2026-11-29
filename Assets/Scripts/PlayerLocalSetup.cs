using System.Reflection;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using Cinemachine;
using StarterAssets;
using Unity.Netcode.Components;

public class PlayerLocalSetup : NetworkBehaviour
{
    [SerializeField] private Transform cameraRoot; // prefab ke andar ka PlayerCameraRoot

    public override void OnNetworkSpawn()
    {
        var playerInput = GetComponent<PlayerInput>();
        var controller = GetComponent<ThirdPersonController>();
        var inputs = GetComponent<StarterAssetsInputs>();

        // Doosre player ki copy: input aur movement band
        if (!IsOwner)
        {
            if (playerInput) playerInput.enabled = false;
            if (controller) controller.enabled = false;
            if (inputs) inputs.enabled = false;
            return;
        }

        // Spawn point par bhejo
        var cc = GetComponent<CharacterController>();
        if (cc) cc.enabled = false;

        var sp = GameObject.Find("SpawnPoint");
        if (sp != null)
        {
            Vector3 pos = sp.transform.position + new Vector3(OwnerClientId * 1.5f, 0f, 0f); // dono players alag jagah
            var nt = GetComponent<NetworkTransform>();
            if (nt != null) nt.Teleport(pos, sp.transform.rotation, transform.localScale);
            else transform.SetPositionAndRotation(pos, sp.transform.rotation);
        }
        else Debug.LogError("SpawnPoint scene mein nahi mila");

        if (cc) cc.enabled = true;

        // Apna player: scene ka camera jodo
        var vcam = FindFirstObjectByType<CinemachineVirtualCamera>();
        if (vcam != null) vcam.Follow = cameraRoot;
        else Debug.LogError("PlayerFollowCamera scene mein nahi mila");

        // Apna player: touch UI (Virtual Input) jodo
        bool uiFound = false;
        foreach (var mb in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (mb == null || mb.GetComponentInParent<NetworkObject>() != null) continue;

            foreach (var f in mb.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (f.FieldType != typeof(StarterAssetsInputs)) continue;

                f.SetValue(mb, inputs);
                for (var t = mb.transform; t != null; t = t.parent)
                    t.gameObject.SetActive(true);
                uiFound = true;
            }
        }
        if (!uiFound) Debug.LogError("Touch UI mein StarterAssetsInputs wala script nahi mila");

#if UNITY_ANDROID || UNITY_IOS
        if (playerInput) playerInput.neverAutoSwitchControlSchemes = true;
#endif
    }
}