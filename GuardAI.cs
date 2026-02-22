using UnityEngine;

public class GuardAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform[] patrolPoints;
    public VisionCone visionCone;
    [Header("Movement Settings")]
    public float moveSpeed = 2f;
    public float waitTime = 1f;

    [Header("Vision Settings")]
    public float viewDistance = 10f;
    public float viewAngle = 60f;
    public float detectionSpeed = 1f;

    private int currentPoint = 0;
    private float waitTimer = 0f;
    private bool waiting = false;

    private Collider2D guardCollider;

    void Start()
    {
        guardCollider = GetComponent<Collider2D>();
        if (visionCone != null)
        {
            visionCone.viewDistance = viewDistance;
            visionCone.viewAngle = viewAngle;
        }
    }

    void Update()
    {
        Patrol();
        DetectPlayer();
    }

    // ---------------- PATROL LOGIC ----------------

    void Patrol()
    {
        if (patrolPoints.Length == 0) return;

        if (waiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                waiting = false;
                currentPoint = (currentPoint + 1) % patrolPoints.Length;
            }
            return;
        }

        Transform target = patrolPoints[currentPoint];

        Vector2 direction = (target.position - transform.position).normalized;

        // Move
        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            moveSpeed * Time.deltaTime
        );

        // Rotate to face movement direction
        if (direction != Vector2.zero)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        // Reached point?
        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            waiting = true;
            waitTimer = waitTime;
        }
    }

    // ---------------- DETECTION LOGIC ----------------

    void DetectPlayer()
    {
        if (player == null) return;

        Vector2 directionToPlayer = player.position - transform.position;
        float distance = directionToPlayer.magnitude;

        if (distance > viewDistance) return;

        float angle = Vector2.Angle(transform.up, directionToPlayer);
        if (angle > viewAngle / 2f) return;

        Vector2 direction = directionToPlayer.normalized;

        Vector2 rayOrigin = guardCollider.ClosestPoint(
            transform.position + (Vector3)direction
        );

        RaycastHit2D hit = Physics2D.Raycast(
            rayOrigin,
            direction,
            viewDistance
        );

        Debug.DrawRay(rayOrigin, direction * viewDistance, Color.green);

        if (hit.collider != null && hit.collider.CompareTag("Player"))
        {
            PlayerDetection pd = player.GetComponent<PlayerDetection>();
            if (pd != null)
                pd.IncreaseDetection(detectionSpeed);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, viewDistance);
    }
}