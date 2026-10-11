using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class PauseMenu : MonoBehaviour
{
    public event System.Action<bool> PauseChanged = delegate { };
    [SerializeField] private GameObject panel;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button startMenuButton;
    [SerializeField] private string startMenuScene = "Assets/Scenes/StartMenu.unity";

    private PauseMenuActions actions;
    private InputAction pauseAction;

    public void EndMission()
    {
        enabled = false;
        panel.SetActive(false);
        pauseButton.gameObject.SetActive(false);
    }

    private void Awake()
    {
        actions = new PauseMenuActions(startMenuScene);
        pauseAction = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
        pauseAction.AddBinding("<Gamepad>/start");
        panel.SetActive(false);
    }

    private void OnEnable()
    {
        pauseButton.onClick.AddListener(Pause);
        resumeButton.onClick.AddListener(Resume);
        startMenuButton.onClick.AddListener(actions.ReturnToStartMenu);
        pauseAction.performed += TogglePause;
        pauseAction.Enable();
    }

    private void OnDisable()
    {
        pauseAction.Disable();
        pauseAction.performed -= TogglePause;
        pauseButton.onClick.RemoveListener(Pause);
        resumeButton.onClick.RemoveListener(Resume);
        startMenuButton.onClick.RemoveListener(actions.ReturnToStartMenu);
        actions.Resume();
    }

    private void OnDestroy()
    {
        pauseAction.Dispose();
    }

    private void TogglePause(InputAction.CallbackContext context)
    {
        if (actions.IsPaused)
            Resume();
        else
            Pause();
    }

    private void Pause()
    {
        actions.Pause();
        PauseChanged(true);
        panel.SetActive(true);
        pauseButton.gameObject.SetActive(false);
        resumeButton.Select();
    }

    private void Resume()
    {
        actions.Resume();
        panel.SetActive(false);
        PauseChanged(false);
        pauseButton.gameObject.SetActive(true);
        pauseButton.Select();
    }
}
