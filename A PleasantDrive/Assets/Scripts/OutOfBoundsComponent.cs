using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class OutOfBoundsComponent : MonoBehaviour
{
    #region Fields
    private GameObject Player;

    private float distanceCounter;
    [SerializeField] private float distanceTimeToCheck = 0.5f;

    [SerializeField] private float distanceCutOff;

    [SerializeField]
    public UnityEvent outOfBoundsEvent = new UnityEvent();
    #endregion Fields
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        distanceCounter += Time.deltaTime;
        if(distanceCounter > distanceTimeToCheck )
        {
            distanceCounter = 0;
            CheckDistanceToPlayer();
        }
    }

    private void CheckDistanceToPlayer()
    {
        if(Vector3.Distance(transform.position,Player.transform.position) >= distanceCutOff )
        {
            outOfBoundsEvent.Invoke();
        }
    }
}
