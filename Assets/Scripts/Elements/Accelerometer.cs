using UnityEngine;

public class Accelerometer : MonoBehaviour
{
    [SerializeField] private Rigidbody _rb;
    private Vector3 _lastVelocity;

    private Vector3 _acceleration;
    public Vector3 acceleration => _acceleration;

    void Start() => _lastVelocity = transform.InverseTransformDirection(_rb.velocity);

    void FixedUpdate()
    {
        Vector3 currentVelocity = transform.InverseTransformDirection(_rb.velocity);
        _acceleration = (currentVelocity - _lastVelocity) / Time.fixedDeltaTime;
        _lastVelocity = currentVelocity;
    }
}