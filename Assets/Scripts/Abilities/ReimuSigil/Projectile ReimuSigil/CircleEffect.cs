using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircleEffect : MonoBehaviour
{
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float falloffRadius = 0.8f;

    //[SerializeField] private float stayDuration = 0.2f; // Время после достижения макс. радиуса

    private float currentRadius;
    private float maxRadius;
    private float damage;
    private float growthSpeed = 5f; // Скорость роста
    private float falloff;
    private HashSet<EnemyHealth> damagedEnemies = new HashSet<EnemyHealth>();
    private SpriteRenderer spriteRenderer;

   

    public void Initialize(int baseDamage, float radius, float damageFalloff, float growthSpeed)
    {
        damage = baseDamage;
        maxRadius = radius;
        falloff = damageFalloff;
        this.growthSpeed = growthSpeed;
        spriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(ExpandCircle());
    }

    private IEnumerator ExpandCircle()
    {
        // Фаза роста
        while (currentRadius < maxRadius)
        {
            currentRadius += growthSpeed * Time.deltaTime;
            currentRadius = Mathf.Min(currentRadius, maxRadius);

            transform.localScale = Vector3.one * currentRadius * 2;
            DamageEnemiesInRadius();
            UpdateVisuals();

            yield return null;
        }

        // Фаза задержки (опционально)
        //yield return new WaitForSeconds(stayDuration);

        Destroy(gameObject);
    }

    private void DamageEnemiesInRadius()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, currentRadius * falloffRadius, enemyLayer);

        foreach (Collider2D enemy in enemies)
        {
            EnemyHealth enemyComponent = enemy.GetComponent<EnemyHealth>();
            if (enemyComponent != null && !damagedEnemies.Contains(enemyComponent))
            {
                float distance = Vector2.Distance(transform.position, enemy.transform.position);
                float finalDamage = CalculateDamage(distance);

                enemyComponent.TakeDamage(finalDamage);
                damagedEnemies.Add(enemyComponent);
            }
        }
    }

    private float CalculateDamage(float distance)
    {
        float damageMultiplier = 1f - Mathf.Clamp01(distance / maxRadius) * falloff;
        return Mathf.Round(damage * damageMultiplier);
        //return Mathf.RoundToInt(damage * damageMultiplier);
    }

    private void UpdateVisuals()
    {
        Color color = spriteRenderer.color;
        color.a = 1f - (currentRadius / (maxRadius)); 
        spriteRenderer.color = color;
    }
}