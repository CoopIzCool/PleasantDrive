using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoadChunkData: MonoBehaviour
{
    public Transform startPoint;
    public Transform[] midPoints;
    public Transform endPoint;
    public int splineKnots;
    private ChunkSpawning chunkManager;
    

    public void Start()
    {
        chunkManager = FindAnyObjectByType<ChunkSpawning>();
        GetComponent<OutOfBoundsComponent>().outOfBoundsEvent.AddListener(DespawnChunk);
    }

    private void DespawnChunk()
    {
        print("Calling Despawn");
        chunkManager.SpawnChunkPoint();
    }
}
