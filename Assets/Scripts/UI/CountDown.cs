using UnityEngine;
using UnityEngine.Events;

public class CountDown : MonoBehaviour
{
    public AudioClip[] sfx_clips;
    public UnityEvent onAnimationFinished;

    public void callAnimation()
    {
        onAnimationFinished.Invoke();
    }

    public void playSFX(int sfx_id)
    {
        Singleton.instance.AudioManager.playSFX(sfx_clips[sfx_id]);
    }
}
