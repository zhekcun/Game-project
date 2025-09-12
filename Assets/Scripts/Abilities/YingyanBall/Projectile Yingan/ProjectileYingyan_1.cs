using UnityEngine;

public class ProjectileYingyan_1 : MonoBehaviour
{
    [Header("Phase 1: Initial Launch")]
    public float initialSpeed = 15f;        // Начальная скорость вылета
    public float decelerationRate = 5f;     // Скорость замедления
    public float minSpeedThreshold = 1f;    // Минимальная скорость перед переходом к фазе 2

    [Header("Phase 2: Homing")]
    public float accelerationRate = 8f;     // Скорость ускорения к цели
    public float maxHomingSpeed = 20f;      // Максимальная скорость самонаведения
    public float rotationSpeed = 200f;      // Скорость поворота к цели
    public float detectionRadius = 10f;     // Радиус обнаружения целей
    public float damage = 15f;                 // Урон снаряда

    [Header("References")]
    public Transform player;                // Ссылка на игрока

    private enum ProjectilePhase { Launching, Homing }
    private ProjectilePhase currentPhase = ProjectilePhase.Launching;

    private Transform target;               // Текущая цель
    private Rigidbody2D rb;
    private Vector2 launchDirection;        // Направление вылета
    private float currentSpeed;             // Текущая скорость
    private Vector2 movementDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Находим игрока, если не установлен вручную
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }
        
        // Определяем направление вылета (от игрока)
        if (player != null)
        {
            launchDirection = (transform.position - player.position).normalized;
        }
        else
        {
            // Если игрок не найден, летим вправо
            launchDirection = Vector2.right;
        }
        
        // Устанавливаем начальную скорость
        currentSpeed = initialSpeed;
        movementDirection = launchDirection;

        // Поворачиваем снаряд в направлении вылета
        float angle = Mathf.Atan2(launchDirection.y, launchDirection.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void FixedUpdate()
    {
        switch (currentPhase)
        {
            case ProjectilePhase.Launching:
                HandleLaunchPhase();
                break;
                
            case ProjectilePhase.Homing:
                HandleHomingPhase();
                break;
        }
        // Применяем движение 
        Vector2 newPosition = rb.position + movementDirection * currentSpeed * Time.fixedDeltaTime;
        rb.MovePosition(newPosition);
    }

    void HandleLaunchPhase()
    {
        // Замедляем снаряд
        currentSpeed -= decelerationRate * Time.fixedDeltaTime;

        // Обновляем скорость
        movementDirection = transform.up;

        // Проверяем переход ко второй фазе
        if (currentSpeed <= minSpeedThreshold)
        {
            currentPhase = ProjectilePhase.Homing;
            currentSpeed = 0f;
            FindNewTarget();
        }
    }

    void HandleHomingPhase()
    {
        // Если цель уничтожена, ищем новую
        if (target == null || !target.gameObject.activeInHierarchy)
        {
            FindNewTarget();
            
            // Если цель не найдена, продолжаем движение по прямой
            if (target == null)
            {
                movementDirection = transform.up;
                return;
            }
        }

        // Вычисляем направление к цели
        Vector2 directionToTarget = (target.position - transform.position).normalized;

        // Плавно поворачиваем снаряд к цели
        float targetAngle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);

        // Обновляем направление движения
        movementDirection = transform.up;

        // Ускоряемся к цели
        currentSpeed = Mathf.Min(currentSpeed + accelerationRate * Time.fixedDeltaTime, maxHomingSpeed);
    }

    void FindNewTarget()
    {
        // Ищем всех врагов в радиусе обнаружения
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, detectionRadius);
        float closestDistance = Mathf.Infinity;
        Transform closestEnemy = null;
        
        foreach (Collider2D enemy in enemies)
        {
            if (enemy.CompareTag("Enemy") && enemy.transform != target)
            {
                float distance = Vector2.Distance(transform.position, enemy.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestEnemy = enemy.transform;
                }
            }
        }
        
        // Устанавливаем новую цель
        target = closestEnemy;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // Наносим урон врагу
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
            
            // Уничтожаем снаряд
            Destroy(gameObject);
        }
    }

    // Визуализация радиуса обнаружения в редакторе
    void OnDrawGizmosSelected()
    {
        // Радиус обнаружения целей
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        
        // Текущая цель (если есть)
        if (target != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, target.position);
        }
    }
}
