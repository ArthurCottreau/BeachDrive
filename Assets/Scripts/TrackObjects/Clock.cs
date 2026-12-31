using UnityEngine;
using UnityEngine.Events;

public class Clock : MonoBehaviour
{
    public float time_to_add = 1.0f;
    public UnityEvent<float> onPickUp;

    private void OnTriggerEnter(Collider other)
    {
        onPickUp.Invoke(time_to_add);
        //Destroy(gameObject);
        gameObject.SetActive(false);
    }
}
