using System;
using UnityEngine;

[Serializable]
public class OldHorizontalNavigation
{
    [SerializeField] private float _maxSpeed = 5;
    [SerializeField] private float _maxDistance = 10;

    private float _speed;
    private float _prevValue;
    private Vector3 _position;
    private Vector3 _angles;

    public float speed => _speed;
    public float speedValue => Mathf.Clamp(_speed / _maxSpeed, -1, 1);
    public float arrangement => _position.x;
    public float arrangementValue => Mathf.Clamp(_position.x / _maxDistance, -1, 1);
    public Vector3 position => _position;
    public Vector3 angles => _angles;
    public Vector3 forward => Quaternion.Euler(_angles) * Vector3.forward;

    public void Clear()
    {
        _position = Vector3.zero;
        _angles = Vector3.zero;
        _prevValue = 0;
        _speed = 0;
    }

    public void Update(Vector3 deltaPos, Vector3 deltaRot, float deltaTime)
    {
        deltaRot.z = 0;
        _angles += deltaRot;

        deltaPos.y = 0;
        _position += Quaternion.Euler(_angles) * deltaPos;
        _position.y = 0;

        float delta = MathF.Sign(_position.x) * (_position.x - _prevValue);
        _prevValue = _position.x;

        _speed = delta / deltaTime;
    }
}