using System;
using UnityEngine;

[Serializable]
public class OldHorizontalStabilizer
{
    [SerializeField] private OldHorizontalNavigation _navigation;
    [SerializeField] private PIDCounter _pid;
    [SerializeField] private float _maxStearAngle = 35;

    public Vector3 position => _navigation.position;
    public Vector3 angles => _navigation.angles;
    public float speed => _navigation.speedValue;
    public float arrangement => _navigation.arrangementValue;
    public float PIDError => _pid.previousError;
    public float PIDIntegral => _pid.integral;

    private float _current;
    public float current => _current;

    public void Clear() => _navigation.Clear();

    public void Update(Vector3 deltaPos, Vector3 deltaRot, float deltaTime)
    {
        _navigation.Update(deltaPos, deltaRot, deltaTime);
    }

    public float GetValue(float deltaTime)
    {
        float along = GetAlongValue(_navigation.forward, _maxStearAngle);
        float to = GetToValue(_navigation.position, _navigation.forward);
        float distance = Mathf.Abs(_navigation.arrangementValue);
        float value = EvaluateTanh(distance, 0, 1);
        float target = Mathf.Lerp(along, to, value);
        return target;
        //float error = target - _current;
        //Debug.Log($"current:{_current} target:{target} error:{error}");
        //_current += _pid.GetValue(error, deltaTime);
    }

    private float GetAlongValue(Vector3 direction, float maxAngle)
    {
        Vector3 dir = direction;
        dir.y = 0;
        dir.Normalize();

        float angle = Vector3.SignedAngle(dir, Vector3.forward, Vector3.up);
        return Mathf.Clamp(angle / maxAngle, -1, 1);
    }

    private float GetToValue(Vector3 position, Vector3 forward)
    {
        Vector3 frw = forward;
        frw.y = 0;
        frw.Normalize();

        Vector3 pos = position;
        pos.y = 0;

        float toRight = Vector3.Dot(frw, Vector3.back);
        float lineSide = Mathf.Sign(pos.x);

        return lineSide * toRight;
    }

    private float EvaluateTanh(float v, float x0, float x1)
    {
        v = Mathf.Clamp01(v);
        float k = 5.4f / (x1 - x0);
        float c = (x0 + x1) / 2;
        float t = MathF.Tanh(k * (v - c));
        return (t + 1f) / 2f;
    }

    private float EvalueateByCircle(float value, float width)
    {
        value = Mathf.Clamp01(value);
        float part = 1 + width;
        float pow = MathF.Pow(value * part - part, 2);

        if (pow > 1)
            return 0;

        return MathF.Sqrt(1 - pow);
    }
}