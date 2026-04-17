using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AICarSpawner : MonoBehaviour
{
    #region Fields
    private static float AISPAWNCHANCE = 10;
    [SerializeField] private GameObject[] carPrefabs;
    #endregion Fields

    public void AISpawnHandling(RoadChunkData chunkData)
    {
        float spawnOdds = UnityEngine.Random.value * AISPAWNCHANCE;
        int randomCarPrefabIndex = (int)(Random.value* carPrefabs.Length);
        if (spawnOdds < 1.0f)
        {
            OtherCarDrivingScript newCar = Instantiate(carPrefabs[randomCarPrefabIndex], chunkData.endPoint.position, chunkData.gameObject.transform.rotation).GetComponent<OtherCarDrivingScript>();
            newCar.transform.forward = chunkData.transform.right;
            newCar.SetCurrentRoadChunk(chunkData);
        }
    }
}
