using UnityEngine;

public class PlayerVisionSystem : MonoBehaviour
{   
    /* Hitbox:
    PlayerVisionSystem модуль обнаружения целей для юнитов игрока,
    Основные механики:
    Режимы обнаружения (по приоритету):
    - Главный приоритет имеет радиус восприятия. Это не полноценный обзор а лишь зона вокруг бойца,
    в которой он может почуствовать противника со спины. 
    - После идет FOV который имеет меньший приоритет в сравнении с радиусом восприятия, 
    но это уже полноценный обзор со всеми вытекающими
    - Липкость цели (Гистезис):
    боец не дергается при смене целей, переключение на новую цель из FOV происходит только если она стала ближе как минимум в 2 раза.
    Это предотвращает бесконечное переключение между врагами на границе дистанции.
    - Валидация цели (IsTargetValid):
    Проверяет, что цель: жива, видна (стены не блокируют), в зоне досягаемости.
    Проверка выполняется каждый кадр (мнгновеный сброс мертвой цели)

    To do: Планируется узнать есть ли механика радиуса восприятия у противника в игре референсе (Door Kickers)
    To do: Планируется сделать базовый класс и унаследовать его
    To do: В различных играх есть проверка сразу несколькими рейкастами чтобы если врага было видно частично на него можно было реагировать
    */

    [Header("Настройки:")]
    [Tooltip("Поле зрения")]
    [SerializeField] private float fieldOfView = 90f;
    [Tooltip("Радиус обзора")]
    [SerializeField] private float fovRadius = 10f;
    [Tooltip("Радиус восприятия")]
    [SerializeField] private float perceptionRadius = 0.5f;
    [Tooltip("Интервал обновления")]
    [SerializeField] private float searchInterval = 0.2f;
    private float nextSearchTime;
    private Collider2D[] fovBuffer = new Collider2D[50];
    private Collider2D[] perceptionBuffer = new Collider2D[10];
    private ContactFilter2D enemyFilter; //To do: Потом можно ренеймнуть на: targetFilter
    private LayerMask wallLayer;
    [SerializeField] private Transform currentTarget; //To do: Временно будет видно в инспекторе потом будет private
    public Transform target => currentTarget;

    

    void Start()
    {
        enemyFilter.SetLayerMask(LayerMask.GetMask("Enemy"));
        wallLayer = LayerMask.GetMask("Wall");
        nextSearchTime = Time.time;
    }

    void Update()
    {
        if (PauseManager.paused == true) return;        

        if (currentTarget != null && IsTargetValid(currentTarget) == false) currentTarget = null;

        if (Time.time >= nextSearchTime)
        {   
            //To do: Я хз есть ли у противников в Door Kickers эта механика или нет надо будет узнать
            Transform perceptionTarget = ScanPerceptionCircle();
            if (perceptionTarget != null)
            {
                currentTarget = perceptionTarget;
                nextSearchTime = Time.time + searchInterval;
                return;
            }

            Transform fovTarget = ScanFieldOfView();
            if (fovTarget != null)
            {
                if (currentTarget == null)
                {
                    currentTarget = fovTarget;
                }
                else
                {
                    float distanceToCurrentTarget = Vector2.Distance(transform.position, currentTarget.position); 
                    float distanceToFovTarget = Vector2.Distance(transform.position, fovTarget.position);

                    if (distanceToFovTarget < distanceToCurrentTarget / 2)
                    {
                        currentTarget = fovTarget;
                    }
                }              
            }
            nextSearchTime = Time.time + searchInterval;
        }
    }

    private bool IsTargetValid(Transform target)
    {
        if (target == null) return false;

        //To do: GetComponent каждый кадр дороговато но сейчас не критично, позже придумать более оптимизированное решение
        EnemyHealthSystem health = target.GetComponent<EnemyHealthSystem>(); if (health != null && health.dead) return false;
        Vector2 directionToTarget = (target.position - transform.position).normalized;
        float distanceToTarget = Vector2.Distance(transform.position, target.position);
        bool inPerceptionCircle = distanceToTarget <= perceptionRadius;
        bool inFieldOfView = distanceToTarget <= fovRadius && Vector2.Angle(-transform.up, directionToTarget) <= fieldOfView / 2;
        if (inPerceptionCircle == false && inFieldOfView == false) return false;
        RaycastHit2D hitWallCollider = Physics2D.Raycast(transform.position, directionToTarget, distanceToTarget, wallLayer); 
        if (hitWallCollider.collider != null) return false;
        return true;
    }


    private Transform ScanPerceptionCircle()
    {
        //To do: В методах ScanPerceptionCircle() && ScanFieldOfView() есть дублирование кода в теории позже можно вынести в отдельный метод дублирующийся код
        float nearestDistance = Mathf.Infinity;
        Transform newTarget = null;
        int hitCountPerceptionBuffer = Physics2D.OverlapCircle(transform.position, perceptionRadius, enemyFilter, perceptionBuffer);
    
        for (int i = 0; i < hitCountPerceptionBuffer; i++)
        {
            Collider2D hitCollider = perceptionBuffer[i];
            Vector2 directionToTarget = (hitCollider.transform.position - transform.position).normalized;
            float distanceToTarget = Vector2.Distance(transform.position, hitCollider.transform.position);
            RaycastHit2D hitWallCollider = Physics2D.Raycast(transform.position, directionToTarget, distanceToTarget, wallLayer);
            if (hitWallCollider.collider != null) continue;

            if (distanceToTarget < nearestDistance)
            {
                nearestDistance = distanceToTarget;
                newTarget = hitCollider.transform;
            }
        }
        return newTarget;
    }

    private Transform ScanFieldOfView()
    {
        //To do: В методах ScanPerceptionCircle() && ScanFieldOfView() есть дублирование кода в теории позже можно вынести в отдельный метод дублирующийся код
        float nearestDistance = Mathf.Infinity;
        Transform newTarget = null;
        int hitCountFovBuffer = Physics2D.OverlapCircle(transform.position, fovRadius, enemyFilter, fovBuffer);

        for (int i = 0; i < hitCountFovBuffer; i++)
        {
            Collider2D hitCollider = fovBuffer[i]; //To do: Можно ренеймнуть на hitTargetCollider
            Vector2 directionToTarget = (hitCollider.transform.position - transform.position).normalized;
            float angleToTarget = Vector2.Angle(-transform.up, directionToTarget);
            
            if (angleToTarget <= fieldOfView / 2)
            {   
                float distanceToTarget = Vector2.Distance(transform.position, hitCollider.transform.position);
                RaycastHit2D hitWallCollider = Physics2D.Raycast(transform.position, directionToTarget, distanceToTarget, wallLayer);
                if (hitWallCollider.collider != null) continue;

                if (distanceToTarget < nearestDistance)
                {
                    nearestDistance = distanceToTarget;
                    newTarget = hitCollider.transform;
                }
            }
        }
        return newTarget;
    }


    void OnDrawGizmos()
    {   
        //To do: Не много над оформлением поработать
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, perceptionRadius);

        Gizmos.DrawWireSphere(transform.position, fovRadius);
        Vector3 leftBorder = Quaternion.Euler(0, 0, fieldOfView / 2) * -transform.up * fovRadius;
        Vector3 rightBorder = Quaternion.Euler(0, 0, -fieldOfView / 2) * -transform.up * fovRadius;
        Gizmos.DrawLine(transform.position, transform.position + leftBorder);
        Gizmos.DrawLine(transform.position, transform.position + rightBorder);

        //To do: После тестов решу оставить или нет
        // (Опционально) Отрисовка линии к текущей цели в редакторе
        //if (currentTarget != null)
        //{
        //    Gizmos.color = Color.red;
        //    Gizmos.DrawLine(transform.position, currentTarget.position);
        //}
    }
}