using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    public float speed = 7f;
    public int damage = 10;
    public float lifetime = 4f;

    private Vector2 direction;
    private bool hasHit = false;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        if (!hasHit)
        {
            transform.position += (Vector3)direction * speed * Time.deltaTime;
        }
    }

    public void SetDirection(Vector2 fireDirection)
    {
        direction = fireDirection.normalized;

        // Поворачиваем снаряд в направлении полета
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;

        if (other.CompareTag("Player"))
        {
            hasHit = true;

            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }

            // Визуальные эффекты попадания
            GetComponent<SpriteRenderer>().enabled = false;
            Destroy(gameObject, 0.1f);
        }
        // под вопросом
        //else if (!other.CompareTag("Enemy")) // Игнорируем столкновения с другими врагами
        //{
        //    hasHit = true;
        //    GetComponent<SpriteRenderer>().enabled = false;
        //    Destroy(gameObject, 0.1f);
        //}
    }
}