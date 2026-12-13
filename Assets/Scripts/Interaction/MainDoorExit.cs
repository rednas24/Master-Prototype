using UnityEngine;
using UnityEngine.SceneManagement;

// Check if player has the last key
public class MainDoorExit : MonoBehaviour, Interactable
{
    [SerializeField] private string keyId = "KeyEnd";
    [SerializeField] private string menuScene = "MainMenu";

    public string GetPrompt(GameObject player)
    {
        return HasKey(player) ? "Leave" : "Locked - needs a key";
    }

    public bool CanInteract(GameObject player)
    {
        return HasKey(player);
    }

    public void Interact(GameObject player)
    {
        SceneManager.LoadScene(menuScene);
    }

    private bool HasKey(GameObject player)
    {
        KeyInventory keys = player.GetComponent<KeyInventory>();
        return keys != null && keys.Has(keyId);
    }
}