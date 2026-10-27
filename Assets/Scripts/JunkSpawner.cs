using UnityEngine;

public class JunkSpawner : MonoBehaviour
{
    [Header("setup")]
    public BoxCollider2D outerBox;
    public float movementSpeed = 5f;
    public float arrivalDistance = 0.2f;

    public Vector3 targetPosition;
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
        if (outerBox == null) return;

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, movementSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < arrivalDistance)
        {
            targetPosition = GetRandomPointInBounds(outerBox.bounds);
        }
    }

    private Vector3 GetRandomPointInBounds(Bounds bounds)
    {
        float x = Random.Range(bounds.min.x, bounds.max.x);
        float y = Random.Range(bounds.min.y, bounds.max.y);
        return new Vector3(x, y, 0f);
    }
}
