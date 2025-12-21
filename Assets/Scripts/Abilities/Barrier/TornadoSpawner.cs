using UnityEngine;
using System.Collections;

public class TornadoSpawner : MonoBehaviour
{
    [Header("Base")]
    [SerializeField] private GameObject tornadoPrefab;
    private float spawnInterval = 2f;

    private Transform player;   
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        spawnInterval = tornadoPrefab.GetComponent<Tornado>().GetLifeTime();
        StartCoroutine(ShootRoutine());
    }
    private IEnumerator ShootRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            SpawnTornado();
        }
    }

    private void SpawnTornado()
    {
        GameObject tornado = Instantiate(tornadoPrefab, player.position, Quaternion.identity);
    }
}
