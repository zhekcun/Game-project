using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public float invincibilityDuration = 1.5f;
    public float flashSpeed = 0.1f;
    public Color flashColor = new Color(1f, 0f, 0f, 0.5f);

    private bool barrierBlockDamage = false;
    private int currentHealth;
    private bool isInvincible = false;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private bool reimuBarrier = false;
    private GameObject player;

    private void Awake()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible) return;

        if (reimuBarrier)
        {
            reimuBarrier = false;
            ReimuBarrierBlockDamage reimuBarrierBlockDamage = player.GetComponentInChildren<ReimuBarrierBlockDamage>();
            reimuBarrierBlockDamage.ReimuBarrierDeactivated();
            StartCoroutine(BecomeInvincible());
            return;
        }

        currentHealth -= damage;
        Debug.Log($"Player took {damage} damage. Health: {currentHealth}/{maxHealth}");

        // Включаем неуязвимость
        StartCoroutine(BecomeInvincible());

        // Проверяем смерть
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private IEnumerator BecomeInvincible()
    {
        isInvincible = true;
        float invincibleTimer = 0f;
        bool isFlashing = false;

        // Мигание спрайта во время неуязвимости
        while (invincibleTimer < invincibilityDuration)
        {
            invincibleTimer += Time.deltaTime;

            // Мигание
            if (spriteRenderer != null)
            {
                // Вычисляем shouldFlash на основе времени
                bool shouldFlash = Mathf.FloorToInt(invincibleTimer * (1f / flashSpeed)) % 2 == 0;
                spriteRenderer.color = shouldFlash ? flashColor : originalColor;
            }

            yield return null; // Ждём следующий кадр
        }

        // Восстанавливаем оригинальный цвет
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }

        isInvincible = false;
    }

    private void Die()
    {
        Debug.Log("Player died!");
        // Здесь можно добавить:
        // - Эффект смерти
        // - Перезагрузку уровня
        // - Меню Game Over
        gameObject.SetActive(false);
    }

    public void ReimuBarrierActivate() 
    {
        reimuBarrier = true;
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        Debug.Log($"Player healed. Health: {currentHealth}/{maxHealth}");
    }

    // Для отображения здоровья в UI
    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public float GetHealthPercentage()
    {
        return (float)currentHealth / maxHealth;
    }
}