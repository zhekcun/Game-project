using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;

    private Transform playerTarget;

    [Header("Combat Settings")]
    public int damage = 10;

    private PlayerHealth playerHealth;

    void Start()
    {    
        // Находим игрока по тегу
        playerTarget = GameObject.FindGameObjectWithTag("Player").transform;        
        //
        playerHealth = playerTarget.GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (playerTarget == null) return;
        // Рассчитываем направление к игроку
        Vector3 direction = playerTarget.position - transform.position;
        direction.Normalize();

        // Двигаем врага
        transform.position += direction * moveSpeed * Time.deltaTime;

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

    void Attack()
    {
        playerHealth.TakeDamage(damage);
        //Debug.Log("Enemy attacked player!");        
    }
}
