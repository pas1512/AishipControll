using UnityEngine;

public class StearPlane : MonoBehaviour
{
    [SerializeField] private float _force;

    private float _dot;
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

    private void FixedUpdate()
    {
        if (_rb == null)
            return;

        _dot = -Vector3.Dot(_rb.velocity.normalized, transform.right);
        float speed = _dot * _force * _rb.velocity.magnitude;

        _rb.AddForceAtPosition(transform.right * speed, transform.position);
    }

    private void OnDrawGizmos()
    {
        if(_dot > 0)
            Gizmos.color = Color.red;
        else
            Gizmos.color = Color.blue;

        Gizmos.DrawRay(transform.position, transform.right * _dot * 2);
    }
}