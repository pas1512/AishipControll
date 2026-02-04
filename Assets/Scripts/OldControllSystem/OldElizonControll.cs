using UnityEngine;

public class OldElizonControll : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private Motor _motor;
    [SerializeField] private Servo _servoMotor;
    [SerializeField] private Servo _servoStear;

    [Header("Controll")]
    [SerializeField, Range(-1, 1)] private float _steps;
    [SerializeField, Range(0, 1)] private float _errors;

    [Header("Stabilizers")]
    [SerializeField] private OldHorizontalStabilizer _horStab;

    private Ray _stabLine;
    private Ray _stabDir;
    private float _lastValue;

    private void Start()
    {
        _stabDir = SetupRay();
        _stabLine = SetupRay();
    }

    private void Update()
    {
        if (_rb != null)
        {
            Vector3 spoilDeltaPos = Spoil(transform.InverseTransformDirection(_rb.velocity) * Time.deltaTime, _errors);
            Vector3 spoilDeltaRot = Spoil(_rb.angularVelocity * Mathf.Rad2Deg * Time.deltaTime, _errors);

            _horStab.Update(spoilDeltaPos, spoilDeltaRot, Time.deltaTime);
        }

        if(_motor != null)
        {
            if (Input.GetKeyDown(KeyCode.Q))
                _steps += 0.2f;

            if (Input.GetKeyDown(KeyCode.E))
                _steps -= 0.2f;

            _steps = Mathf.Clamp(_steps, -1, 1);
            _motor.value = _steps;
        }


        if(_servoMotor != null)
            _servoMotor.value = Input.GetAxis("Vertical");

        if(_servoStear != null)
        {
            float stearInput = Input.GetAxis("Horizontal");
            _servoStear.value = stearInput;

            if (stearInput != 0)
            {
                _horStab.Clear();
                _stabDir = SetupRay();
                _stabLine = SetupRay();
            }
            else
            {
                _servoStear.value = _horStab.GetValue(Time.deltaTime);
            }
        }
    }

    private void OnGUI()
    {
        if(_motor != null && _servoMotor != null && _servoStear != null)
        {
            GUILayout.Label($"______________ Controll ______________");
            GUILayout.Label($"Motor: {_motor.value}");
            GUILayout.Label($"Servo of motor: {_servoMotor.value}");
            GUILayout.Label($"Servo of stear: {_servoStear.value}");

            GUILayout.Label($"__________ HorStabilization __________");
            GUILayout.Label($"Position: {_horStab.position}");
            GUILayout.Label($"Angles: {_horStab.angles}");
            GUILayout.Label($"Speed: {_horStab.speed}");
            GUILayout.Label($"Arrangement: {_horStab.arrangement}");
            GUILayout.Label($"Value: {_horStab.current}");

            GUILayout.Label($"__________ PIDStabilization __________");
            GUILayout.Label($"Error: {_horStab.PIDError}");
            GUILayout.Label($"Integral: {_horStab.PIDIntegral}");
        }
    }

    private Vector3 Spoil(Vector3 data, float errorsValue)
    {
        float xTurb = Mathf.PerlinNoise(Time.time * 10f, 1) - 0.5f;
        float yTurb = Mathf.PerlinNoise(Time.time * 10f, 2) - 0.5f;
        float zTurb = Mathf.PerlinNoise(Time.time * 10f, 3) - 0.5f;
        Vector3 error = new Vector3(xTurb, yTurb, zTurb) * errorsValue;
        return data + error;
    }

    private Ray SetupRay()
    {
        return new Ray(transform.position, transform.forward);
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