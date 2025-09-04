using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float speed = 10f;
    public float damage = 10f;
    public float lifetime = 3f;

    private Vector2 direction;
    private Transform target;
    //private bool hasTarget = false;
    private bool hasHit = false;

    void Start()
    {
        // Автоуничтожение через время
        Destroy(gameObject, lifetime);
    }

    public void SetTarget(Transform targetTransform)
    {
        target = targetTransform;
       // hasTarget = true;

        // Рассчитываем направление один раз при создании
        if (target != null)
        {
            direction = (target.position - transform.position).normalized;

            // Поворачиваем снаряд в сторону цели
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }

    public void SetDirection(Vector2 fireDirection)
    {
        direction = fireDirection;
        //hasTarget = false;

        // Поворачиваем снаряд в направлении выстрела
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    void Update()
    {
        // Движемся в заданном направлении
        if (!hasHit)
        {
            transform.position += (Vector3)direction * speed * Time.deltaTime;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Если уже попали в цель, игнорируем другие столкновения
        if (hasHit) return; 

        if (other.CompareTag("Enemy"))
        {
            hasHit = true;
            // Наносим урон врагу
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }

            // Отключаем видимость снаряда
            //GetComponent<SpriteRenderer>().enabled = false;

            // Эффект попадания (можно добавить частицы)
            Destroy(gameObject);
        }
    }
}