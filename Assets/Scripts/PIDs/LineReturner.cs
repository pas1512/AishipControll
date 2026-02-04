using System;
using UnityEngine;

[Serializable]
public class LineReturner
{
    [SerializeField] private float _maxCourceLimit = 0.5f;
    [SerializeField] private float _arragementRate = 0.1f;

    [SerializeField] private PIDCounter _pidLine = new PIDCounter(0.06f, 0.00001f, 0.005f);

    public void Clear() => _pidLine.Clear();

    public float GetValue(IMUParcer navigation, float deltaTime)
    {
        return _pidLine.GetValue(navigation.globalVelocity.x, -navigation.arrangement * _arragementRate, deltaTime, -_maxCourceLimit, _maxCourceLimit);
    }
}