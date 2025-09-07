using UnityEngine;
using System.Collections.Generic;

public class YinangBall_2B : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    private HashSet<Collider2D> damagedEnemies = new HashSet<Collider2D>();
    private int orbIndex;

    public int OrbIndex
    {
        get { return orbIndex; }
        set { orbIndex = value; }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // ѕровер€ем, что столкнулись с врагом и ещЄ не наносили урон в этом контакте
        if (!damagedEnemies.Contains(other) && other.TryGetComponent<EnemyHealth>(out var enemyHealth))
        {
            enemyHealth.TakeDamage(damage);
            damagedEnemies.Add(other);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // ”дал€ем врага из множества при выходе из контакта
        if (damagedEnemies.Contains(other))
        {
            damagedEnemies.Remove(other);
        }
    }
}
