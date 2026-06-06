using UnityEngine;

public class EnemyVisionSystem : MonoBehaviour
{   
    /* Hitbox:
    Система поля видимости противника
    */

    [Header("Настройки поля зрения:")]
    [Tooltip("Угол поля зрения (FOV)")]
    public float fieldOfView = 90f;
    [Tooltip("Радиус обнаружения")]
    public float detectionRadius = 10f;
    [Tooltip("Ближайщая цель")]
    public Transform nearestTarget;
    private LayerMask wallLayer;



    void Start()
    {
        wallLayer = LayerMask.GetMask("Wall");
    }


    void Update()
    {
        /*To do(не срочно): 
        На будущее сделать систему обнаружения более честной,
        допустим спотнул противника и пока ты его не убил на другого не переводишься
        */
    
        //To do: Сделать либо 1 скрипт VisionSystem и прото сделать возможность тег менять

        FindNearestTarget();
    }


    void FindNearestTarget()
    {
        nearestTarget = null; 
        float nearestDistance = Mathf.Infinity;
        Collider2D[] allHitColliders = Physics2D.OverlapCircleAll(transform.position, detectionRadius); 

        foreach (Collider2D hitCollider in allHitColliders)
        {
            if (!hitCollider.CompareTag("Player")) continue;

            Vector2 directionToTarget = (hitCollider.transform.position - transform.position).normalized;
            float angle = Vector2.Angle(-transform.up, directionToTarget);

            if (angle < fieldOfView / 2)
            {
                float distance = Vector2.Distance(transform.position, hitCollider.transform.position);
                RaycastHit2D hitWallCollider = Physics2D.Raycast(transform.position, directionToTarget, distance, wallLayer);
                if (hitWallCollider.collider != null) continue;

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestTarget = hitCollider.transform;
                }
            }
        }
    }


    void OnDrawGizmos()
    {   
        //To do: настроить гизмоз противника иначе чтобы он отличался
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Vector3 leftBorder = Quaternion.Euler(0, 0, fieldOfView / 2) * -transform.up * detectionRadius;
        Vector3 rightBorder = Quaternion.Euler(0, 0, -fieldOfView / 2) * -transform.up * detectionRadius;
        Gizmos.DrawLine(transform.position, transform.position + leftBorder);
        Gizmos.DrawLine(transform.position, transform.position + rightBorder);
    }
}
