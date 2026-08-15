using UnityEngine;

public class VisionSystem : MonoBehaviour
{
    /* Hitbox:
    Система обзора основной класс который будет унаследоваться позже
    Механика шестое чуство
    */

    [Header("Настройки:")] //
    [Tooltip("Поле зрения")]
    [SerializeField] private float fieldOfView = 90f;
    [Tooltip("Радиус поле зрения")]
    [SerializeField] private float radiusFieldOfView = 0.5f;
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

        //To do: Это как рейкасты работает или как?
        //To do: В идеале надо заменить на: OverlapCircleNonAlloc я хз какая разница надо будет разобраться
        //To do: каждый кадр вызывать дорого нужен интервал
        //Rename: radiusFOVhHits
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radiusFieldOfView, wallLayer);//To do: Сейчас он ищет стены по факту

        //foreach
    }


    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radiusFieldOfView);

        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Vector3 leftBorder = Quaternion.Euler(0, 0, fieldOfView / 2) * -transform.up * detectionRadius;
        Vector3 rightBorder = Quaternion.Euler(0, 0, -fieldOfView / 2) * -transform.up * detectionRadius;
        Gizmos.DrawLine(transform.position, transform.position + leftBorder);
        Gizmos.DrawLine(transform.position, transform.position + rightBorder);
    }
}