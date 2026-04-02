using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DrivingTimer : MonoBehaviour
{

    #region Fields
    [SerializeField] private float driveTime;
    private float elapsedDriveTime;
    public UnityEvent playerHasDrivenFullDurationEvent;
    #endregion Fields
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        elapsedDriveTime += Time.fixedDeltaTime;
        if (elapsedDriveTime >= driveTime)
        {
            playerHasDrivenFullDurationEvent.Invoke();
        }
    }
}
