using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class WaterMesh : MonoBehaviour
{
    public float width = 100f;
    public float depth = 100f;
    public int resX = 100;
    public int resZ = 100;

    void OnValidate() // This runs whenever you change a value in the Inspector
    {
        GenerateMesh();
    }

    void Start()
    {
        GenerateMesh();
    }

    public void GenerateMesh()
    {
        Mesh mesh = new Mesh();
        mesh.name = "MyWater";

        Vector3[] vertices = new Vector3[(resX + 1) * (resZ + 1)];
        int[] triangles = new int[resX * resZ * 6];

        for (int z = 0; z <= resZ; z++)
        {
            for (int x = 0; x <= resX; x++)
            {
                int i = z * (resX + 1) + x;
                float px = ((float)x / resX - 0.5f) * width;
                float pz = ((float)z / resZ - 0.5f) * depth;
                vertices[i] = new Vector3(px, 0f, pz);
            }
        }

        int t = 0;
        for (int z = 0; z < resZ; z++)
        {
            for (int x = 0; x < resX; x++)
            {
                int i = z * (resX + 1) + x;
                triangles[t++] = i;
                triangles[t++] = i + resX + 1;
                triangles[t++] = i + 1;
                triangles[t++] = i + 1;
                triangles[t++] = i + resX + 1;
                triangles[t++] = i + resX + 2;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        GetComponent<MeshFilter>().mesh = mesh;
    }
}