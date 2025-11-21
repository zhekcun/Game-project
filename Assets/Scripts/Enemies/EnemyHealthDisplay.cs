using UnityEngine;
using TMPro;
using System.Collections;

public class EnemyHealthDisplay : MonoBehaviour
{
    public EnemyHealth enemyHealth; // Ссылка на компонент здоровья
    public TextMeshPro healthText; // Компонент TextMeshPro
    public Vector3 offset = new Vector3(0, 1f, 0); // Смещение над головой

    private BaseEnemy baseEnemy;

    void Start()
    {
        // Автопоиск компонентов если не заданы в инспекторе
        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();
        if (baseEnemy == null)
            baseEnemy = GetComponent<BaseEnemy>();

        if (healthText == null)
            healthText = GetComponentInChildren<TextMeshPro>();

        
        UpdateHealthDisplay();
    }

    void Update()
    {
        if (!healthText.gameObject.activeSelf)
        {
            healthText.gameObject.SetActive(true);
        }
        // Обновляем позицию текста
        healthText.transform.position = transform.position + offset;

        // Постоянно обновляем значение здоровья
        UpdateHealthDisplay();
    }

    void UpdateHealthDisplay()
    {
        healthText.text = enemyHealth.GetHealth().ToString("F2") + "  " + baseEnemy.GetmoveSpeed().ToString("F2");

        // Опционально: скрываем текст при смерти
        if (enemyHealth.GetHealth() <= 0)
        {
            healthText.gameObject.SetActive(false);
        }
    }
}