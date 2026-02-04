using UnityEngine;

public class Servo : MonoBehaviour
{
    [SerializeField] private Transform _rotor;
    [SerializeField] private float _offset;
    [SerializeField] private float _maxAngle;
    [SerializeField] private float _minAngle;
    [SerializeField, Range(-1, 1)] private float _value;

    public float value
    {
        get => Mathf.Clamp(_value, -1, 1);
        set => _value = Mathf.Clamp(value, -1, 1);
    }

    private void OnValidate() => Rotate();
    private void Update() => Rotate();

    private void Rotate()
    {
        float angle = Mathf.Lerp(_minAngle, _maxAngle, (_value + 1) / 2);
        
        if(_rotor != null)
            _rotor.localEulerAngles = Vector3.up * (angle + _offset);
    }
}