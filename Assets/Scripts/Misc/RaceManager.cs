using UnityEngine;

public class RaceManager : MonoBehaviour
{
    public AudioClip jingleVictory;
    public AudioClip jingleDefeat;
    public AudioClip musicTrack;

    public void playVictoryJingle()
    {
        Singleton.instance.AudioManager.stopMusic();
        Singleton.instance.AudioManager.playSFX(jingleVictory);
    }

    public void playDefeatJingle()
    {
        Singleton.instance.AudioManager.stopMusic();
        Singleton.instance.AudioManager.playSFX(jingleDefeat);
    }

    public void playMusic()
    {
        Singleton.instance.AudioManager.playMusic(musicTrack);
    }
}
