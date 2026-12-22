using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioClip battleMusic;
    [SerializeField] private AudioClip victoryMusic;

    private AudioSource musicSource;

    void Start()
    {
        musicSource = GetComponent<AudioSource>();
        musicSource.clip = battleMusic;
        musicSource.Play();
    }

    void Update()
    {
        
    }

    public void PlayVictory()
    {
        musicSource.loop = false;
        musicSource.clip = victoryMusic;
        musicSource.Play();
    }
}
