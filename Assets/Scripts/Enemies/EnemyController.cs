using UnityEngine;
using System.Collections;
public class EnemyController : BaseEnemy
{
    [Header("Movement Settings")]

    private EnemyCrowdingAvoidance crowdingAvoidance; //отталкивание

    [Header("Combat Settings")]
    public int damage = 10;

    private PlayerHealth playerHealth;

    void Start()
    {      
        playerHealth = playerTarget.GetComponent<PlayerHealth>();//hp

        crowdingAvoidance = GetComponent<EnemyCrowdingAvoidance>(); //отталкивание
    }

    protected override void CalculateMovement()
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
