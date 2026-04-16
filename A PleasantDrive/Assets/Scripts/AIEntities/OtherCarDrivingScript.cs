using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class OtherCarDrivingScript : MonoBehaviour
{
    #region Fields
    private RoadChunkData currentRoadChunk;
    [SerializeField]private List<Vector3> pointsPerChunk = new List<Vector3>();
    private int currentPointToDriveTo;

    #region Movement
    [Header("Movement Fields")]
    [SerializeField] private float vehicleSpeed;
    [SerializeField] private float[] drivingRotationSpeeds;
    private float rotationSpeed;
    [SerializeField] private float distanceToNextPoint;
    #endregion Movement
    #endregion

    // Start is called before the first frame update
    void Start()
    {
        rotationSpeed = drivingRotationSpeeds[0];
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //transform.LookAt(pointsPerChunk[currentPointToDriveTo], Vector3.up);
        Quaternion lookAtRotation = Quaternion.LookRotation(pointsPerChunk[currentPointToDriveTo] - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookAtRotation, rotationSpeed * Time.fixedDeltaTime);
        transform.position += transform.forward.normalized * vehicleSpeed * Time.fixedDeltaTime;


        if (Vector3.Distance(transform.position, pointsPerChunk[currentPointToDriveTo]) <= distanceToNextPoint)
        {
            SetNextDriveToPoint();
        }

        if(transform.position.y <= -50)
        {
            DisposeOfObject();
        }
    }

    public void SetCurrentRoadChunk(RoadChunkData _currentRoadChunk)
    {
        currentRoadChunk = _currentRoadChunk;
        SetRotationSpeedByChunkType(_currentRoadChunk.roadType);


        ScrapeChunks(currentRoadChunk);

        
    }

    private void SetRotationSpeedByChunkType(RoadBiomeType roadType)
    {
        switch(roadType)
        {
            case RoadBiomeType.LeftTurn:
            case RoadBiomeType.RightTurn:
                {
                    rotationSpeed = drivingRotationSpeeds[1];
                }
                break;
            default:
                {
                    rotationSpeed = drivingRotationSpeeds[0];
                }
                break;
        }
    }


    private void SetNextDriveToPoint()
    {
        //print("NextPoint");
        currentPointToDriveTo++;
        if (currentPointToDriveTo >= pointsPerChunk.Count)
        {
            if(currentRoadChunk.previousChunk == null)
            {
                DisposeOfObject();
            }
            else
            {
                currentRoadChunk = currentRoadChunk.previousChunk;
                ScrapeChunks(currentRoadChunk);
            }

        }
    }

    private void ScrapeChunks(RoadChunkData roadChunkToUse)
    {
        Vector3 offsetVector = new Vector3(0, 0, -5f);
        offsetVector = roadChunkToUse.gameObject.transform.rotation * offsetVector;
        pointsPerChunk.Clear();
        pointsPerChunk.Add(roadChunkToUse.endPoint.position + offsetVector);
 
        for(int i = roadChunkToUse.midPoints.Length-1; i >= 0; i--)
        {
            pointsPerChunk.Add(roadChunkToUse.midPoints[i].position + offsetVector);
        }
        pointsPerChunk.Add(roadChunkToUse.startPoint.position + offsetVector);

        currentPointToDriveTo = 0;
    }

    private void DisposeOfObject()
    {
        Destroy(gameObject);
    }
}
