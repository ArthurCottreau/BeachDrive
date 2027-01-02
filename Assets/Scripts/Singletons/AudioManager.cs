using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource MusicAudioSource;
    public AudioSource[] SFXAudioSource;

    public void playMusic(AudioClip clip)
    {
        MusicAudioSource.clip = clip;
        MusicAudioSource.Play();
    }

    public void stopMusic()
    {
        MusicAudioSource.Stop();
    }

    public void playSFX(AudioClip clip, int source_id = 0)
    {
        SFXAudioSource[source_id].clip = clip;
        SFXAudioSource[source_id].Play();
    }

    public void stopSFX(int source_id = 0)
    {
        SFXAudioSource[source_id].Stop();
    }
}
