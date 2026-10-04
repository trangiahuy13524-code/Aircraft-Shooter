using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class StartMenuActions
{
    private readonly string gameplayScene;

    public StartMenuActions(string gameplayScene)
    {
        this.gameplayScene = gameplayScene;
    }

    public void StartGame()
    {
        SceneManager.LoadScene(gameplayScene);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
