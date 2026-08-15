using UnityEngine;

public class VisionSystem : MonoBehaviour
{
    /* Hitbox:
    Система обзора основной класс который будет унаследоваться позже
    */

    [Header("Настройки:")] //
    [Tooltip("Поле зрения")]
    [SerializeField] private float fieldOfView = 90f;
    [Tooltip("Дистанция обнаружения")]
    [SerializeField] private float detectionRadius = 10f;
    private LayerMask wallLayer;



    void Start()
    {
        wallLayer = LayerMask.GetMask("Wall");
    }

    void Update()
    {
        if (PauseManager.paused == true) return;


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