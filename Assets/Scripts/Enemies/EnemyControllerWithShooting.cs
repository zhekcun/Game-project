using UnityEngine;
using System.Collections;

public class AdvancedEnemyController : BaseEnemy
{
    [Header("Movement Settings")]
    public float stoppingDistance = 5f; // Дистанция остановки (distance1)
    public float retreatDistance = 2f;  // Дистанция отступления (distance2)
    public float shootingDistance = 4f; // Дистанция стрельбы (distance3)

    [Header("Combat Settings")]
    public int bulletCount = 3;         // Количество пуль в очереди
    public float timeBetweenShots = 0.3f;
    public float timeBetweenBursts = 2f;
    public float bulletSpread = 15f;    // Угол разброса пуль в градусах
    public GameObject enemyBulletPrefab;
    public Transform firePoint;
    
    private bool isRetreating = false; // для поворота
    private bool canShoot = true;
    //private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private EnemyCrowdingAvoidance crowdingAvoidance; //отталкивание
    
    void Start()
    {
        crowdingAvoidance = GetComponent<EnemyCrowdingAvoidance>(); //отталкивание        
    }

    protected override void AdditionalUpdateLogic()
    {
        if (playerTarget == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, playerTarget.position);
        // Логика стрельбы
        if (distanceToPlayer <= shootingDistance && canShoot)
        {
            StartCoroutine(ShootBurst());
        }
        // Поворот в сторону игрока
        //HandleRotation();
    }

    protected override void CalculateMovement()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, playerTarget.position);
        // Вычисляем базовое направление движения
        Vector2 baseDirection = (playerTarget.position - transform.position).normalized;
        Vector2 movement = Vector2.zero;

        if (distanceToPlayer > stoppingDistance)
        {
            // Двигаемся к игроку
            isRetreating = false;
            movement = baseDirection * moveSpeed * Time.fixedDeltaTime;
        }
        else if (distanceToPlayer < retreatDistance)
        {
            // Отступаем от игрока
            isRetreating = true;
            movement = -baseDirection * moveSpeed * Time.fixedDeltaTime;
        }
        else
        {
            // Стоим на месте
            isRetreating = false;
        }
        // Добавляем избегание скучивания, если компонент существует
        if (crowdingAvoidance != null)
        {
            Vector2 avoidanceVelocity = crowdingAvoidance.GetAvoidanceVelocity() * Time.fixedDeltaTime;
            movement += avoidanceVelocity;
        }

        // итоговое движение
        movementVelocity = movement;
    }

    void HandleRotation()
    {
        if (playerTarget != null)
        {
            Vector2 direction = (playerTarget.position - transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            // Если отступаем, разворачиваемся спиной к игроку
            if (isRetreating)
            {
                angle += 180f;
            }

            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }

    IEnumerator ShootBurst()
    {
        canShoot = false;

        // Стреляем очередью пуль
        for (int i = 0; i < bulletCount; i++)
        {
            Shoot();
            yield return new WaitForSeconds(timeBetweenShots);
        }

        // Ждем перед следующей очередью
        yield return new WaitForSeconds(timeBetweenBursts);
        canShoot = true;
    }

    void Shoot()
    {
        if (enemyBulletPrefab == null || firePoint == null) return;

        // Создаем пулю
        GameObject bullet = Instantiate(enemyBulletPrefab, firePoint.position, Quaternion.identity);
        EnemyProjectile projectile = bullet.GetComponent<EnemyProjectile>();

        if (projectile != null)
        {
            // Вычисляем направление к игроку со случайным разбросом
            Vector2 directionToPlayer = (playerTarget.position - firePoint.position).normalized;
            float spread = Random.Range(-bulletSpread, bulletSpread);
            Vector2 spreadDirection = Quaternion.Euler(0, 0, spread) * directionToPlayer;

            projectile.SetDirection(spreadDirection);
        }
    }

    // Визуализация дистанций в редакторе
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stoppingDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, retreatDistance);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, shootingDistance);
    }
}