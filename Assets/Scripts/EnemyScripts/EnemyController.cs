using UnityEngine;

public class EnemyController : MonoBehaviour
{   
    /* Hitbox:
    Скрипт отвечающий за поведение и мувмент противника пока назван EnemyMovementController в нем будет стейт машина и управление мувментом
    позже можно будет разделить на EnemyMovementController + AIStateMachine
    */

    [Header("Настройки передвижения:")]
    [Tooltip("Скорость бега")]
    [SerializeField] private float runningSpeed = 1.5f; //To do: Пока не используется, будет задействоваться позже
    [Tooltip("Скорость ходьбы")]
    [SerializeField] private float walkingSpeed = 1f;
    private Rigidbody2D rb2D;

    private Animator legsAnimator;
    private EnemyVisionSystem enemyVisionSystem;//Test
    private float idleEnterTime; //Test new code 


    [Header("Настройки (AI)StateMachine:")]
    [Tooltip("Стартовое состояние")]
    [SerializeField] private State startState = State.Idle;
    private State currentState; //To do: Сделать проперти для чтения
    private State stateBeforeEngage; //Test new code
    private enum State {Idle, Patrol, TakeCover, Engage}

    [Tooltip("дистанция до путевой точки")] //
    [SerializeField] private float waypointDistance = 0.2f;
    [Tooltip("Точки патруля")]
    [SerializeField] private Transform[] patrolPoints;
    private int currentPatrolIndex;
    [Tooltip("Точки отступления")]
    [SerializeField] private Transform[] coverPoints;
    private int currentCoverIndex;


    [Header("Настройки Engage:")]
    [Tooltip("Предпочитаемая дистанция стрельбы")]
    [SerializeField] private float preferredRange = 4f;
    [Tooltip("Зазор вокруг preferredRange, чтобы враг не дёргался туда-сюда")]
    [SerializeField] private float rangeTolerance = 0.5f;

    [Header("Настройки Idle-скана:")]
    [Tooltip("Максимальный угол поворота в каждую сторону")]
    [SerializeField] private float scanAngle = 45f;
    [Tooltip("Скорость покачивания (чем больше — тем быстрее)")]
    [SerializeField] private float scanSpeed = 1f;

    private float baseAngle; // угол, от которого качаемся
    private bool idleInitialized;



    void Start()
    {   
        enemyVisionSystem = GetComponent<EnemyVisionSystem>(); //Test new unstable code. To do: add null guard
        legsAnimator = transform.Find("Legs").GetComponent<Animator>(); if (legsAnimator == null) Debug.LogError($"EnemyMovementController: Обьект {name} компонент LegsAnimator не найден!");
        rb2D = GetComponent<Rigidbody2D>(); if (rb2D == null) Debug.LogError($"EnemyMovementController: Обьект {name} компонент Rigidbody2D не найден!");
        currentState = startState;
        rangeTolerance = Mathf.Min(rangeTolerance, preferredRange * 0.5f); //Test new code
    
        switch (startState)
        {
            case State.Patrol:
                StartPatrol();
                break;
            case State.TakeCover:
                GoToCover();
                break;
            case State.Engage:
                GoToEngage();
                break;
            default:
                currentState = State.Idle;
                break;
        }
    }

    void Update()
    {   
        UpdateMovementAnimation(); //Test new code
        CheckEngageTrigger(); // новое
    }

    private void CheckEngageTrigger()
    {
        bool canSeeTarget = enemyVisionSystem.target != null;

        if (canSeeTarget && currentState != State.Engage && currentState != State.TakeCover)
        {
            GoToEngage();
        }
        else if (!canSeeTarget && currentState == State.Engage)
        {
            ReturnFromEngage(); // было: EnterIdle();
        }
    }

    private void UpdateMovementAnimation()
    {
        bool isMoving = rb2D.linearVelocity.magnitude > 0.1f && PauseManager.paused == false;
        legsAnimator.SetBool("IsWalking", isMoving);
    }

    void FixedUpdate() //Лучше вынести движение в FixedUpdate а в Update оставить обновление состояний
    {
        //To do: Узнать хот кей для комментирования массивного кода
        switch (currentState)
        {   
            case State.Idle:
                IdleUpdate();
                break;
            case State.Patrol:
                PatrolUpdate();
                break;
            case State.TakeCover:
                TakeCoverUpdate();
                break;
            case State.Engage:
                EngageUpdate();
                break;
        }
    }

    public void StartPatrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        currentPatrolIndex = 0;
        currentState = State.Patrol;
    }

    public void GoToCover()
    {   
        if (currentState == State.TakeCover) return; //Test neww code
        
        if (coverPoints == null || coverPoints.Length == 0) return;

        currentCoverIndex = 0;
        currentState = State.TakeCover;
    }

    public void GoToEngage()
    {
        if (currentState != State.Engage) stateBeforeEngage = currentState;
        currentState = State.Engage;
    }

    private void PatrolUpdate()
    {
        Transform point = patrolPoints[currentPatrolIndex];
        Vector3 direction = (point.position - transform.position).normalized;
        FaceDirection(direction);
        rb2D.linearVelocity = direction * walkingSpeed;

        if (Vector3.Distance(transform.position, point.position) < waypointDistance)
        {
            currentPatrolIndex++;

            if (currentPatrolIndex >= patrolPoints.Length)
            {
                currentPatrolIndex = 0;   
            }
        }
    }

    private void IdleUpdate()
    {
        if (!idleInitialized)
        {   
            baseAngle = transform.rotation.eulerAngles.z;
            idleEnterTime = Time.time;
            idleInitialized = true;
        }

        float offset = Mathf.Sin((Time.time - idleEnterTime) * scanSpeed) * scanAngle;
        transform.rotation = Quaternion.Euler(0, 0, baseAngle + offset);
    }

    private void EnterIdle()
    {
        idleInitialized = false;
        currentState = State.Idle;  
        rb2D.linearVelocity = Vector2.zero;//Test new code
    }

    private void ReturnFromEngage()
    {
        if (stateBeforeEngage == State.Patrol)
        {
            currentState = State.Patrol;
        }
        else
        {
            EnterIdle();
        }
    }

    private void TakeCoverUpdate()
    {
        if (currentCoverIndex >= coverPoints.Length)
        {
            EnterIdle();
            return;
        }

        Transform point = coverPoints[currentCoverIndex];
        Vector3 direction = (point.position - transform.position).normalized;
        FaceDirection(direction);
        rb2D.linearVelocity = direction * walkingSpeed;

        if (Vector3.Distance(transform.position, point.position) < waypointDistance)
        {
            currentCoverIndex++;

            if (currentCoverIndex >= coverPoints.Length)
            {   
                ReturnFromEngage(); // было: EnterIdle();
                rb2D.linearVelocity = Vector2.zero; //Test
            }
        }
    }

    private void EngageUpdate()
    {
        Transform target = enemyVisionSystem.target;

        if (target == null)
        {
            rb2D.linearVelocity = Vector2.zero;
            ReturnFromEngage(); // было: EnterIdle();
            return;
        }

        //float distance = enemyVisionSystem.DistanceToTarget;
        float distance = Vector2.Distance(transform.position, target.position);
        Vector3 direction = (target.position - transform.position).normalized;

        FaceDirection(direction);

        if (distance > preferredRange + rangeTolerance)
        {
            // слишком далеко — сближаемся
            rb2D.linearVelocity = direction * walkingSpeed;
        }
        else if (distance < preferredRange - rangeTolerance)
        {
            // слишком близко — отступаем
            rb2D.linearVelocity = -direction * walkingSpeed;
        }
        else
        {
            // в норме — держим позицию
            rb2D.linearVelocity = Vector2.zero;
        }
    }
    


    private void FaceDirection(Vector3 direction)
    {   
        //To do: Сделать систему поворота как в системе PlayerMovementController вариант с методом поворота без него вроде никак вообще
        if (direction.magnitude < 0.1f) return;
        //Old stable code
        //float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        //transform.rotation = Quaternion.Euler(0, 0, angle + 90f);

        //Test new unstable code
        if (enemyVisionSystem.target == null)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle + 90f);
        }
    }
}
