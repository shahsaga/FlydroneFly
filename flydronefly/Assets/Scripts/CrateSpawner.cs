using UnityEngine;

public class CrateSpawner : MonoBehaviour
{
    public GameObject cratePrefab;
    public Transform water;

    public int cratesPerClass = 5;

    void Start()
    {
        SpawnCrates(10f, Color.green);
        SpawnCrates(50f, Color.yellow);
        SpawnCrates(100f, Color.red);
    }

    void SpawnCrates(float mass, Color color)
    {
        for (int i = 0; i < cratesPerClass; i++)
        {
            float x = Random.Range(240f, 340f);
            float z = Random.Range(0f, 100f);

            Vector3 position = water.TransformPoint(
                new Vector3(x, 1.5f, z));

            GameObject crate = Instantiate(
                cratePrefab, position, Quaternion.identity);

            crate.name = "Crate_" + mass + "kg";

            Rigidbody rb = crate.GetComponent<Rigidbody>();
            rb.mass = mass;
            rb.useGravity = true;
            crate.AddComponent<CrateBuoyancy>();

            crate.GetComponent<Renderer>().material.color = color;
        }
    }
}