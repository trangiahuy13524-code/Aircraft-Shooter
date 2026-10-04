using UnityEngine;
using UnityEngine.UI;

public class StartMenu : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private string gameplayScene = "Assets/Scenes/Game.unity";

    private StartMenuActions actions;

    private void Awake()
    {
        actions = new StartMenuActions(gameplayScene);
        Application.targetFrameRate = 48;
    }

    private void OnEnable()
    {
        startButton.onClick.AddListener(actions.StartGame);
        quitButton.onClick.AddListener(actions.QuitGame);
        startButton.Select();
    }

    private void OnDisable()
    {
        startButton.onClick.RemoveListener(actions.StartGame);
        quitButton.onClick.RemoveListener(actions.QuitGame);
    }
}
