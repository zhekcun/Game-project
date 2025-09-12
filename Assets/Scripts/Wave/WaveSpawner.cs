using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class WaveSpawner : MonoBehaviour
{
    [Header("Wave Settings")]
    public EnemyWaveSettings[] waveSettings; // Настройки для 20 волн
    public float waveDuration = 60f; // Длительность волны в секундах
    public float timeBetweenWaves = 0f; // Перерыв между волнами

    [Header("Spawn Settings")]
    public float spawnRadius = 15f; // Радиус спавна вокруг игрока

    private Transform player;
    private int currentWave = 0;
    private float waveTimer = 0f;
    private float spawnTimer = 0f;
    private float currentWeight = 0f;
    private bool isWaveActive = false;
    private bool isSpawning = true;

    private List<GameObject> activeEnemies = new List<GameObject>();

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        StartCoroutine(WaveManager());
    }

    IEnumerator WaveManager()
    {
        // Ждем начала первой волны
        yield return new WaitForSeconds(2f);

        for (currentWave = 0; currentWave < waveSettings.Length; currentWave++)
        {
            Debug.Log($"Starting Wave {currentWave + 1}");

            // Сбрасываем таймеры для новой волны
            waveTimer = 0f;
            spawnTimer = 0f;
            //currentWeight = 0f;
            isWaveActive = true;
            isSpawning = true;

            // Запускаем волну
            StartCoroutine(WaveRoutine());

            // Ждем завершения волны
            yield return new WaitForSeconds(waveDuration);

            isWaveActive = false;
            Debug.Log($"Wave {currentWave + 1} completed");

            // Ждем перед следующей волной, если это не последняя волна
            if (currentWave < waveSettings.Length - 1)
            {
                yield return new WaitForSeconds(timeBetweenWaves);
            }
        }

        Debug.Log("All waves completed!");
    }

    IEnumerator WaveRoutine()
    {
        currentWeight = waveSettings[currentWave].startingWeight;
        while (isWaveActive)
        {
            waveTimer += Time.deltaTime;

            // Увеличиваем вес спавна со временем
            if (waveTimer < waveSettings[currentWave].stopSpawnAtSecond)
            {
                currentWeight += waveSettings[currentWave].weightIncreasePerSecond * Time.deltaTime;
            }
            else if (isSpawning)
            {
                isSpawning = false;
                Debug.Log($"Spawning stopped at {waveTimer:F1}s for wave {currentWave + 1}");
            }

            // Спавним врагов
            if (isSpawning)
            {
                spawnTimer += Time.deltaTime;

                if (spawnTimer >= waveSettings[currentWave].spawnInterval)
                {
                    SpawnEnemy();
                    spawnTimer = 0f;
                }
            }

            yield return null;
        }
    }

    void SpawnEnemy()
    {
        if (waveSettings[currentWave].enemySpawnChances.Length == 0) return;

        // Выбираем врага на основе весов
        GameObject enemyToSpawn = SelectEnemyByWeight();

        if (enemyToSpawn == null) return;

        // Получаем позицию для спавна
        Vector2 spawnPosition = GetSpawnPosition();

        // Спавним врага
        GameObject newEnemy = Instantiate(enemyToSpawn, spawnPosition, Quaternion.identity);
        activeEnemies.Add(newEnemy);

        // Настраиваем врага, если нужно
        //SetupEnemy(newEnemy);
    }

    GameObject SelectEnemyByWeight()
    {
        // Создаем список доступных врагов
        List<GameObject> availableEnemies = new List<GameObject>();
        List<float> enemyWeights = new List<float>();

        foreach (EnemySpawnChance enemyChance in waveSettings[currentWave].enemySpawnChances)
        {
            // Вычисляем количество врагов, которое можно заспавнить
            float enemyCount = currentWeight / enemyChance.baseWeight;

            // Если можем заспавнить хотя бы одного врага, добавляем его в список
            if (enemyCount >= 1f)
            {
                availableEnemies.Add(enemyChance.enemyPrefab);
                enemyWeights.Add(enemyCount);
            }
        }

        // Если нет доступных врагов, возвращаем null
        if (availableEnemies.Count == 0) return null;

        // Выбираем врага на основе весов
        float totalWeight = 0f;
        foreach (float weight in enemyWeights)
        {
            totalWeight += weight;
        }

        float randomValue = Random.Range(0f, totalWeight);
        float weightSum = 0f;

        for (int i = 0; i < availableEnemies.Count; i++)
        {
            weightSum += enemyWeights[i];
            if (randomValue <= weightSum)
            {
                return availableEnemies[i];
            }
        }

        return availableEnemies[availableEnemies.Count - 1];
    }

    Vector2 GetSpawnPosition()
    {
        // Генерируем случайный угол для равномерного распределения по окружности
        float randomAngle = Random.Range(0f, 360f);
        Vector2 spawnDirection = new Vector2(
            Mathf.Cos(randomAngle * Mathf.Deg2Rad),
            Mathf.Sin(randomAngle * Mathf.Deg2Rad)
        );

        // Вычисляем позицию спавна
        return (Vector2)player.position + spawnDirection * spawnRadius;
    }

    void SetupEnemy(GameObject enemy)
    {
        // Здесь можно добавить настройку врага в зависимости от волны
        // Например, увеличение здоровья или урона с каждой волной

        EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            // Увеличиваем здоровье врага в зависимости от волны
            float healthMultiplier = 1f + (currentWave * 0.1f);
            enemyHealth.maxHealth = Mathf.RoundToInt(enemyHealth.maxHealth * healthMultiplier);
        }
    }

    void Update()
    {
        // Очищаем список от уничтоженных врагов
        activeEnemies.RemoveAll(enemy => enemy == null);
    }

    // Методы для получения информации о текущей волне
    public int GetCurrentWave()
    {
        return currentWave + 1;
    }

    public float GetWaveTimeRemaining()
    {
        return waveDuration - waveTimer;
    }

    public bool IsWaveActive()
    {
        return isWaveActive;
    }

    public bool IsSpawning()
    {
        return isSpawning;
    }
}