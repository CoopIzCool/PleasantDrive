using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PassedDespawnPoint : MonoBehaviour
{
    [SerializeField]
    public UnityEvent outOfBoundsEvent = new UnityEvent();

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            GetComponent<Collider>().enabled = false;
            outOfBoundsEvent.Invoke();
        }
    }
}
