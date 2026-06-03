using UnityEngine;

public class PlayerVisionSystem : MonoBehaviour
{   
    /* Hitbox:
    Система поля видимости игрока
    */

    [Header("Настройки поля зрения:")]
    [Tooltip("Угол поля зрения (FOV)")]
    public float fieldOfView = 90f;
    [Tooltip("Радиус обнаружения")]
    public float detectionRadius = 10f;

    //###################################
    [Tooltip("Ближайщая цель")]
    public Transform nearestTarget;
    public bool enemyDetected = false;



    void Update()
    {
        FindNearestTarget();
        enemyDetected = nearestTarget != null;
    }

    void FindNearestTarget()
    {
        nearestTarget = null; 
        float nearestDistance = Mathf.Infinity;
        Collider2D[] allHits = Physics2D.OverlapCircleAll(transform.position, detectionRadius); 

        //To do: Тут вопросы еще остались
        foreach (Collider2D hit in allHits)
        {
            if (!hit.CompareTag("Enemy")) continue;

            Vector2 directionToTarget = (hit.transform.position - transform.position).normalized;
            float angle = Vector2.Angle(-transform.up, directionToTarget);

            if (angle < fieldOfView / 2)
            {
                float distance = Vector2.Distance(transform.position, hit.transform.position);

                // Проверка стен (кривая) (Есть предположение что сначала надо делать проверку на стену а потом только на противника)
                RaycastHit2D wall = Physics2D.Raycast(transform.position, directionToTarget, distance);
                if (wall.collider != null && wall.collider.CompareTag("Wall")) continue;

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestTarget = hit.transform;
                }
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Vector3 leftBorder = Quaternion.Euler(0, 0, fieldOfView / 2) * -transform.up * detectionRadius;
        Vector3 rightBorder = Quaternion.Euler(0, 0, -fieldOfView / 2) * -transform.up * detectionRadius;
        Gizmos.DrawLine(transform.position, transform.position + leftBorder);
        Gizmos.DrawLine(transform.position, transform.position + rightBorder);
    }
}
