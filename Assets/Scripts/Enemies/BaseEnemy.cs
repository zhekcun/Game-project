using UnityEngine;
using System.Collections;
public abstract class BaseEnemy : MonoBehaviour
{
    // Общие свойства для всех врагов
    //public abstract float Health { get; set; }
    //public abstract bool IsAlive { get; }

    // Общие методы для всех врагов
    //public abstract void TakeDamage(float damage);
    public abstract void ApplyRepulsion(Vector2 direction, float force, float duration);

}