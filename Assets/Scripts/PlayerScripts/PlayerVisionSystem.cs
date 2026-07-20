using UnityEngine;

public class PlayerVisionSystem : MonoBehaviour
{   
    /* Hitbox:
    Система поля зрения бойца игрока.
    Отвечает за:
    - Обнаружение ближайшего противника в конусе поля зрения
    - Проверку видимости цели через рейкаст (стены блокируют обнаружение)
    - Передачу ближайшей цели в систему оружия для прицеливания
    Планируется: единый VisionSystem для игрока и противника,
    более честная система обнаружения (не переключаться на другую цель
    пока текущая не устранена)
    */

    [Header("Настройки поля зрения:")]
    [Tooltip("Угол поля зрения (FOV)")]
    [SerializeField] private float fieldOfView = 90f;
    [Tooltip("Радиус обнаружения")]
    [SerializeField] private float detectionRadius = 10f;
    [Tooltip("Слой стены")]
    [SerializeField] private LayerMask wallLayer;
    [Tooltip("Ближайщая цель")]
    [SerializeField] private Transform nearestTarget;//To do: Пока в инспекторе удобно смотреть но позже стоит сделать Private или же логами компенсировать недостающую инфу
    private Transform currentTarget;
    public Transform target => nearestTarget;


    
    void Start()
    {   
        //To do: Полностью переписать систему обзора
        //To do: Можно константу использовать для слоя (например, private const string WALL_LAYER_NAME = "Wall")
        if (wallLayer == 0) wallLayer = LayerMask.GetMask("Wall");
        if (wallLayer == 0) Debug.LogError($"PlayerVisionSystem: {name} обьект слой Wall не был найден.");
    }
    

    void Update()
    {   
        if (PauseManager.paused == true) return;

        if (currentTarget != null && IsTargetValid(currentTarget))
        {
            nearestTarget = currentTarget;
            return;
        }

        // Ищем новую цель
        currentTarget = FindNewTarget();
        nearestTarget = currentTarget;
    }


    bool IsTargetValid(Transform target)
    {
        if (target == null) return false;

        // Проверка, жив ли враг
        EnemyHealthSystem health = target.GetComponent<EnemyHealthSystem>();
        if (health == null || health.dead) return false;

        Vector2 directionToTarget = (target.position - transform.position).normalized;
        float distance = Vector2.Distance(transform.position, target.position);

        // Проверка радиуса
        if (distance > detectionRadius) return false;

        // Проверка FOV
        float angle = Vector2.Angle(-transform.up, directionToTarget);
        if (angle > fieldOfView / 2) return false;

        // Проверка стены
        RaycastHit2D hit = Physics2D.Raycast(transform.position, directionToTarget, distance, wallLayer);
        if (hit.collider != null) return false;

        return true;
    }

    Transform FindNewTarget()
    {
        float nearestDistance = Mathf.Infinity;
        Transform newTarget = null;
        Collider2D[] allHitColliders = Physics2D.OverlapCircleAll(transform.position, detectionRadius);

        foreach (Collider2D hitCollider in allHitColliders)
        {
            if (!hitCollider.CompareTag("Enemy")) continue;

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
