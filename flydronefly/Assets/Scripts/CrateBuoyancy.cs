using UnityEngine;

public class CrateBuoyancy : MonoBehaviour
{
    public float waterLevel = 72f;
    public float buoyancyStrength = 15f;
    public float waterDamping = 5f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
    }

    void FixedUpdate()
    {
        float targetHeight = waterLevel + 1f;
        float depth = targetHeight - rb.position.y;

        if (depth > 0f)
        {
            float force = rb.mass * 
            (-Physics.gravity.y + depth * buoyancyStrength - rb.linearVelocity.y * waterDamping);

            rb.AddForce(Vector3.up * Mathf.Max(0f, force));
        }
    }
}
