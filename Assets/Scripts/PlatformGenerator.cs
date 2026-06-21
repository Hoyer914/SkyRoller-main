using System.Collections.Generic;
using UnityEngine;

public class PlatformGenerator : MonoBehaviour
{
    public Transform player;

    [Header("Platform Settings")]
    public GameObject[] platformPrefabs;
    public float platformLength = 20f;
    public float startZ = 40f;

    [Header("Generation Settings")]
    public int initialPlatforms = 5;
    public float spawnAheadDistance = 80f;
    public float destroyBehindDistance = 40f;

    private float nextSpawnZ;
    private List<GameObject> spawnedPlatforms = new List<GameObject>();

    private void Start()
    {
        nextSpawnZ = startZ;

        for (int i = 0; i < initialPlatforms; i++)
        {
            SpawnPlatform();
        }
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        while (player.position.z + spawnAheadDistance > nextSpawnZ)
        {
            SpawnPlatform();
        }

        RemoveOldPlatforms();
    }

    private void SpawnPlatform()
    {
        if (platformPrefabs == null || platformPrefabs.Length == 0)
        {
            return;
        }

        int randomIndex = Random.Range(0, platformPrefabs.Length);
        GameObject selectedPlatform = platformPrefabs[randomIndex];

        Vector3 spawnPosition = new Vector3(0, 0, nextSpawnZ);
        GameObject newPlatform = Instantiate(selectedPlatform, spawnPosition, Quaternion.identity);

        spawnedPlatforms.Add(newPlatform);

        nextSpawnZ += platformLength;
    }

    private void RemoveOldPlatforms()
    {
        for (int i = spawnedPlatforms.Count - 1; i >= 0; i--)
        {
            if (spawnedPlatforms[i] == null)
            {
                spawnedPlatforms.RemoveAt(i);
                continue;
            }

            float platformEndZ = spawnedPlatforms[i].transform.position.z + platformLength / 2f;

            if (platformEndZ < player.position.z - destroyBehindDistance)
            {
                Destroy(spawnedPlatforms[i]);
                spawnedPlatforms.RemoveAt(i);
            }
        }
    }
}