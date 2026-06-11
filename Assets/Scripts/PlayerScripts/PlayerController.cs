using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    /* Hitbox:
    Система управления бойцом игроком через приказы что в них входит:
    использование систем различных гранат от осколочных до светошумовых
    возможность открывать различные двери различных сложностей
    (и прочие механики которые будут добавляться)
    */

    [Header("Настройки передвижения:")]
    [Tooltip("Скорость передвижения")]
    public float moveSpeed;
    private bool isMoving = false;
    private Rigidbody2D rb2D;


    [Header("Настройки пути:")]
    [Tooltip("Порог добавления точек")]
    public float pathSmoothness = 0.05f;
    [Tooltip("Минимальное расстояние до стены")]
    public float safeDistance = 0.05f;
    private List<Vector2> pathPoints = new List<Vector2>();
    private LineRenderer lineRenderer;
    private LayerMask wallLayer;
    private int currentPointIndex = 0;
    private bool isDragging = false;


    // ######################################

    public GameObject uxPanel; // ренеймнуть нужно
    public static bool isUXOpen = false; // Временно публична потом сделать приватной
    private PauseManager pauseManager;
    private RaycastHit2D playerHit;

    // ######################################


    [Header("Настройки звука:")]
    [Tooltip("Звук ходьбы")]
    public AudioClip walkAudio;
    private AudioSource audioSource;
    private Animator animator; // Можно будет выше вынести



    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        lineRenderer = GetComponent<LineRenderer>();
        wallLayer = LayerMask.GetMask("Wall");
        pauseManager = FindFirstObjectByType<PauseManager>();
        audioSource = transform.Find("Legs").GetComponent<AudioSource>();
        animator = transform.Find("Legs").GetComponent<Animator>();

        // To do: потом поиграться с значениями и выставить их вручную
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.positionCount = 0;
        lineRenderer.startColor = Color.blue;
        lineRenderer.endColor = Color.blue;
    }


    void Update()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        if (isUXOpen == false) playerHit = Physics2D.Raycast(mousePosition, Vector2.zero);

        if (Mouse.current.rightButton.wasPressedThisFrame) 
        {   
            if (playerHit.collider != null && uxPanel != null && playerHit.collider.gameObject == gameObject && isUXOpen == false)
            {   
                isUXOpen = true;
                pauseManager.PauseOn();
                uxPanel.SetActive(true);
                Debug.Log($"PlayerContoller: UX панель бойца {name} активирована. Режим планирования пути для всех бойцов заблокирован. isUXOpen {isUXOpen}.");
            }
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {   
            if (playerHit.collider != null && playerHit.collider.gameObject == gameObject && isUXOpen == false)
            {   
                //To do: Добавить возможность продолжить моделировать путь из любой точки пути
                isDragging = true;
                lineRenderer.positionCount = 1;
                lineRenderer.SetPosition(0, transform.position);
                Debug.Log($"PlayerController: Боец {name} начал строить путь.");
            }
        }

        
        if (isDragging == true)
        {   
            RaycastHit2D wallHit = Physics2D.Raycast(mousePosition, Vector2.zero, 0f, wallLayer);
            if (wallHit.collider == null)
            {
                Vector2 lastPoint = lineRenderer.positionCount > 1 ? (Vector2)lineRenderer.GetPosition(lineRenderer.positionCount - 1) : rb2D.position;
                Vector2 directionToMouse = (mousePosition - lastPoint).normalized;
                float distanceToMouse = Vector2.Distance(lastPoint, mousePosition);

                RaycastHit2D wallBetween = Physics2D.Raycast(lastPoint, directionToMouse, distanceToMouse, wallLayer);
                if (wallBetween.collider != null) Debug.Log("PlayerController: Путь заблокирован стеной между точками.");

                Collider2D nearWall = Physics2D.OverlapCircle(mousePosition, safeDistance, wallLayer);
                if (nearWall != null) Debug.Log("PlayerController: Слишком близко к стене.");

                if (wallBetween.collider == null && nearWall == null)
                {
                    if (lineRenderer.positionCount == 0 || Vector2.Distance(lineRenderer.GetPosition(lineRenderer.positionCount - 1), mousePosition) > pathSmoothness)
                    {
                        lineRenderer.positionCount++;
                        lineRenderer.SetPosition(lineRenderer.positionCount - 1, mousePosition);
                        Debug.Log($"PlayerController: Точка пути добавлена. Всего точек: {lineRenderer.positionCount}.");
                    }
                }
            }
            else
            {
                Debug.Log("PlayerCotroller: Курсор на стене, точка не добавлена.");
            }
        }


        if (Mouse.current.leftButton.wasReleasedThisFrame && isDragging == true)
        {
            isDragging = false;
            pathPoints.Clear();

            for (int i = 0; i < lineRenderer.positionCount; i++)
            {
                pathPoints.Add(lineRenderer.GetPosition(i));
            }

            currentPointIndex = 0;
            isMoving = true;
            Debug.Log($"PlayerController: Боец {name} идёт по пути из {pathPoints.Count} точек.");
        }


        // To do: не много переделать
        bool isActuallyMoving = isMoving && rb2D.linearVelocity.magnitude > 0.1f;
        animator.SetBool("IsWalking", isActuallyMoving);

        if (isActuallyMoving)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(walkAudio);
            }
        }
        else
        {
            audioSource.Stop();
        }
    }


    public void ClearPathPoints()
    {       
        //To do: Добавить закрытие UI после использования
        isMoving = false;
        lineRenderer.positionCount = 0;
        Debug.Log($"PlayerController: Путь бойца {name} очищен. Удалено {pathPoints.Count} точек.");
        pathPoints.Clear(); 
    }


    void FixedUpdate()
    {
        if (isMoving == true && pathPoints.Count > 0)
        {
            Vector2 currentTarget = pathPoints[currentPointIndex];
            rb2D.MovePosition(Vector2.MoveTowards(rb2D.position, currentTarget, moveSpeed * Time.fixedDeltaTime));

            Vector2 directionToTarget = currentTarget - rb2D.position;
            if (directionToTarget != Vector2.zero)
            {
                float angle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle + 90f);
            }


            lineRenderer.positionCount = pathPoints.Count - currentPointIndex;
            for (int i = 0; i < lineRenderer.positionCount; i++)
            {
                lineRenderer.SetPosition(i, pathPoints[currentPointIndex + i]);
            }

            if (Vector2.Distance(rb2D.position, currentTarget) < 0.1f)
            {
                currentPointIndex++;
                if (currentPointIndex >= pathPoints.Count)
                {   
                    isMoving = false;
                    Debug.Log($"PlayerController: Боец {name} дошёл до конца пути. Удалено {pathPoints.Count} точек.");
                    pathPoints.Clear();
                }
            }
        }
    }
}
