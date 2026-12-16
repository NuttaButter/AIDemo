using UnityEngine;

/// <summary>
/// Builds the Tower's current perception context from nearby objects.
/// </summary>
[RequireComponent(typeof(TowerAgentContext))]
public sealed class TowerPerceptionSensor : MonoBehaviour
{
    [SerializeField] private float perceptionRadius = 7f;

    [SerializeField] private float sensorHeight = 0.45f;

    [SerializeField] private LayerMask detectedObjectMask;

    [SerializeField] private LayerMask visionObstructionMask;

    [SerializeField] public GameObject projectilePrefab;

    private TowerAgentContext context;

    /// <summary>
    /// Caches the Tower context component.
    /// </summary>
    private void Awake()
    {
        context = GetComponent<TowerAgentContext>();
    }

    /// <summary>
    /// Rebuilds the Tower's current context each frame.
    /// </summary>
    // private void Update()
    // {
    //     BuildContext();
    // }

    /// <summary>
    /// Clears old values and rebuilds object and movement perception.
    /// </summary>
    // private void BuildContext()
    // {
    //     context.ClearPerception();

    //     DetectVisibleObjects();
    // }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, perceptionRadius);
    }

    /// <summary>
    /// Detects visible enemies.
    /// </summary>
    public void DetectVisibleObjects()
    {
        Collider[] nearbyColliders = Physics.OverlapSphere(
        transform.position,
        perceptionRadius,
        detectedObjectMask,
        QueryTriggerInteraction.Collide);
        // Debug.Log("Nearby colliders detected: " + nearbyColliders.Length);
        foreach (Collider nearbyCollider in nearbyColliders)
        {
            Transform perceivedTransform = GetDetectedObject(nearbyCollider);

            if (perceivedTransform == null)
            {
                continue;
            }
            if (HasLineOfSight(perceivedTransform))
            {
                if (perceivedTransform.CompareTag("Enemy"))
                {
                    context.VisibleEnemies.Add(perceivedTransform);
                }
            }

        }
    }

    public void Fire(Transform target)
    {
        GameObject firedProjectile = Instantiate(projectilePrefab, this.gameObject.transform);
        firedProjectile.GetComponent<Projectile>().SetTarget(context.TargetEnemy);
    }

    /// <summary>
    /// Finds a detectable tagged object in a collider's transform hierarchy.
    /// </summary>
    private Transform GetDetectedObject(Collider detectedCollider)
    {
        Transform current = detectedCollider.transform;

        while (current != null)
        {
            if (current.CompareTag("Enemy"))
            {
                return current;
            }
            current = current.parent;
        }
        return null;

    }

    /// <summary>
    /// Determines whether walls block sight to a detected object.
    /// </summary>
    private bool HasLineOfSight(Transform detectedObject)
    {
        Vector3 origin = transform.position + Vector3.up * sensorHeight;
        Vector3 destination = detectedObject.position + Vector3.up * sensorHeight;
        Vector3 direction = destination - origin;
        float distance = direction.magnitude;

        direction.Normalize();
        Debug.DrawRay(origin, direction * distance, Color.cyan);
        if (!Physics.Raycast(
            origin,
            direction,
            out RaycastHit hit,
            distance,
            visionObstructionMask,
            QueryTriggerInteraction.Collide))
        {
            // Debug.Log("Root transform " + hit.transform + "DetectedObject " + detectedObject.root);
            return true;
        }
        // Debug.Log("Root transform " + hit.transform + "DetectedObject " + detectedObject.root);
        return false;

    }

}
