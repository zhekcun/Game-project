using UnityEngine;
using UnityEngine.InputSystem;

public class ProjectileYingyan_1A : MonoBehaviour
{
    [Header("Phase 1: Initial Launch")]
    public float initialSpeed = 15f;
    public float decelerationRate = 5f;
    public float minSpeedThreshold = 1f;

    [Header("Phase 2: Mouse Direction")]
    public float accelerationRate = 8f;
    public float maxSpeed = 20f;
    public float damage = 15f;
    public float lifetime = 6f;
    private enum ProjectilePhase { Launching, ToMouse }
    private ProjectilePhase currentPhase = ProjectilePhase.Launching;

    private Rigidbody2D rb;
    private Vector2 movementDirection;
    private float currentSpeed;
    private float spreadAngle;
    private Vector2 mouseTargetPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, lifetime);
    }

    public void Initialize(Vector2 direction, float spread)
    {
        movementDirection = direction.normalized;
        currentSpeed = initialSpeed;
        spreadAngle = spread;

        // Поворачиваем снаряд в направлении вылета
        float angle = Mathf.Atan2(movementDirection.y, movementDirection.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void FixedUpdate()
    {
        switch (currentPhase)
        {
            case ProjectilePhase.Launching:
                HandleLaunchPhase();
                break;

            case ProjectilePhase.ToMouse:
                HandleMouseDirectionPhase();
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

        // Проверяем переход ко второй фазе
        if (currentSpeed <= minSpeedThreshold)
        {
            currentPhase = ProjectilePhase.ToMouse;
            currentSpeed = 0f;

            // Вычисляем позицию курсора мыши
            CalculateMouseTarget();

            // Вычисляем направление к курсору с учетом разброса
            Vector2 directionToMouse = (mouseTargetPosition - rb.position).normalized;

            // Добавляем случайный разброс
            float randomAngle = Random.Range(-spreadAngle, spreadAngle);
            directionToMouse = Quaternion.Euler(0, 0, randomAngle) * directionToMouse;

            movementDirection = directionToMouse;

            // Поворачиваем снаряд в новом направлении
            float angle = Mathf.Atan2(movementDirection.y, movementDirection.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }

    void HandleMouseDirectionPhase()
    {
        // Ускоряемся к цели
        currentSpeed = Mathf.Min(currentSpeed + accelerationRate * Time.fixedDeltaTime, maxSpeed);
    }

    void CalculateMouseTarget()
    {
        // Проверяем, что мышь доступна
        if (Mouse.current == null) return;

        // Получаем позицию мыши из новой системы ввода
        Vector2 mousePos = Mouse.current.position.ReadValue();

        // Преобразуем в мировые координаты
        Vector3 screenPos = new Vector3(mousePos.x, mousePos.y, -Camera.main.transform.position.z);
        mouseTargetPosition = Camera.main.ScreenToWorldPoint(screenPos);

        //// Получаем позицию курсора мыши в мировых координатах
        //Vector3 mousePos = Input.mousePosition;
        //mousePos.z = -Camera.main.transform.position.z;
        //mouseTargetPosition = Camera.main.ScreenToWorldPoint(mousePos);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }

    void OnDrawGizmosSelected()
    {
        // Визуализация направления движения
        Gizmos.color = currentPhase == ProjectilePhase.Launching ? Color.blue : Color.red;
        Gizmos.DrawLine(transform.position, transform.position + (Vector3)movementDirection * 1f);

        // Визуализация цели во второй фазе
        if (currentPhase == ProjectilePhase.ToMouse)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(mouseTargetPosition, 0.3f);
            Gizmos.DrawLine(transform.position, mouseTargetPosition);
        }
    }
}