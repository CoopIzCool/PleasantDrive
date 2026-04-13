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
    [SerializeField] private float rotationSpeed;
    [SerializeField] private float distanceToNextPoint;
    #endregion Movement
    #endregion

    // Start is called before the first frame update
    void Start()
    {
        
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
            Destroy(gameObject);
        }
    }

    public void SetCurrentRoadChunk(RoadChunkData _currentRoadChunk)
    {
        currentRoadChunk = _currentRoadChunk;
        ScrapeChunks(currentRoadChunk);
    }


    private void SetNextDriveToPoint()
    {
        print("NextPoint");
        currentPointToDriveTo++;
        if (currentPointToDriveTo >= pointsPerChunk.Count)
        {
            currentRoadChunk = currentRoadChunk.previousChunk;
            ScrapeChunks(currentRoadChunk);
        }
    }

    private void ScrapeChunks(RoadChunkData roadChunkToUse)
    {
        pointsPerChunk.Clear();
        pointsPerChunk.Add(roadChunkToUse.endPoint.position + new Vector3(5.0f, 0, 0));
        for(int i = roadChunkToUse.midPoints.Length-1; i >= 0; i--)
        {
            pointsPerChunk.Add(roadChunkToUse.midPoints[i].position + new Vector3(5.0f, 0,0));
        }
        pointsPerChunk.Add(roadChunkToUse.startPoint.position + new Vector3(5.0f, 0, 0));

        currentPointToDriveTo = 0;
    }
}
