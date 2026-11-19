using System.Collections.Generic;
using UnityEngine;

public class SpringRope : MonoBehaviour
{
    [Header("Rope Settings")]
    public int vertexCount = 10;
    public float spacing = 1.5f;
    public float vertexMass = 1f;
    public float springK = 500f;

    private List<GameObject> vertices = new List<GameObject>();
    private List<Rigidbody> bodies = new List<Rigidbody>();
    private LineRenderer line;

    void Start()
    {
        line = gameObject.GetComponent<LineRenderer>();
        if (line == null) line = gameObject.AddComponent<LineRenderer>();
        
        line.positionCount = vertexCount;
        line.startWidth = 0.3f; 
        line.endWidth = 0.3f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = Color.black;
        line.endColor = Color.black;

        for (int i = 0; i < vertexCount; i++)
        {
            GameObject v = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            v.name = "Vertex_" + i;
            v.transform.parent = transform;
            v.transform.position = transform.position + Vector3.down * (i * spacing);
            v.transform.localScale = Vector3.one * 0.4f;

            Rigidbody rb = v.AddComponent<Rigidbody>();
            rb.mass = vertexMass;
            rb.linearDamping = 1.5f;
            rb.angularDamping = 2f;

            if (i == 0)
            {
                rb.isKinematic = true; 
                v.GetComponent<Renderer>().material.color = Color.cyan; 
            }
            else
            {
                v.GetComponent<Renderer>().material.color = Color.red;
            }

            vertices.Add(v);
            bodies.Add(rb);
        }
    }

    void FixedUpdate()
    {
        // SAFETY CHECK: If the list isn't ready, don't do physics
        if (bodies.Count < 2 || line == null) return; 

        for (int i = 0; i < bodies.Count - 1; i++)
        {
            Rigidbody a = bodies[i];
            Rigidbody b = bodies[i + 1];

            Vector3 delta = b.position - a.position;
            float currentDistance = delta.magnitude;

            float extension = currentDistance - spacing;
            float forceMagnitude = springK * extension;

            Vector3 forceDirection = delta.normalized;
            Vector3 force = forceDirection * forceMagnitude;

            if (!b.isKinematic) b.AddForce(-force, ForceMode.Force);
            if (!a.isKinematic) b.AddForce(force, ForceMode.Force); // Fixed Newton's 3rd law here
        }

        UpdateLinePositions();
    }

    void UpdateLinePositions()
    {
        line.positionCount = vertices.Count;
        for (int i = 0; i < vertices.Count; i++)
        {
            line.SetPosition(i, vertices[i].transform.position);
        }
    }
}