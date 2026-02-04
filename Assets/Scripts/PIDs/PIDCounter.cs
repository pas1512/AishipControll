using System;
using UnityEngine;

[Serializable]
public class PIDCounter
{
    [SerializeField] private float _proportional = 1.0f;
    [SerializeField] private float _integral = 0.5f;
    [SerializeField] private float _derivative = 0.1f;

    private float _integralValue;
    public float integral => _integralValue;

    private float _previousError;
    public float previousError => _previousError;

    public PIDCounter( float prop, float intg, float deriv)
    {
        _proportional = prop;
        _integral = intg;
        _derivative = deriv;
    }

    public void SetupPID(float proportional, float integral, float derivative)
    {
        _proportional = proportional;
        _integral = integral;
        _derivative = derivative;
    }

    public void SetupPID(Vector3 pid) => SetupPID(pid.x, pid.y, pid.z);

    public float GetValue(float current, float taget, float deltaTime, float min = -1, float max = 1)
    {
        if(deltaTime == 0)
            return 0;

        float error = taget - current;

        if (Mathf.Sign(_previousError) != Mathf.Sign(error))
            _integralValue = 0;

        _integralValue += error * deltaTime;
        float derivative = (error - _previousError) / deltaTime;
        float value = _proportional * error + _integral * _integralValue + _derivative * derivative;
        _previousError = error;

        return Mathf.Clamp(value, min, max);
    }

    public void Clear()
    {
        _integralValue = 0;
        _previousError = 0;
    }
}