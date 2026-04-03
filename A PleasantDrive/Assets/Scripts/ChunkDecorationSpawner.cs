using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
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

    public void SpawnDecorum(RoadType roadType)
    {
        float randomDecorumSpawnChance = Random.value;
        //I do not feel like breaking down this math function into desmos so guess who is writing this out by hand!!!
        if (randomDecorumSpawnChance >= 0.95f)
        {
            SpawnBiomePrefabs(roadType, 3);
        }
        else if (randomDecorumSpawnChance >= 0.85f)
        {
            SpawnBiomePrefabs(roadType, 2);
        }
        else if (randomDecorumSpawnChance >= 0.7f)
        {
            SpawnBiomePrefabs(roadType, 1);
        }
    }

    private void SpawnBiomePrefabs(RoadType roadType, int prefabsToSpawn)
    {
        int roadTypeIndex= (int)roadType;
        for(int i = 0; i < prefabsToSpawn; i++)
        {
            //Logic to add in object and ignore road here
        }
    }
}
