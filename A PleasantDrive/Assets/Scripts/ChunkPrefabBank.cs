using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Jobs;


public enum ChunkTypes
{
    Flat = 0,
    Incline = 1,
    Decline = 2,
    LeftTurn = 3,
    RightTurn = 4
}

[System.Serializable]
public struct TypeBank
{
    public GameObject[] chunkVariants;
}

public class ChunkPrefabBank : MonoBehaviour
{
    #region Fields
    [SerializeField] private TypeBank[] chunkTypes;
    private GameObject lastUsedChunk;
    #endregion Fields

    public GameObject GetChunkByType(ChunkTypes type)
    {
        float randomValue = Random.value;
        int variantCount = chunkTypes[(int)type].chunkVariants.Length;

        lastUsedChunk = chunkTypes[(int)type].chunkVariants[(int)(randomValue * variantCount)];
        return lastUsedChunk;
    }

    public GameObject GetMostRecentlyUsedChunkVariant()
    {
        return lastUsedChunk;
    }
}
