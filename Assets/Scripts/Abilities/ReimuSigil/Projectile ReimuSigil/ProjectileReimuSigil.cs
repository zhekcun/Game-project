using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ProjectileReimuSigil : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Sprite phase1Sprite;
    [SerializeField] private Sprite phase2Sprite;
    [SerializeField] private GameObject circleEffectPrefab;
    [SerializeField] private float circleDuration = 0.5f;
    [SerializeField] private float maxCircleRadius = 3f;
    [SerializeField] private float growthSpeed = 5f;
    [SerializeField] private int baseDamage = 10;
    [SerializeField] private float damageFalloff = 0.5f;

    private Vector2 targetPosition;
    private bool isPhase2 = false;
    private SpriteRenderer spriteRenderer;
    private HashSet<EnemyHealth> damagedEnemies = new HashSet<EnemyHealth>();

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetTarget(Vector2 target)
    {
        targetPosition = target;
        StartCoroutine(MoveToTarget());
    }

    private IEnumerator MoveToTarget()
    {
        while (Vector2.Distance(transform.position, targetPosition) > 0.1f)
        {
            transform.position = Vector2.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }
        StartPhase2();
    }

    private void StartPhase2()
    {
        isPhase2 = true;
        spriteRenderer.sprite = phase2Sprite;
        damagedEnemies.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isPhase2) return;

        if (other.CompareTag("Enemy"))
        {
            StartCoroutine(ActivateCircleEffect());
            GetComponent<Collider2D>().enabled = false;
            spriteRenderer.enabled = false;
        }
    }

    private IEnumerator ActivateCircleEffect()
    {
        GameObject circle = Instantiate(circleEffectPrefab, transform.position, Quaternion.identity);
        CircleEffect effect = circle.GetComponent<CircleEffect>();
        effect.Initialize(baseDamage, maxCircleRadius, damageFalloff, growthSpeed);

        yield return new WaitForSeconds(circleDuration);
        Destroy(gameObject);
    }
}