using UnityEngine;

public class EnemyController : MonoBehaviour
{   
    //To do: Можно будет потом ренеймнуть на EnemyMovementController

    private enum State { Idle, Patrol, TakeCover }

    [Header("Стартовое состояние")]
    [SerializeField] private State startState = State.Idle;

    [Header("Точки патруля")]
    [SerializeField] private Transform[] patrolPoints;

    [Header("Точки отступления")]
    [SerializeField] private Transform[] coverPoints;

    [Header("Настройки")]
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float waypointDistance = 0.2f;

    private Rigidbody2D rb2D; //Test

    
    private State currentState;
    private int currentPatrolIndex;
    private int currentCoverIndex;


    void Start()
    {   
        rb2D = GetComponent<Rigidbody2D>();//Test
        currentState = startState; //To do: в инспекторе добавить возможность менять стартовое состояние

        if (patrolPoints == null || patrolPoints.Length == 0)
            Debug.LogWarning($"EnemyController на {gameObject.name}: не назначены точки патруля!");

        if (coverPoints == null || coverPoints.Length == 0)
            Debug.LogWarning($"EnemyController на {gameObject.name}: не назначены точки отступления!");
    }


    void FixedUpdate() //Лучше вынести движение в FixedUpdate а Update оставить
    {
        switch (currentState)
        {
            case State.Patrol:
                PatrolUpdate();
                break;
            case State.TakeCover:
                TakeCoverUpdate();
                break;
        }
    }

    public void GoToIdle()
    {
        if (currentState != State.Idle) currentState = State.Idle;
    }


    // --- PATROL ---
    public void StartPatrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        currentPatrolIndex = 0;
        currentState = State.Patrol;
    }

    private void PatrolUpdate()
    {
        Transform point = patrolPoints[currentPatrolIndex];
        Vector3 direction = (point.position - transform.position).normalized;
        //transform.position += direction * moveSpeed * Time.deltaTime;
        rb2D.MovePosition(transform.position + direction * moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, point.position) < waypointDistance)
        {
            currentPatrolIndex++;

            // Дошли до последней — возвращаемся на первую
            if (currentPatrolIndex >= patrolPoints.Length)
                currentPatrolIndex = 0;
        }
    }


    public void GoToCover()
    {
        if (coverPoints == null || coverPoints.Length == 0) return;

        currentCoverIndex = 0;
        currentState = State.TakeCover;
    }

    private void TakeCoverUpdate()
    {
        if (currentCoverIndex >= coverPoints.Length)
        {
            currentState = State.Idle;
            return;
        }

        Transform point = coverPoints[currentCoverIndex];
        Vector3 direction = (point.position - transform.position).normalized;
        rb2D.MovePosition(transform.position + direction * moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, point.position) < waypointDistance)
        {
            currentCoverIndex++;

            if (currentCoverIndex >= coverPoints.Length)
                currentState = State.Idle;
        }
    }
}
