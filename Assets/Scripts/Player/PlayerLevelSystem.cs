using Assets.Scripts.Cards;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerLevelSystem : MonoBehaviour
{
    [Header("Level Settings")]
    public int currentLevel = 1;
    public int currentExperience = 0;
    public int[] experienceToNextLevel; // Массив опыта для каждого уровня

    [Header("UI References")]
    public Slider experienceSlider;
    public Text levelText;
    public Text experienceText;

    [Header("LevelUp Settings")]
    public GameObject levelUpCanvas;
    public LevelUpUI levelUpUI;

    void Start()
    {
        // Инициализируем массив опыта, если он не задан
        if (experienceToNextLevel == null || experienceToNextLevel.Length == 0)
        {
            InitializeExperienceTable(20); // Создаем таблицу для 20 уровней
        }

        UpdateUI();
    }

    void InitializeExperienceTable(int maxLevel)
    {
        experienceToNextLevel = new int[maxLevel];

        // Формула для расчета необходимого опыта (можно настроить)
        for (int i = 0; i < maxLevel; i++)
        {
            experienceToNextLevel[i] = (i + 1) * 100; // 100, 200, 300...
        }
    }

    public void AddExperience(int amount)
    {
        currentExperience += amount;
        CheckLevelUp();
        UpdateUI();
        Debug.Log($"Add Exp! Now Exp {currentExperience}");
    }

    void CheckLevelUp()
    {
        if (currentLevel - 1 < experienceToNextLevel.Length &&
            currentExperience >= experienceToNextLevel[currentLevel - 1])
        {
            LevelUp();
        }
    }

    void LevelUp()
    {
        // Вычитаем опыт, необходимый для текущего уровня
        currentExperience -= experienceToNextLevel[currentLevel - 1];

        // Повышаем уровень
        currentLevel++;        

        // Показываем сообщение о новом уровне
        Debug.Log($"Level Up! Now level {currentLevel}");

        //SceneManager.LoadScene("LevelUpUI", LoadSceneMode.Additive);

        levelUpCanvas.SetActive(true);

        List<UpgradeCard> allAvailable = levelUpUI.GetAllAvailableCards();
        List<UpgradeCard> randomCards = levelUpUI.GetRandomCards(3, allAvailable);
        levelUpUI.ShowCards(randomCards);
        GameManager.Instance.PauseGame();

        // Проверяем, не нужно ли снова повысить уровень
        CheckLevelUp();

        UpdateUI();
    }

    void UpdateUI()
    {
        if (experienceSlider != null)
        {
            if (currentLevel - 1 < experienceToNextLevel.Length)
            {
                experienceSlider.maxValue = experienceToNextLevel[currentLevel - 1];
                experienceSlider.value = currentExperience;
            }
            else
            {
                // Максимальный уровень достигнут
                experienceSlider.maxValue = 1;
                experienceSlider.value = 1;
            }
        }

        if (levelText != null)
        {
            levelText.text = $"Level: {currentLevel}";
        }

        if (experienceText != null)
        {
            if (currentLevel - 1 < experienceToNextLevel.Length)
            {
                experienceText.text = $"{currentExperience}/{experienceToNextLevel[currentLevel - 1]}";
            }
            else
            {
                experienceText.text = "MAX LEVEL";
            }
        }
    }

    // Метод для получения текущего уровня (для других скриптов)
    public int GetCurrentLevel()
    {
        return currentLevel;
    }

    // Метод для получения текущего опыта (для других скриптов)
    public int GetCurrentExperience()
    {
        return currentExperience;
    }

    // Метод для получения опыта до следующего уровня (для других скриптов)
    public int GetExperienceToNextLevel()
    {
        if (currentLevel - 1 < experienceToNextLevel.Length)
        {
            return experienceToNextLevel[currentLevel - 1];
        }
        return 0;
    }

    // Метод для сброса прогресса (для тестирования)
    public void ResetProgress()
    {
        currentLevel = 1;
        currentExperience = 0;
        UpdateUI();
    }
}