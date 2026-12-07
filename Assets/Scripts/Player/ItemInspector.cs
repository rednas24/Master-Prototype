using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// The photo/item is held out infront of the player, and able to be turned around
public class ItemInspector : MonoBehaviour
{
    [SerializeField] private float distance = 0.25f;
    [SerializeField] private float moveSeconds = 0.25f;
    [SerializeField] private float turnSpeed = 0.3f;
    [SerializeField] private Light inspectLight;
    [SerializeField] private TMP_Text hintText;

    private const uint DefaultLayer = 1u << 0;
    private const uint InspectLayer = 1u << 1;

    private FirstPersonController controller;
    private PlayerInteractor interactor;
    private Transform cam;
    private InputAction lookAction;
    private InputAction interactAction;

    public bool IsInspecting { get; private set; }

    private void Awake()
    {
        controller = GetComponent<FirstPersonController>();
        interactor = GetComponent<PlayerInteractor>();
        cam = GetComponentInChildren<Camera>().transform;
        lookAction = InputSystem.actions.FindAction("Player/Look", throwIfNotFound: true);
        interactAction = InputSystem.actions.FindAction("Player/Interact", throwIfNotFound: true);
    }

    public void Inspect(Transform item, bool putBack, Action done = null)
    {
        if (!IsInspecting)
            StartCoroutine(InspectRoutine(item, putBack, done));
    }

    private IEnumerator InspectRoutine(Transform item, bool putBack, Action done)
    {
        IsInspecting = true;

        bool couldMove = controller.CanMove;
        bool couldLook = controller.CanLook;
        bool couldInteract = interactor.enabled;
        CursorLockMode cursorLock = Cursor.lockState;
        bool cursorVisible = Cursor.visible;

        controller.CanMove = false;
        controller.CanLook = false;
        interactor.enabled = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SetHeld(item, true);

        Transform oldParent = item.parent;
        Vector3 oldPosition = item.localPosition;
        Quaternion oldRotation = item.localRotation;

        item.SetParent(cam);
        yield return Move(item, Vector3.forward * distance, Quaternion.LookRotation(Vector3.up, Vector3.back));

        while (!interactAction.WasPressedThisFrame() && !Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Vector2 turn = lookAction.ReadValue<Vector2>() * turnSpeed;
            item.Rotate(cam.up, -turn.x, Space.World);
            item.Rotate(cam.right, turn.y, Space.World);
            yield return null;
        }

        item.SetParent(oldParent);
        if (putBack)
            yield return Move(item, oldPosition, oldRotation);

        SetHeld(item, false);
        controller.CanMove = couldMove;
        controller.CanLook = couldLook;
        interactor.enabled = couldInteract;
        Cursor.lockState = cursorLock;
        Cursor.visible = cursorVisible;

        done?.Invoke();
        IsInspecting = false;
    }

    private void SetHeld(Transform item, bool held)
    {
        foreach (Collider c in item.GetComponentsInChildren<Collider>())
            c.enabled = !held;

        if (inspectLight != null)
        {
            inspectLight.enabled = held;
            foreach (Renderer r in item.GetComponentsInChildren<Renderer>())
                r.renderingLayerMask = held ? InspectLayer : DefaultLayer;
        }

        if (hintText != null)
            hintText.text = held ? "Move mouse to turn   [E] Put away" : "";
    }

    private IEnumerator Move(Transform item, Vector3 position, Quaternion rotation)
    {
        Vector3 startPosition = item.localPosition;
        Quaternion startRotation = item.localRotation;

        for (float t = 0f; t < 1f; t += Time.deltaTime / moveSeconds)
        {
            float s = Mathf.SmoothStep(0f, 1f, t);
            item.localPosition = Vector3.Lerp(startPosition, position, s);
            item.localRotation = Quaternion.Slerp(startRotation, rotation, s);
            yield return null;
        }

        item.localPosition = position;
        item.localRotation = rotation;
    }
}