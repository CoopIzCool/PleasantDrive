using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.ShaderKeywordFilter;
using UnityEngine;

[System.Serializable]
public struct Biome
{
    public WeightedType[] weightedPrefabs;
    public string biomeName;
}

public enum RoadType
{
    Grass = 0,
    Rocky = 1,
    Cliffside = 2
}
public class ChunkDecorationSpawner : MonoBehaviour
{
    #region 
    [SerializeField] private Biome[] weightedTypes;
    private static float SAFESPAWNDISTANCE = 20.0f;
    [SerializeField] private int lowSpawnWeight;
    [SerializeField] private int mediumSpawnWeight;
    [SerializeField] private int highSpawnWeight;
    #endregion

    public void SpawnDecorum(RoadType roadType, GameObject roadChunk)
    {
        //print("Trying to spawn");
        float randomDecorumSpawnChance = Random.value;
        int roadTypeIndex = (int)roadType;
        int numOfChunksToSpawn = 0;
        RoadChunkData chunkData = roadChunk.GetComponent<RoadChunkData>();
        Bounds chunkBounds = roadChunk.GetComponentInChildren<Collider>().bounds;

        //I do not feel like breaking down this math function into desmos so guess who is writing this out by hand!!!
        if (randomDecorumSpawnChance >= 0.9f)
        {
            numOfChunksToSpawn = highSpawnWeight;
        }
        else if (randomDecorumSpawnChance >= 0.75f)
        {
            numOfChunksToSpawn = mediumSpawnWeight;
        }
        else if (randomDecorumSpawnChance >= 0.4f)
        {
            numOfChunksToSpawn = lowSpawnWeight;
        }
        
        for (int i = 0; i < numOfChunksToSpawn; i++)
        {
            //Logic to add in object and ignore road here
            //Send chunk data over that indicates, where the road is, where the chunk is
            int attemptsAtSpawning = 0;
            bool breakFromLoop = false;
            while(attemptsAtSpawning < 10 && !breakFromLoop)
            {
                attemptsAtSpawning++;
                Vector3 attemptedSpawnLoc = new Vector3(
                    Random.Range(chunkBounds.min.x, chunkBounds.max.x),
                    Random.Range(chunkBounds.min.y, chunkBounds.max.y),
                    Random.Range(chunkBounds.min.z, chunkBounds.max.z)
                    ) ;

                attemptedSpawnLoc = roadChunk.transform.rotation * attemptedSpawnLoc;

                Vector3 completeSpawnPoint = attemptedSpawnLoc + roadChunk.transform.position;

                if (!IsPointInterceptingRoad(chunkData, completeSpawnPoint))
                {
                    GameObject spawnedDecorum = Instantiate(STCMethods.GetWeightedElement(weightedTypes[roadTypeIndex].weightedPrefabs), completeSpawnPoint, Quaternion.identity);
                    //print("Spawned an object");
                    spawnedDecorum.transform.parent = roadChunk.transform;
                    breakFromLoop = true;
                }
            }
            
        }
    }

    private bool IsPointInterceptingRoad(RoadChunkData chunkData,Vector3 spawnLoc)
    {
        if(Vector3.Distance(chunkData.startPoint.position,spawnLoc) < SAFESPAWNDISTANCE)
        {
            //print("With " + spawnLoc + " to " + chunkData.startPoint.position);
            return true;
        }
        if (Vector3.Distance(chunkData.endPoint.position, spawnLoc) < SAFESPAWNDISTANCE)
        {
            //print("Failed on End Node");
            return true;
        }
        for(int i = 0; i < chunkData.midPoints.Length; i++)
        {
            if(Vector3.Distance(chunkData.endPoint.position, spawnLoc) < SAFESPAWNDISTANCE)
            {
                //print("Failed on Mid Node");
                return true;
            }
        }
        return false;
    }

    
}
