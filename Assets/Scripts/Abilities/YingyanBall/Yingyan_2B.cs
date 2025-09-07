using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Yingyan_2B : MonoBehaviour
{
    [Header("Orbital Settings")]
    public float orbitalRadius = 1f;
    public float orbitalSpeed = 100f;
    public GameObject orbPrefab;
    public Vector2 orbitCenterOffset = new Vector2(0, 0.0f); // Смещение центра вращения

    [Header("Ray settings")]
    public float beamDamage = 5f;
    public float damageInterval = 0.5f;
    public float beamWidth = 0.1f;
    public Material beamMaterial;
    public Color beamColor = Color.cyan;

    private LineRenderer[] playerToOrbBeams;
    private LineRenderer[] orbToOrbBeams;
    private HashSet<Collider2D>[] damagedEnemies;
    private float[] damageTimers;

    private Transform player;
    private Transform[] orbs = new Transform[5];
    private float[] angles = new float[5];

    public void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        // Создаем два орбитальных шара
        for (int i = 0; i < 5; i++)
        {
            GameObject orb = Instantiate(orbPrefab);
            orbs[i] = orb.transform;
            // Устанавливаем индекс шара
            YinangBall_2B orbScript = orb.GetComponent<YinangBall_2B>();
            if (orbScript != null)
            {
                orbScript.OrbIndex = i;
            }
            angles[i] = i * 72f; 
        }
        InitializeBeams();
    }

    void LateUpdate()
    {
        UpdateOrbits();
    }

    private void Update()
    {
        UpdateBeams();
        UpdateDamageTimers();
        CheckBeamCollisions();
    }

    void UpdateOrbits()
    {
        for (int i = 0; i < 5; i++)
        {
            angles[i] += orbitalSpeed * Time.deltaTime;
            if (angles[i] > 360f) angles[i] -= 360f;

            float x = Mathf.Cos(angles[i] * Mathf.Deg2Rad) * orbitalRadius;
            float y = Mathf.Sin(angles[i] * Mathf.Deg2Rad) * orbitalRadius;

            orbs[i].position = player.position + new Vector3(x + orbitCenterOffset.x, y + orbitCenterOffset.y, 0);
        }
    }

    void InitializeBeams()
    {
        // Инициализация массивов
        playerToOrbBeams = new LineRenderer[orbs.Length];
        orbToOrbBeams = new LineRenderer[orbs.Length];
        damagedEnemies = new HashSet<Collider2D>[orbs.Length * 2]; // Умножаем на 2, так как есть лучи к игроку и к следующему шару
        damageTimers = new float[orbs.Length * 2];

        for (int i = 0; i < damagedEnemies.Length; i++)
        {
            damagedEnemies[i] = new HashSet<Collider2D>();
        }

        // Создание лучей от каждого шара к игроку
        for (int i = 0; i < orbs.Length; i++)
        {
            // Луч к игроку
            GameObject playerBeamObj = new GameObject($"PlayerBeam_{i}");
            playerBeamObj.transform.SetParent(transform);
            playerToOrbBeams[i] = playerBeamObj.AddComponent<LineRenderer>();
            SetupBeamRenderer(playerToOrbBeams[i], "OrbBeam");

            // Луч к следующему шару
            GameObject orbBeamObj = new GameObject($"OrbBeam_{i}");
            orbBeamObj.transform.SetParent(transform);
            orbToOrbBeams[i] = orbBeamObj.AddComponent<LineRenderer>();
            SetupBeamRenderer(orbToOrbBeams[i], "OrbBeam");
        }
    }
    void SetupBeamRenderer(LineRenderer renderer, string tag)
    {
        renderer.material = beamMaterial;
        renderer.startColor = beamColor;
        renderer.endColor = beamColor;
        renderer.startWidth = beamWidth;
        renderer.endWidth = beamWidth;
        renderer.positionCount = 2;
        renderer.tag = tag;
    }
    void UpdateBeams()
    {
        for (int i = 0; i < orbs.Length; i++)
        {
            // Обновление луча от шара к игроку
            if (playerToOrbBeams[i] != null)
            {
                playerToOrbBeams[i].SetPosition(0, orbs[i].position);
                playerToOrbBeams[i].SetPosition(1, player.position);
            }

            // Обновление луча от шара к следующему шару
            if (orbToOrbBeams[i] != null)
            {
                int nextIndex = (i + 1) % orbs.Length;
                orbToOrbBeams[i].SetPosition(0, orbs[i].position);
                orbToOrbBeams[i].SetPosition(1, orbs[nextIndex].position);
            }
        }
    }
    void UpdateDamageTimers()
    {
        for (int i = 0; i < damageTimers.Length; i++)
        {
            if (damageTimers[i] > 0)
            {
                damageTimers[i] -= Time.deltaTime;
            }
        }
    }
    void CheckBeamCollisions()
    {
        for (int i = 0; i < orbs.Length; i++)
        {
            CheckSingleBeamCollision(orbs[i].position, player.position, i, 0); // Луч к игроку

            int nextIndex = (i + 1) % orbs.Length;
            CheckSingleBeamCollision(orbs[i].position, orbs[nextIndex].position, i, 1); // Луч к следующему шару
        }
    }
    void CheckSingleBeamCollision(Vector2 start, Vector2 end, int orbIndex, int beamType)
    {
        // Вычисляем направление и длину луча
        Vector2 direction = end - start;
        float distance = direction.magnitude;
        direction.Normalize();

        // Используем Raycast для обнаружения врагов на пути луча:cite[1]
        RaycastHit2D[] hits = Physics2D.RaycastAll(start, direction, distance);

        int beamId = orbIndex * 2 + beamType;

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider != null && hit.collider.CompareTag("Enemy"))
            {
                // Проверяем, не наносили ли уже урон этому врагу
                if (damageTimers[beamId] <= 0 && !damagedEnemies[beamId].Contains(hit.collider))
                {
                    EnemyHealth enemyHealth = hit.collider.GetComponent<EnemyHealth>();
                    if (enemyHealth != null)
                    {
                        enemyHealth.TakeDamage(beamDamage);
                        damagedEnemies[beamId].Add(hit.collider);
                        damageTimers[beamId] = damageInterval;
                    }
                }
            }
        }

        // Очищаем список поврежденных врагов, когда таймер истек
        if (damageTimers[beamId] <= 0)
        {
            damagedEnemies[beamId].Clear();
        }
    }

    void OnDestroy()
    {
        // Уничтожаем созданные орбы при уничтожении способности
        for (int i = 0; i < 5; i++)
        {
            if (orbs[i] != null)
            {
                Destroy(orbs[i].gameObject);
            }
        }
    }
}