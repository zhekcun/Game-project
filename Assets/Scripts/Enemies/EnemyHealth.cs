using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 30;
    public GameObject deathEffect;

    [Header("Experience Settings")]
    public GameObject experienceOrbPrefab; // Префаб объекта опыта
    public int minOrbs = 1; // Минимальное количество сфер опыта
    public int maxOrbs = 1; // Максимальное количество сфер опыта
    public int experiencePerOrb = 10; // Опыт за одну сферу

    private float currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    public float GetHealth()
    { 
        return currentHealth;
    }

    void Die()
    {
        // Эффект смерти
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }
        // Создаем объекты опыта
        SpawnExperienceOrbs();
        Destroy(gameObject);
    }

    void SpawnExperienceOrbs()
    {
        if (experienceOrbPrefab == null) return;

        // Определяем случайное количество сфер опыта
        int orbCount = Random.Range(minOrbs, maxOrbs + 1);

        for (int i = 0; i < orbCount; i++)
        {
            // Создаем сферу опыта
            GameObject orb = Instantiate(experienceOrbPrefab, transform.position, Quaternion.identity);

            // Добавляем небольшой разброс позиции
            Vector2 randomOffset = Random.insideUnitCircle * 0.5f;
            orb.transform.position += (Vector3)randomOffset;

            // Настраиваем значение опыта
            ExperienceOrb experienceOrb = orb.GetComponent<ExperienceOrb>();
            if (experienceOrb != null)
            {
                experienceOrb.experienceValue = experiencePerOrb;
            }
        }
    }
}
