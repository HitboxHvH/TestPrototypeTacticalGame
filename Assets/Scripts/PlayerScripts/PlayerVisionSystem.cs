using UnityEngine;

public class PlayerVisionSystem : MonoBehaviour
{   
    //To do: Сделать ближний круг обзора при поподании в который будет моментальный перевод огня

    [Header("Настройки поля зрения:")]
    [SerializeField] private float fieldOfView = 90f;
    [SerializeField] private float detectionRadius = 10f;
    [Tooltip("Дистанция захвата: переключение на новую цель только если она ближе этого порога")]
    [SerializeField] private float distanceRotateFire = 1.5f;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private Transform nearestTarget;

    private Transform currentTarget;
    public Transform target => nearestTarget;

    // NonAlloc буфер и фильтр
    private Collider2D[] overlapBuffer = new Collider2D[30];
    private ContactFilter2D enemyFilter;

    // Таймер периодического сканирования
    private float scanTimer = 0f;
    private float scanInterval = 0.2f;
    private Transform bestTargetCache;

    void Start()
    {
        if (wallLayer == 0) wallLayer = LayerMask.GetMask("Wall");
        if (wallLayer == 0) Debug.LogError($"PlayerVisionSystem: {name} объект слой Wall не был найден.");

        enemyFilter = new ContactFilter2D();
        enemyFilter.SetLayerMask(LayerMask.GetMask("Enemy"));
        enemyFilter.useLayerMask = true;
    }

    void Update()
    {   
        if (PauseManager.paused == true) return;

        // Периодическое сканирование
        scanTimer -= Time.deltaTime;
        if (scanTimer <= 0f)
        {
            scanTimer = scanInterval;
            bestTargetCache = FindNewTarget();
        }

        Transform bestTarget = bestTargetCache;

        //--- ИСПРАВЛЕННАЯ ЛОГИКА: липкость цели ---
        if (bestTarget != null)
        {
           float distanceToBest = Vector2.Distance(transform.position, bestTarget.position);
        
           // Переключаемся только если:
           // - новая цель внутри порога захвата (distanceRotateFire), или
           // - текущей цели нет / она невалидна
           if (distanceToBest <= distanceRotateFire || currentTarget == null || !IsTargetValid(currentTarget))
           {
               currentTarget = bestTarget;
           }
           // Иначе удерживаем текущую цель (даже если bestTarget чуть ближе, но дальше порога)
        }
        else if (currentTarget != null && !IsTargetValid(currentTarget))
        {
           currentTarget = null;
        }


        nearestTarget = currentTarget;
    }

    bool IsTargetValid(Transform target)
    {
        if (target == null) return false;

        EnemyHealthSystem health = target.GetComponent<EnemyHealthSystem>();
        if (health == null || health.dead) return false;

        Vector2 directionToTarget = (target.position - transform.position).normalized;
        float distance = Vector2.Distance(transform.position, target.position);

        if (distance > detectionRadius) return false;

        float angle = Vector2.Angle(-transform.up, directionToTarget);
        if (angle > fieldOfView / 2) return false;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, directionToTarget, distance, wallLayer);
        if (hit.collider != null) return false;

        return true;
    }

    Transform FindNewTarget()
    {
        float nearestDistance = Mathf.Infinity;
        Transform newTarget = null;

        int hitCount = Physics2D.OverlapCircle(transform.position, detectionRadius, enemyFilter, overlapBuffer);

        for (int i = 0; i < hitCount; i++)
        {
            Collider2D hitCollider = overlapBuffer[i];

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
                    newTarget = hitCollider.transform;
                }
            }
        }
        return newTarget;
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