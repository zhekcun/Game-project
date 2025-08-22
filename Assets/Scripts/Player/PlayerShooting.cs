using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [Header("Shooting Settings")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireRate = 0.5f;

    private InputSystem_Actions controls;
    private float nextFireTime = 0f;
    private Camera mainCamera;

    void Awake()
    {
        controls = new InputSystem_Actions();
        mainCamera = Camera.main;
    }

    void OnEnable()
    {
        controls.Player.Fire.Enable();
        controls.Player.Fire.performed += OnFire;
    }

    void OnDisable()
    {
        controls.Player.Fire.Disable();
        controls.Player.Fire.performed -= OnFire;
    }

    private void OnFire(InputAction.CallbackContext context)
    {
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        // Находим ближайшего врага
        GameObject nearestEnemy = FindNearestEnemy();

        // Создаем снаряд
        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Projectile projectileScript = projectile.GetComponent<Projectile>();

        if (nearestEnemy != null)
        {
            // Стреляем в ближайшего врага
            projectileScript.SetTarget(nearestEnemy.transform);
        }
        else
        {
            // Стреляем в направлении курсора (если врагов нет)
            //Vector2 mousePosition = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            //Vector2 fireDirection = (mousePosition - (Vector2)transform.position).normalized;
            //projectileScript.SetDirection(fireDirection);


            // Более точный расчет направления к курсору
            Vector3 mouseScreenPos = Mouse.current.position.ReadValue();

            // Устанавливаем Z-координату равной расстоянию от камеры до игрока
            float distanceToCamera = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(
                new Vector3(mouseScreenPos.x, mouseScreenPos.y, distanceToCamera));

            // Направление от точки выстрела к позиции курсора
            Vector2 fireDirection = (mouseWorldPos - firePoint.position).normalized;

            projectileScript.SetDirection(fireDirection);
        }
    }

    GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearestEnemy = null;
        float nearestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    // Визуализация радиуса поиска врагов (только в редакторе)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 10f); // Радиус поиска врагов
    }
}