using TMPro;
using UnityEngine;

public class RoleUI : MonoBehaviour
{
    public static RoleUI Instance;
    [SerializeField] private TMP_Text roleText;

    private void Awake()
    {
        Instance = this;
        roleText.text = "";
    }

    public void SetRole(Role role)
    {
        switch (role)
        {
            case Role.Player:
                roleText.text = "PLAYER";
                roleText.color = Color.white;
                break;
            case Role.Enemy:
                roleText.text = "ENEMY";
                roleText.color = Color.red;
                break;
            default:
                roleText.text = "";
                break;
        }
    }
}