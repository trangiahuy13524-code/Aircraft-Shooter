using UnityEngine;

public class GameMusic : MonoBehaviour
{
    [SerializeField] private bool gameplay;
    [SerializeField] private Space space;
    [SerializeField] private PauseMenu pauseMenu;
    [SerializeField] private AudioClip[] tracks;
    [SerializeField] private AudioClip intro;
    [SerializeField] private AudioClip final;
    [SerializeField] private AudioClip victory;
    [SerializeField] private AudioClip defeat;
    [SerializeField, Min(1)] private int finalWave = 5;
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;

    private MusicPlayback playback;

    private void Awake()
    {
        playback = new MusicPlayback(CreateSource(), CreateSource(), tracks, intro, final);
    }

    private void OnEnable()
    {
        if (gameplay)
        {
            space.Session.WaveStarted += OnWaveStarted;
            space.Session.Completed += OnCompleted;
            pauseMenu.PauseChanged += playback.SetPaused;
        }
    }

    private void Start()
    {
        if (gameplay)
            playback.StartWave(false);
        else
            playback.PlayIntro();
    }

    private void Update()
    {
        playback.Tick();
    }

    private void OnDisable()
    {
        if (gameplay)
        {
            space.Session.WaveStarted -= OnWaveStarted;
            space.Session.Completed -= OnCompleted;
            pauseMenu.PauseChanged -= playback.SetPaused;
        }
    }

    private AudioSource CreateSource()
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.ignoreListenerPause = true;
        source.volume = volume;
        return source;
    }

    private void OnWaveStarted(int wave)
    {
        playback.StartWave(wave >= finalWave);
    }

    private void OnCompleted(bool succeeded)
    {
        playback.Complete(succeeded ? victory : defeat);
    }
}
