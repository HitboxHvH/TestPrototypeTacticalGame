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
    public float fieldOfView = 90f;
    [Tooltip("Радиус обнаружения")]
    public float detectionRadius = 10f;
    [Tooltip("Ближайщая цель")]
    public Transform nearestTarget; //To do: Потом просто передавать в скрипт в идеал сделать приватной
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
                    nearestTarget = hitCollider.transform;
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
