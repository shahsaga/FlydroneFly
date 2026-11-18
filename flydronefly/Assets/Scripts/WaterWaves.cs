using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class WaterWaves : MonoBehaviour
{
    [Header("Wave Settings")]
    public float amplitude = 1f;    // A (How high the waves go)
    public float wavelength = 20f;  // Lambda (Distance between wave peaks)
    public float frequency = 0.5f;  // f (How fast the waves move)
    public float phase = 0f;        // Phi (Start offset)

    private Mesh mesh;
    private Vector3[] baseVertices;

    void Start()
    {
        // Get the mesh that our WaterMesh script generated
        mesh = GetComponent<MeshFilter>().mesh;
        
        // Save the original flat positions of all vertices
        baseVertices = mesh.vertices;
    }

    void Update()
    {
        // Create a new array to hold the moving vertices
        Vector3[] vertices = new Vector3[baseVertices.Length];

        for (int i = 0; i < baseVertices.Length; i++)
        {
            Vector3 v = baseVertices[i];
            
            
            float y = amplitude * Mathf.Sin(
                (2f * Mathf.PI / wavelength) * v.x
                - 2f * Mathf.PI * frequency * Time.time
                + phase
            );
            
            // Apply the new Y height, keep the X and Z the same
            vertices[i] = new Vector3(v.x, y, v.z);
        }

        // Update the mesh with the new heights
        mesh.vertices = vertices;
        mesh.RecalculateNormals(); // Fixes the lighting so the water looks smooth
    }
}