using UnityEngine;

public class MusicPlayback
{
    private readonly AudioSource combatSource;
    private readonly AudioSource menuSource;
    private readonly AudioClip[] tracks;
    private readonly AudioClip intro;
    private readonly AudioClip final;
    private int trackIndex;
    private bool fighting;
    private bool paused;
    private bool finalMode;

    public MusicPlayback(AudioSource combatSource, AudioSource menuSource,
        AudioClip[] tracks, AudioClip intro, AudioClip final)
    {
        this.combatSource = combatSource;
        this.menuSource = menuSource;
        this.tracks = tracks;
        this.intro = intro;
        this.final = final;
    }

    public void PlayIntro()
    {
        Play(menuSource, intro, true);
    }

    public void StartWave(bool useFinal)
    {
        if (useFinal && !finalMode)
        {
            finalMode = true;
            fighting = true;
            menuSource.Stop();
            Play(combatSource, final, true);
        }
        else if (!fighting)
        {
            fighting = true;
            menuSource.Stop();
            trackIndex = Random.Range(0, tracks.Length);
            Play(combatSource, tracks[trackIndex], false);
        }
    }

    public void Tick()
    {
        if (fighting && !paused && !finalMode && !combatSource.isPlaying)
        {
            trackIndex = (trackIndex + Random.Range(1, tracks.Length)) % tracks.Length;
            Play(combatSource, tracks[trackIndex], false);
        }
    }

    public void SetPaused(bool isPaused)
    {
        paused = isPaused;
        if (!fighting)
            return;

        if (paused)
        {
            combatSource.Pause();
            PlayIntro();
        }
        else
        {
            menuSource.Stop();
            combatSource.UnPause();
        }
    }

    public void Complete(AudioClip result)
    {
        fighting = false;
        combatSource.Stop();
        Play(menuSource, result, false);
    }

    private static void Play(AudioSource source, AudioClip clip, bool loop)
    {
        source.clip = clip;
        source.loop = loop;
        source.Play();
    }
}
