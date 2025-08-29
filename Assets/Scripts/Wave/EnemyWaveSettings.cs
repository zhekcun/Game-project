using UnityEngine;
using System;

[Serializable]
public class EnemyWaveSettings
{
    public int waveNumber; // Номер волны (1-20)
    public float spawnInterval; // Интервал между спавном врагов
    public EnemySpawnChance[] enemySpawnChances; // Список врагов и их весов
    public float startingWeight;// Начальный вес волны
    public float weightIncreasePerSecond; // Увеличение веса каждую секунду
    public float stopSpawnAtSecond; // Секунда, после которой спавн прекращается
}

[Serializable]
public class EnemySpawnChance
{
    public GameObject enemyPrefab;
    public float baseWeight; // Базовый вес врага
}