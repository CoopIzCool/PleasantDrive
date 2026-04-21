using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Linq;
using Unity.Mathematics;
using Unity.Splines.Examples;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Splines;


public struct RoadChunkHolder
{
    public GameObject chunkObject;
    public int totalKnotNum;
}

public enum RoadBiomeType
{
    Flat,
    Incline,
    Decline,
    LeftTurn,
    RightTurn
}
public class ChunkSpawnManager : MonoBehaviour
{
    #region Fields

    [Header("Chunks")]
    [SerializeField] private int chunkCount;

    [SerializeField] private Transform chunkFather;
    private Queue<RoadChunkHolder> currentChunkQueue;
    private GameObject lastGameObjectSpawnedInQueue;
    private Vector3 lastZOffset = Vector3.zero;
    private ChunkPrefabBank prefabBank;


    #region Splines
    [Header("Splines")]
    [SerializeField] private float roadThickness = 5.0f;
    private Spline TestSpline;
    GameObject splineGameObject;
    private static float DIRTYROADYOFFSET = 0.01f;
    private static float MEDIANGAUSIANVALUE = 0.674f;
    private static float ROADOFFSETTHRESHOLD = 1.0f;
    private float gausianValue = 0.0f;
    #endregion Splines

    #region RNG
    private float xRandomSeed;
    private float yRandomSeed;
    private RoadBiomeType currentBiomeType = RoadBiomeType.Flat;
    float biomeSteak = 0.0f;
    private static int CHUNKSTOBEGENERATEDBEFORENEXTTURN = 15;
    private static int TURNDISCOURAGE = 10;
    private int turnBuffer = 0;
    private int turnStreak = 0;
    #endregion RNG

    #region Decorum
    private ChunkDecorationSpawner decorationSpawner;
    private RoadType currentBiome = RoadType.Grass;
    private float xBiomeSeedA;
    private float yBiomeSeedA;
    private float xBiomeSeedB;
    private float yBiomeSeedB;
    #endregion Decorum

    #region Despawning
    [Header("Despawning")]
    [SerializeField] private int chunksPassedBeforeDespawning;
    int countedChunks = 0;
    #endregion Despawning

    #region AI
    //Replace with prefab bank
    [Header("AI")]
    private AICarSpawner carSpawner;
    #endregion AI

    #endregion Fields
    // Start is called before the first frame update
    void Start()
    {
        prefabBank = GetComponent<ChunkPrefabBank>(); 
        decorationSpawner = FindAnyObjectByType<ChunkDecorationSpawner>();
        carSpawner = GetComponent<AICarSpawner>();
        SetUpRNG();
        SetUpRoad();
        

    }

    // Update is called once per frame
    void Update()
    {
       
    }

    #region Set Up
    private void SetUpRoad()
    {
        SetUpSpline();

        //instantiate chunk queue
        currentChunkQueue = new Queue<RoadChunkHolder>();
        for (int i = 0; i < chunkCount; i++)
        {
            SpawnChunkPoint();
        }
    }

    private void SetUpSpline()
    {
        splineGameObject = new GameObject("The Road");
        splineGameObject.AddComponent<SplineContainer>();
        splineGameObject.AddComponent<MeshRenderer>();
        splineGameObject.AddComponent<MeshFilter>();
        LoftRoadBehaviour loftRoad = splineGameObject.AddComponent<LoftRoadBehaviour>();

        loftRoad.Widths.Add(new SplineData<float>(roadThickness));


        TestSpline = splineGameObject.GetComponent<SplineContainer>().Spline;
        TestSpline.SetTangentMode(TangentMode.AutoSmooth);
        TestSpline.Add(new BezierKnot(new Vector3(0,0.5f,0)));
        splineGameObject.transform.parent = chunkFather;
        splineGameObject.transform.position = new Vector3(0, DIRTYROADYOFFSET, 0);

    }

    private void SetUpRNG()
    {
        xRandomSeed = UnityEngine.Random.value * 1000000.0f;
        //print(xRandomSeed);
        yRandomSeed = UnityEngine.Random.value * 1000000.0f;
        xBiomeSeedA = UnityEngine.Random.value * 1000000.0f;
        yBiomeSeedA = UnityEngine.Random.value * 1000000.0f;

        xBiomeSeedB = UnityEngine.Random.value * 1000000.0f;
        yBiomeSeedB = UnityEngine.Random.value * 1000000.0f;
    }

    #endregion Set Up

    //ToDo, Fix road handling to delete spline when road has gone overboard. This will add up if left around
    public void SpawnChunkPoint()
    {
        RoadChunkHolder currentRoadChunk = new RoadChunkHolder();

        //Step 1: get random chunk with terrain
        //Hey future Ryan, if this is gonna be a problem should these be converted into a pooler? Maybe past Ryan maybe. 
        if (lastGameObjectSpawnedInQueue != null)
        {
            currentRoadChunk.chunkObject = Instantiate(GetChunkPrefab());
            currentRoadChunk.chunkObject.GetComponent<RoadChunkData>().previousChunk = lastGameObjectSpawnedInQueue.GetComponent<RoadChunkData>();
        }
        else
        {
            currentRoadChunk.chunkObject = Instantiate(prefabBank.GetFirstChunk());
        }
        currentRoadChunk.chunkObject.GetComponent<RoadChunkData>()?.SetChunkManager(this);
            
        currentRoadChunk.totalKnotNum = currentRoadChunk.chunkObject.GetComponent<RoadChunkData>().splineKnots;

        //Step 2: add random levels of z variance. NEED (occasionally Add y variance)
        HandleChunkVariance(currentRoadChunk);

        //Step 3: Assign road chunk to parent for easy organization and debugging
        currentRoadChunk.chunkObject.transform.parent = chunkFather;

        //Step 4: Garbage collect chunks and spline knots
        DeleteOverflowingChunks();

        //Step 5: Add Terrain Chunk to queue and add new point to road
        AddEndSplineKnotAndEnqueue(currentRoadChunk);

        //Step 6:Smooth chunk placements based on proximity to the last to keep chunks in line
        HandleLastChunk(currentRoadChunk.chunkObject, gausianValue);

        //Step 7: Add decorum to road chunk
        //Temporarily adding in set value to grass, update based on Perlin Noise? when ready
        HandleBiomeGeneration();
        decorationSpawner.SpawnDecorum(currentBiome, currentRoadChunk.chunkObject);

        //Step 8: Occasionally add in a car 
        if(currentRoadChunk.chunkObject.GetComponent<RoadChunkData>().roadType != RoadBiomeType.LeftTurn ||
            currentRoadChunk.chunkObject.GetComponent<RoadChunkData>().roadType != RoadBiomeType.RightTurn)
        carSpawner.AISpawnHandling(currentRoadChunk.chunkObject.GetComponent<RoadChunkData>());
    }

    #region Chunk Spawning and Handling
    private void HandleChunkVariance(RoadChunkHolder currentRoadChunk)
    {
        if (lastGameObjectSpawnedInQueue != null)
        {
            //y values
            Vector3 yVariance = Vector3.zero;
            //Vector3 yVariance = new Vector3(0,GetYVariance(1.0f, 1.5f),0);

            if (yVariance != Vector3.zero)
            {
                currentRoadChunk.chunkObject.transform.position = (lastGameObjectSpawnedInQueue.GetComponent<RoadChunkData>().endPoint.position + yVariance);
                TestSpline.RemoveAt(TestSpline.Count - 1);
                //TestSpline.Count;
                AddKnotToSpline(currentRoadChunk.chunkObject.GetComponent<RoadChunkData>().startPoint.position, currentRoadChunk.chunkObject.GetComponent<RoadChunkData>().startPoint.rotation);
                //currentRoadChunk.totalKnotNum += 1;
                lastZOffset = Vector3.zero;
            }
            else
            {
                gausianValue = 0;// STCMethods.ExtremeNextGausian(0, true, 0.65f);
                //If the gausian value falls in the 50th percentile, set it to 0
                gausianValue = (Mathf.Abs(gausianValue)) <= (0.75 * MEDIANGAUSIANVALUE) ? 0 : gausianValue;
                Vector3 newOffset = new Vector3(0f, 0, gausianValue);
                //Update Z Offset to this plus next value and then reset it to next chunk
                lastZOffset += newOffset;
                currentRoadChunk.chunkObject.transform.position = (lastGameObjectSpawnedInQueue.GetComponent<RoadChunkData>().endPoint.position);// + lastZOffset);
                currentRoadChunk.chunkObject.transform.rotation = Quaternion.LookRotation(lastGameObjectSpawnedInQueue.GetComponent<RoadChunkData>().endPoint.forward);
                lastZOffset = newOffset;
            }
        }
        else
        {

            currentRoadChunk.chunkObject.transform.position = Vector3.zero;
        }
    }

    private float GetYVariance(float stdDeviation = 1.0f, float yThreshold = 2.0f)
    {
        float yVariance = STCMethods.NextGausian(0, stdDeviation);
        if (yVariance > yThreshold)
        {
            yVariance = yVariance - yThreshold;
        }
        else if (yVariance < yThreshold * -1)
        {
            yVariance = yVariance + yThreshold;
        }
        else
        {
            print("Theres Nothing");
            yVariance = 0;
        }
        return yVariance;
    }

    private void HandleLastChunk(GameObject chunkObject, float zOffset)
    {
        if (lastGameObjectSpawnedInQueue != null && zOffset < ROADOFFSETTHRESHOLD)
        {
            Vector3 currentChunkPos = chunkObject.transform.position;
            //chunkObject.transform.position = new Vector3(currentChunkPos.x, currentChunkPos.y, lastGameObjectSpawnedInQueue.transform.position.z);
        }
        lastGameObjectSpawnedInQueue = chunkObject;
    }

    private void DeleteOverflowingChunks()
    {
        //To do, find a way to optimize how I'm destroying this?
        if (currentChunkQueue.Count >= chunkCount)
        {
            RoadChunkHolder dequedChunk = currentChunkQueue.Dequeue();
            
            for(int i = 0; i < dequedChunk.totalKnotNum; i++) TestSpline.RemoveAt(i);

            Destroy(dequedChunk.chunkObject);
        }
    }

    #region Spline Knots
    private void AddEndSplineKnotAndEnqueue(RoadChunkHolder currentRoadChunk)
    {
        float elevatedNodePoint = 0.51f;

        if(currentRoadChunk.chunkObject.GetComponent<RoadChunkData>().roadType == RoadBiomeType.Incline ||
            currentRoadChunk.chunkObject.GetComponent<RoadChunkData>().roadType == RoadBiomeType.Decline)
        {
            elevatedNodePoint = 0.6f;
        }

        for(int i = 0; i <  currentRoadChunk.chunkObject.GetComponent<RoadChunkData>().midPoints.Length; i++)
        {
            Vector3 spawnedRoadChunkMidPos = currentRoadChunk.chunkObject.GetComponent<RoadChunkData>().midPoints[i].position;
            AddKnotToSpline(spawnedRoadChunkMidPos + new Vector3(0, elevatedNodePoint, 0), currentRoadChunk.chunkObject.GetComponent<RoadChunkData>().midPoints[i].rotation);
            currentRoadChunk.totalKnotNum += 1;
        }

        Vector3 spawnedRoadChunkEndPos = currentRoadChunk.chunkObject.GetComponent<RoadChunkData>().endPoint.position;
        AddKnotToSpline(spawnedRoadChunkEndPos + new Vector3(0, elevatedNodePoint, 0), currentRoadChunk.chunkObject.GetComponent<RoadChunkData>().endPoint.rotation);
        //currentRoadChunk.totalKnotNum += 1;

        currentChunkQueue.Enqueue(currentRoadChunk);

    }

    private void AddKnotToSpline(Vector3 knotPos, Quaternion knotRot)
    {
        BezierKnot newKnot = new BezierKnot(knotPos);
        newKnot.Rotation = knotRot;
        TestSpline.Add(newKnot);
        TestSpline.SetTangentMode(TangentMode.AutoSmooth);
        
    }

    private void AdjustKnotBeforeElevation()
    {
        BezierKnot lastKnot = TestSpline[TestSpline.Count - 1];
        lastKnot.Position = lastKnot.Position + new float3(0, 0.1f, 0);
    }

    #endregion Spline Knots

    //Theres a lot I can do here so I want to document it.
    /// 
    /// Goal: Create a immersive hill environment, to do so would require a string of consecutive inclines or declines
    /// Part 2: Perlin noise created spurts but I want them to be rarer and have more significance
    /// 
    private GameObject GetChunkPrefab()
    {
        float perlinSample = Mathf.PerlinNoise(xRandomSeed, yRandomSeed);
        float turnSample = Mathf.PerlinNoise(xRandomSeed * -1.0f, yRandomSeed * -1.0f);
        xRandomSeed+= 1.0f;
        turnBuffer--;
        switch (currentBiomeType)
        {
            case RoadBiomeType.Flat:
                {
                    if (perlinSample <= 0.125f)
                    {
                        print("Going low");
                        currentBiomeType = RoadBiomeType.Decline;

                        biomeSteak = 0.98f;
                        return prefabBank.GetChunkByType(ChunkTypes.Decline);
                    }
                    else if (perlinSample >= 0.875f)
                    {
                        print("Going high");
                        currentBiomeType = RoadBiomeType.Incline;
                        biomeSteak = 0.98f;
                        return prefabBank.GetChunkByType(ChunkTypes.Incline);
                    }
                    //Turn only if its been an amount of turns and we dont have the road turning in on itself (turn steak) End goal is to encourage turns but only those that keep the road healthy
                    else if(turnSample <= 0.15f && turnBuffer <= 0 && turnStreak > -1)
                    {
                        print("Turning Left");
                        currentBiomeType = RoadBiomeType.LeftTurn;
                        turnStreak--;
                        return prefabBank.GetChunkByType(ChunkTypes.LeftTurn);
                    }
                    else if (turnSample >= 0.85f && turnBuffer <= 0 && turnStreak < 1)
                    {
                        print("Turning Right");
                        currentBiomeType = RoadBiomeType.RightTurn;
                        turnStreak++;
                        return prefabBank.GetChunkByType(ChunkTypes.RightTurn);
                    }

                    return prefabBank.GetChunkByType(ChunkTypes.Flat);
                }
                
            case RoadBiomeType.Incline:
                {
                    if(perlinSample <= biomeSteak)
                    {
                        biomeSteak *= UnityEngine.Random.Range(0.95f, 0.99f); 
                        return prefabBank.GetMostRecentlyUsedChunkVariant();
                    }
                    else
                    {
                        biomeSteak = 0.0f;
                        currentBiomeType = RoadBiomeType.Flat;
                        return prefabBank.GetChunkByType(ChunkTypes.Flat);
                    }
                }
                
            case RoadBiomeType.Decline:
                {
                    if (perlinSample <= biomeSteak)
                    {
                        biomeSteak *= UnityEngine.Random.Range(0.95f, 0.99f);
                        return prefabBank.GetMostRecentlyUsedChunkVariant();
                    }
                    else
                    {
                        biomeSteak = 0.0f;
                        currentBiomeType = RoadBiomeType.Flat;
                        return prefabBank.GetChunkByType(ChunkTypes.Flat);
                    }
                }

                //Add more logic for turning when needed
            case RoadBiomeType.LeftTurn:
                {
                    currentBiomeType = RoadBiomeType.Flat;
                    turnBuffer = CHUNKSTOBEGENERATEDBEFORENEXTTURN + Mathf.Max(0, TURNDISCOURAGE - turnBuffer);
                    return prefabBank.GetChunkByType(ChunkTypes.Flat);
                }

            case RoadBiomeType.RightTurn:
                {
                    currentBiomeType = RoadBiomeType.Flat;
                    turnBuffer = CHUNKSTOBEGENERATEDBEFORENEXTTURN + Mathf.Max(0, TURNDISCOURAGE - turnBuffer);
                    return prefabBank.GetChunkByType(ChunkTypes.Flat);
                }

            default:
                {
                    return prefabBank.GetChunkByType(ChunkTypes.Flat);
                }
        }  
    }
    #endregion

    #region Decorum
    private void HandleBiomeGeneration()
    {
        float randomBiomeValueA = Mathf.PerlinNoise(xBiomeSeedA,0);
        float randomBiomeValueB = Mathf.PerlinNoise(xBiomeSeedB, yBiomeSeedB);
        int autumnWind = 0;
        xBiomeSeedA += 0.025f;
        xBiomeSeedB += 0.025f;
        yBiomeSeedA += 0.025f;
        yBiomeSeedB += 0.025f;
        //Perhaps this statement will be edited in the future but for now a switch statement for each part and what the transition values look like for each one will suffice
        switch (currentBiome)
        {
            case RoadType.Grass:
                {
                    if(randomBiomeValueA > 0.75f)
                    {
                        //print("Autumn Time! " + randomBiomeValueA);
                        currentBiome = RoadType.Autumn;
                    }
                    else if(randomBiomeValueA < 0.25)
                    {
                        print("BRRRRRR");
                        currentBiome = RoadType.Cold;
                    }

                }
                break;

            case RoadType.Autumn:
                {
                    autumnWind++;
                    if (randomBiomeValueA < 0.27f)
                    {
                        //print("Autumn streak: " + autumnWind + " : " + randomBiomeValueA);
                        autumnWind = 0;
                        currentBiome = RoadType.Grass;
                    }

                }
                break;

            case RoadType.Cold:
                {
                    autumnWind++;
                    if (randomBiomeValueA > 0.73f)
                    {
                        //print("Autumn streak: " + autumnWind + " : " + randomBiomeValueA);
                        autumnWind = 0;
                        currentBiome = RoadType.Grass;
                    }

                }
                break;
        }

    }
    #endregion

    public void PassedDespawnPoint()
    {
        countedChunks++;
        if(countedChunks >= chunksPassedBeforeDespawning)
        {
            //print(countedChunks);
            SpawnChunkPoint();
        }
    }

}
