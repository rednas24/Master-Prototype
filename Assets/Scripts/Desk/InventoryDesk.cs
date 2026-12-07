using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// To interact with the desk and se inventory Press E
public class InventoryDesk : MonoBehaviour, Interactable
{
    [SerializeField] private Transform viewPoint;
    [SerializeField] private DeskInventoryDisplay display;
    [SerializeField] private float moveSeconds = 0.5f;
    [SerializeField] private GameObject[] hideWhileUsing;

    private InputAction interactAction;
    private FirstPersonController controller;
    private PlayerInteractor interactor;
    private Transform cam;
    private Vector3 camLocalPosition;
    private Quaternion camLocalRotation;
    private bool inUse;
    private bool moving;

    private void Awake()
    {
        interactAction = InputSystem.actions.FindAction("Player/Interact", throwIfNotFound: true);
    }

    public string GetPrompt(GameObject player) => "Use desk";

    public bool CanInteract(GameObject player) => !inUse;

    public void Interact(GameObject player)
    {
        controller = player.GetComponent<FirstPersonController>();
        interactor = player.GetComponent<PlayerInteractor>();
        Camera playerCamera = player.GetComponentInChildren<Camera>();

        cam = playerCamera.transform;
        camLocalPosition = cam.localPosition;
        camLocalRotation = cam.localRotation;

        inUse = true;
        SetPlayerControl(false);
        display.Show(player, playerCamera);
        StartCoroutine(MoveCamera(viewPoint.position, viewPoint.rotation, null));
    }

    private void Update()
    {
        if (!inUse || moving || display.IsInspecting)
            return;

        if (interactAction.WasPressedThisFrame() || Keyboard.current.escapeKey.wasPressedThisFrame)
            Leave();
    }

    private void Leave()
    {
        display.Hide();
        Vector3 backPosition = cam.parent.TransformPoint(camLocalPosition);
        Quaternion backRotation = cam.parent.rotation * camLocalRotation;

        StartCoroutine(MoveCamera(backPosition, backRotation, () =>
        {
            cam.localPosition = camLocalPosition;
            cam.localRotation = camLocalRotation;
            SetPlayerControl(true);
            inUse = false;
        }));
    }

    private void SetPlayerControl(bool on)
    {
        controller.CanMove = on;
        controller.CanLook = on;
        interactor.enabled = on;
        foreach (GameObject obj in hideWhileUsing)
            obj.SetActive(on);

        Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !on;
    }

    private IEnumerator MoveCamera(Vector3 targetPosition, Quaternion targetRotation, System.Action done)
    {
        moving = true;
        Vector3 startPosition = cam.position;
        Quaternion startRotation = cam.rotation;

        for (float t = 0f; t < 1f; t += Time.deltaTime / moveSeconds)
        {
            float s = Mathf.SmoothStep(0f, 1f, t);
            cam.SetPositionAndRotation(Vector3.Lerp(startPosition, targetPosition, s),
                                       Quaternion.Slerp(startRotation, targetRotation, s));
            yield return null;
        }

        cam.SetPositionAndRotation(targetPosition, targetRotation);
        moving = false;
        done?.Invoke();
    }
}