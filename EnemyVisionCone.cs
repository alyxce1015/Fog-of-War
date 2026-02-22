using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class VisionCone : MonoBehaviour
{
    public float viewDistance = 10f;
    public float viewAngle = 60f;
    public int rayCount = 30;

    private Mesh mesh;

    void Start()
    {
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;
    }

    void LateUpdate()
    {
        GenerateMesh();
    }

    void GenerateMesh()
    {
        float angleStep = viewAngle / rayCount;
        float angle = -viewAngle / 2f;

        Vector3[] vertices = new Vector3[rayCount + 2];
        int[] triangles = new int[rayCount * 3];

        vertices[0] = Vector3.zero;

        for (int i = 0; i <= rayCount; i++)
        {
            float currentAngle = angle + (angleStep * i);
            float rad = currentAngle * Mathf.Deg2Rad;

            Vector3 direction = new Vector3(
                Mathf.Sin(rad),
                Mathf.Cos(rad)
            );

            vertices[i + 1] = direction * viewDistance;

            if (i < rayCount)
            {
                int triangleIndex = i * 3;

                triangles[triangleIndex] = 0;
                triangles[triangleIndex + 1] = i + 1;
                triangles[triangleIndex + 2] = i + 2;
            }
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
    }
}