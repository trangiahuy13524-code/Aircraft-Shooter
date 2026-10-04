using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class MissionResultMenu : MonoBehaviour
{
    [SerializeField] private Space space;
    [SerializeField] private PauseMenu pauseMenu;
    [SerializeField] private GameObject panel;
    [SerializeField] private Text title;
    [SerializeField] private Text description;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private string gameScene = "Assets/Scenes/Game.unity";
    [SerializeField] private string menuScene = "Assets/Scenes/StartMenu.unity";

    private PauseMenuActions actions;

    private void Awake()
    {
        actions = new PauseMenuActions(menuScene);
        panel.SetActive(false);
    }

    private void OnEnable()
    {
        space.Session.Completed += ShowResult;
        retryButton.onClick.AddListener(Retry);
        menuButton.onClick.AddListener(actions.ReturnToStartMenu);
    }

    private void OnDisable()
    {
        space.Session.Completed -= ShowResult;
        retryButton.onClick.RemoveListener(Retry);
        menuButton.onClick.RemoveListener(actions.ReturnToStartMenu);
        actions.Resume();
    }

    private void ShowResult(bool succeeded)
    {
        pauseMenu.EndMission();
        actions.Pause();
        title.text = succeeded ? "MISSION COMPLETE" : "MISSION FAILED";
        description.text = succeeded ? "ALL WAVES CLEARED. WELL FLOWN, PILOT." : "YOUR SHIP WAS DESTROYED. READY FOR ANOTHER FLIGHT?";
        panel.SetActive(true);
        retryButton.Select();
    }

    private void Retry()
    {
        actions.Resume();
        SceneManager.LoadScene(gameScene);
    }
}
