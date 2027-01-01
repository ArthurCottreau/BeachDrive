using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource MusicAudioSource;
    public AudioSource SFXAudioSource;

    public void playMusic(AudioClip clip)
    {
        MusicAudioSource.clip = clip;
        MusicAudioSource.Play();
    }

    public void stopMusic()
    {
        MusicAudioSource.Stop();
    }

    public void playSFX(AudioClip clip)
    {
        SFXAudioSource.clip = clip;
        SFXAudioSource.Play();
    }

    public void stopSFX()
    {
        SFXAudioSource.Stop();
    }
}
