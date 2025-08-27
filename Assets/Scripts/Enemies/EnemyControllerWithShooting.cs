using UnityEngine;
using System.Collections;

public class AdvancedEnemyController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 3f;
    public float stoppingDistance = 5f; // Дистанция остановки (distance1)
    public float retreatDistance = 2f;  // Дистанция отступления (distance2)
    public float shootingDistance = 4f; // Дистанция стрельбы (distance3)

    [Header("Combat Settings")]
    public int health = 50;
    public int bulletCount = 3;         // Количество пуль в очереди
    public float timeBetweenShots = 0.3f;
    public float timeBetweenBursts = 2f;
    public float bulletSpread = 15f;    // Угол разброса пуль в градусах
    public GameObject enemyBulletPrefab;
    public Transform firePoint;

    private Transform playerTarget;
    private bool isRetreating = false; // для поворота
    private bool canShoot = true;
    //private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private EnemyCrowdingAvoidance crowdingAvoidance; //отталкивание

    private void Awake()
    {
       
        //spriteRenderer = GetComponent<SpriteRenderer>();
        //if (spriteRenderer != null)
        //{
        //    originalColor = spriteRenderer.color;
        //}
    }
    void Start()
    {
        crowdingAvoidance = GetComponent<EnemyCrowdingAvoidance>(); //отталкивание
        playerTarget = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (playerTarget == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, playerTarget.position);

        // Логика движения
        HandleMovement(distanceToPlayer);

        // Логика стрельбы
        if (distanceToPlayer <= shootingDistance && canShoot)
        {
            StartCoroutine(ShootBurst());
        }

        // Поворот в сторону игрока
        //HandleRotation();
    }

    void HandleMovement(float distance)
    {
        // Вычисляем базовое направление движения
        Vector2 baseDirection = (playerTarget.position - transform.position).normalized;
        Vector2 movement = Vector2.zero;

        if (distance > stoppingDistance)
        {
            // Двигаемся к игроку
            isRetreating = false;
            movement = baseDirection * moveSpeed * Time.deltaTime;
        }
        else if (distance < retreatDistance)
        {
            // Отступаем от игрока
            isRetreating = true;
            movement = -baseDirection * moveSpeed * Time.deltaTime;
        }
        else
        {
            // Стоим на месте
            isRetreating = false;
        }
        // Добавляем избегание скучивания, если компонент существует
        if (crowdingAvoidance != null)
        {
            Vector2 avoidanceVelocity = crowdingAvoidance.GetAvoidanceVelocity() * Time.deltaTime;
            movement += avoidanceVelocity;
        }

        // Применяем итоговое движение
        transform.position += (Vector3)movement;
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

    //public void TakeDamage(int damage)
    //{
    //    health -= damage;

    //    // Эффект получения урона
    //    if (spriteRenderer != null)
    //    {
    //        StartCoroutine(FlashDamage());
    //    }

    //    if (health <= 0)
    //    {
    //        Die();
    //    }
    //}

    //IEnumerator FlashDamage()
    //{
    //    spriteRenderer.color = Color.red;
    //    yield return new WaitForSeconds(0.1f);
    //    spriteRenderer.color = originalColor;
    //}

    //void Die()
    //{
    //    // Эффекты смерти, выпадение лута и т.д.
    //    Destroy(gameObject);
    //}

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