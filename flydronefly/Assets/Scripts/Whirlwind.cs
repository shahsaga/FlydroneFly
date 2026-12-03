using System.Collections.Generic;
using UnityEngine;

public class Whirlwind : MonoBehaviour
{
    [Header("Emitter Settings")]
    public GameObject dropletPrefab;
    public float spawnRate = 20f; 
    public float lifetime = 4f;
    public int maxDroplets = 150;
    public float startSpeed = 3f;

    [Header("Forces (for mass = 1kg)")]
    public float liftForce = 12f;          // Straight up, slightly > m*g
    public float windBaseForce = 1f;       // Wind at water level
    public float windHeightMultiplier = 1.5f; // Wind increase per meter (b)
    public float inwardForce = 10f;        // Pull towards the center

    [Header("Water Level")]
    public float waterLevelY = 0f;

    private float spawnTimer;
    private List<Rigidbody> activeDroplets = new List<Rigidbody>();

    void Update()
    {
        // Don't spawn if we hit the max limit
        if (activeDroplets.Count >= maxDroplets) return;

        spawnTimer += Time.deltaTime;
        float interval = 1f / spawnRate;

        if (spawnTimer >= interval)
        {
            spawnTimer -= interval;
            SpawnDroplet();
        }
    }

    void SpawnDroplet()
    {
        // Spawn position on the water surface
        Vector3 spawnPos = new Vector3(transform.position.x, waterLevelY, transform.position.z);
        GameObject droplet = Instantiate(dropletPrefab, spawnPos, Quaternion.identity);
        Rigidbody rb = droplet.GetComponent<Rigidbody>();

        // Start velocity in a random direction inside an upward cone
        Vector3 randomDir = new Vector3(Random.Range(-0.3f, 0.3f), 1f, Random.Range(-0.3f, 0.3f)).normalized;
        rb.linearVelocity = randomDir * startSpeed;

        activeDroplets.Add(rb);

        // Remove with Destroy when lifetime is over
        Destroy(droplet, lifetime);
    }

    void FixedUpdate()
    {
        // Clean up the list (remove droplets that were destroyed)
        activeDroplets.RemoveAll(item => item == null);

        Vector3 centerAxis = new Vector3(transform.position.x, 0, transform.position.z);

        foreach (Rigidbody rb in activeDroplets)
        {
            Vector3 pos = rb.position;
            
            // h = height above water
            float h = pos.y - waterLevelY;

            // Vector from center axis to droplet (only x and z)
            Vector3 outwardDir = new Vector3(pos.x - centerAxis.x, 0f, pos.z - centerAxis.z);
            float r = outwardDir.magnitude;

            // Avoid division by zero if it's exactly in the center
            if (r > 0.1f)
            {
                outwardDir.Normalize();

                // 1. Wind round the axis: direction (-z, 0, x) normalized
                // In code, that is Vector3(-outwardDir.z, 0, outwardDir.x)
                Vector3 tangentialDir = new Vector3(-outwardDir.z, 0f, outwardDir.x);
                
                // Size grows with height: F0 + b*h
                float currentWindForce = windBaseForce + (windHeightMultiplier * h);
                rb.AddForce(tangentialDir * currentWindForce, ForceMode.Force);

                // 2. Force in towards the axis: -(x, 0, z)
                rb.AddForce(-outwardDir * inwardForce, ForceMode.Force);
            }

            // 3. Lift: constant force straight up
            rb.AddForce(Vector3.up * liftForce, ForceMode.Force);
        }
    }
}