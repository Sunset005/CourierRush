using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class PackageSpawner : MonoBehaviour
{
    public Transform player;
    public GameObject package;
    public WorldSpawner worldSpawner;
    public PackageManager packageManager;

    float minSpawnDistance = 10f;
    float collectDistance = 1f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Invoke(nameof(SpawnPackageInitial), 0.1f);
    }

    //void SpawnPackageInitial()
    //{
    //    SpawnPackage(true);
    //}

    public void SpawnPackage(bool ignoreDistance)
    {
        List<Vector3> candidates = new List<Vector3>();

        foreach (var kvp in worldSpawner.GetActiveChunks())
        {
            GameObject chunkObject = kvp.Value;

            if (chunkObject == null)
            {
                continue;
            }

            if (!ignoreDistance && Vector3.Distance(player.position, chunkObject.transform.position) < minSpawnDistance)
            {
                continue;
            }

            Tilemap road = chunkObject.transform.Find("Road")?.GetComponent<Tilemap>();

            if (road == null)
            {
                continue;
            }
            
            foreach (Vector3Int cellPosition in road.cellBounds.allPositionsWithin)
            {
                if (road.HasTile(cellPosition))
                {
                    Vector3 worldPosition = road.GetCellCenterWorld(cellPosition);
                    candidates.Add(worldPosition);
                }
            }
        }

        if (candidates.Count == 0)
        {
            Debug.LogWarning("No valid package spawn position found!");
            return;
        }

        package.transform.position = candidates[Random.Range(0, candidates.Count)];
        package.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (package == null || player == null || worldSpawner == null || !package.activeSelf)
        {
            return;
        }

        float distance = Vector3.Distance(player.position, package.transform.position);
        
        if (distance < collectDistance)
        {
            package.SetActive(false);
            packageManager.PackageCollected();
        }

        Vector2Int packageCoord = worldSpawner.WorldToGrid(package.transform.position);

        if (package.activeSelf && !worldSpawner.IsChunkActive(packageCoord))
        {
            SpawnPackage(false);
        }
    }
}