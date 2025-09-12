using UnityEngine;
using UnityEngine.UI;

public class WaveUI : MonoBehaviour
{
    [Header("UI References")]
    public Text waveText;
    public Text timerText;
    public Text spawningText;
    public Slider waveProgressSlider;

    private WaveSpawner waveSpawner;

    void Start()
    {
        waveSpawner = FindObjectOfType<WaveSpawner>();

        if (waveSpawner == null)
        {
            Debug.LogError("WaveSpawner not found!");
            enabled = false;
        }
    }

    void Update()
    {
        if (waveSpawner == null) return;

        // Обновляем текст волны
        waveText.text = $"Wave: {waveSpawner.GetCurrentWave()}/20";

        // Обновляем таймер
        if (waveSpawner.IsWaveActive())
        {
            float timeRemaining = waveSpawner.GetWaveTimeRemaining();
            timerText.text = $"Time: {timeRemaining:F1}s";
            waveProgressSlider.value = 1f - (timeRemaining / 60f);

            // Отображаем статус спавна
            spawningText.text = waveSpawner.IsSpawning() ? "Spawning: ON" : "Spawning: OFF";
            spawningText.color = waveSpawner.IsSpawning() ? Color.green : Color.red;
        }
        else
        {
            timerText.text = "Next wave preparing...";
            waveProgressSlider.value = 0f;
            spawningText.text = "Spawning: OFF";
            spawningText.color = Color.red;
        }
    }
}