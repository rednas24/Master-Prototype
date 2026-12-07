using System.Collections.Generic;
using UnityEngine;

// Checks if player holds a photo
public class PhotoInventory : MonoBehaviour
{
    private readonly List<PhotoPickup> photos = new List<PhotoPickup>();

    public IReadOnlyList<PhotoPickup> Photos => photos;

    public void Add(PhotoPickup photo) => photos.Add(photo);
}