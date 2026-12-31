using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class Timer : MonoBehaviour
{
    public float time_left = 10.0f;
    public UnityEvent onTimerEnd;

    private Text timer_text;

    private bool is_timer_playing = false;

    private void Start()
    {
        timer_text = GetComponentInChildren<Text>();
        formatText();
    }

    private void Update()
    {
        if (!is_timer_playing) { return; }

        time_left -= Time.deltaTime;

        if (time_left <= 0)
        {
            is_timer_playing = false;
            time_left = 0.0f;
            onTimerEnd.Invoke();
        }

        formatText();
    }

    private void formatText()
    {
        int minutes = Mathf.FloorToInt(time_left / 60);
        int seconds = Mathf.FloorToInt(time_left % 60);
        timer_text.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void setTimerPlaying(bool play)
    {
        is_timer_playing = play;
    }

    public void addTime(float time)
    {
        time_left += time;
    }
}
