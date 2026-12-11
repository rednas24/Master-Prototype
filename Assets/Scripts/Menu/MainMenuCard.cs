using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Main Menu, when the start button is pressed shows controls before loading the game
[RequireComponent(typeof(Collider))]
public class MainMenuCard : MonoBehaviour
{
    [SerializeField] private string gameScene = "EnvironmentTest";
    [SerializeField] private TMP_Text cardText;

    [SerializeField, TextArea(2, 8)] private string[] pages =
    {
        "Start",
        "Controls\n\nWASD - walk\nMouse - look around",
        "E - pick up / open\nE or Esc - put item away",
        "F - head lamp on/off\nR - swap battery",
    };

    [SerializeField] private string continueHint = "click to continue";
    [SerializeField] private string beginHint = "click to begin";
    [SerializeField] private float hoverScale = 1.05f;

    private Camera cam;
    private Collider cardCollider;
    private Vector3 baseScale;
    private int page;

    private void Awake()
    {
        cam = Camera.main;
        cardCollider = GetComponent<Collider>();
        baseScale = transform.localScale;

        if (cardText == null)
            cardText = GetComponentInChildren<TMP_Text>();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        ShowPage(0);
    }

    private void Update()
    {
        bool hovered = IsHovered();
        transform.localScale = hovered ? baseScale * hoverScale : baseScale;

        bool clicked = hovered && Mouse.current.leftButton.wasPressedThisFrame;
        bool keyPressed = Keyboard.current != null
            && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame);

        if (clicked || keyPressed)
            Next();
    }

    private bool IsHovered()
    {
        if (Mouse.current == null || cam == null)
            return false;

        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        return cardCollider.Raycast(ray, out _, 100f);
    }

    private void Next()
    {
        if (page < pages.Length - 1)
        {
            ShowPage(page + 1);
            return;
        }

        enabled = false;
        SceneManager.LoadScene(gameScene);
    }

    private void ShowPage(int index)
    {
        page = index;
        string text = pages[index];

        if (index > 0)
        {
            string hint = index == pages.Length - 1 ? beginHint : continueHint;
            text += $"\n\n<size=60%>({hint})</size>";
        }

        cardText.text = text;
    }
}
