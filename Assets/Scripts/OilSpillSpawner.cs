using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class OilSpillSpawner : MonoBehaviour
{
    public Transform player;
    public GameObject oilSpill;
    public WorldSpawner worldSpawner;

    public int maxSpills = 5;
    public float minDistance = 8f;

    private List<GameObject> spills = new List<GameObject>();

    void Start()
    {
        // No more single delayed spawn at startup
    }

    void Update()
    {
        // Clean up any spills that got destroyed or left behind if necessary
        spills.RemoveAll(item => item == null);

        // If we are under our spill cap, try to spawn more in the newly loaded chunks
        if (spills.Count < maxSpills)
        {
            Vector3 pos = GetRandomRoadPosition();
            if (pos != Vector3.zero && pos != player.position)
            {
                GameObject spill = Instantiate(oilSpill, pos, Quaternion.identity);
                spills.Add(spill);
            }
        }
    }

    Vector3 GetRandomRoadPosition()
    {
        List<Vector3> candidates = new List<Vector3>();

        foreach (var kvp in worldSpawner.GetActiveChunks())
        {
            GameObject chunk = kvp.Value;
            if (chunk == null)
                continue;

            // Only spawn on chunks that are far enough away so they don't pop up right under the player
            if (Vector3.Distance(player.position, chunk.transform.position) < minDistance)
            {
                continue;
            }

            Tilemap road = chunk.transform.Find("Road")?.GetComponent<Tilemap>();
            if (road == null)
            {
                continue;
            }

            foreach (Vector3Int cell in road.cellBounds.allPositionsWithin)
            {
                if (road.HasTile(cell))
                {
                    candidates.Add(road.GetCellCenterWorld(cell));
                }
            }
        }

        if (candidates.Count == 0)
        {
            // Return zero vector to signify no valid spawn area found on this frame
            return Vector3.zero; 
        }

        return candidates[Random.Range(0, candidates.Count)];
    }
}