using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ProjectileYingyanLaserBeam_2A : MonoBehaviour
{
    public LayerMask enemyLayerMask;

    private Vector2 direction;
    private float currentDamage;
    private float damageReduction;
    private float damageInterval;
    private float maxDuration;
    private float maxLength;
    private Transform orbTransform;
    private LineRenderer lineRenderer;
    //private List<GameObject> damagedEnemies = new List<GameObject>();
    private HashSet<GameObject> damagedEnemies = new HashSet<GameObject>();
    private float initialDamage;
    //private float timer;
    private float visualLaserLength=5f;
    private RaycastHit2D[] currentHits;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            lineRenderer.startColor = Color.red;
            lineRenderer.endColor = Color.yellow;
            lineRenderer.startWidth = 0.1f;
            lineRenderer.endWidth = 0.1f;
        }
    }

    public void Initialize(Vector2 dir, float dmg, float reduction, float interval, float duration, float length, Transform orb)
    {
        direction = dir;
        currentDamage = dmg;
        damageReduction = reduction;
        damageInterval = interval;
        maxDuration = duration;
        maxLength = length;
        orbTransform = orb;

        // Поворачиваем луч в направлении стрельбы
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        Destroy(gameObject, duration);
        StartCoroutine(DamageRoutine());
    }

    void Update()
    {
        UpdateLaserPosition();
        UpdateLaserVisual();
    }

    void UpdateLaserPosition()
    {
        if (orbTransform != null)
        {
            transform.position = orbTransform.position;
        }
    }

    void UpdateLaserVisual()
    {
        // Получаем все попадания на полную длину луча
        currentHits = Physics2D.RaycastAll(transform.position, direction, maxLength, enemyLayerMask);

        // Рассчитываем визуальную длину на основе текущего урона
        CalculateVisualLaserLength(currentHits);

        // Отрисовываем луч
        lineRenderer.SetPosition(0, transform.position);
        lineRenderer.SetPosition(1, transform.position + (Vector3)direction * visualLaserLength);

        // Обновляем эффекты
        //UpdateImpactEffect();
    }
    public void UpdateDirection(Vector2 newDirection)
    {
        direction = newDirection;
        // Поворачиваем луч в новом направлении
        float angle = Mathf.Atan2(newDirection.y, newDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    IEnumerator DamageRoutine()
    {
        while (true)
        {
            // Используем актуальные попадания из последнего Update
            if (currentHits != null)
            {
                DealContinuousDamage(currentHits);
            }
            yield return new WaitForSeconds(damageInterval);
        }
    }

    void DealContinuousDamage(RaycastHit2D[] hits)
    {
        float remainingDamage = currentDamage;

        // Сортируем попадания по расстоянию
        var sortedHits = hits.OrderBy(hit => hit.distance).ToArray();

        foreach (var hit in sortedHits)
        {
            if (hit.distance > visualLaserLength) break;

            if (hit.collider.CompareTag("Enemy"))
            {
                EnemyHealth enemy = hit.collider.GetComponent<EnemyHealth>();
                if (enemy != null)
                {
                    enemy.TakeDamage(remainingDamage);
                    //damagedEnemies.Add(hit.collider.gameObject);

                    remainingDamage *= (1 - damageReduction);
                    if (remainingDamage <= 0.1f) break;
                }
            }
        }

        // Обновляем текущий урон для визуала
        //currentDamage = remainingDamage;
    }

    void ReduceDamage()
    {
        currentDamage *= (1 - damageReduction);
        //if (currentDamage <= 0.1f)
        //{
        //    // Деактивируем луч если урон слишком низкий
        //    gameObject.SetActive(false);
        //    Destroy(gameObject);
        //}

        // Можно также изменить цвет луча в зависимости от урона
        //UpdateLaserColorBasedOnDamage();
    }

    void CalculateVisualLaserLength(RaycastHit2D[] hits)
    {
        float remainingDamage = currentDamage;
        visualLaserLength = maxLength;

        // Сортируем попадания по расстоянию
        var sortedHits = hits.OrderBy(hit => hit.distance).ToArray();

        foreach (RaycastHit2D hit in sortedHits)
        {
            if (hit.collider.CompareTag("Enemy"))
            {
                float distanceToEnemy = Vector2.Distance(transform.position, hit.point);

                // Если враг уже был поврежден, пропускаем его
                if (damagedEnemies.Contains(hit.collider.gameObject))
                    continue;

                if (remainingDamage <= 0.1f)
                {
                    visualLaserLength = distanceToEnemy;
                    break;
                }

                remainingDamage *= (1 - damageReduction);

                if (remainingDamage <= 0.1f)
                {
                    visualLaserLength = distanceToEnemy;
                    break;
                }
            }
        }
    }
    //void UpdateImpactEffect()
    //{
    //    // Находим первую точку попадания в пределах визуальной длины
    //    RaycastHit2D hit = FindFirstHitInVisualRange();

    //    if (hit.collider != null)
    //    {
    //        if (currentImpactEffect == null && impactEffect != null)
    //        {
    //            currentImpactEffect = Instantiate(impactEffect, hit.point, Quaternion.identity);
    //        }

    //        if (currentImpactEffect != null)
    //        {
    //            currentImpactEffect.transform.position = hit.point;
    //            float effectAngle = Mathf.Atan2(hit.normal.y, hit.normal.x) * Mathf.Rad2Deg;
    //            currentImpactEffect.transform.rotation = Quaternion.Euler(0, 0, effectAngle);
    //        }
    //    }
    //    else
    //    {
    //        if (currentImpactEffect != null)
    //        {
    //            Destroy(currentImpactEffect);
    //            currentImpactEffect = null;
    //        }
    //    }
    //}

    //void UpdateLaserColorBasedOnDamage()
    //{
    //    if (lineRenderer != null)
    //    {
    //        float damageRatio = currentDamage / initialDamage;
    //        Color laserColor = Color.Lerp(Color.gray, Color.red, damageRatio);
    //        lineRenderer.startColor = laserColor;
    //        lineRenderer.endColor = Color.Lerp(Color.white, Color.yellow, damageRatio);
    //    }
    //}
}
