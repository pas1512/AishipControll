using System;
using UnityEngine;

[Serializable]
public class HeightStabilizer
{
    [SerializeField] private float _maxCourceLimit = 0.2f;
    [SerializeField] private float _height;

    [SerializeField] private PIDCounter _pidLine = new PIDCounter(0.065f, 0.00001f, 0.007f);

    public void SetHeight(float height)
    {
        _height = height;
    }

    public void Clear()
    {
        _pidLine.Clear();
    }

    public float GetValue(IMUParcer navigation, float deltaTime)
    {
        return _pidLine.GetValue(navigation.position.y, _height, deltaTime, -_maxCourceLimit, _maxCourceLimit);
    }
}
