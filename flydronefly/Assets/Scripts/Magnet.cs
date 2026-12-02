using UnityEngine.InputSystem;
using UnityEngine;

public class Magnet : MonoBehaviour
{
    public float attractionRadius = 5f;
    public float attractionForce = 20f;

    private FixedJoint attachedCrate;
    private bool magnetActive = true;

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            magnetActive = !magnetActive;

            if (!magnetActive && attachedCrate != null)
            {
                Destroy(attachedCrate);
                attachedCrate = null;
            }
        }
    }

    void FixedUpdate()
    {
        if (!magnetActive || attachedCrate != null) return;

        Collider[] nearbyObjects = Physics.OverlapSphere(transform.position, attractionRadius);

        foreach (Collider obj in nearbyObjects)
        {
            if (!obj.CompareTag("Crate")) continue;

            Rigidbody rb = obj.attachedRigidbody;

            if (rb == null || rb.isKinematic) continue;

            Vector3 direction = transform.position - rb.position;

            rb.AddForce(direction.normalized * attractionForce);

            if (Vector3.Distance(transform.position, obj.ClosestPoint(transform.position)) < 0.4f)
            {
                attachedCrate = gameObject.AddComponent<FixedJoint>();
                attachedCrate.connectedBody = rb;
                break;
            }
        }
    }
}
