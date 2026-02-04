using System;
using UnityEngine;

[Serializable]
public class LineStabilizer
{
    [SerializeField] private float _maxCourceLimit = 0.2f;

    [SerializeField] private PIDCounter _pidLine = new PIDCounter(0.06f, 0.00001f, 0.005f);
    [SerializeField] private PIDCounter _pidAxis = new PIDCounter(0.2f, 0.00001f, 0.0001f);
    private float _direction;

    public void Clear()
    {
        _pidLine.Clear();
        _pidAxis.Clear();
    }

    public float GetValue(IMUParcer navigation, float deltaTime)
    {
        _direction = _pidLine.GetValue(navigation.arrangement, 0, deltaTime, -_maxCourceLimit, _maxCourceLimit);
        float current = GetCurrentAxis(navigation.forward, Vector3.forward);
        return _pidAxis.GetValue(current, _direction * 90, deltaTime);
    }

    public float GetCurrentAxis(Vector3 curret, Vector3 target)
    {
        Vector2 crnt = new Vector2(curret.x, curret.z).normalized;
        Vector2 trgt = new Vector2(target.x, target.z).normalized;
        return Vector2.SignedAngle(crnt, trgt);
    }
}