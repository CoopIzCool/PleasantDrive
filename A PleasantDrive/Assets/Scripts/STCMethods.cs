using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class STCMethods 
{
    public static float NextGausian(float mean, float standardDeviation = 1f)
    {
        float u1 = Random.value; // uniform random in [0,1]
        float u2 = Random.value; // uniform random in [0,1]

        // Box-Muller transform
        float randStdNormal = Mathf.Sqrt(-2.0f * Mathf.Log(u1)) * Mathf.Sin(2.0f * Mathf.PI * u2);

        // Transform to the desired mean and standard deviation
        float randNormal = mean + standardDeviation * randStdNormal;
        
        return randNormal;
    }

    public static float ExtremeNextGausian(float mean, bool canBeNegative,float standardDeviation = 1f)
    {
        float u1 = Random.value; // uniform random in [0,1]
        float u2 = Random.value; // uniform random in [0,1]

        // Box-Muller transform
        float randStdNormal = Mathf.Sqrt(-2.0f * Mathf.Log(u1)) * Mathf.Sin(2.0f * Mathf.PI * u2);

        // Transform to the desired mean and standard deviation
        float randNormal = mean + standardDeviation * randStdNormal;

        if(canBeNegative)
        {
            return randNormal * randNormal * ((float) Random.Range(0, 2) * 2 - 1);
        }

        return randNormal * randNormal;
    }

    public static GameObject GetWeightedElement(WeightedType[] weightedType)
    {
        int fullWeight = GetFullWeightPerType(weightedType);
        float selectedWeight = (int)(Random.value * GetFullWeightPerType(weightedType));
        //if (selectedWeight < 0 || selectedWeight > GetFullWeightPerType(typeBank))
        //{
        //    print("Uh oh selected weight was " + selectedWeight + " in a weight of" + GetFullWeightPerType(typeBank));
        //    return null;
        //}
        int weightThreshhold = 0;
        for (int i = 0; i < weightedType.Length; i++)
        {
            weightThreshhold += weightedType[i].weightedChance;
            if (weightThreshhold >= selectedWeight)
            {
                return weightedType[i].chunkPrefab;
            }
        }
        return weightedType[weightedType.Length - 1].chunkPrefab;
    }

    private static int GetFullWeightPerType(WeightedType[] weightedType)
    {
        int fullWeight = 0;
        for (int i = 0; i < weightedType.Length; i++)
        {
            fullWeight += weightedType[i].weightedChance;
        }
        return fullWeight;
    }
}
