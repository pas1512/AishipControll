using UnityEngine;

public class AirshipControll : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private Motor _motor;
    [SerializeField] private Servo _servoMotor;
    [SerializeField] private Servo _servoStear;
    [SerializeField] private Accelerometer _accelerometer;

    [Header("Controll")]
    [SerializeField, Range(-1, 1)] private float _steps;
    [SerializeField, Range(0, 1)] private float _errors;

    [Header("Stabilizers")]
    [SerializeField] private float _maxSpeed = 50;
    [SerializeField] private AirshipStateMachine _stateMashine;

    private Ray _stabLine;
    private Ray _stabDir;

    private void Start()
    {
        _stabDir = SetupRay(transform.forward);
        _stabLine = SetupRay(transform.forward);
        _stateMashine.Clear(_rb.rotation);
        _stateMashine.SetHeihgt(80);
    }

    private void Update()
    {
        if (_accelerometer != null && _rb != null)
            _stateMashine.Update(_accelerometer.acceleration, _rb.rotation, Time.deltaTime);

        if (_motor != null)
        {
            if (Input.GetKeyDown(KeyCode.Q))
                _steps += 0.2f;

            if (Input.GetKeyDown(KeyCode.E))
                _steps -= 0.2f;

            _steps = Mathf.Clamp(_steps, -1, 1);
            _stateMashine.SetSpeed(_steps * _maxSpeed);
            _motor.value = _stateMashine.thrust;
        }

        if(_servoMotor != null)
        {
            float stearInput = Input.GetAxis("Vertical");
            _servoMotor.value = stearInput;

            if (stearInput != 0)
                _stateMashine.SetHeihgt(transform.position.y);
            else
                _servoMotor.value = _stateMashine.pitch;
        }

        if(_servoStear != null)
        {
            float stearInput = Input.GetAxis("Horizontal");
            _servoStear.value = stearInput;

            if (stearInput != 0)
            {
                _stateMashine.Clear(_rb.rotation);
                _stabDir = SetupRay(transform.forward);
                _stabLine = SetupRay(transform.forward);
            }
            else
            {
                _servoStear.value = _stateMashine.yaw;
            }
        }
    }

    private void OnGUI()
    {
        if(_motor != null && _servoMotor != null && _servoStear != null)
        {
            GUI.color = Color.blue;
            GUILayout.Label($"______________ Controll ______________");
            GUILayout.Label($"Motor: {_motor.value}");
            GUILayout.Label($"Servo of motor: {_servoMotor.value}");
            GUILayout.Label($"Servo of stear: {_servoStear.value}");
            GUILayout.Label($"Accelerometer: {_accelerometer.acceleration}");

            GUILayout.Label($"__________ HorStabilization __________");
            GUILayout.Label($"Position: {_stateMashine.imu.position};");
            GUILayout.Label($"Rotation: {_stateMashine.imu.rotation}; Angles: {_stateMashine.imu.angles}; Direction: {_stateMashine.imu.forward};");
            GUILayout.Label($"Speed: {_stateMashine.imu.speed}; SideSpeed: {_stateMashine.imu.sideSpeed};");
            GUILayout.Label($"Arrangement: {_stateMashine.imu.arrangement}; Side: {_stateMashine.imu.side};");
            GUILayout.Label($"Stabiblize distance: {_stabDir.direction} Stabiblize value: {_servoStear.value}");
            GUILayout.Label($"Velocity || Local: {_stateMashine.imu.velocity}; Global: {_stateMashine.imu.globalVelocity}");
        }
    }

    private Ray SetupRay(Vector3 direction)
    {
        return new Ray(transform.position, direction);
    }

    private void DrawRay(Ray ray, Color color, Vector3 position, float length, bool moveToPos)
    {
        Gizmos.color = color;
        Vector3 dir = new Vector3(ray.direction.x, 0, ray.direction.z).normalized;
        Vector3 pos = new Vector3(ray.origin.x, position.y, ray.origin.z);

        if (moveToPos)
            pos = position;

        Gizmos.DrawRay(pos - (dir * length), dir * length * 2);
    }

    private void OnDrawGizmos()
    {
        DrawRay(_stabLine, Color.red, transform.position, 25000, false);
        DrawRay(_stabDir, Color.green, transform.position, 25000, true);
    }
}