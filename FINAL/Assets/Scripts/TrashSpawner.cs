using UnityEngine;

public class TrashSpawner : MonoBehaviour
{
    public GameObject[] itemPrefabs;

    [Header("Random area around the SpawnPoint (meters)")]
    public float spreadX = 0.5f;
    public float spreadZ = 0.2f;

    [Header("Keep-out rules")]
    public float binClearance = 0.3f;          // minimum distance from the center of any bin
    public float minDistanceFromLast = 0.2f;   // avoid the same spot twice in a row
    public int maxAttempts = 30;

    Transform spawnPoint;
    Bin[] bins;
    GameObject current;
    int lastIndex = -1;
    Vector3 lastLocal;

    public void Setup(Transform point)
    {
        spawnPoint = point;
        // All bins that belong to the same BinSet as the SpawnPoint
        bins = point.parent != null
            ? point.parent.GetComponentsInChildren<Bin>()
            : new Bin[0];
    }

    public void SpawnNext()
    {
        if (spawnPoint == null || itemPrefabs == null || itemPrefabs.Length == 0) return;
        if (current != null) Destroy(current);

        // Random item, never the same twice in a row
        int index;
        do { index = Random.Range(0, itemPrefabs.Length); }
        while (itemPrefabs.Length > 1 && index == lastIndex);
        lastIndex = index;

        // Find a random spot that is clear of every bin
        Vector3 local = Vector3.zero;
        Vector3 world = spawnPoint.position;
        bool found = false;

        for (int i = 0; i < maxAttempts; i++)
        {
            local = new Vector3(Random.Range(-spreadX, spreadX), 0f, Random.Range(-spreadZ, spreadZ));
            world = spawnPoint.TransformPoint(local);

            if (IsClearOfBins(world) && (local - lastLocal).magnitude >= minDistanceFromLast)
            {
                found = true;
                break;
            }
        }

        if (!found)
            Debug.LogWarning("TrashSpawner: no clear spot found. Move SpawnPoint further from the bins or reduce Bin Clearance.");

        lastLocal = local;

        Quaternion rot = spawnPoint.rotation * Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        current = Instantiate(itemPrefabs[index], world, rot);
    }

    // Compares flat (floor) distance only, ignoring height
    bool IsClearOfBins(Vector3 worldPos)
    {
        foreach (var bin in bins)
        {
            if (bin == null) continue;
            Vector3 d = bin.transform.position - worldPos;
            d.y = 0f;
            if (d.magnitude < binClearance) return false;
        }
        return true;
    }

    public void ClearCurrent() { if (current != null) Destroy(current); }
}