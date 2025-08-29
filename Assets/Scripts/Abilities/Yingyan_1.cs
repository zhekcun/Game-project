using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Yingyan_1 : MonoBehaviour
{
    [Header("Orbital Settings")]
    public float orbitalRadius = 1.3f;        // Радиус орбиты
    public float orbitalSpeed = 50f;       // Скорость вращения
    public Vector2 orbitCenterOffset = new Vector2(0, 0.5f); // Смещение центра вращения

    [Header("Combat Settings")]
    public GameObject homingProjectilePrefab;  // Префаб самонаводящегося снаряда
    public Transform firePoint;                 // Точка выстрела
    public float attackRange = 10f;             // Дальность атаки
    public float fireRate = 1f;                 // Скорострельность

    private Transform player;
    private float angle;
    private float nextFireTime;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        // Автоматически создаем точку выстрела если не задана
        if (firePoint == null)
        {
            GameObject firePointObj = new GameObject("FirePoint");
            firePointObj.transform.SetParent(transform);
            firePointObj.transform.localPosition = Vector3.forward;
            firePoint = firePointObj.transform;
        }
    }

    void Update()
    {
        OrbitAroundPlayer();

        // Атакуем врагов по таймеру
        if (Time.time >= nextFireTime)
        {
            TryAttackEnemies();
            nextFireTime = Time.time + 1f / fireRate;
        }
    }

    void OrbitAroundPlayer()
    {
        if (player == null) return;

        // Вычисляем позицию на орбите в 2D пространстве
        angle += orbitalSpeed * Time.deltaTime;
        if (angle > 360f) angle -= 360f;

        float x = Mathf.Cos(angle * Mathf.Deg2Rad) * orbitalRadius;
        float y = Mathf.Sin(angle * Mathf.Deg2Rad) * orbitalRadius;

        // Добавляем смещение и устанавливаем позицию
        Vector3 targetPosition = player.position + new Vector3(x + orbitCenterOffset.x, y + orbitCenterOffset.y, 0);
        transform.position = targetPosition;

        // Поворачиваем спутник по направлению движения
        float lookAngle = Mathf.Atan2(y, x) * Mathf.Rad2Deg - 90f; // -90 для правильной ориентации
        transform.rotation = Quaternion.Euler(0, 0, lookAngle);
    }

    void TryAttackEnemies()
    {
        // Ищем ближайшего врага
        GameObject nearestEnemy = FindNearestEnemy();

        if (nearestEnemy != null)
        {
            FireHomingProjectile(nearestEnemy.transform);
        }
    }
    GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearestEnemy = null;
        float nearestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < attackRange && distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }    

    void FireHomingProjectile(Transform target)
    {
        if (homingProjectilePrefab == null || target == null) return;

        // Создаем снаряд
        GameObject projectile = Instantiate(
            homingProjectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        //// Настраиваем самонаведение
        //ProjectileYingyan_1 homingScript = projectile.GetComponent<ProjectileYingyan_1>();
        //if (homingScript != null)
        //{
        //    homingScript.SetTarget(target);
        //}

        // Добавляем визуальные эффекты
        CreateMuzzleEffect();
    }

    void CreateMuzzleEffect()
    {
        // Здесь можно добавить эффекты выстрела (частицы, свет, звук)
    }

    // Визуализация в редакторе
    void OnDrawGizmosSelected()
    {
        // Радиус атаки
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        // Орбита
        if (player != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(player.position, orbitalRadius);
        }
    }
}
