using UnityEngine;
using TMPro;

public class TimerUI : MonoBehaviour
{
    public TextMeshProUGUI timerText;

    private float timeRemaining = 90f; // 🔥 1 минута 30 секунд
    private bool isRunning = true;

    void Start()
    {
        UpdateTimerText(timeRemaining);
    }

    void Update()
    {
        if (!isRunning) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            UpdateTimerText(timeRemaining);
        }
        else
        {
            timeRemaining = 0;
            isRunning = false;
            UpdateTimerText(timeRemaining);
            TimerFinished();
        }
    }

    void UpdateTimerText(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        
        if (time <= 10)
            timerText.color = Color.red;
    }

    void TimerFinished()
    {
        

        
    }
}