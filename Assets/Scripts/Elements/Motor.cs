using UnityEngine;

public class Motor : MonoBehaviour
{
    [SerializeField] private Transform _rotor;
    [SerializeField] private float _visualSpeed;
    [SerializeField] private float _force;
    [SerializeField, Range(-1, 1)] private float _value;

    public float value 
    { 
        get => Mathf.Clamp(_value, -1, 1); 
        set => _value = Mathf.Clamp(value, -1, 1);
    }

    private Rigidbody _rb;

    private void Awake()
    {
        Transform parent = transform;

        do
        {
            parent = parent.parent;
            _rb = parent?.GetComponent<Rigidbody>();

        } while (parent != null && _rb == null);
    }

    public void FixedUpdate()
    {
        _rb?.AddForceAtPosition(transform.forward * _force * _value, transform.position);
    }

    public void Update()
    {
        _rotor?.Rotate(0, 0, _visualSpeed * Time.deltaTime * _value);
    }

    private void OnDrawGizmos()
    {
        if(_value > 0)
            Gizmos.color = Color.red;
        else
            Gizmos.color = Color.blue;

        Gizmos.DrawRay(transform.position, transform.forward * _value * 2);
    }
}