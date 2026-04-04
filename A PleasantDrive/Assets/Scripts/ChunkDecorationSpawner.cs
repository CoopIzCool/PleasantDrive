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
    #endregion

    public void SpawnDecorum(RoadType roadType, GameObject roadChunk)
    {
        float randomDecorumSpawnChance = Random.value;
        int roadTypeIndex = (int)roadType;
        int numOfChunksToSpawn = 0;
        RoadChunkData chunkData = roadChunk.GetComponent<RoadChunkData>();
        Bounds chunkBounds = roadChunk.GetComponentInChildren<BoxCollider>().bounds;

        //I do not feel like breaking down this math function into desmos so guess who is writing this out by hand!!!
        if (randomDecorumSpawnChance >= 0.95f)
        {
            numOfChunksToSpawn = 3;
        }
        else if (randomDecorumSpawnChance >= 0.85f)
        {
            numOfChunksToSpawn = 2;
        }
        else if (randomDecorumSpawnChance >= 0.7f)
        {
            numOfChunksToSpawn = 1;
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
                    );

                    GameObject spawnedDecorum = Instantiate(STCMethods.GetWeightedElement(weightedTypes[roadTypeIndex].weightedPrefabs), (attemptedSpawnLoc) + roadChunk.transform.position, Quaternion.identity);
                    //print("Spawned an object at" + );
                    spawnedDecorum.transform.parent = roadChunk.transform;
                    breakFromLoop = true;
                

            }
            
        }
    }


    
}
