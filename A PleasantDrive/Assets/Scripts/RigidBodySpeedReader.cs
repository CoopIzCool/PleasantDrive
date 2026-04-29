using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RigidBodySpeedReader : MonoBehaviour
{
    #region Fields
    [SerializeField] private Rigidbody rb;
    [SerializeField] private TMP_Text speedText;
    float currentSpeed;
    #endregion Fields
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        currentSpeed = rb.velocity.magnitude * 2.0f;
        if(currentSpeed < 5f)
        {
            currentSpeed = 0;
        }
        int hundrethSpeed = (int)(currentSpeed * 100f);
        speedText.text = (((float)(hundrethSpeed))/100f).ToString();
    }
}
