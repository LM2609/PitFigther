using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioClip battleMusic;
    [SerializeField] private AudioClip victoryMusic;

    private AudioSource musicSource;

    void Start()
    {
        //sets the default music
        musicSource = GetComponent<AudioSource>();
        musicSource.clip = battleMusic;
        musicSource.Play();
    }

    public void PlayVictory()
    {
        //sets the music after defeating the boss
        musicSource.loop = false;
        musicSource.clip = victoryMusic;
        musicSource.Play();
    }
}
