using System.Collections;
using DoorScript;
using UnityEngine;

// Door is locked and needs to be unlocked with a key
[RequireComponent(typeof(Door))]
public class LockedDoor : MonoBehaviour, Interactable
{
    [SerializeField] private string keyId = "Key";
    [SerializeField] private bool locked = true;
    [SerializeField] private bool consumeKey = true;
    [SerializeField] private AudioClip unlockSound;

    [Header("Unlocking")]
    [SerializeField] private float pauseAfterSound = 0.2f;
    [SerializeField] private bool openAfterUnlock = true;

    private Door door;
    private bool unlocking;

    private void Awake()
    {
        door = GetComponent<Door>();
    }

    public string GetPrompt(GameObject player)
    {
        if (unlocking)
            return "Unlocking...";

        if (!locked)
            return door.open ? "Close door" : "Open door";

        return HasKey(player) ? "Unlock door" : "Locked - needs a key";
    }

    public bool CanInteract(GameObject player)
    {
        if (unlocking)
            return false;

        return !locked || HasKey(player);
    }

    public void Interact(GameObject player)
    {
        if (unlocking)
            return;

        if (locked)
        {
            StartCoroutine(Unlock(player));
            return;
        }

        door.OpenDoor(); //allready existed from package
    }

    public void CloseAndLock()
    {
        StopAllCoroutines();

        unlocking = false;
        locked = true;

        if (door.open)
            door.OpenDoor();
    }

    private IEnumerator Unlock(GameObject player)
    {
        unlocking = true;

        if (consumeKey)
            player.GetComponent<KeyInventory>().Remove(keyId);

        float wait = pauseAfterSound;
        if (unlockSound != null)
        {
            AudioSource.PlayClipAtPoint(unlockSound, transform.position);
            wait += unlockSound.length;
        }

        yield return new WaitForSeconds(wait);

        locked = false;
        unlocking = false;

        if (openAfterUnlock)
            door.OpenDoor();
    }

    private bool HasKey(GameObject player)
    {
        KeyInventory keys = player.GetComponent<KeyInventory>();
        return keys != null && keys.Has(keyId);
    }
    
}