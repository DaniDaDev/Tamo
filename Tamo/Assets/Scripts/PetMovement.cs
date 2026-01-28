using UnityEngine;

public class PetMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float movementRadius = 5f;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float arrivalThreshold = 0.5f;

    [Header("Wait Time Settings")]
    [SerializeField] private float minWaitTime = 1f;
    [SerializeField] private float maxWaitTime = 3f;

    private Vector3 centerPosition;
    private Vector3 targetPosition;
    private float waitTimer;
    private bool isWaiting;
    private float sqrArrivalThreshold;

    private void Start()
    {
        centerPosition = transform.position;
        sqrArrivalThreshold = arrivalThreshold * arrivalThreshold;
        ChooseNewTarget();
    }

    private void Update()
    {
        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0)
            {
                isWaiting = false;
                ChooseNewTarget();
            }
            return;
        }

        MoveTowardsTarget();
    }

    private void MoveTowardsTarget()
    {
        Vector3 currentPos = transform.position;
        float currentY = currentPos.y;

        // Calculate direction only on X and Z axes
        Vector3 direction = targetPosition - currentPos;
        direction.y = 0;

        // Check if arrived at target using squared distance (avoids expensive sqrt)
        float sqrDistance = direction.sqrMagnitude;
        if (sqrDistance < sqrArrivalThreshold)
        {
            StartWaiting();
            return;
        }

        direction.Normalize();

        // Move towards target (keeping Y position constant)
        Vector3 newPosition = Vector3.MoveTowards(
            currentPos,
            targetPosition,
            moveSpeed * Time.deltaTime
        );
        newPosition.y = currentY;
        transform.position = newPosition;

        // Rotate around Y axis only (horizontal rotation)
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    private void ChooseNewTarget()
    {
        // Generate random point within a circle (X and Z only)
        Vector2 randomCircle = Random.insideUnitCircle * movementRadius;
        targetPosition = new Vector3(
            centerPosition.x + randomCircle.x,
            centerPosition.y,
            centerPosition.z + randomCircle.y
        );
    }

    private void StartWaiting()
    {
        isWaiting = true;
        waitTimer = Random.Range(minWaitTime, maxWaitTime);
    }

    // Visualize the movement radius in the editor
    private void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying ? centerPosition : transform.position;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(center, movementRadius);

        if (Application.isPlaying)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(targetPosition, 0.3f);

            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, targetPosition);
        }
    }
}
