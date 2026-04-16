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

    #region Specific Chunk Data
    public RoadChunkData previousChunk;
    [SerializeField] public RoadBiomeType roadType;
    private float turnSpacing = 1.0f;
    #endregion

    #region Properties
    public float TurnSpacing
    {
        get {  return turnSpacing; } 
    }
    #endregion

    public void Start()
    {
        if(roadType == RoadBiomeType.LeftTurn || roadType == RoadBiomeType.RightTurn)
        {
            turnSpacing = 3.0f;
        }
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
