using UnityEngine;
using System.Collections;

public class ReimuBarrierBlockDamage : MonoBehaviour
{
    [SerializeField] private float barrierInterval = 10f;

    [SerializeField] private float repulsionRadius = 50f;
    [SerializeField] private float repulsionForce = 50f;
    [SerializeField] private float repulsionDuration = 1f;
    [SerializeField] private LayerMask enemyLayerMask;

    private GameObject player;
    private bool reimuBarrierDeactivated = true;

    PlayerHealth playerHealth;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.enabled = false;

        player = GameObject.FindGameObjectWithTag("Player");
        playerHealth = player.GetComponent<PlayerHealth>();
        StartCoroutine(BarrierRoutine());
    }
    private IEnumerator BarrierRoutine()
    {
        while (true)
        {
            yield return new WaitUntil(() => reimuBarrierDeactivated); 
            yield return new WaitForSeconds(barrierInterval);
            playerHealth.ReimuBarrierActivate();
            reimuBarrierDeactivated =false;
            spriteRenderer.enabled = true;
            Debug.Log("Reimu Barrier Activate");
        }
    }

    public void ReimuBarrierDeactivated()
    {
        reimuBarrierDeactivated = true;
        spriteRenderer.enabled = false;
        ActivateRepulsion();
    }

    protected virtual void ActivateRepulsion()
    {
        // Находим всех врагов в радиусе
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, repulsionRadius, enemyLayerMask);

        foreach (var collider in hitColliders)
        {
            if (collider.CompareTag("Enemy"))
            {
                ApplyEnemyRepulsion(collider.gameObject);
            }
        }
    }

    private void ApplyEnemyRepulsion(GameObject enemy)
    {
        BaseEnemy baseEnemy = enemy.GetComponent<BaseEnemy>();
        if (baseEnemy != null)
        {
            Vector2 direction = (enemy.transform.position - transform.position).normalized;
            // Добавляем немного случайности для естественности
            direction = Quaternion.Euler(0, 0, Random.Range(-20f, 20f)) * direction;

            baseEnemy.ApplyRepulsion(direction, repulsionForce, repulsionDuration);
        }
    }
}
