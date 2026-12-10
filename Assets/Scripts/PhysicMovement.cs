using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class PhysicMovement : MonoBehaviour
{
        
    [SerializeField] private float _forwardForce = 5; 
    [SerializeField] private float _brakeForce = 3; 
    [SerializeField] private float _speedMax = 100f;
    [SerializeField] private float _speedMaxVariance = 10f;
    [SerializeField] private float _torqueForce = 5;
    
    private Rigidbody _rb;
    private Boost _boost;
    
    public float _turnDirection = 0f;
    public bool _accelerate = false;
    public bool _brake = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _boost = GetComponent<Boost>();
    }

    private void FixedUpdate()
    {
        _rb.maxLinearVelocity = Random.Range(_speedMax - _speedMaxVariance * 0.5f, _speedMax + _speedMaxVariance * 0.5f);
        if(_accelerate)
        {
            _rb.AddForce(transform.forward * _forwardForce, ForceMode.Acceleration);
        }

        if (_boost.CanBoost)
        {
            _rb.AddForce(transform.forward * _boost.BoostForce, ForceMode.Acceleration);
        }

        // Not allowed
        // _boost.BoostForce = 50;
        
        Vector3 localVelocity = transform.InverseTransformDirection(_rb.linearVelocity);
        if(localVelocity.z > 0 && _brake) _rb.AddForce(transform.forward * (-1.0f * _brakeForce), ForceMode.Acceleration);
        
        if(_rb.linearVelocity.magnitude > 0)
        {
            _rb.AddTorque(Vector3.up * _turnDirection, ForceMode.VelocityChange);
        }
        
    }

    private void OnDrawGizmos()
    {
        if(_rb)
        {
            Debug.DrawRay(transform.position, _rb.linearVelocity, Color.orange);
        }
    }

    public void OnTurn(InputAction.CallbackContext ctx)
    {
        _turnDirection = ctx.ReadValue<float>();
    }
    public void OnAccelerate(InputAction.CallbackContext ctx)
    {
        _accelerate = ctx.ReadValueAsButton();
    }
    public void OnBrake(InputAction.CallbackContext ctx)
    {
        _brake = ctx.ReadValueAsButton();
    }
}