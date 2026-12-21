
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject plusPowerUpPrefab;
    public GameObject minusPowerUpPrefab;
    public GameObject fencePrefab;
    public GameObject coinPrefab;

    [Header("Fence Settings")]
    [Range(0f, 1f)]
    public float fenceSpawnChance = 0.04f;

    public float fenceSpawnIncrease = 0.01f;
    public float distanceInterval = 100f;
    public float maxFenceSpawnChance = 0.2f;
    private float nextDistanceIncrease = 100f;

    [Header("Power Up Time Settings")]
    public float minPowerUpInterval = 8f;
    public float maxPowerUpInterval = 15f;

    public float minCoinInterval = 1f;
    public float maxCoinInterval = 3f;

    [Header("Position Settings")]
    public float edgeMargin = 0.4f;

    [Header("Cleanup Settings")]
    public float destroyBehind = 5.5f;

    private List<GameObject> spawnedObjects =
        new List<GameObject>();

    private float powerUpTimer;
    private float nextPowerUpTime;

    private float coinTimer;
    private float nextCoinTime;
    private bool coinReady = false;

    void Start()
    {
        SetNextPowerUpTime();
        SetNextCoinTime();
    }

    void Update()
    {
        powerUpTimer += Time.deltaTime;

        if (powerUpTimer >= nextPowerUpTime)
        {
            // Wait for a suitable road position to spawn
            powerUpTimer = 0f;
            SetNextPowerUpTime();
            powerUpReady = true;
        }

        //Coin Timer
        coinTimer += Time.deltaTime;
        if(coinTimer >= nextCoinTime)
        {
            coinTimer = 0f;
            SetNextCoinTime();
            coinReady = true;
        }
    }

    private bool powerUpReady = false;

    void SetNextPowerUpTime()
    {
        nextPowerUpTime = Random.Range(
            minPowerUpInterval,
            maxPowerUpInterval
        );
    }

    void SetNextCoinTime()
    {
        nextCoinTime = Random.Range(
            minCoinInterval,
            maxCoinInterval
        );
    }

    public void SpawnRandomObject(
        Vector3 center,
        Vector3 direction,
        float roadWidth)
    {
        Vector3 side = new Vector3(
            direction.y,
            -direction.x,
            0f
        );

        float availableWidth = roadWidth / 2f - edgeMargin;

        if (availableWidth <= 0f)
            return;

        float randomOffset = Random.Range(
            -availableWidth,
            availableWidth
        );

        Vector3 spawnPosition = center + side * randomOffset;

        // Spawn fences randomly
        if (Random.value < fenceSpawnChance)
        {
            SpawnObject(fencePrefab, spawnPosition);
        }

        // Spawn power-up when its timer is ready
        if (powerUpReady)
        {
            GameObject selectedPrefab = Random.value < 0.5f
                ? plusPowerUpPrefab
                : minusPowerUpPrefab;

            SpawnObject(selectedPrefab, spawnPosition);

            powerUpReady = false;
        }

        // Spawn coin when its timer is ready
        if (coinReady)
        {
            float coinOffset = Random.Range(
                -availableWidth,
                availableWidth
            );

            Vector3 coinPosition = center + side * coinOffset;

            SpawnObject(coinPrefab, coinPosition);

            coinReady = false;
        }
    }

    void SpawnObject(GameObject prefab, Vector3 position)
    {
        if (prefab == null)
            return;

        GameObject newObject = Instantiate(prefab,position,Quaternion.identity);

        spawnedObjects.Add(newObject);
    }

    public void CleanupPowerUps(float playerY)
    {
        float destroyY = playerY - destroyBehind;

        for (int i = spawnedObjects.Count - 1; i >= 0; i--)
        {
            if (spawnedObjects[i] == null)
            {
                spawnedObjects.RemoveAt(i);
                continue;
            }

            if (spawnedObjects[i].transform.position.y < destroyY)
            {
                Destroy(spawnedObjects[i]);
                spawnedObjects.RemoveAt(i);
            }
        }
    }

    public void IncreseFenceSpawnRate(float distance)
    {
        if (distance >= nextDistanceIncrease)
        {
            fenceSpawnChance = Mathf.Min(fenceSpawnChance + fenceSpawnIncrease, maxFenceSpawnChance);
            nextDistanceIncrease += distanceInterval;
            Debug.Log("Fence Spawn Chance: " + fenceSpawnChance);
        }
    }
}
