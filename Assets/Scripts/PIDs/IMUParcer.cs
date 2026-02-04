using System;
using UnityEngine;

[Serializable]
public class IMUParcer
{
    [SerializeField] private Vector3 _acceleration;
    public Vector3 acceleration => _acceleration;

    [SerializeField] private Vector3 _globalVelocity;
    public Vector3 globalVelocity => _globalVelocity;

    [SerializeField] private Vector3 _velocity;
    public Vector3 velocity => _velocity;

    [SerializeField] private Vector3 _position;

    private Quaternion _originRotation;
    private Quaternion _currentRotation;

    public Vector3 position => _position;
    public float arrangement => _position.x;
    public float side => Mathf.Sign(_position.x);
    public float distance => Mathf.Abs(_position.x);

    public float speed => _velocity.magnitude;
    public float sideSpeed => Mathf.Abs(_globalVelocity.x);

    public Quaternion rotation => Quaternion.Inverse(_originRotation) * _currentRotation;
    public Vector3 angles => rotation.eulerAngles;
    public Vector3 forward => rotation * Vector3.forward;

    public void Clear(Quaternion eulerAngels)
    {
        _position.x = 0;
        _position.z = 0;
        _originRotation = eulerAngels;
    }

    public void ClearPosition()
    {
        _position = Vector3.zero;
    }

    public void Update(Vector3 acceleration, Quaternion rotation, float deltaTime)
    {
        _acceleration = acceleration;
        _currentRotation = rotation;
        _velocity += acceleration * deltaTime;
        _globalVelocity = this.rotation * _velocity;
        _position += _globalVelocity * deltaTime;
    }
}