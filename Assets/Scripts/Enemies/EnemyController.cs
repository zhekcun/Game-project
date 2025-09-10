using UnityEngine;
using System.Collections;
public class EnemyController : BaseEnemy
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;

    private Transform playerTarget;
    private EnemyCrowdingAvoidance crowdingAvoidance; //отталкивание

    [Header("Combat Settings")]
    public int damage = 10;

    private PlayerHealth playerHealth;
    private Rigidbody2D rb;
    private Vector2 movementVelocity;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        // Находим игрока по тегу
        playerTarget = GameObject.FindGameObjectWithTag("Player").transform;        
        //
        playerHealth = playerTarget.GetComponent<PlayerHealth>();

        crowdingAvoidance = GetComponent<EnemyCrowdingAvoidance>(); //отталкивание
    }

    void Update()
    {
        CalculateMovement();
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + movementVelocity);
    }
    private void CalculateMovement()
    {
        if (playerTarget == null) return;

        // Вычисляем основное движение к игроку
        Vector2 directionToPlayer = (playerTarget.position - transform.position).normalized;
        Vector2 movement = directionToPlayer * moveSpeed * Time.fixedDeltaTime;

        // Добавляем избегание скручивания, если компонент существует
        if (crowdingAvoidance != null)
        {
            Vector2 avoidanceVelocity = crowdingAvoidance.GetAvoidanceVelocity() * Time.fixedDeltaTime;
            movement += avoidanceVelocity;
        }

        movementVelocity = movement;
    }
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player") && playerHealth != null)
        {
            Attack();
        }
    }

    // Метод для обработки отталкивания от игрока
    public override void ApplyRepulsion(Vector2 direction, float force, float duration)
    {
        StartCoroutine(RepulsionEffect(direction, force, duration));
    }

    private IEnumerator RepulsionEffect(Vector2 direction, float force, float duration)
    {
        float elapsedTime = 0f;
        Vector2 originalVelocity = movementVelocity;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            float forceMultiplier = Mathf.Lerp(force, 0f, t);

            // Добавляем силу отталкивания к основному движению
            movementVelocity = originalVelocity + direction * forceMultiplier * Time.fixedDeltaTime;

            yield return null;
        }

        // Возвращаем к нормальному движению
        movementVelocity = originalVelocity;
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
