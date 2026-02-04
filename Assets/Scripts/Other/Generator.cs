using Unity.VisualScripting;
using UnityEngine;

public class Generator : MonoBehaviour
{
    [SerializeField] private int _number;
    [SerializeField] private float _friquancy;
    [SerializeField] private GameObject[] _prefabs;
    [SerializeField] private Vector3 _size = new Vector3(500, 0, 500);

    private void Awake()
    {
        float x = _size.x;
        float z = _size.z;

        for (int i = 0; i < _number; i++)
        {
            float value = 0;
            int counter = 0;

            do
            {
                if (counter > 50)
                    break;

                float rX = Random.Range(-x, x) / _friquancy;
                float rZ = Random.Range(-z, z) / _friquancy;
                value = Mathf.PerlinNoise(rX, rZ);

                if (value >= 0.5f)
                    Create(rX, rZ);

                counter++;
            } while (value >= 0.5f);
        }
    }

    private void Create(float x, float z)
    {
        int max = _prefabs.Length - 1;
        int id = Random.Range(0, max);
        GameObject random = _prefabs[id];
        Instantiate(random, new Vector3(x, 0, z), Quaternion.identity);
    }
}