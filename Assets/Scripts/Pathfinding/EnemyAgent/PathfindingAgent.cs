using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(EnemyAgentContext))]
[RequireComponent(typeof(ContextSensor))]
public class PathfindingAgent : MonoBehaviour
{
    [SerializeField] private PathGrid pathGrid;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float turnSpeed = 8f;
    [SerializeField] public float nodeReachDistance = 0.2f;
    private EnemyAgentContext context;
    public Rigidbody rigidBody;


    /// <summary>
    /// Gets required components and configures top-down Rigidbody movement.
    /// </summary>
    private void Awake()
    {
        context = GetComponent<EnemyAgentContext>();
        rigidBody = GetComponent<Rigidbody>();
        rigidBody.useGravity = false;
        rigidBody.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    /// <summary>
    /// Runs A* and stores the generated path in the agent context.
    /// </summary>
    public void RequestPath()
    {
        // Run A* and store the generated path in the agent context.

        List<GridNode> path = pathGrid.RunSearch(this.transform.position);

        context.SetPath(path, pathGrid.GoalNode);
    }

    /// <summary>
    /// Selects the locally available direction that best supports the desired path direction.
    /// </summary>
    public Vector3 SelectBestAvailableDirection(Vector3 desiredDirection)
    {
        // Stop when no local directions are available.
        if (context.AvailableDirections.Count == 0)
        {
            context.ClearAvailableDirections();
            return Vector3.zero;
        }
        Vector3 normalizedDesiredDirection = desiredDirection.normalized;

        // Keep a useful committed direction.
        if (context.HasCommittedDirection && IsDirectionAvailable(context.CurrentDirection))
        {
            if (Vector3.Dot(context.CurrentDirection, normalizedDesiredDirection) > 0.5f)
            {
                return context.CurrentDirection;
            }
        }
        Vector3 bestDirection = Vector3.zero;
        float bestAlignment = float.NegativeInfinity;

        // Compare each available direction against the desired path direction.
        foreach (Vector3 candidateDirection in context.AvailableDirections)
        {
            if (IsReverseDirection(candidateDirection))
            {
                continue;
            }
            float alignment = Vector3.Dot(candidateDirection.normalized, normalizedDesiredDirection);
            if (alignment <= bestAlignment)
            {
                continue;
            }
            bestAlignment = alignment;
            bestDirection = candidateDirection.normalized;
        }

        // Permit reversal when no other direction is available.
        if (bestDirection.sqrMagnitude <= 0f)
        {
            foreach (Vector3 candidateDirection in context.AvailableDirections)
            {
                float alignment = Vector3.Dot(candidateDirection.normalized, normalizedDesiredDirection);
                if (alignment <= bestAlignment)
                {
                    continue;
                }
                bestAlignment = alignment;
                bestDirection = candidateDirection.normalized;
            }
        }

        // Commit to the selected direction.
        context.SetCommittedDirection(bestDirection);
        return bestDirection;
    }

    private bool IsDirectionAvailable(Vector3 direction)
    {
        foreach (Vector3 availableDirection in context.AvailableDirections)
        {
            if (Vector3.Dot(availableDirection.normalized, direction.normalized) > 0.99f)
            {
                return true;
            }
        }

        return false;
    }

    private bool IsReverseDirection(Vector3 candidateDirection)
    {
        if (!context.HasCommittedDirection)
        {
            return false;
        }

        return Vector3.Dot(context.CurrentDirection.normalized, candidateDirection.normalized) < -0.9f;
    }

    public void RotateAgent(Vector3 movementDirection)
    {
        Quaternion targetRotation = Quaternion.LookRotation(movementDirection, Vector3.up);
        Quaternion nextRotation = Quaternion.Slerp(rigidBody.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime);
        rigidBody.MoveRotation(nextRotation);
    }

    public void MoveAgent(Vector3 movementDirection)
    {
        Vector3 nextPosition = rigidBody.position + movementDirection * moveSpeed * Time.fixedDeltaTime;
        rigidBody.MovePosition(nextPosition);
    }

}
