using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 4;
    public float sens = 4;

    private void Update()
    {
        float rotation = Input.GetAxis("Mouse X");
        transform.Rotate(0, rotation * sens, 0);

        Vector3 from = transform.position;
        Vector3 to = target.position;
        Vector3 current = Vector3.MoveTowards(from, to, smoothTime);
        transform.position = current;
    }

    private void FixedUpdate()
    {
        
    }
}