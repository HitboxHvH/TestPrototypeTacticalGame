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
    private bool isPathSet = false;
    private bool isMoving = false;
    private Rigidbody2D rb2D;


    [Header("Настройки пути:")]
    [Tooltip("Порог добавления точек")]
    public float pathSmoothness = 0.05f;
    [Tooltip("Минимальное расстояние до стены")]
    public float safeDistance = 0.115f;
    private List<Vector2> pathPoints = new List<Vector2>();
    private LineRenderer lineRenderer;
    private LayerMask pathBlockLayer;
    private RaycastHit2D playerHit;
    private GameObject hoverIndicator;  // Test (потом ренеймнуть)
    private int currentPointIndex = 0;
    private bool isDragging = false;


    // ######################################

    public GameObject uxPanel;
    private UXManager uxManager;
    private PauseManager pauseManager;
    public static bool isUxOpen = false; // Потом в идеал надо приватной сделать

    // #############################################

    private PlayerGrenadeSystem grenadeSystem;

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
        pathBlockLayer = LayerMask.GetMask("Wall", "Obstacle");
        hoverIndicator = transform.Find("HoverIndicator").gameObject; // Test
        hoverIndicator.SetActive(false); // Test
        uxManager = uxPanel.GetComponent<UXManager>();
        pauseManager = FindFirstObjectByType<PauseManager>();
        audioSource = transform.Find("Legs").GetComponent<AudioSource>();
        grenadeSystem = GetComponent<PlayerGrenadeSystem>();// Test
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
        if (isUxOpen == false) playerHit = Physics2D.Raycast(mousePosition, Vector2.zero);

        // Визуальная обратная связь при наведении (Очень криво написанна чуть позже доработать)
        bool isHovered = playerHit.collider != null && playerHit.collider.gameObject == gameObject && isUxOpen == false;

        if (isHovered == true)
        {
            hoverIndicator.SetActive(isHovered);
            hoverIndicator.GetComponent<Animator>().Play("HoverIndicatorAnimation");
        }
        else
        {
            hoverIndicator.SetActive(false);
        }


        // ##############################################################
        //if (Keyboard.current.gKey.isPressed && playerHit.collider != null && playerHit.collider.gameObject == gameObject)
        //{
        //
        //    if (Keyboard.current.gKey.wasPressedThisFrame) 
        //    {
        //        grenadeSystem.StartPlanning(transform.position);
        //    }
        //
        //    grenadeSystem.UpdatePlanning(mousePosition);
        //}

        //if (Keyboard.current.gKey.wasReleasedThisFrame)
        //{
        //    grenadeSystem.ThrowGrenade();
        //}   
        // ##############################################################


        if (isUxOpen == false && Mouse.current.rightButton.wasReleasedThisFrame)
        {
            if (playerHit.collider != null && uxPanel != null && playerHit.collider.gameObject == gameObject)
            {   
                uxManager.OpenUX();
            }
        }
        //else
        //{
        // //To do: Потом добавить закрытие UX если ты нажал на свободное место где нету UX    
        //}
        

        if (isUxOpen == false && Mouse.current.leftButton.wasPressedThisFrame)
        {   
            if (playerHit.collider != null && playerHit.collider.gameObject == gameObject)
            {   
                //To do: Добавить возможность продолжить моделировать путь из любой точки пути
                //To do: Сделать так чтобы боец сразу шел по пути не дожидаясь пока его достроят
                isDragging = true;
                lineRenderer.positionCount = 1;
                lineRenderer.SetPosition(0, transform.position);
                Debug.Log($"PlayerController: Боец {name} начал строить путь.");
            }
        }

        
        if (isDragging == true)
        {   
            RaycastHit2D wallHit = Physics2D.Raycast(mousePosition, Vector2.zero, 0f, pathBlockLayer);
            if (wallHit.collider == null)
            {
                Vector2 lastPoint = lineRenderer.positionCount > 1 ? (Vector2)lineRenderer.GetPosition(lineRenderer.positionCount - 1) : rb2D.position;
                Vector2 directionToMouse = (mousePosition - lastPoint).normalized;
                float distanceToMouse = Vector2.Distance(lastPoint, mousePosition);

                RaycastHit2D wallBetween = Physics2D.Raycast(lastPoint, directionToMouse, distanceToMouse, pathBlockLayer);
                if (wallBetween.collider != null) Debug.Log("PlayerController: Путь заблокирован стеной между точками.");

                Collider2D nearWall = Physics2D.OverlapCircle(mousePosition, safeDistance, pathBlockLayer);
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
            isPathSet = true;
            Debug.Log($"PlayerController: Боец {name} идёт по пути из {pathPoints.Count} точек.");
        }


        // To do: При планировки пути во время паузы все ок но если начать движение а потом продолжить тогда когда будет пауза будет баг со звуком
        isMoving = isPathSet == true && rb2D.linearVelocity.magnitude > 0.1f && pauseManager.paused == false;
        animator.SetBool("IsWalking", isMoving);

        if (isMoving == true)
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
        if (pathPoints.Count == 0 && isPathSet == false)
        {
            Debug.Log($"PlayerController: Путь бойца {name} уже пуст.");
            return;
        }

        isPathSet = false;
        lineRenderer.positionCount = 0;
        Debug.Log($"PlayerController: Путь бойца {name} очищен. Удалено {pathPoints.Count} точек.");
        pathPoints.Clear(); 
    }


    void FixedUpdate()
    {
        if (isPathSet == true && pathPoints.Count > 0)
        {
            Vector2 currentTarget = pathPoints[currentPointIndex];
            Vector2 direction = (currentTarget - rb2D.position).normalized;
            rb2D.linearVelocity = direction * moveSpeed;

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
                    rb2D.linearVelocity = Vector2.zero;
                    isPathSet = false;
                    Debug.Log($"PlayerController: Боец {name} дошёл до конца пути. Удалено {pathPoints.Count} точек.");
                    pathPoints.Clear();
                }
            }
        }
        else
        {
            rb2D.linearVelocity = Vector2.zero;
        }
    }
}
