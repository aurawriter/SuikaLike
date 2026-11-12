using System.Collections.Generic;
using UnityEngine;

public class JunkSpawner : MonoBehaviour
{
    private class SpawnRequest
    {
        public GameObject prefab;
        public JunkSpawner spawner;
    }

    [Header("setup")]
    public BoxCollider2D outerBox;
    public float movementSpeed = 5f;
    public float arrivalDistance = 0.2f;
    public float spawnDelay = 2f;

    public Vector3 targetPosition;
    private readonly Queue<SpawnRequest> spawnQueue = new Queue<SpawnRequest>();
    private float nextSpawnTime;

    public bool HasPendingSpawns => spawnQueue.Count > 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      if(outerBox == null)
      {
        Debug.LogError("Outer Box Collider is not assigned in the inspector.");
        return;
      }  
      targetPosition = GetRandomPointInBounds(outerBox.bounds);
    }

    // Update is called once per frame
    void Update()
    {
        if (outerBox != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, movementSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPosition) < arrivalDistance)
            {
                targetPosition = GetRandomPointInBounds(outerBox.bounds);
            }
        }

        ProcessSpawnQueue();
    }

    public void QueueSpawn(GameObject prefab)
    {
        spawnQueue.Enqueue(new SpawnRequest
        {
            prefab = prefab,
            spawner = this
        });
    }

    private void ProcessSpawnQueue()
    {
        if (spawnQueue.Count == 0 || Time.unscaledTime < nextSpawnTime)
        {
            return;
        }

        SpawnRequest request = spawnQueue.Dequeue();
        if (request.prefab != null && request.spawner != null)
        {
            Instantiate(request.prefab, request.spawner.transform.position, Quaternion.identity);
        }

        nextSpawnTime = Time.unscaledTime + Mathf.Max(0f, spawnDelay);
    }

    private Vector3 GetRandomPointInBounds(Bounds bounds)
    {
        float x = Random.Range(bounds.min.x, bounds.max.x);
        float y = Random.Range(bounds.min.y, bounds.max.y);
        return new Vector3(x, y, 0f);
    }
}
