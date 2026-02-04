using UnityEngine;

public class RBVelocity : MonoBehaviour
{
    [SerializeField] private Vector3 _frictionValues;
    private Rigidbody _rb;
    private Vector3 _frictionVelocity;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private Vector3 GetVelocity()
    {
        Vector3 velocity = _rb.velocity;
        float dotF = Vector3.Dot(velocity.normalized, transform.forward); 
        float dotR = Vector3.Dot(velocity.normalized, transform.right); 
        float dotU = Vector3.Dot(velocity.normalized, transform.up); 
        dotF = Mathf.Abs(dotF) * _frictionValues.z;
        dotR = Mathf.Abs(dotR) * _frictionValues.x;
        dotU = Mathf.Abs(dotU) * _frictionValues.y;
        return -velocity * (dotU + dotF + dotR);
    }

    private void FixedUpdate()
    {
        if(_rb != null)
        {
            _frictionVelocity = GetVelocity();
            _rb.AddForce(_frictionVelocity);
        }
    }

    private void OnDrawGizmos()
    {

        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position,  transform.right * _frictionValues.x);
        Gizmos.DrawRay(transform.position, -transform.right * _frictionValues.x);

        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position,  transform.forward * _frictionValues.z);
        Gizmos.DrawRay(transform.position, -transform.forward * _frictionValues.z);

        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position,  transform.up * _frictionValues.y);
        Gizmos.DrawRay(transform.position, -transform.up * _frictionValues.y);

        if(_rb != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(transform.position, _rb.velocity);

            Gizmos.color = Color.cyan;
            Gizmos.DrawRay(transform.position, _frictionVelocity);
        }
    }
}