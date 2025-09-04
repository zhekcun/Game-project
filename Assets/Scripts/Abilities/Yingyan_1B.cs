using UnityEngine;

public class Yingyan_1B : MonoBehaviour
{    
    [Header("Orbital Settings")]
    public float orbitalRadius = 1f;
    public float orbitalSpeed = 100f;
    public GameObject orbPrefab;
    public Vector2 orbitCenterOffset = new Vector2(0, 0.0f); // Смещение центра вращения

    //[Header("Combat Settings")]

    private Transform player;
    private Transform[] orbs = new Transform[3];
    private float[] angles = new float[3];

    public void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        // Создаем два орбитальных шара
        for (int i = 0; i < 3; i++)
        {
            GameObject orb = Instantiate(orbPrefab);

            //GameObject orb = new GameObject($"YinYangBall_1A_{i}");
            //SpriteRenderer spriteRenderer = orb.AddComponent<SpriteRenderer>();
            //spriteRenderer.sprite = ballSprite;

            orbs[i] = orb.transform;
            angles[i] = i * 120f; // Противоположные позиции (0 и 180 градусов)
        }
    }

    void LateUpdate()
    {
        UpdateOrbits();
    }

    private void Update()
    {
       
    }

    void UpdateOrbits()
    {
        for (int i = 0; i < 3; i++)
        {
            angles[i] += orbitalSpeed * Time.deltaTime;
            if (angles[i] > 360f) angles[i] -= 360f;

            float x = Mathf.Cos(angles[i] * Mathf.Deg2Rad) * orbitalRadius;
            float y = Mathf.Sin(angles[i] * Mathf.Deg2Rad) * orbitalRadius;

            orbs[i].position = player.position + new Vector3(x + orbitCenterOffset.x, y + orbitCenterOffset.y, 0);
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