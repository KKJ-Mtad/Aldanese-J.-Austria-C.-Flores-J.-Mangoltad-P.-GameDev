using UnityEngine;

public class RandomCubeSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject cubePrefab;       // Assign your cube prefab
    public int numberOfCubes = 10;
    public float spawnHeight = 20f;     // Height above ground to start raycast

    [Header("Ground Settings")]
    public GameObject groundObject;     // Assign your ground object

    private MeshCollider groundCollider;

    void Start()
    {
        if (groundObject == null)
        {
            Debug.LogError("Please assign a Ground Object in the Inspector!");
            return;
        }

        // Automatically get the MeshCollider
        groundCollider = groundObject.GetComponent<MeshCollider>();
        if (groundCollider == null)
        {
            Debug.LogError("The ground object must have a MeshCollider component!");
            return;
        }

        SpawnCubes();
    }

    void SpawnCubes()
    {
        Bounds bounds = groundCollider.bounds;

        for (int i = 0; i < numberOfCubes; i++)
        {
            // Pick random X and Z within the bounds of the MeshCollider
            float randomX = Random.Range(bounds.min.x, bounds.max.x);
            float randomZ = Random.Range(bounds.min.z, bounds.max.z);

            // Start raycast from above the mesh
            Vector3 rayStart = new Vector3(randomX, bounds.max.y + spawnHeight, randomZ);

            if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, Mathf.Infinity))
            {
                if (hit.collider == groundCollider)
                {
                    // Spawn cube at hit point
                    Instantiate(cubePrefab, hit.point, Quaternion.identity);
                }
            }
            else
            {
                Debug.LogWarning("Raycast missed the ground at: " + rayStart);
            }
        }
    }
}
