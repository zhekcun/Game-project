using UnityEngine;

public class EnemyCrowdingAvoidance : MonoBehaviour
{
    [Header("Crowding Avoidance Settings")]
    public float personalSpaceRadius = 1.5f; // Личное пространство врага
    public Vector2 personalSpaceOffset = Vector2.zero; // Смещение центра радиуса
    public float repulsionForce = 2f;        // Сила отталкивания
    public LayerMask enemyLayer;             // Слой, на котором находятся враги

    // Получения позиции центра радиуса personalSpaceRadius с учетом смещения
    public Vector2 PersonalSpaceCenter
    {
        get
        {
            return (Vector2)transform.position + personalSpaceOffset;
        }
    }

    public Vector2 GetAvoidanceVelocity()
    {
        // Используем смещенный центр для проверки
        Vector2 checkCenter = PersonalSpaceCenter;

        // Находим всех врагов в радиусе личного пространства
        Collider2D[] nearbyEnemies = Physics2D.OverlapCircleAll(checkCenter, personalSpaceRadius, enemyLayer);

        Vector2 avoidanceVelocity = Vector2.zero;
        int count = 0;

        foreach (Collider2D enemy in nearbyEnemies)
        {
            if (enemy.gameObject != gameObject && enemy.CompareTag("Enemy"))
            {
                // Получаем компонент избегания у другого врага
                EnemyCrowdingAvoidance otherAvoidance = enemy.GetComponent<EnemyCrowdingAvoidance>();
                Vector2 otherCenter = otherAvoidance != null ? otherAvoidance.PersonalSpaceCenter : enemy.transform.position;

                // Вычисляем вектор от другого врага к текущему
                Vector2 toOther = checkCenter - otherCenter;
                float distance = toOther.magnitude;

                if (distance < personalSpaceRadius && distance > 0)
                {
                    // Нормализуем и усиливаем вектор обратно пропорционально расстоянию
                    avoidanceVelocity += toOther.normalized * (personalSpaceRadius - distance) / personalSpaceRadius;
                    count++;
                }
            }
        }

        // Усредняем вектор избегания
        if (count > 0)
        {
            avoidanceVelocity /= count;
            avoidanceVelocity *= repulsionForce;
        }

        return avoidanceVelocity;
    }

    //public Vector2 GetAvoidanceVelocity()
    //{
    //    // Находим всех врагов в радиусе личного пространства
    //    Collider2D[] nearbyEnemies = Physics2D.OverlapCircleAll(transform.position, personalSpaceRadius, enemyLayer);

    //    Vector2 avoidanceVelocity = Vector2.zero;
    //    int count = 0;

    //    foreach (Collider2D enemy in nearbyEnemies)
    //    {
    //        if (enemy.gameObject != gameObject && enemy.CompareTag("Enemy"))
    //        {
    //            // Вычисляем вектор от другого врага к текущему
    //            Vector2 toOther = transform.position - enemy.transform.position;
    //            float distance = toOther.magnitude;

    //            if (distance < personalSpaceRadius && distance > 0)
    //            {
    //                // Нормализуем и усиливаем вектор обратно пропорционально расстоянию
    //                avoidanceVelocity += toOther.normalized * (personalSpaceRadius - distance) / personalSpaceRadius;
    //                count++;
    //            }
    //        }
    //    }

    //    // Усредняем вектор избегания
    //    if (count > 0)
    //    {
    //        avoidanceVelocity /= count;
    //        avoidanceVelocity *= repulsionForce;
    //    }

    //    return avoidanceVelocity;
    //}    

    // Визуализация радиуса личного пространства в редакторе
    private void OnDrawGizmosSelected()
    {
        // Рисуем круг с учетом смещения
        Gizmos.color = new Color(1, 0.5f, 0, 0.3f);
        Gizmos.DrawWireSphere(PersonalSpaceCenter, personalSpaceRadius);

        // Рисуем линию от центра объекта к центру радиуса
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, PersonalSpaceCenter);

        // Рисуем значок в центре радиуса
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(PersonalSpaceCenter, Vector3.one * 0.2f);
    }
}