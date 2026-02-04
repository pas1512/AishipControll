using System;
using UnityEngine;

[Serializable]
public class DirectionStabiliser
{
    [SerializeField] private PIDCounter _pid = new PIDCounter(0.06f, 0.00001f, 0.003f);

    public void Clear() => _pid.Clear();

    public float GetValue(IMUParcer navigation, float deltaTime)
    {
        return _pid.GetValue(navigation.globalVelocity.x, 0, deltaTime);
    }
}