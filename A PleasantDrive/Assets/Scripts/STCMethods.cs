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
}
