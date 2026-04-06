using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovementHandler : MonoBehaviour
{
    #region Fields
    [SerializeField] private float accelSpeed;
    [SerializeField] private float turnSpeed;
    [SerializeField] private float maxVelocity;
    private Vector3 currentVelocity;

    [SerializeField] private PlayerInput _playerInput;
    private bool _isMoving;
    private bool _isBreaking;
    private bool _isTurningLeft;
    private bool _isTurningRight;
    #endregion
    // Start is called before the first frame update
    void Start()
    {
        _playerInput = GetComponent<PlayerInput>();
        //_playerInput.actions["Accel"].performed += Accelerate;
        //_playerInput.actions["Brake"].performed += Brake;
        //_playerInput.actions["LeftSteer"].performed += TurnLeft;
        //_playerInput.actions["RightSteer"].performed += TurnRight;
        _playerInput.actions["Accel"].started += ctx => { _isMoving = true; };
        _playerInput.actions["Brake"].started += ctx => { _isBreaking = true; };
        _playerInput.actions["LeftSteer"].started += ctx => { _isTurningLeft = true; };
        _playerInput.actions["RightSteer"].started += ctx => { _isTurningRight = true; };
        _playerInput.actions["Accel"].canceled += ctx => { _isMoving = false; };
        _playerInput.actions["Brake"].canceled += ctx => { _isBreaking = false; };
        _playerInput.actions["LeftSteer"].canceled += ctx => { _isTurningLeft = false; };
        _playerInput.actions["RightSteer"].canceled += ctx => { _isTurningRight = false; };
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += currentVelocity;
        //print(currentVelocity);

        if (_isMoving)
        {
            Accelerate();
        }
        if (_isBreaking)
        {
            Brake();
        }
        if (_isTurningLeft)
        {
            Turn(false);
        }
        if (_isTurningRight)
        {
            Turn(true);
        }
    }

    public void Accelerate()
    {
        print("vroooom");
        currentVelocity += (transform.forward.normalized) * accelSpeed * Time.fixedDeltaTime;
        // = currentVelocity.magnitude > maxVelocity ? currentVelocity : transform.forward * maxVelocity;
        

    }

    public void Brake()
    {
        currentVelocity /= 1.1f;
        currentVelocity -= transform.forward.normalized * accelSpeed * Time.fixedDeltaTime;
        currentVelocity = currentVelocity.magnitude <= 1.0f ? Vector3.zero : currentVelocity;
        //transform.position += currentVelocity;
    }

    //Yeah we should handle this later if Choi cant get back to us
    public void Turn(bool right)
    {
        print("TURNING");
        float turnInput = turnSpeed * (right ? 1 : -1);
        Vector3 currentRotation = transform.rotation.eulerAngles;
        transform.rotation = Quaternion.Euler(currentRotation.x, currentRotation.y + turnInput, currentRotation.z);//new Vector3(currentRotation.x, currentRotation.y, currentRotation.z);
        //currentVelocity += (right ? transform.right : transform.right * -1.0f) * turnSpeed * Time.fixedDeltaTime;
    }

}
