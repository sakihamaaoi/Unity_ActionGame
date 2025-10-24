using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ConeGenerator : MonoBehaviour
{
    public int segments = 20;
    public float height = 2f;
    public float radius = 1f;

    void Start()
    {
        Mesh mesh = new Mesh();
        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 3 * 2];

        vertices[0] = Vector3.up * height; // 頂点（先端）
        for (int i = 0; i <= segments; i++)
        {
            float angle = 2 * Mathf.PI * i / segments;
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;
            vertices[i + 1] = new Vector3(x, 0, z);
        }

        int triIndex = 0;
        for (int i = 0; i < segments; i++)
        {
            // 側面の三角形
            triangles[triIndex++] = 0;
            triangles[triIndex++] = i + 1;
            triangles[triIndex++] = i + 2;
        }

        // 底面の三角形（扇形）
        int centerIndex = vertices.Length - 1;
        System.Array.Resize(ref vertices, vertices.Length + 1);
        vertices[centerIndex] = Vector3.zero;

        for (int i = 0; i < segments; i++)
        {
            System.Array.Resize(ref triangles, triangles.Length + 3);
            triangles[triIndex++] = centerIndex;
            triangles[triIndex++] = i + 2;
            triangles[triIndex++] = i + 1;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        GetComponent<MeshFilter>().mesh = mesh;
    }
}
