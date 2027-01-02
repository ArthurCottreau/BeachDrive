using UnityEngine;
using UnityEngine.Events;

public class Clock : MonoBehaviour
{
    public float time_to_add = 1.0f;
    public AudioClip collect_sfx;
    public UnityEvent<float> onPickUp;

    private void OnTriggerEnter(Collider other)
    {
        onPickUp.Invoke(time_to_add);
        gameObject.SetActive(false);
        Singleton.instance.AudioManager.playSFX(collect_sfx, 1);
    }
}
