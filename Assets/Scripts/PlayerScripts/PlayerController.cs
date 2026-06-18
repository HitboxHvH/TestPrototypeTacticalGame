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
    private LineRenderer legsLineRenderer;
    private List<Vector2> pathPoints = new List<Vector2>();
    private int currentPointIndex = 0;
    private bool isDragging = false;
    private static bool anyoneIsDragging = false;


    [Header("Настройки отображения:")]
    [Tooltip("UX панель")]
    public GameObject uxPanel;
    private UXManager uxManager;
    private PauseManager pauseManager;
    private SpriteRenderer hoverIndicatorSpriteRenderer;
    private Animator animator;


    // #########################################
    private PlayerGrenadePlanningSystem grenadePlanning;
    private bool isGrenadeMode = false;
    // #########################################

    // ##########################################    
    private LineRenderer rotationLineRenderer; // Test (ренеймнуть на bodyLineRenderer)
    private bool isRotating = false; // Test
    // ###########################################
    

    [Header("Настройки звука:")]
    [Tooltip("Звук ходьбы")]
    public AudioClip walkAudio;
    private AudioSource audioSource;



    void Start()
    {   
        rb2D = GetComponent<Rigidbody2D>();
        pathBlockLayer = LayerMask.GetMask("Wall", "Obstacle");
        legsLineRenderer = transform.Find("Legs").GetComponent<LineRenderer>();
        uxManager = uxPanel.GetComponent<UXManager>();
        pauseManager = FindFirstObjectByType<PauseManager>();
        hoverIndicatorSpriteRenderer = transform.Find("HoverIndicator").GetComponent<SpriteRenderer>();
        animator = transform.Find("Legs").GetComponent<Animator>();
        audioSource = transform.Find("Legs").GetComponent<AudioSource>();

        grenadePlanning = GetComponent<PlayerGrenadePlanningSystem>(); // Временно потом удалим и перенесем в UX менеджер

        //To do: потом поиграться с значениями и выставить их вручную
        rotationLineRenderer = GetComponent<LineRenderer>();//Test
        rotationLineRenderer.startWidth = 0.05f;
        rotationLineRenderer.endWidth = 0.05f;
        rotationLineRenderer.positionCount = 0;
        rotationLineRenderer.startColor = Color.green;
        rotationLineRenderer.endColor = Color.green;

        // To do: потом поиграться с значениями и выставить их вручную (лайнрендер пути/ног)
        legsLineRenderer.startWidth = 0.05f;
        legsLineRenderer.endWidth = 0.05f;
        legsLineRenderer.positionCount = 0;
        legsLineRenderer.startColor = Color.blue;
        legsLineRenderer.endColor = Color.blue;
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

        HandleGrenadeInput(); //To do: Пока временно чуть позже лучше в UX менеджер все вынести
        UpdateHoverIndicator();
        HandleUXInput();
        HandleRotationInput();// Test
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
        bool isHovered = isDragging == false && anyoneIsDragging == false && playerHit.collider != null && playerHit.collider.gameObject == gameObject;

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
        //To do: Потом ограничитель поставить надо чтобы при использовании поворота игрока он случайно не открыл UX
        if (Mouse.current.rightButton.wasReleasedThisFrame && playerHit.collider != null && playerHit.collider.gameObject == gameObject)
        {
            uxManager.OpenUX();
        }
        //else
        //{
        // //To do: Потом добавить закрытие UX если ты нажал на свободное место где нету UX    
        //}
    }
    

    // #########################################################################
    void HandleRotationInput()
    {   
        if (Mouse.current.rightButton.wasPressedThisFrame && playerHit.collider != null && playerHit.collider.gameObject == gameObject && !UXManager.uxOpen)
        {
            isRotating = true;
            rotationLineRenderer.positionCount = 2;
            rotationLineRenderer.SetPosition(0, transform.position);
        }

        if (isRotating && Mouse.current.rightButton.isPressed)
        {
            rotationLineRenderer.SetPosition(1, mousePosition);
        }

        if (Mouse.current.rightButton.wasReleasedThisFrame && isRotating)
        {
            isRotating = false;
            rotationLineRenderer.positionCount = 0;

            Vector2 direction = mousePosition - (Vector2)transform.position;
            if (direction != Vector2.zero)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle + 90f);
            }
        }
    }
    // ##################################################################################


    void HandlePathDrawing()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && playerHit.collider != null && playerHit.collider.gameObject == gameObject)
        {     
            //To do: Добавить возможность продолжить моделировать путь из любой точки пути
            //To do: Сделать так чтобы боец сразу шел по пути не дожидаясь пока его достроят
            isDragging = true;
            anyoneIsDragging = true;
            legsLineRenderer.positionCount = 1;
            legsLineRenderer.SetPosition(0, transform.position);
            Debug.Log($"PlayerController: Боец {name} начал строить путь.");        
        }

        
        if (isDragging == true)
        {   
            RaycastHit2D wallHit = Physics2D.Raycast(mousePosition, Vector2.zero, 0f, pathBlockLayer);
            if (wallHit.collider == null)
            {
                Vector2 lastPoint = legsLineRenderer.positionCount > 1 ? (Vector2)legsLineRenderer.GetPosition(legsLineRenderer.positionCount - 1) : rb2D.position;
                Vector2 directionToMouse = (mousePosition - lastPoint).normalized;
                float distanceToMouse = Vector2.Distance(lastPoint, mousePosition);

                RaycastHit2D wallBetween = Physics2D.Raycast(lastPoint, directionToMouse, distanceToMouse, pathBlockLayer);
                if (wallBetween.collider != null) Debug.Log("PlayerController: Путь заблокирован стеной между точками.");

                Collider2D nearWall = Physics2D.OverlapCircle(mousePosition, minWallDistance, pathBlockLayer);
                if (nearWall != null) Debug.Log("PlayerController: Слишком близко к стене.");

                if (wallBetween.collider == null && nearWall == null)
                {
                    if (legsLineRenderer.positionCount == 0 || Vector2.Distance(legsLineRenderer.GetPosition(legsLineRenderer.positionCount - 1), mousePosition) > minPointDistance)
                    {
                        legsLineRenderer.positionCount++;
                        legsLineRenderer.SetPosition(legsLineRenderer.positionCount - 1, mousePosition);
                        Debug.Log($"PlayerController: Точка пути добавлена. Всего точек: {legsLineRenderer.positionCount}.");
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
            anyoneIsDragging = false;
            pathPoints.Clear();

            for (int i = 0; i < legsLineRenderer.positionCount; i++)
            {
                pathPoints.Add(legsLineRenderer.GetPosition(i));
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
        legsLineRenderer.positionCount = 0;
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
            legsLineRenderer.positionCount = pathPoints.Count - currentPointIndex;
            for (int i = 0; i < legsLineRenderer.positionCount; i++)
            {
                legsLineRenderer.SetPosition(i, pathPoints[currentPointIndex + i]);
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
