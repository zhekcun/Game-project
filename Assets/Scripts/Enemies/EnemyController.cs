using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;

    private Transform playerTarget;
    private EnemyCrowdingAvoidance crowdingAvoidance; //отталкивание

    [Header("Combat Settings")]
    public int damage = 10;

    private PlayerHealth playerHealth;

    void Start()
    {    
        // Находим игрока по тегу
        playerTarget = GameObject.FindGameObjectWithTag("Player").transform;        
        //
        playerHealth = playerTarget.GetComponent<PlayerHealth>();

        crowdingAvoidance = GetComponent<EnemyCrowdingAvoidance>(); //отталкивание
    }

    void Update()
    {
        // Вычисляем основное движение к игроку
        Vector2 directionToPlayer = (playerTarget.position - transform.position).normalized;
        Vector2 movement = directionToPlayer * moveSpeed * Time.deltaTime;

        // Добавляем избегание скучивания, если компонент существует
        if (crowdingAvoidance != null)
        {
            Vector2 avoidanceVelocity = crowdingAvoidance.GetAvoidanceVelocity() * Time.deltaTime;
            movement += avoidanceVelocity;
        }

        // Применяем итоговое движение
        transform.position += (Vector3)movement;

        // Поворот в сторону игрока (опционально)
        //HandleRotation();

        //if (playerTarget == null) return;
        //// Рассчитываем направление к игроку
        //Vector3 direction = playerTarget.position - transform.position;
        //direction.Normalize();

        //// Двигаем врага
        //transform.position += direction * moveSpeed * Time.deltaTime;

        // Поворот в сторону движения (опционально)
        //if (direction != Vector3.zero)
        //{
        //    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        //    transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        //}
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player") && playerHealth != null)
        {
            Attack();
        }
    }

    void HandleRotation()
    {
        if (playerTarget != null)
        {
            Vector2 direction = (playerTarget.position - transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }

    void Attack()
    {
        playerHealth.TakeDamage(damage);
        //Debug.Log("Enemy attacked player!");        
    }
}
