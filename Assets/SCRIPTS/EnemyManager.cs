using UnityEngine;
using System.Collections;


public class EnemyManager : MonoBehaviour
{
    // SINGLETON

    public static EnemyManager instance;

    private void Awake()
    {
        instance = this;
    }

    [SerializeField] GameObject spawnPositionObject;
    [SerializeField] float respawnDelay = 5f;


    Vector3 spawnPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPosition = spawnPositionObject.transform.position;
    }


    public void EnemyDeath(GameObject enemy)
    {
        // DEATH
        enemy.SetActive(false);
        enemy.transform.position = spawnPosition;

        // START RESPAWN DELAY
        StartCoroutine(StartRespawnDelay(enemy));

    }

    IEnumerator StartRespawnDelay(GameObject enemy)
    {
        yield return new WaitForSeconds(respawnDelay);

        enemy.SetActive(true);

    }
}
