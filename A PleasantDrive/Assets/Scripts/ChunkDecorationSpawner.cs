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
    Autumn = 1,
    Cold = 2,
    Cliffside = 3,
    Rocky = 4,

}
public class ChunkDecorationSpawner : MonoBehaviour
{
    #region 
    [SerializeField] private Biome[] weightedTypes;
    private static float SAFESPAWNDISTANCE = 25.0f;
    [SerializeField] private int lowSpawnWeight;
    [SerializeField] private int mediumSpawnWeight;
    [SerializeField] private int highSpawnWeight;

    private float rngSeed;
    #endregion

    private void Start()
    {
        rngSeed = UnityEngine.Random.value * 1000000.0f;
    }
    private void Update()
    {
        rngSeed += 1.0f;
    }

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
                    //Return the object and have a perlin rotation that changes over time copled with a +- ten degree variance
                    GameObject spawnedDecorum = Instantiate(STCMethods.GetWeightedElement(weightedTypes[roadTypeIndex].weightedPrefabs), completeSpawnPoint, 
                        Quaternion.Euler(new Vector3(0,(Mathf.PerlinNoise(0,rngSeed) * 360.0f) + UnityEngine.Random.Range(-10.0f,10.0f),0 )));
                    //print("Spawned an object");
                    spawnedDecorum.transform.parent = roadChunk.transform.GetChild(0);
                    breakFromLoop = true;
                }
            }
            
        }
    }

    private bool IsPointInterceptingRoad(RoadChunkData chunkData,Vector3 spawnLoc)
    {
        if(Vector3.Distance(chunkData.startPoint.position,spawnLoc) < (SAFESPAWNDISTANCE * chunkData.TurnSpacing))
        {
            //print("With " + spawnLoc + " to " + chunkData.startPoint.position);
            return true;
        }
        if (Vector3.Distance(chunkData.endPoint.position, spawnLoc) < (SAFESPAWNDISTANCE * chunkData.TurnSpacing))
        {
            //print("Failed on End Node");
            return true;
        }
        for(int i = 0; i < chunkData.midPoints.Length; i++)
        {
            if(Vector3.Distance(chunkData.endPoint.position, spawnLoc) < (SAFESPAWNDISTANCE * chunkData.TurnSpacing))
            {
                //print("Failed on Mid Node");
                return true;
            }
        }
        return false;
    }

    
}
