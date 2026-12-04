using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Lays out 3D models of the inventory of the player
public class DeskInventoryDisplay : MonoBehaviour
{
    [Header("Batteries")]
    [SerializeField] private GameObject batteryModel;
    [SerializeField] private Transform batterySpot;

    [Header("Keys")]
    [SerializeField] private GameObject keyModel;
    [SerializeField] private Transform keySpot;

    [Header("Layout")]
    [SerializeField] private Vector3 spacing = new Vector3(0.06f, 0f, 0f);
    [SerializeField] private TMP_Text infoText;

    private readonly List<GameObject> models = new List<GameObject>();
    private Camera cam;
    private DeskItem hovered;

    private void Awake()
    {
        enabled = false;
    }

    public void Show(GameObject player, Camera playerCamera)
    {
        cam = playerCamera;

        BatteryInventory batteries = player.GetComponent<BatteryInventory>();
        if (batteries != null)
            for (int i = 0; i < batteries.Count; i++)
                Spawn(batteryModel, batterySpot, i, "Spare battery");

        KeyInventory keys = player.GetComponent<KeyInventory>();
        if (keys != null)
        {
            int index = 0;
            foreach (string keyId in keys.Keys)
                Spawn(keyModel, keySpot, index++, keyId);
        }

        enabled = true;
    }

    public void Hide()
    {
        foreach (GameObject model in models)
            Destroy(model);
        models.Clear();
        hovered = null;

        if (infoText != null)
            infoText.text = "";
        enabled = false;
    }

    private void Spawn(GameObject prefab, Transform spot, int index, string label)
    {
        Vector3 position = spot.position + spot.rotation * (spacing * index);
        GameObject model = Instantiate(prefab, position, spot.rotation);
        model.AddComponent<DeskItem>().Setup(label);
        models.Add(model);
    }

    private void Update()
    {
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        Physics.Raycast(ray, out RaycastHit hit, 10f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        DeskItem item = hit.collider != null ? hit.collider.GetComponentInParent<DeskItem>() : null;

        if (item == hovered)
            return;

        if (hovered != null) hovered.SetHighlighted(false);
        hovered = item;
        if (hovered != null) hovered.SetHighlighted(true);

        if (infoText != null)
            infoText.text = hovered != null ? hovered.Label : "";
    }
}