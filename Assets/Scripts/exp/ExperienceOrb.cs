using UnityEngine;
using UnityEngine.UIElements;

public class ExperienceOrb : MonoBehaviour
{
    [Header("Experience Settings")]
    public int experienceValue = 10; // Количество опыта
    public float attractionRadius = 2f; // Радиус притяжения
    public float attractionSpeed = 5f; // Скорость притяжения
    public float initialDelay = 0.5f; // Задержка перед началом притяжения

    private Transform player;
    private bool isAttracted = false;
    private float delayTimer = 0f;    

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        // Обрабатываем задержку перед началом притяжения
        if (delayTimer < initialDelay)
        {
            delayTimer += Time.deltaTime;
            return;
        }

        // Проверяем расстояние до игрока
        if (player != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);

            // Если игрок в радиусе притяжения, начинаем притягивание
            if (distanceToPlayer <= attractionRadius)
            {                
                Vector2 direction = (player.position - transform.position).normalized;
                transform.position += (Vector3)direction * attractionSpeed * Time.deltaTime;

                // Увеличиваем скорость по мере приближения к игроку
                attractionSpeed = Mathf.Min(attractionSpeed + Time.deltaTime * 5f, 15f);
            }            
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Проверяем, что столкнулись с игроком
        if (other.CompareTag("Player"))
        {
            // Находим систему уровней игрока
            PlayerLevelSystem levelSystem = other.GetComponent<PlayerLevelSystem>();  
            
            // Добавляем опыт
            if (levelSystem != null)
            {
                levelSystem.AddExperience(experienceValue);
            }

            // Эффект сбора 
            //CreateCollectionEffect();

            // Уничтожаем объект опыта
            Destroy(gameObject);
        }        
    }    

    void CreateCollectionEffect()
    {
        // Визуальные или звуковые эффекты сбора
    }

    // Визуализация радиуса притяжения в редакторе
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, attractionRadius);
    }
}