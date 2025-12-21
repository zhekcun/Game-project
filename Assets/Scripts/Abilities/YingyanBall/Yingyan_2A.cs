using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Yingyan_2A : MonoBehaviour
{
    public Sprite ballSprite;
    [Header("Orbital Settings")]
    public float orbitalRadius = 1f;
    public float orbitalSpeed = 100f;
    public Vector2 orbitCenterOffset = new Vector2(0, 0.0f); // Смещение центра вращения

    [Header("Laser Settings")]
    public GameObject laserBeamPrefab; // Префаб луча
    public float laserDuration = 2f;
    public float laserCooldown = 3f;
    public float initialDamage = 10f;
    public float damageReductionPercent = 0.2f;
    public float damageInterval = 0.1f;
    public float maxLaserLength = 20f; // Максимальная длина луча

    private Transform player;
    private Transform[] orbs = new Transform[2];
    private float[] angles = new float[2];
    private bool canFire = true;
    private List<GameObject> activeLasers = new List<GameObject>();
    //private float nextFireTime;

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
        if (activeLasers.Count > 0)
        {
            UpdateLaserDirections();
        }
        if (canFire)
        {
            StartCoroutine(FireLaserCycle());
        }
    }
    void UpdateLaserDirections()
    {
        for (int i = 0; i < activeLasers.Count; i++)
        {
            if (activeLasers[i] != null)
            {
                ProjectileYingyanLaserBeam_2A laserScript = activeLasers[i].GetComponent<ProjectileYingyanLaserBeam_2A>();
                if (laserScript != null)
                {
                    Vector2 newDirection = (GetMouseWorldPosition() - (Vector2)orbs[i].position).normalized;
                    if (GameManager.Instance.IsPaused()==false) // если на паузе, не обновлять луч
                        laserScript.UpdateDirection(newDirection);
                }
            }
        }
    }
    IEnumerator FireLaserCycle()
    {
        canFire = false;
        FireLaserBeams();
        yield return new WaitForSeconds(laserDuration);

        // Отключаем все активные лазеры
        foreach (GameObject laser in activeLasers)
        {
            if (laser != null)
            {
                laser.SetActive(false);
                Destroy(laser);
            }
        }
        activeLasers.Clear();

        yield return new WaitForSeconds(laserCooldown);
        canFire = true;
    }
    void FireLaserBeams()
    {
        for (int i = 0; i < orbs.Length; i++)
        {
            GameObject laser = Instantiate(
                laserBeamPrefab,
                orbs[i].position,
                Quaternion.identity
            );

            ProjectileYingyanLaserBeam_2A laserScript = laser.GetComponent<ProjectileYingyanLaserBeam_2A>();
            Vector2 direction = (GetMouseWorldPosition() - (Vector2)orbs[i].position).normalized;

            if (laserScript != null)
            {
                laserScript.Initialize(
                    direction,
                    initialDamage,
                    damageReductionPercent,
                    damageInterval,
                    laserDuration,
                    maxLaserLength,
                    orbs[i] // Привязываем к орбите
                );
            }

            activeLasers.Add(laser);
        }
    }

    Vector2 GetMouseWorldPosition()
    {
        // Получаем позицию мыши из новой системы ввода
        Vector3 mousePos = Mouse.current.position.ReadValue();
        mousePos.z = Camera.main.nearClipPlane;
        return Camera.main.ScreenToWorldPoint(mousePos);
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

    //void FireProjectiles()
    //{
    //    for (int i = 0; i < 2; i++)
    //    {
    //        GameObject projectile = Instantiate(projectilePrefab, orbs[i].position, Quaternion.identity);
    //        ProjectileYingyan_1A projectileScript = projectile.GetComponent<ProjectileYingyan_1A>();

    //        if (projectileScript != null)
    //        {
    //            // Направление вылета - от игрока
    //            Vector2 fireDirection = (orbs[i].position - player.position).normalized;
    //            projectileScript.Initialize(fireDirection, spreadAngle);
    //        }
    //    }
    //}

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