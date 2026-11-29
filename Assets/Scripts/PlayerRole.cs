using Unity.Netcode;
using UnityEngine;

public enum Role { None, Player, Enemy }

public class PlayerRole : NetworkBehaviour
{
    // Sirf server likh sakta hai, aur sirf owner (us player) ko dikhta hai
    public NetworkVariable<Role> CurrentRole = new NetworkVariable<Role>(
        Role.None,
        NetworkVariableReadPermission.Owner,
        NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        CurrentRole.OnValueChanged += OnRoleChanged;

        // Agar role pehle se set ho (late join), to foran UI update karo
        if (IsOwner) RoleUI.Instance?.SetRole(CurrentRole.Value);
    }

    public override void OnNetworkDespawn()
    {
        CurrentRole.OnValueChanged -= OnRoleChanged;
    }

    private void OnRoleChanged(Role oldRole, Role newRole)
    {
        if (IsOwner) RoleUI.Instance?.SetRole(newRole);
    }

    public bool IsEnemy => CurrentRole.Value == Role.Enemy;
}