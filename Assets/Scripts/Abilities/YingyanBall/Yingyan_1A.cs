using UnityEngine;

public class Yingyan_1A : MonoBehaviour
{
    public Sprite ballSprite;
    [Header("Orbital Settings")]
    public float orbitalRadius = 1f;
    public float orbitalSpeed = 100f;
    public GameObject projectilePrefab;
    public Vector2 orbitCenterOffset = new Vector2(0, 0.0f); // Смещение центра вращения

    [Header("Combat Settings")]
    public float fireRate = 1f;
    public float spreadAngle = 15f;

    private Transform player;
    private Transform[] orbs = new Transform[2];
    private float[] angles = new float[2];
    private float nextFireTime;

    public void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        // Создаем два орбитальных шара
        for (int i = 0; i < 2; i++)
        {
            GameObject orb = new GameObject($"YinYangBall_1A_{i}");
            SpriteRenderer spriteRenderer = orb.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = ballSprite;
            orbs[i] = orb.transform;
            angles[i] = i * 180f; // Противоположные позиции (0 и 180 градусов)
        }
    }

    void LateUpdate()
    {
        UpdateOrbits();        
    }

    private void Update()
    {
        if (Time.time >= nextFireTime && projectilePrefab != null)
        {
            FireProjectiles();
            nextFireTime = Time.time + 1f / fireRate;
        }
    }

    void UpdateOrbits()
    {
        for (int i = 0; i < 2; i++)
        {
            angles[i] += orbitalSpeed * Time.deltaTime;
            if (angles[i] > 360f) angles[i] -= 360f;

            float x = Mathf.Cos(angles[i] * Mathf.Deg2Rad) * orbitalRadius;
            float y = Mathf.Sin(angles[i] * Mathf.Deg2Rad) * orbitalRadius;

            orbs[i].position = player.position + new Vector3(x + orbitCenterOffset.x, y + orbitCenterOffset.y, 0);
        }
    }

    void FireProjectiles()
    {
        for (int i = 0; i < 2; i++)
        {
            GameObject projectile = Instantiate(projectilePrefab, orbs[i].position, Quaternion.identity);
            ProjectileYingyan_1A projectileScript = projectile.GetComponent<ProjectileYingyan_1A>();

            if (projectileScript != null)
            {
                // Направление вылета - от игрока
                Vector2 fireDirection = (orbs[i].position - player.position).normalized;
                projectileScript.Initialize(fireDirection, spreadAngle);
            }
        }
    }

    void OnDestroy()
    {
        // Уничтожаем созданные орбы при уничтожении способности
        for (int i = 0; i < 2; i++)
        {
            if (orbs[i] != null)
            {
                Destroy(orbs[i].gameObject);
            }
        }
    }
}