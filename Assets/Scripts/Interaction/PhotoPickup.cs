using UnityEngine;

// Pick up the photo with E, is added to inventory when picked up
public class PhotoPickup : MonoBehaviour, Interactable
{
    [SerializeField] private string title = "Old photo";
    [SerializeField] private AudioClip pickupSound;

    public string Title => title;

    public string GetPrompt(GameObject player) => "Pick up photo";

    public bool CanInteract(GameObject player)
    {
        return player.GetComponent<PhotoInventory>() != null && player.GetComponent<ItemInspector>() != null;
    }

    public void Interact(GameObject player)
    {
        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        player.GetComponent<ItemInspector>().Inspect(transform, false, () =>
        {
            player.GetComponent<PhotoInventory>().Add(this);
            gameObject.SetActive(false);
        });
    }
}