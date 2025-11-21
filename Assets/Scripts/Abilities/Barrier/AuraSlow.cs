using UnityEngine;
using System.Collections;

public class AuraSlow : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float slowRadius = 5f;
    [SerializeField] private float slowMultiplier = 0.5f;
    [SerializeField] private LayerMask enemyLayer = 1 << 6;

    [SerializeField] private float checkInterval = 0.1f;

    private float checkTimer; 
    Collider2D[] enemies;


    private void Update()
    {
        bool shouldApplySlow = false;
        checkTimer -= Time.deltaTime;
        if (checkTimer <= 0f)
        {
            enemies = Physics2D.OverlapCircleAll(transform.position, slowRadius, enemyLayer);
            checkTimer = checkInterval;
            shouldApplySlow = true;
        }

        foreach (Collider2D enemyCollider in enemies)
        {
            if (enemyCollider != null && enemyCollider.CompareTag("Enemy"))
            {
                BaseEnemy enemy = enemyCollider.GetComponent<BaseEnemy>();
                if (enemy != null)
                {
                    // Постоянно обновляем замедление пока враг в радиусе
                    if (shouldApplySlow)
                        enemy.ApplySlow(slowMultiplier, checkInterval);
                }
            }
        }
    }
}
