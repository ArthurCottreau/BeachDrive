using UnityEngine;
using UnityEngine.Events;

public class CountDown : MonoBehaviour
{
    public UnityEvent onAnimationFinished;

    public void callAnimation()
    {
        onAnimationFinished.Invoke();
    }
}
