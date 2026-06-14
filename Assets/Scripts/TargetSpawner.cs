using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class TargetSpawner : MonoBehaviour
{
    public Transform player;
    public GameObject target;
    public WorldSpawner worldSpawner;
    public PackageManager packageManager;

    float minSpawnDistance = 10f;
    float collectDistance = 1f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target.SetActive(false);
    }

    void SpawnTargetInitial()
    {
        SpawnTarget(true);
    }

    public void SpawnTarget(bool ignoreDistance)
    {
        List<Vector3> candidates = new List<Vector3>();

        foreach (var kvp in worldSpawner.GetActiveChunks())
        {
            GameObject chunkObject = kvp.Value;

            if (chunkObject == null)
                continue;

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

        if (candidates.Count == 0 && !ignoreDistance)
        {
            Debug.Log("No targets found far away, retrying closer to player...");
            SpawnTarget(true); 
            return;
        }

        if (candidates.Count == 0)
        {
            Debug.LogWarning("CRITICAL: No valid road tiles found anywhere in active chunks!");
            return;
        }

        target.transform.position = candidates[Random.Range(0, candidates.Count)];
        target.SetActive(true);
    }

        

    // Update is called once per frame
    void Update()
    {
        if (target == null || player == null || worldSpawner == null || !target.activeSelf)
        {
            return;
        }

        float distance = Vector3.Distance(player.position, target.transform.position);
        
        if (distance < collectDistance)
        {
            target.SetActive(false);
            packageManager.DeliveryCompleted();
        }

        Vector2Int targetCoord = worldSpawner.WorldToGrid(target.transform.position);

        if (target.activeSelf && !worldSpawner.IsChunkActive(targetCoord))
        {
            SpawnTarget(false);
        }
    }
}