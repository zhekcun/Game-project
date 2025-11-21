using System.Collections;
using UnityEngine;

public class Tornado : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float lifetime = 4f;

    [SerializeField] private float damagePerTick = 1f;
    [SerializeField] private float damageInterval = 0.2f;
    [SerializeField] private float Radius = 5f;
    [SerializeField] private float slowMultiplier = 0.5f;
    [SerializeField] private float checkInterval = 0.1f;
    [SerializeField] private LayerMask enemyLayer = 1 << 6;

    private float damageTimer;
    private float checkTimer;
    Collider2D[] enemies;

    public float GetLifeTime()
    {
        return lifetime;
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }
    private void Update()
    {
        bool shouldApplySlow = false;
        checkTimer -= Time.deltaTime;
        if (checkTimer <= 0f)
        {
            enemies = Physics2D.OverlapCircleAll(transform.position, Radius, enemyLayer);
            checkTimer = checkInterval;
            shouldApplySlow = true;
        }

        damageTimer -= Time.deltaTime;
        bool shouldApplyDamage = damageTimer <= 0f;        

        foreach (Collider2D enemyCollider in enemies)
        {
            if (enemyCollider!=null && enemyCollider.CompareTag("Enemy"))
            {
                BaseEnemy enemy = enemyCollider.GetComponent<BaseEnemy>();
                EnemyHealth enemyHealth = enemyCollider.GetComponent<EnemyHealth>();
                if (enemy != null)
                {
                    // Постоянно обновляем замедление пока враг в радиусе
                    if (shouldApplySlow)
                    {
                        enemy.ApplySlow(slowMultiplier, checkInterval);
                    }

                    // Наносим урон по таймеру
                    if (shouldApplyDamage && enemyHealth != null)
                    {
                        enemyHealth.TakeDamage(damagePerTick);
                    }
                }                
            }
        }
        // Сбрасываем таймер если пришло время наносить урон
        if (shouldApplyDamage)
        {
            damageTimer = damageInterval;
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        // Только контур круга когда объект выделен
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, Radius);
    }
#endif
}
