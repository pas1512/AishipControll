using UnityEngine;

public class WindedObject : MonoBehaviour
{
    [SerializeField] private Vector2 _windDirection;
    [SerializeField] private float _base = 5.0f;
    [SerializeField] private Vector2 _gusts = new Vector2(3.0f, 0.5f);
    [SerializeField] private float _turbulence = 1.0f;
    [SerializeField] private float _heightEffect = 0.1f;
    [SerializeField] private float _maxChanges = 0.1f;

    private Vector3 _wind;
    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (_rb == null)
            return;

        float xT = Time.time * transform.position.x;
        float zT = Time.time * transform.position.z;
        float angle = _windDirection.x + (Mathf.PerlinNoise(xT, zT) * 2 - 1) * _maxChanges;
        float x = Mathf.Cos(angle * Mathf.Deg2Rad);
        float z = Mathf.Sin(angle * Mathf.Deg2Rad);
        Vector3 windDirection = new Vector3(x, 0, z);

        Vector3 baseWind = windDirection * _base;

        float xPos = Time.time * _gusts.y + transform.position.x;
        float zPos = Time.time * _gusts.y + transform.position.z;
        float gust = (Mathf.PerlinNoise(xPos, zPos) * 2 - 1) * _gusts.x;
        Vector3 gustWind = windDirection * gust;

        float xTurb = Mathf.PerlinNoise(Time.time * 10f, 1) - 0.5f;
        float yTurb = Mathf.PerlinNoise(Time.time * 10f, 2) - 0.5f;
        float zTurb = Mathf.PerlinNoise(Time.time * 10f, 3) - 0.5f;
        Vector3 turbWind = new Vector3(xTurb, yTurb, zTurb) * _turbulence;

        float heightFactor = Mathf.Clamp(transform.position.y * _heightEffect, 0.5f, 2.0f);

        _wind = (baseWind + gustWind + turbWind) * heightFactor;
        _rb.AddForce(_wind);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawRay(transform.position, _wind);
    }
}