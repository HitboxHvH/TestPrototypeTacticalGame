using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    /* Hitbox:
    Система управления бойцом игроком через приказы.
    Отвечает за:
    - Построение и выполнение пути движения бойца
    - Визуальную обратную связь при наведении курсора
    - Открытие UX-панели управления бойцом
    - Анимацию и звук ходьбы в зависимости от состояния движения
    Планируется: система гранат, продление пути из любой точки,
    немедленное движение во время построения пути
    */

    [Header("Настройки передвижения:")]
    [Tooltip("Скорость передвижения")]
    public float moveSpeed = 1f;
    private bool isPathSet = false;
    private Rigidbody2D rb2D;


    [Header("Настройки пути:")]
    [Tooltip("Минимальное расстояние между точками")]
    public float minPointDistance = 0.05f;
    [Tooltip("Минимальное расстояние до стены")]
    public float minWallDistance = 0.115f;
    private Vector2 mousePosition;
    private RaycastHit2D playerHit;
    private LayerMask pathBlockLayer;
    private LineRenderer lineRenderer;
    private List<Vector2> pathPoints = new List<Vector2>();
    private int currentPointIndex = 0;
    private bool isDragging = false;


    [Header("Настройки отображения:")]
    [Tooltip("UX панель")]
    public GameObject uxPanel;
    private UXManager uxManager;
    private PauseManager pauseManager;
    public SpriteRenderer hoverIndicatorSpriteRenderer;
    //private static bool isTestBool; //Может поможет с отображением индикатора
    private Animator animator;


    // #########################################
    private PlayerGrenadePlanningSystem grenadePlanning;
    private bool isGrenadeMode = false;
    // #########################################
    

    [Header("Настройки звука:")]
    [Tooltip("Звук ходьбы")]
    public AudioClip walkAudio;
    private AudioSource audioSource;



    void Start()
    {   
        rb2D = GetComponent<Rigidbody2D>();
        pathBlockLayer = LayerMask.GetMask("Wall", "Obstacle");
        lineRenderer = transform.Find("Legs").GetComponent<LineRenderer>();
        uxManager = uxPanel.GetComponent<UXManager>();
        pauseManager = FindFirstObjectByType<PauseManager>();
        hoverIndicatorSpriteRenderer = transform.Find("HoverIndicator").GetComponent<SpriteRenderer>();
        animator = transform.Find("Legs").GetComponent<Animator>();
        audioSource = transform.Find("Legs").GetComponent<AudioSource>();

        grenadePlanning = GetComponent<PlayerGrenadePlanningSystem>(); // Временно потом удалим и перенесем в UX менеджер

        // To do: потом поиграться с значениями и выставить их вручную
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.positionCount = 0;
        lineRenderer.startColor = Color.blue;
        lineRenderer.endColor = Color.blue;
    }


    void Update()
    {
        mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        if (UXManager.uxOpen == false) 
        {
            playerHit = Physics2D.Raycast(mousePosition, Vector2.zero);
        }
        else if (UXManager.uxOpen == true && playerHit != default)
        {
            playerHit = default;
        }


        //To do: Пока временно чуть позже лучше в UX менеджер все вынести
        HandleGrenadeInput();


        UpdateHoverIndicator();
        HandleUXInput();
        HandlePathDrawing();
        UpdateMovementAudioAndAnimation();
    }


    // ##########################################################################
    void HandleGrenadeInput()
    {   
        if (Keyboard.current.gKey.wasPressedThisFrame && playerHit.collider != null && playerHit.collider.gameObject == gameObject)
        {   
            isGrenadeMode = true;
            grenadePlanning.StartPlanning(transform.position);
        }

        if (isGrenadeMode && Keyboard.current.gKey.isPressed)
        {
            grenadePlanning.UpdatePlanning(mousePosition);

            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                isGrenadeMode = false;
                grenadePlanning.ThrowGrenade();
            }

            if (Mouse.current.rightButton.wasReleasedThisFrame)
            {
                isGrenadeMode = false;
                grenadePlanning.CancelPlanning();
            }
        }

        if (Keyboard.current.gKey.wasReleasedThisFrame)
        {
            isGrenadeMode = false;
            grenadePlanning.CancelPlanning();
        }
    }
    // ##########################################################################


    void UpdateHoverIndicator()
    {   
        //To do: остается баг при планировании индикатор все еще горит (сделать статик)
        bool isHovered = isDragging == false && playerHit.collider != null && playerHit.collider.gameObject == gameObject;

        if (isHovered == true && hoverIndicatorSpriteRenderer.enabled == false)
        {   
            hoverIndicatorSpriteRenderer.enabled = true;
        }
        else if (isHovered == false && hoverIndicatorSpriteRenderer.enabled == true)
        {   
            hoverIndicatorSpriteRenderer.enabled = false;
        }
    }

    void HandleUXInput()
    {   
        if (Mouse.current.rightButton.wasReleasedThisFrame && playerHit.collider != null && playerHit.collider.gameObject == gameObject)
        {
            uxManager.OpenUX();
        }
        //else
        //{
        // //To do: Потом добавить закрытие UX если ты нажал на свободное место где нету UX    
        //}
    }


    void HandlePathDrawing()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && playerHit.collider != null && playerHit.collider.gameObject == gameObject)
        {     
            //To do: Добавить возможность продолжить моделировать путь из любой точки пути
            //To do: Сделать так чтобы боец сразу шел по пути не дожидаясь пока его достроят
            isDragging = true;
            lineRenderer.positionCount = 1;
            lineRenderer.SetPosition(0, transform.position);
            Debug.Log($"PlayerController: Боец {name} начал строить путь.");        
        }

        
        //To do: можно обьеденить чтобы убрать лишнюю вложенность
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

                Collider2D nearWall = Physics2D.OverlapCircle(mousePosition, minWallDistance, pathBlockLayer);
                if (nearWall != null) Debug.Log("PlayerController: Слишком близко к стене.");

                if (wallBetween.collider == null && nearWall == null)
                {
                    if (lineRenderer.positionCount == 0 || Vector2.Distance(lineRenderer.GetPosition(lineRenderer.positionCount - 1), mousePosition) > minPointDistance)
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
    }


    void UpdateMovementAudioAndAnimation()
    {
        bool isMoving = isPathSet == true && rb2D.linearVelocity.magnitude > 0.1f && PauseManager.paused == false;
        animator.SetBool("IsWalking", isMoving);

        if (isMoving == true && audioSource.isPlaying == false)
        {
            audioSource.PlayOneShot(walkAudio);
        }
        else if (isMoving == false && audioSource.isPlaying == true)
        {
            audioSource.Stop();
        }
    }


    public void ClearPathPoints()
    {       
        if (pathPoints.Count == 0 && isPathSet == false)
        {
            Debug.Log($"PlayerController: Путь бойца {name} уже пуст, очистка невозможна.");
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

            //To do: Нужно работать с визуалом в Update а не в FixedUpdate иначе будут рассинхроны визуальные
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
