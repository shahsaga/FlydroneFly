using System.Collections.Generic;
using UnityEngine;

public class SpringRope : MonoBehaviour
{
    [Header("Rope Settings")]

    public GameManager gameManager;
    public int vertexCount = 10;
    public float spacing = 1.5f;
    public float vertexMass = 1f;
    public float springK = 500f;

    public float currentRopeForce = 0f;         
    public float maxRopeForce = 750f;
    public float currentRopeForc = 0f;
    public bool ropeBroken = false;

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
            if (i == 0)
            {
                v.transform.parent = transform;

            }
            v.transform.position = transform.position + Vector3.down * (i * spacing);
            v.transform.localScale = Vector3.one * 0.4f;

            Rigidbody rb = v.AddComponent<Rigidbody>();
            rb.mass = vertexMass;
            rb.linearDamping = 1.5f;
            rb.angularDamping = 2f;

            if (i == 0)
            {
                rb.isKinematic = true; 
                v.GetComponent<Collider>().enabled = false;
                v.GetComponent<Renderer>().material.color = Color.cyan; 
            }
            else if (i == vertexCount - 1)
            {
                v.name = "Magnet";
                v.AddComponent<Magnet>();
                v.transform.localScale = Vector3.one * 0.6f; 
                v.GetComponent<Renderer>().material.color = Color.blue;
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
    if (bodies.Count < 2 || line == null) return;

    currentRopeForce = 0f;

    for (int i = 0; i < bodies.Count - 1; i++)
    {
        if (ropeBroken && i == 0) continue;

        Rigidbody a = bodies[i];
        Rigidbody b = bodies[i + 1];

        Vector3 delta = b.position - a.position;
        float currentDistance = delta.magnitude;

        float extension = currentDistance - spacing;
        float forceMagnitude = springK * extension;

        currentRopeForce = Mathf.Max(
            currentRopeForce, forceMagnitude);

        if (!ropeBroken && currentRopeForce > maxRopeForce)
        {
            ropeBroken = true;
            if (gameManager != null)
                {
                    gameManager.RopeBroken();
                }
            Debug.Log("Rope broken!");
        }

        if (ropeBroken && i == 0) continue;

        Vector3 forceDirection = delta.normalized;
        Vector3 force = forceDirection * forceMagnitude;

        if (!b.isKinematic)
            b.AddForce(-force, ForceMode.Force);

        if (!a.isKinematic)
            a.AddForce(force, ForceMode.Force);
    }

    UpdateLinePositions();
}

    void UpdateLinePositions()
{
    int start = ropeBroken ? 1 : 0;

    line.positionCount = vertices.Count - start;

    for (int i = start; i < vertices.Count; i++)
    {
        line.SetPosition(
            i - start, vertices[i].transform.position);
    }
}

void OnGUI()
{
    GUI.Label(new Rect(10, 10, 400, 25),
        "Rope force: " + currentRopeForce.ToString("F1") + " N");

    GUI.Label(new Rect(10, 35, 400, 25),
        "Maximum force: " + maxRopeForce + " N");

    GUI.Label(new Rect(10, 60, 400, 25),
        "Rope status: " + (ropeBroken ? "BROKEN" : "OK"));
}
}