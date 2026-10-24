using UnityEngine;

public class MusicMenu : MonoBehaviour
{
    [SerializeField] private AudioClip intro;
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;
    [SerializeField] private AudioSource musicSource;

    private void Start()
    {
        musicSource.ignoreListenerPause = true;
        musicSource.volume = volume;
        musicSource.clip = intro;
        musicSource.loop = true;
        musicSource.Play();
    }
}
