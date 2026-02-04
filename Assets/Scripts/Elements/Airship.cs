using UnityEngine;

public class Airship : MonoBehaviour
{
    private struct Airbag
    {
        private float _volume;
        private Transform _transform;
        private float _volumeNormalized;

        public float volume => _volume;

        public Airbag(Collider collider)
        {
            _transform = collider.transform;
            _volumeNormalized = 0;

            Vector3 size = collider.bounds.size;
            _volume = size.x * size.y * size.z;
        }

        public void NormalizeVolume(float vlumesSum)
        {
            _volumeNormalized = _volume / vlumesSum;
        }

        public Force GetNormalizedForce() => new Force(_transform.position, Vector3.up * _volumeNormalized);
    }

    public struct Force
    {
        public Vector3 position { get; }
        public Vector3 velocity { get; }

        public Force(Vector3 position, Vector3 velocity)
        {
            this.position = position;
            this.velocity = velocity;
        }
    }

    [SerializeField] private Rigidbody _rb;
    [SerializeField] private Collider[] _airbags;
    [SerializeField] private float _maxForce;
    [SerializeField] private float _maxHeight;

    private Airbag[] _airbagsForces;

    private void Awake()
    {
        int count = _airbags.Length;
        _airbagsForces = new Airbag[count];
        float sum = 0;

        for (int i = 0; i < count; i++)
        {
            _airbagsForces[i] = new Airbag(_airbags[i]);
            sum += _airbagsForces[i].volume;
        }

        for (int i = 0; i < count; i++)
            _airbagsForces[i].NormalizeVolume(sum);
    }

    private void OnValidate()
    {
        _rb = GetComponent<Rigidbody>();
        _airbags = GetComponentsInChildren<Collider>();
    }

    private void FixedUpdate()
    {
        for (int i = 0; i < _airbagsForces.Length; i++)
        {
            Force force = _airbagsForces[i].GetNormalizedForce();
            Vector3 velocity = GetFinalForce(force);
            _rb.AddForceAtPosition(velocity, force.position, ForceMode.Force);
        }
    }

    private void OnDrawGizmos()
    {
        if (_airbagsForces == null)
            return;

        for (int i = 0; i < _airbagsForces.Length; i++)
        {
            Force force = _airbagsForces[i].GetNormalizedForce();
            Vector3 velocity = GetFinalForce(force);

            if (Vector3.Dot(velocity, Vector3.up) > 0)
                Gizmos.color = Color.red;
            else
                Gizmos.color = Color.blue;

            Gizmos.DrawRay(force.position, velocity / (_rb.mass *_maxForce) * 15);
        }
    }

    private Vector3 GetFinalForce(Force force)
    {
        float heightValue = force.position.y / _maxHeight;
        float heightForce = _maxForce * ( 1 - heightValue);
        return force.velocity * heightForce * _rb.mass;
    }
}