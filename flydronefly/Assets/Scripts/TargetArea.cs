using UnityEngine;

public class TargetArea : MonoBehaviour
{
    public GameManager gameManager;
    public int deliveredCrates = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Crate"))
        {
            gameManager.CrateDelivered();
            
            deliveredCrates++;
            Debug.Log("Crate delivered! Total: " + deliveredCrates);

            Rigidbody rb = other.GetComponent<Rigidbody>();

            

            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;
            }
        }
    }
}
