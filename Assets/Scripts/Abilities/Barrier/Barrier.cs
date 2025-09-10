using UnityEngine;
using System.Collections;

public class Barrier : MonoBehaviour
{
    [Header("Base")]
    [SerializeField] private float repulsionRadius = 5f;
    [SerializeField] private float repulsionForce = 10f;    
    [SerializeField] private float activationInterval = 3f;
    [SerializeField] private float repulsionDuration = 0.5f;
    [SerializeField] private AnimationCurve forceCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);
    [SerializeField] private LayerMask enemyLayerMask;

    [Header("Damage")]
    [SerializeField] private bool enableDamage = true;
    [SerializeField] private float damageAmount = 10f;

    [Header("Viseal")]
    [SerializeField] private GameObject repulsionEffectPrefab;
    [SerializeField] private AudioClip repulsionSound;

    private float timer = 0f;
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        timer = activationInterval; // Активируем сразу при старте
    }

    private void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            ActivateRepulsion();
            timer = activationInterval;
        }
    }

    private void ActivateRepulsion()
    {
        // Находим всех врагов в радиусе
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, repulsionRadius, enemyLayerMask);

        foreach (var collider in hitColliders)
        {
            if (collider.CompareTag("Enemy"))
            {
                ApplyEnemyRepulsion(collider.gameObject);

                if (enableDamage)
                {
                    DamageEnemy(collider.gameObject);
                }
            }
        }

        // Визуальные эффекты
        PlayVisualEffects();
        PlaySound();
    }

    private void ApplyEnemyRepulsion(GameObject enemy)
    {
        EnemyController enemyController = enemy.GetComponent<EnemyController>();
        if (enemyController != null)
        {
            Vector2 direction = (enemy.transform.position - transform.position).normalized;
            // Добавляем немного случайности для естественности
            direction = Quaternion.Euler(0, 0, Random.Range(-20f, 20f)) * direction;

            enemyController.ApplyRepulsion(direction, repulsionForce, repulsionDuration);
        }
    }
    private IEnumerator RepelEnemyOverTime(GameObject enemy)
    {
        Vector2 startPosition = enemy.transform.position;
        Vector2 direction = (enemy.transform.position - transform.position).normalized;

        // Добавляем немного случайности для естественности
        float randomAngle = Random.Range(-15f, 15f);
        direction = Quaternion.Euler(0, 0, randomAngle) * direction;

        float elapsedTime = 0f;
        Rigidbody2D enemyRb = enemy.GetComponent<Rigidbody2D>();

        while (elapsedTime < repulsionDuration)
        {
            if (enemy == null) yield break;

            elapsedTime += Time.deltaTime;
            float t = elapsedTime / repulsionDuration;
            float curveValue = forceCurve.Evaluate(t);

            // Вычисляем целевое положение
            Vector2 targetPosition = startPosition + direction * repulsionForce * curveValue;

            if (enemyRb != null)
            {
                // Для kinematic Rigidbody используем MovePosition
                enemyRb.MovePosition(targetPosition);
            }
            else
            {
                // На всякий случай, если Rigidbody отсутствует
                enemy.transform.position = targetPosition;
            }

            yield return null;
        }
    }

    private void DamageEnemy(GameObject enemy)
    {
        EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damageAmount);
        }
    }

    private void PlayVisualEffects()
    {
        if (repulsionEffectPrefab != null)
        {
            GameObject effect = Instantiate(repulsionEffectPrefab, transform.position, Quaternion.identity);
            effect.transform.localScale = Vector3.one * repulsionRadius * 2f;
            Destroy(effect, 2f);
        }
    }

    private void PlaySound()
    {
        if (repulsionSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(repulsionSound);
        }
    }

    // Визуализация радиуса в редакторе
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, repulsionRadius);
    }

    // Методы для изменения параметров во время игры
    public void SetRepulsionRadius(float newRadius)
    {
        repulsionRadius = newRadius;
    }

    public void SetRepulsionForce(float newForce)
    {
        repulsionForce = newForce;
    }

    public void SetDamageAmount(float newDamage)
    {
        damageAmount = newDamage;
    }

    public void SetActivationInterval(float newInterval)
    {
        activationInterval = newInterval;
    }

    public void ToggleDamage(bool isEnabled)
    {
        enableDamage = isEnabled;
    }
}
