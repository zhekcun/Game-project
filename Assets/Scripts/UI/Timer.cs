using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Timer : MonoBehaviour
{
    [Header("Timer Settings")]
    public bool startOnAwake = true;

    [Header("UI References")]
    public Text timerText;

    private float elapsedTime = 0f;
    private bool isRunning = false;
    private Coroutine timerCoroutine;

    void Start()
    {
        // Автоматически находим текстовый компонент, если не установлен
        if (timerText == null)
        {
            timerText = GetComponent<Text>();
            if (timerText == null)
            {
                Debug.LogError("Timer: No Text component found!");
                return;
            }
        }

        // Устанавливаем начальное значение
        UpdateTimerText(0);

        // Запускаем таймер
        if (startOnAwake)
        {
            StartTimer();
        }
    }

    public void StartTimer()
    {
        if (isRunning) return;

        isRunning = true;
        timerCoroutine = StartCoroutine(TimerRoutine());
    }

    public void StopTimer()
    {
        if (!isRunning) return;

        isRunning = false;
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }
    }

    public void ResetTimer()
    {
        elapsedTime = 0f;
        UpdateTimerText(elapsedTime);
    }

    public void RestartTimer()
    {
        ResetTimer();
        StartTimer();
    }
    public void PauseTimer()
    {
        isRunning = false;
    }

    public void ResumeTimer()
    {
        if (elapsedTime > 0)
        {
            isRunning = true;
            timerCoroutine = StartCoroutine(TimerRoutine());
        }
    }

    private IEnumerator TimerRoutine()
    {
        while (isRunning)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerText(elapsedTime);
            yield return null;
        }
    }

    private void UpdateTimerText(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);

        // Форматируем строку с ведущими нулями
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // Для доступа к времени из других скриптов
    public float GetCurrentTime()
    {
        return elapsedTime;
    }

    public string GetCurrentTimeFormatted()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void OnDestroy()
    {
        // Останавливаем корутину при уничтожении объекта
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
        }
    }
}