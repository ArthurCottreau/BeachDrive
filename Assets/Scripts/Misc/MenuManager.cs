using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public AudioClip musicTrack;

    private void Start()
    {
        Singleton.instance.AudioManager.playMusic(musicTrack);
    }
}
