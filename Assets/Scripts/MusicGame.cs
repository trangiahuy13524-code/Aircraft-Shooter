using UnityEngine;

public class MusicGame : MonoBehaviour
{
    [SerializeField] private Space space;
    [SerializeField] private PauseMenu pauseMenu;
    [SerializeField] private AudioClip intro;
    [SerializeField] private AudioClip[] tracks;
    [SerializeField] private AudioClip final;
    [SerializeField] private AudioClip victory;
    [SerializeField] private AudioClip defeat;
    [SerializeField, Min(1)] private int finalWave = 5;
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;
    [SerializeField] private AudioSource musicSourceGame;
    [SerializeField] private AudioSource musicSourceMenu;

    private bool playingTracks;
    private bool finalStarted;
    private bool isPaused;
    private bool completed;
    private int trackIndex;

    private void Awake()
    {
        musicSourceGame.ignoreListenerPause = true;
        musicSourceMenu.ignoreListenerPause = true;
        musicSourceGame.volume = volume;
        musicSourceMenu.volume = volume;
    }

    private void Update()
    {
        if (playingTracks && !isPaused && !musicSourceGame.isPlaying)
        {
            trackIndex = (trackIndex + Random.Range(1, tracks.Length)) % tracks.Length;
            PlayGameClip(tracks[trackIndex], false);
        }
    }

    private void OnEnable()
    {
        space.Session.WaveStarted += OnWaveStarted;
        space.Session.Completed += OnCompleted;
        pauseMenu.PauseChanged += OnPaused;
    }

    private void OnDisable()
    {
        space.Session.WaveStarted -= OnWaveStarted;
        space.Session.Completed -= OnCompleted;
        pauseMenu.PauseChanged -= OnPaused;
    }

    private void OnWaveStarted(int wave)
    {
        if (completed)
            return;

        if (wave >= finalWave && !finalStarted)
        {
            finalStarted = true;
            playingTracks = false;
            PlayGameClip(final, true);
        }
        else if (wave == 0 && !playingTracks && !finalStarted)
        {
            playingTracks = true;
            trackIndex = Random.Range(0, tracks.Length);
            PlayGameClip(tracks[trackIndex], false);
        }
    }

    private void OnCompleted(bool succeeded)
    {
        completed = true;
        playingTracks = false;
        isPaused = false;
        musicSourceMenu.Stop();
        PlayGameClip(succeeded ? victory : defeat, false);
    }

    private void OnPaused(bool paused)
    {
        if (completed || isPaused == paused)
            return;

        isPaused = paused;
        if (paused)
        {
            musicSourceGame.Pause();
            musicSourceMenu.Stop();
            musicSourceMenu.clip = intro;
            musicSourceMenu.loop = true;
            musicSourceMenu.Play();
        }
        else
        {
            musicSourceMenu.Stop();
            musicSourceGame.UnPause();
        }
    }

    private void PlayGameClip(AudioClip clip, bool loop)
    {
        musicSourceGame.Stop();
        musicSourceGame.clip = clip;
        musicSourceGame.loop = loop;
        musicSourceGame.Play();
        if (isPaused)
            musicSourceGame.Pause();
    }
}
