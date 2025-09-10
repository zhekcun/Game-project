using UnityEngine;
using System.Collections;

public class ReimuSigil : MonoBehaviour
{
    [Header("Base")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float shootInterval = 2f;
    [SerializeField] private float shootRadius = 5f;
    [SerializeField] private float minDistance = 2f;

    [Header("purple Sigil")]
    [SerializeField] private bool purpleSigilIsActive = false;
    [SerializeField] private GameObject projectilePrefabPurpleSigil;
    [SerializeField] private int purpleSigilInterval = 9;

    private int counterPurpleSigil = 0;
    private Transform player;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        StartCoroutine(ShootRoutine());
    }
    private void Update()
    {
        //transform.position = player.position;
    }
    private IEnumerator ShootRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(shootInterval);
            ShootProjectile();
        }
    }

    private void ShootProjectile()
    {
        Vector2 randomPoint = GetRandomPointInRadius();
        if (purpleSigilIsActive)
        {
            if (counterPurpleSigil < purpleSigilInterval) counterPurpleSigil++;
            else
            {
                if (randomPoint != Vector2.zero)
                {
                    GameObject projectile = Instantiate(projectilePrefabPurpleSigil, transform.position, Quaternion.identity);
                    projectile.GetComponent<ProjectileReimuSigil>().SetTarget(randomPoint);
                }
                counterPurpleSigil = 0;
                return;
            }
        }
        if (randomPoint != Vector2.zero)
        {
            GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            projectile.GetComponent<ProjectileReimuSigil>().SetTarget(randomPoint);
        }
    }

    private Vector2 GetRandomPointInRadius()
    {
        Vector2 center = transform.position;
        Vector2 randomPoint = center + Random.insideUnitCircle * shootRadius;
        int attempts = 0;

        while (Vector2.Distance(center, randomPoint) < minDistance && attempts < 50)
        {
            randomPoint = center + Random.insideUnitCircle * shootRadius;
            attempts++;
        }

        return attempts >= 50 ? Vector2.zero : randomPoint;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, shootRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, minDistance);
    }
}