using System;
using UnityEngine;

[Serializable]
public class ThrustControll
{
    [SerializeField] private float _speed;
    [SerializeField] private PIDCounter _pidThrust = new PIDCounter(0.065f, 0.00001f, 0.007f);
    private float _thrust;

    public void SetSpeed(float speed) => _speed = speed;
    public void Clear() => _pidThrust.Clear();

    public float GetValue(IMUParcer navigation, float deltaTime)
    {
        _thrust += _pidThrust.GetValue(navigation.velocity.z, _speed, deltaTime);
        return Mathf.Clamp01(_thrust);
    }
}
