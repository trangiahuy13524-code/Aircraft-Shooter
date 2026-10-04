using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class PauseMenuActions
{
    private const float PAUSED_TIME_SCALE = 0f;
    private readonly string startMenuScene;
    private float previousTimeScale;
    private bool previousAudioPause;

    public bool IsPaused { get; private set; }

    public PauseMenuActions(string startMenuScene)
    {
        this.startMenuScene = startMenuScene;
    }

    public void Pause()
    {
        if (IsPaused)
            return;

        previousTimeScale = Time.timeScale;
        previousAudioPause = AudioListener.pause;
        Time.timeScale = PAUSED_TIME_SCALE;
        AudioListener.pause = true;
        IsPaused = true;
    }

    public void Resume()
    {
        if (!IsPaused)
            return;

        Time.timeScale = previousTimeScale;
        AudioListener.pause = previousAudioPause;
        IsPaused = false;
    }

    public void ReturnToStartMenu()
    {
        Resume();
        SceneManager.LoadScene(startMenuScene);
    }
}
