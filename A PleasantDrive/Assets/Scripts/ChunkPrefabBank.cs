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
    RightTurn = 4,
}

[System.Serializable]
public struct TypeBank
{
    public WeightedType[] chunkVariants;
}

[System.Serializable]
public struct WeightedType
{
    public GameObject chunkPrefab;
    public int weightedChance;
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
        //print("Pulling from " +  type + (int)type);
        TypeBank bankToPullFrom = chunkTypes[(int)type];

        //int selectedWeight = (int)(Random.value * GetFullWeightPerType(bankToPullFrom));
        //lastUsedChunk = GetRandomChunkByWeight(bankToPullFrom, selectedWeight);

        lastUsedChunk = STCMethods.GetWeightedElement(bankToPullFrom.chunkVariants);
        return lastUsedChunk;
    }

    public GameObject GetMostRecentlyUsedChunkVariant()
    {
        return lastUsedChunk;
    }

    private int GetFullWeightPerType(TypeBank typeBank)
    {
        int fullWeight = 0; 
        for (int i = 0; i < typeBank.chunkVariants.Length; i++)
        {
            fullWeight += typeBank.chunkVariants[i].weightedChance;
        }
        return fullWeight;
    }

    public GameObject GetFirstChunk()
    {
        lastUsedChunk = chunkTypes[0].chunkVariants[0].chunkPrefab;
        return lastUsedChunk;
    }

    private GameObject GetRandomChunkByWeight(TypeBank typeBank, int selectedWeight)
    {
        if(selectedWeight < 0 || selectedWeight > GetFullWeightPerType(typeBank))
        {
            print("Uh oh selected weight was " + selectedWeight + " in a weight of" + GetFullWeightPerType(typeBank));
            return null;
        }
        int weightThreshhold = 0;
        for (int i = 0; i < typeBank.chunkVariants.Length; i++)
        {
            weightThreshhold += typeBank.chunkVariants[i].weightedChance;
            if(weightThreshhold >= selectedWeight)
            {
                print("Sending element " + i);
                return typeBank.chunkVariants[i].chunkPrefab;
            }
        }
        return typeBank.chunkVariants[typeBank.chunkVariants.Length - 1].chunkPrefab;
    }
}
