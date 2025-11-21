using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public abstract class BaseEnemy : MonoBehaviour
{
    // Общие свойства для всех врагов
    //public abstract float Health { get; set; }
    //public abstract bool IsAlive { get; }

    // Общие методы для всех врагов
    //public abstract void TakeDamage(float damage);
    [SerializeField] protected float moveSpeed = 2f;
   
    protected Rigidbody2D rb;
    protected Transform playerTarget;
    protected Vector2 movementVelocity;

    // Переменные для замедления
    protected float originalMoveSpeed;
    protected float currentSlowMultiplier = 1f;

    private List<SlowEffect> activeSlows = new List<SlowEffect>();
    protected Coroutine slowUpdateCoroutine;

    // Ссылка на корутину отталкивания для возможности остановки
    private Coroutine repulsionCoroutine;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Сохраняем оригинальную скорость
        originalMoveSpeed = moveSpeed; 

        // Находим игрока
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTarget = player.transform;

        // Настраиваем физику
        if (rb != null)
        {           
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }
    }
    protected virtual void Update()
    {
        CalculateMovement();
        AdditionalUpdateLogic();
    }
    protected virtual void FixedUpdate()
    {
        rb.MovePosition(rb.position + movementVelocity);
    }
    protected virtual void CalculateMovement()
    {
        if (playerTarget == null) return;

        Vector2 directionToPlayer = (playerTarget.position - transform.position).normalized;
        movementVelocity = directionToPlayer * moveSpeed * Time.fixedDeltaTime;
    }

    // Общая логика отталкивания от игрока для всех врагов
    public virtual void ApplyRepulsion(Vector2 direction, float force, float duration)
    {
        // Останавливаем предыдущую корутину отталкивания, если она активна
        if (repulsionCoroutine != null)
        {
            StopCoroutine(repulsionCoroutine);
        }

        // Запускаем новую корутину
        repulsionCoroutine = StartCoroutine(RepulsionEffect(direction, force, duration));
    }
    protected virtual IEnumerator RepulsionEffect(Vector2 direction, float force, float duration)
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
        repulsionCoroutine = null;
    }

    // Метод для применения замедления
    //public virtual void ApplySlow(float slowMultiplier, float duration)
    //{

    //    // Останавливаем предыдущее замедление если есть
    //    if (slowCoroutine != null)
    //    {
    //        StopCoroutine(slowCoroutine);
    //    }

    //    // Запускаем новое замедление
    //    slowCoroutine = StartCoroutine(SlowEffect(slowMultiplier, duration));
    //}
    public virtual void ApplySlow(float slowMultiplier, float duration)
    {
        // Добавляем новое замедление в список
        activeSlows.Add(new SlowEffect(slowMultiplier, duration));

        // Запускаем корутину обновления если еще не запущена
        if (slowUpdateCoroutine == null)
        {
            slowUpdateCoroutine = StartCoroutine(SlowUpdateRoutine());
        }

        // Немедленно применяем изменения
        RecalculateMoveSpeed();
    }

    private IEnumerator SlowUpdateRoutine()
    {
        while (activeSlows.Count > 0)
        {
            // Уменьшаем длительность всех активных замедлений
            for (int i = activeSlows.Count - 1; i >= 0; i--)
            {
                activeSlows[i].remainingDuration -= Time.deltaTime;

                // Удаляем завершенные эффекты
                if (activeSlows[i].remainingDuration <= 0f)
                {
                    activeSlows.RemoveAt(i);
                }
            }

            // Пересчитываем скорость
            RecalculateMoveSpeed();

            yield return null;
        }

        // Все эффекты закончились
        slowUpdateCoroutine = null;
    }
    private void RecalculateMoveSpeed()
    {
        if (activeSlows.Count == 0)
        {
            moveSpeed = originalMoveSpeed;
            return;
        }

        // Находим самое сильное замедление (самый маленький множитель)
        float currentMultiplier = 1f;
        foreach (var slow in activeSlows)
        {
            currentMultiplier *= slow.multiplier;            
        }

        moveSpeed = originalMoveSpeed * currentMultiplier;
    }

    // Очистка всех эффектов (например, при смерти)
    public void ClearAllSlows()
    {
        activeSlows.Clear();
        if (slowUpdateCoroutine != null)
        {
            StopCoroutine(slowUpdateCoroutine);
            slowUpdateCoroutine = null;
        }
        RecalculateMoveSpeed();
    }


    // Корутина эффекта замедления
    //protected virtual IEnumerator SlowEffect(float slowMultiplier, float duration)
    //{
    //    // Применяем замедление
    //    currentSlowMultiplier = slowMultiplier;
    //    moveSpeed = originalMoveSpeed * slowMultiplier;

    //    // Ждем указанную длительность
    //    yield return new WaitForSeconds(duration);

    //    // Возвращаем нормальную скорость
    //    moveSpeed = originalMoveSpeed;
    //    currentSlowMultiplier = 1f;
    //    slowCoroutine = null;
    //}

    // Метод для снятия замедления
    //public virtual void RemoveSlow()
    //{
    //    if (slowCoroutine != null)
    //    {
    //        StopCoroutine(slowCoroutine);
    //    }

    //    moveSpeed = originalMoveSpeed;
    //    currentSlowMultiplier = 1f;
    //    slowCoroutine = null;
    //}

    // Виртуальный метод для дополнительной логики в наследниках
    protected virtual void AdditionalUpdateLogic() { }

    
    private class SlowEffect
    {
        public float multiplier;
        public float remainingDuration;

        public SlowEffect(float multiplier, float duration)
        {
            this.multiplier = multiplier;
            this.remainingDuration = duration;
        }
    }

    public virtual float GetmoveSpeed()
    {
        return moveSpeed;
    }
}