using System;
using UnityEngine;

[Serializable]
public class AirshipStateMachine
{
    [SerializeField] private float _maxDiviation = 5f;
    [SerializeField] private float _minSideVelocity = 0.42f;
    [SerializeField] private IMUParcer _imuParcer;
    public IMUParcer imu => _imuParcer;

    [SerializeField] private LineStabilizer _lineStab;
    [SerializeField] private DirectionStabiliser _dirStab;
    [SerializeField] private LineReturner _pthRet;
    [SerializeField] private HeightStabilizer _hghtStab;
    [SerializeField] private ThrustControll _thrstCntrl;

    private int _state;

    private float _yaw;
    public float yaw => _yaw;

    private float _pitch;
    public float pitch => _pitch;

    private float _thrust;
    public float thrust => _thrust;

    public void SetHeihgt(float height) => _hghtStab.SetHeight(height);
    public void SetSpeed(float speed) => _thrstCntrl.SetSpeed(speed);

    public void Clear(Quaternion rotation)
    {
        _imuParcer.Clear(rotation);
        _lineStab.Clear();
        _dirStab.Clear();
        _pthRet.Clear();
    }

    public void Update(Vector3 acceleration, Quaternion rotation, float deltaTime)
    {
        _imuParcer.Update(acceleration, rotation, deltaTime);
        _pitch = _hghtStab.GetValue(_imuParcer, deltaTime);
        _thrust = _thrstCntrl.GetValue(_imuParcer, deltaTime);

        switch (_state)
        {
            case 0:
                CourceMoving(deltaTime);
                break;

            case 1:
                DirectionSiabilize(deltaTime);
                break;

            case 2:
                LineReurning(deltaTime);
                break;
        }
    }

    private void CourceMoving(float deltaTime)
    {
        if (_imuParcer.distance > _maxDiviation)
        {
            _state = 1;
        }
        else
        {
            _yaw = _lineStab.GetValue(_imuParcer, deltaTime);
        }
    }

    private void DirectionSiabilize(float deltaTime)
    {
        if (_imuParcer.sideSpeed < _minSideVelocity)
        {
            if (_imuParcer.distance <= _maxDiviation)
                _state = 0;
            else
                _state = 2;
        }
        else
        { 
            _yaw = _dirStab.GetValue(_imuParcer, deltaTime);
        }
    }

    private void LineReurning(float deltaTime)
    {
        if (_imuParcer.distance < _maxDiviation / 2)
        {
            _state = 1;
        }
        else
        {
            _yaw = _pthRet.GetValue(_imuParcer, deltaTime);
        }
    }
}