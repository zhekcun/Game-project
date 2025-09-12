using UnityEngine;
using System.Collections;

public class AuraSlow : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float slowRadius = 5f;
    [SerializeField] private float slowMultiplier = 0.5f;
    [SerializeField] private LayerMask enemyLayer = 1 << 6;

    private void Update()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, slowRadius, enemyLayer);

        foreach (Collider2D enemyCollider in enemies)
        {
            if (enemyCollider.CompareTag("Enemy"))
            {
                BaseEnemy enemy = enemyCollider.GetComponent<BaseEnemy>();
                if (enemy != null)
                {
                    // Постоянно обновляем замедление пока враг в радиусе
                    enemy.ApplySlow(slowMultiplier, 0.2f);
                }
            }
        }
    }
}
