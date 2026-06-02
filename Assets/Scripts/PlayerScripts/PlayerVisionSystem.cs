using UnityEngine;

public class EnemyVisionSystem : MonoBehaviour
{
    [Header("Настройки поля зрения:")]
    [Tooltip("Радиус обнаружения")]
    public float detectionRadius = 10f;
    [Tooltip("Угол поля зрения")]
    public float fieldOfView = 90f;
    [Tooltip("Слой игрока")]
    public LayerMask playerLayer;
    [Tooltip("Слой стен")]
    public LayerMask wallLayer;

    private Transform player;
    public bool playerDetected = false;

    void Start()
    {   
        // To do: Скрипт нейрушный надо будет переписывать
        player = GameObject.FindGameObjectWithTag("Enemy").transform;
    }

    void Update()
    {
        playerDetected = CheckVision();
    }

    bool CheckVision()
    {
        float distance = Vector2.Distance(transform.position, player.position);
        if (distance > detectionRadius) return false;

        Vector2 directionToPlayer = (player.position - transform.position).normalized;
        float angle = Vector2.Angle(-transform.up, directionToPlayer);
        if (angle > fieldOfView / 2) return false;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, directionToPlayer, distance);
        if (hit.collider != null && !hit.collider.CompareTag("Enemy")) return false;

        return true;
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
