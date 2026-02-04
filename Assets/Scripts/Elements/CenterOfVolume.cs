using UnityEngine;

[ExecuteInEditMode]
public class CenterOfVolume : MonoBehaviour
{
    [SerializeField] private Vector3 _offset;

    private Vector3 _centerOfMass;

    private Vector3 GetCenterOfVolume()
    {
        var colliders = GetComponentsInChildren<Collider>();

        if(colliders == null || colliders.Length == 0)
            return transform.position;

        Vector3 mid = GetSum(colliders) / colliders.Length;

        return mid;
    } 

    private Vector3 GetSum(Collider[] colliders)
    {
        Vector3 sum = Vector3.zero;
        float max = float.MinValue;
        Vector3[] result = new Vector3[colliders.Length];
        float[] values = new float[colliders.Length];

        for (int i = 0; i < colliders.Length; i++)
        {
            Bounds bounds = colliders[i].bounds;
            result[i] = Quaternion.Inverse(transform.rotation) * (bounds.center - transform.position);

            values[i] = bounds.size.x * bounds.size.y * bounds.size.z;
            max = Mathf.Max(max, values[i]);
        }

        for (int i = 0; i < colliders.Length; i++)
            sum += result[i] * (values[i] / max);

        return sum;
    }

    private void TrySetupCOM()
    {
        if (TryGetComponent(out Rigidbody rb))
        {
            rb.centerOfMass = _centerOfMass;
        }
    }

    private void Start()
    {
        TrySetupCOM();
    }

    private void Update()
    {
        if (Application.isPlaying)
            return;

        _centerOfMass = GetCenterOfVolume() + _offset;
        TrySetupCOM();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        if (TryGetComponent(out Rigidbody rb))
            Gizmos.DrawSphere(transform.position + (transform.rotation * rb.centerOfMass), 0.1f);
    }
}