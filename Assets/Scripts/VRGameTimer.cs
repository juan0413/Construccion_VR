using UnityEngine;
using TMPro;
using System;

public class VRGameTimer : MonoBehaviour
{
    public static VRGameTimer Instance;

    public TextMeshProUGUI timerText;
    private float elapsedTime;
    private bool isRunning = true;

    void Awake()
    {
        // Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Update()
    {
        if (isRunning)
        {
            elapsedTime += Time.deltaTime;

            if (timerText != null)
            {
                TimeSpan timeSpan = TimeSpan.FromSeconds(elapsedTime);
                string formattedTime = string.Format("{0:00}:{1:00}:{2:00}",
                    timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);

                timerText.text = formattedTime;
            }
        }
    }

    // 🔹 No reseteamos el tiempo aquí para que se mantenga entre escenas
    public void StartTimer()
    {
        isRunning = true;
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void ResumeTimer()
    {
        isRunning = true;
    }

    public float GetElapsedTime()
    {
        return elapsedTime;
    }

    // Método para actualizar el TextMeshPro en nuevas escenas
    public void SetTimerText(TextMeshProUGUI newTimerText)
    {
        timerText = newTimerText;
    }
}
