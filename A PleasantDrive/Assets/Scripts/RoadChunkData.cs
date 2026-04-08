using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoadChunkData: MonoBehaviour
{
    public Transform startPoint;
    public Transform[] midPoints;
    public Transform endPoint;
    public int splineKnots;
    private ChunkSpawnManager chunkManager;

    public void Start()
    {
        //chunkManager = FindAnyObjectByType<ChunkSpawnManager>();
        //GetComponent<OutOfBoundsComponent>().outOfBoundsEvent.AddListener(DespawnChunk);
        
    }


    public void SetChunkManager(ChunkSpawnManager manager)
    {
        chunkManager = manager;
        GetComponentInChildren<PassedDespawnPoint>().outOfBoundsEvent.AddListener(chunkManager.PassedDespawnPoint);
    }

    private void DespawnChunk()
    {
        //print("Calling Despawn");
        chunkManager.SpawnChunkPoint();
    }
}
